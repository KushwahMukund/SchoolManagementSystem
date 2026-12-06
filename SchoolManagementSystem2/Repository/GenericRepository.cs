using AutoMapper;
using Dapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Extensions;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;
using System.Data;
using System.Data.SqlClient;

namespace SchoolManagementSystem2.Repository
{
    internal static class DefaultMapper
    {
        private static readonly Lazy<IMapper> LazyInstance = new(() =>
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            return config.CreateMapper();
        });

        public static IMapper Instance => LazyInstance.Value;
    }

    /// <summary>
    /// Shared Dapper + AutoMapper execution base for all repositories.
    /// </summary>
    public class BaseRepository
    {
        protected DbContext DbContext { get; }
        protected IMapper Mapper { get; }

        public BaseRepository(DbContext dbContext, IMapper? mapper = null)
        {
            DbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            Mapper = mapper ?? DefaultMapper.Instance;
        }

        protected async Task<List<TEntity>> ExecuteSelectAllAsync<TDbRecord, TEntity>(
            string commandText,
            object? parameters = null,
            CommandType commandType = CommandType.StoredProcedure,
            bool suppressErrors = false)
        {
            try
            {
                await using var connection = DbContext.CreateConnection();
                await connection.OpenAsync();
                var rows = (await connection.QueryAsync<TDbRecord>(commandText, parameters, commandType: commandType)).ToList();
                return MapList<TDbRecord, TEntity>(rows);
            }
            catch when (suppressErrors)
            {
                return new List<TEntity>();
            }
        }

        protected async Task<TEntity?> ExecuteSelectSingleAsync<TDbRecord, TEntity>(
            string commandText,
            object? parameters = null,
            CommandType commandType = CommandType.StoredProcedure)
            where TDbRecord : class
            where TEntity : class
        {
            await using var connection = DbContext.CreateConnection();
            await connection.OpenAsync();
            var row = await connection.QueryFirstOrDefaultAsync<TDbRecord>(commandText, parameters, commandType: commandType);
            return MapSingle<TDbRecord, TEntity>(row);
        }

        protected Task<TEntity?> ExecuteGetByIdAsync<TDbRecord, TEntity>(
            string storedProcedure,
            string idParamName,
            int? id)
            where TDbRecord : class
            where TEntity : class
        {
            if (!id.HasValue || id.Value <= 0)
            {
                return Task.FromResult<TEntity?>(null);
            }

            var dp = new DynamicParameters();
            dp.Add(idParamName, id.Value);

            return ExecuteSelectSingleAsync<TDbRecord, TEntity>(
                storedProcedure,
                dp,
                CommandType.StoredProcedure);
        }

        protected async Task<PagedResult<TEntity>> ExecutePagedListAsync<TDbRecord, TEntity>(
            string storedProcedure,
            int pageNo,
            int pageSize,
            string controllerName,
            object? extraParameters = null,
            string actionName = "Index",
            bool fallbackToItemCount = false) where TEntity : class
        {
            if (pageNo < 1) pageNo = 1;
            if (pageSize < 1) pageSize = ConstantHelper.PageSize;

            var dp = extraParameters is DynamicParameters existing
                ? existing
                : new DynamicParameters(extraParameters);

            dp.Add("@PageNumber", pageNo);
            dp.Add("@RowsOfPage", pageSize);
            dp.Add("@TotalRecords", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await using var connection = DbContext.CreateConnection();
            await connection.OpenAsync();

            var rows = (await connection.QueryAsync<TDbRecord>(storedProcedure, dp, commandType: CommandType.StoredProcedure)).ToList();
            var items = MapList<TDbRecord, TEntity>(rows);

            var totalValue = dp.Get<object?>("@TotalRecords");
            int totalRecords = totalValue != null && totalValue != DBNull.Value
                ? Convert.ToInt32(totalValue)
                : (fallbackToItemCount ? items.Count : 0);

            return BuildPagedResult(items, totalRecords, pageNo, pageSize, string.Empty, controllerName, actionName);
        }

        protected async Task<PagedResult<TEntity>> ExecuteSearchPagedAsync<TDbRecord, TEntity>(
            string countSql,
            string dataSql,
            string searchTerm,
            int pageNo,
            int pageSize,
            string controllerName,
            string actionName = "Index") where TEntity : class
        {
            if (pageNo < 1) pageNo = 1;
            if (pageSize < 1) pageSize = ConstantHelper.PageSize;

            string likePattern = SqlSearchHelper.EscapeLikePattern(searchTerm);

            await using var connection = DbContext.CreateConnection();
            await connection.OpenAsync();

            int totalRecords = await connection.ExecuteScalarAsync<int>(
                countSql,
                new { Search = likePattern });

            var rows = (await connection.QueryAsync<TDbRecord>(
                dataSql,
                new
                {
                    Search = likePattern,
                    PageNumber = pageNo,
                    RowsOfPage = pageSize
                })).ToList();

            var items = MapList<TDbRecord, TEntity>(rows);
            return BuildPagedResult(items, totalRecords, pageNo, pageSize, searchTerm.Trim(), controllerName, actionName);
        }

        protected async Task<int> ExecuteInsertUpdateAsync(
            string commandText,
            object? parameters = null,
            string? outputParamName = null,
            CommandType commandType = CommandType.StoredProcedure,
            int? duplicateKeyReturnValue = null)
        {
            await using var connection = DbContext.CreateConnection();
            await connection.OpenAsync();

            try
            {
                int affectedRows = await connection.ExecuteAsync(commandText, parameters, commandType: commandType);
                if (string.IsNullOrWhiteSpace(outputParamName) || parameters is not DynamicParameters dp)
                {
                    return affectedRows;
                }

                var outputVal = dp.Get<object?>(outputParamName);
                return outputVal != null && outputVal != DBNull.Value
                    ? Convert.ToInt32(outputVal)
                    : 0;
            }
            catch (SqlException ex) when (duplicateKeyReturnValue.HasValue && (ex.Number == 2601 || ex.Number == 2627))
            {
                return duplicateKeyReturnValue.Value;
            }
        }

        protected Task<int> ExecuteDeleteAsync(string storedProcedure, string idParamName, int? id)
        {
            if (!id.HasValue || id.Value <= 0)
            {
                return Task.FromResult(0);
            }

            var dp = new DynamicParameters();
            dp.Add(idParamName, id.Value);

            return ExecuteInsertUpdateAsync(
                storedProcedure,
                dp,
                outputParamName: null,
                commandType: CommandType.StoredProcedure);
        }

        private List<TEntity> MapList<TDbRecord, TEntity>(List<TDbRecord> rows)
        {
            if (typeof(TDbRecord) == typeof(TEntity))
            {
                return (rows as List<TEntity>) ?? rows.Cast<TEntity>().ToList();
            }

            return Mapper.Map<List<TEntity>>(rows);
        }

        private TEntity? MapSingle<TDbRecord, TEntity>(TDbRecord? row)
            where TDbRecord : class
            where TEntity : class
        {
            if (row == null)
            {
                return null;
            }

            if (typeof(TDbRecord) == typeof(TEntity))
            {
                return row as TEntity;
            }

            return Mapper.Map<TEntity>(row);
        }

        private static PagedResult<TEntity> BuildPagedResult<TEntity>(
            List<TEntity> items,
            int totalRecords,
            int pageNo,
            int pageSize,
            string searchTerm,
            string controllerName,
            string actionName) where TEntity : class
        {
            var paged = items.GetPaged(totalRecords, pageNo, pageSize, searchTerm);
            if (!string.IsNullOrEmpty(controllerName))
            {
                paged.ControllerName = controllerName;
                paged.ActionName = actionName;
            }
            return paged;
        }
    }

    /// <summary>
    /// Generic Dapper + AutoMapper repository implementing Select, Insert/Update, Delete, and Paged operations.
    /// </summary>
    public class GenericRepository<T> : BaseRepository, IGenericRepository<T> where T : class
    {
        public GenericRepository(DbContext dbContext, IMapper? mapper = null)
            : base(dbContext, mapper)
        {
        }

        public List<T> SelectAll(
            string commandText,
            object? parameters = null,
            CommandType commandType = CommandType.StoredProcedure,
            bool suppressErrors = false)
            => SelectAllAsync(commandText, parameters, commandType, suppressErrors).GetAwaiter().GetResult();

        public Task<List<T>> SelectAllAsync(
            string commandText,
            object? parameters = null,
            CommandType commandType = CommandType.StoredProcedure,
            bool suppressErrors = false)
            => ExecuteSelectAllAsync<T, T>(commandText, parameters, commandType, suppressErrors);

        public Task<List<T>> SelectAllAsync<TDbRecord>(
            string commandText,
            object? parameters = null,
            CommandType commandType = CommandType.StoredProcedure,
            bool suppressErrors = false)
            => ExecuteSelectAllAsync<TDbRecord, T>(commandText, parameters, commandType, suppressErrors);

        public T? SelectSingle(
            string commandText,
            object? parameters = null,
            CommandType commandType = CommandType.StoredProcedure)
            => SelectSingleAsync(commandText, parameters, commandType).GetAwaiter().GetResult();

        public Task<T?> SelectSingleAsync(
            string commandText,
            object? parameters = null,
            CommandType commandType = CommandType.StoredProcedure)
            => ExecuteSelectSingleAsync<T, T>(commandText, parameters, commandType);

        public Task<T?> SelectSingleAsync<TDbRecord>(
            string commandText,
            object? parameters = null,
            CommandType commandType = CommandType.StoredProcedure) where TDbRecord : class
            => ExecuteSelectSingleAsync<TDbRecord, T>(commandText, parameters, commandType);

        public T? GetById(string storedProcedure, string idParamName, int? id)
            => GetByIdAsync(storedProcedure, idParamName, id).GetAwaiter().GetResult();

        public Task<T?> GetByIdAsync(string storedProcedure, string idParamName, int? id)
            => ExecuteGetByIdAsync<T, T>(storedProcedure, idParamName, id);

        public Task<T?> GetByIdAsync<TDbRecord>(string storedProcedure, string idParamName, int? id) where TDbRecord : class
            => ExecuteGetByIdAsync<TDbRecord, T>(storedProcedure, idParamName, id);

        public Task<PagedResult<T>> GetPagedListAsync(
            string storedProcedure,
            int pageNo,
            int pageSize,
            string controllerName,
            object? extraParameters = null,
            string actionName = "Index",
            bool fallbackToItemCount = false)
            => ExecutePagedListAsync<T, T>(storedProcedure, pageNo, pageSize, controllerName, extraParameters, actionName, fallbackToItemCount);

        public Task<PagedResult<T>> GetPagedListAsync<TDbRecord>(
            string storedProcedure,
            int pageNo,
            int pageSize,
            string controllerName,
            object? extraParameters = null,
            string actionName = "Index",
            bool fallbackToItemCount = false)
            => ExecutePagedListAsync<TDbRecord, T>(storedProcedure, pageNo, pageSize, controllerName, extraParameters, actionName, fallbackToItemCount);

        public Task<PagedResult<T>> SearchPagedAsync(
            string countSql,
            string dataSql,
            string searchTerm,
            int pageNo,
            int pageSize,
            string controllerName,
            string actionName = "Index")
            => ExecuteSearchPagedAsync<T, T>(countSql, dataSql, searchTerm, pageNo, pageSize, controllerName, actionName);

        public Task<PagedResult<T>> SearchPagedAsync<TDbRecord>(
            string countSql,
            string dataSql,
            string searchTerm,
            int pageNo,
            int pageSize,
            string controllerName,
            string actionName = "Index")
            => ExecuteSearchPagedAsync<TDbRecord, T>(countSql, dataSql, searchTerm, pageNo, pageSize, controllerName, actionName);

        public int InsertUpdate(
            string commandText,
            object? parameters = null,
            string? outputParamName = null,
            CommandType commandType = CommandType.StoredProcedure,
            int? duplicateKeyReturnValue = null)
            => InsertUpdateAsync(commandText, parameters, outputParamName, commandType, duplicateKeyReturnValue).GetAwaiter().GetResult();

        public Task<int> InsertUpdateAsync(
            string commandText,
            object? parameters = null,
            string? outputParamName = null,
            CommandType commandType = CommandType.StoredProcedure,
            int? duplicateKeyReturnValue = null)
            => ExecuteInsertUpdateAsync(commandText, parameters, outputParamName, commandType, duplicateKeyReturnValue);

        public int Delete(string storedProcedure, string idParamName, int? id)
            => DeleteAsync(storedProcedure, idParamName, id).GetAwaiter().GetResult();

        public Task<int> DeleteAsync(string storedProcedure, string idParamName, int? id)
            => ExecuteDeleteAsync(storedProcedure, idParamName, id);
    }
}
