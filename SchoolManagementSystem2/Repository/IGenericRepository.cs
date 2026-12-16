using SchoolManagementSystem2.Models;
using System.Data;

namespace SchoolManagementSystem2.Repository
{
    /// <summary>
    /// Generic Dapper + AutoMapper repository contract for Select, Insert/Update, Delete, and Paged operations.
    /// </summary>
    public interface IGenericRepository<T> where T : class
    {
        List<T> SelectAll(
            string commandText,
            object? parameters = null,
            CommandType commandType = CommandType.StoredProcedure,
            bool suppressErrors = false);

        Task<List<T>> SelectAllAsync(
            string commandText,
            object? parameters = null,
            CommandType commandType = CommandType.StoredProcedure,
            bool suppressErrors = false);

        Task<List<T>> SelectAllAsync<TDbRecord>(
            string commandText,
            object? parameters = null,
            CommandType commandType = CommandType.StoredProcedure,
            bool suppressErrors = false);

        T? SelectSingle(
            string commandText,
            object? parameters = null,
            CommandType commandType = CommandType.StoredProcedure);

        Task<T?> SelectSingleAsync(
            string commandText,
            object? parameters = null,
            CommandType commandType = CommandType.StoredProcedure);

        Task<T?> SelectSingleAsync<TDbRecord>(
            string commandText,
            object? parameters = null,
            CommandType commandType = CommandType.StoredProcedure) where TDbRecord : class;

        T? GetById(string storedProcedure, string idParamName, int? id);

        Task<T?> GetByIdAsync(string storedProcedure, string idParamName, int? id);

        Task<T?> GetByIdAsync<TDbRecord>(string storedProcedure, string idParamName, int? id) where TDbRecord : class;

        Task<PagedResult<T>> GetPagedListAsync(
            string storedProcedure,
            int pageNo,
            int pageSize,
            string controllerName,
            object? extraParameters = null,
            string actionName = "Index",
            bool fallbackToItemCount = false);

        Task<PagedResult<T>> GetPagedListAsync<TDbRecord>(
            string storedProcedure,
            int pageNo,
            int pageSize,
            string controllerName,
            object? extraParameters = null,
            string actionName = "Index",
            bool fallbackToItemCount = false);

        Task<PagedResult<T>> SearchPagedAsync(
            string countSql,
            string dataSql,
            string searchTerm,
            int pageNo,
            int pageSize,
            string controllerName,
            string actionName = "Index");

        Task<PagedResult<T>> SearchPagedAsync<TDbRecord>(
            string countSql,
            string dataSql,
            string searchTerm,
            int pageNo,
            int pageSize,
            string controllerName,
            string actionName = "Index");

        int InsertUpdate(
            string commandText,
            object? parameters = null,
            string? outputParamName = null,
            CommandType commandType = CommandType.StoredProcedure,
            int? duplicateKeyReturnValue = null);

        Task<int> InsertUpdateAsync(
            string commandText,
            object? parameters = null,
            string? outputParamName = null,
            CommandType commandType = CommandType.StoredProcedure,
            int? duplicateKeyReturnValue = null);

        int Delete(string storedProcedure, string idParamName, int? id);

        Task<int> DeleteAsync(string storedProcedure, string idParamName, int? id);
    }
}
