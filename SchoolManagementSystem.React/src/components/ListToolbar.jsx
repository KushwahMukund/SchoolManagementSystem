export default function ListToolbar({
  search,
  onSearchChange,
  searchPlaceholder = 'Search...',
  onExport,
  addLabel,
  onAdd,
  canAdd = true,
}) {
  return (
    <div className="row mb-2 align-items-center">
      <div className="col-sm-12 d-flex flex-wrap align-items-center justify-content-between">
        <div className="d-flex flex-wrap align-items-center">
          {onExport && (
            <button type="button" onClick={onExport} className="btn btn-primary mr-2 mb-2">
              Excel Export
            </button>
          )}
          <div className="input-group mb-2" style={{ width: '280px' }}>
            <div className="input-group-prepend">
              <span className="input-group-text">
                <i className="fas fa-search" />
              </span>
            </div>
            <input
              type="search"
              className="form-control"
              value={search}
              onChange={(e) => onSearchChange(e.target.value)}
              placeholder={searchPlaceholder}
              aria-label={searchPlaceholder}
              autoComplete="off"
            />
          </div>
        </div>
        {addLabel && canAdd && (
          <button type="button" onClick={onAdd} className="btn btn-primary mb-2">
            {addLabel}
          </button>
        )}
      </div>
    </div>
  );
}
