export default function Pagination({ currentPage, totalPages, totalRecords, onPageChange }) {
  if (!totalPages || totalPages <= 1) {
    return null;
  }

  const safeCurrentPage = Math.min(Math.max(currentPage || 1, 1), totalPages);
  let startPage = Math.max(1, safeCurrentPage - 1);
  let endPage = Math.min(totalPages, safeCurrentPage + 1);

  if (safeCurrentPage === 1) {
    endPage = Math.min(totalPages, 3);
  } else if (safeCurrentPage === totalPages) {
    startPage = Math.max(1, totalPages - 2);
  }

  const pages = [];
  for (let i = startPage; i <= endPage; i += 1) {
    pages.push(i);
  }

  return (
    <div className="container-fluid pt-4 px-4">
      <div className="row g-4 align-items-center">
        <div className="col-sm-12 col-xl-5">
          <span className="text-muted">
            Page {safeCurrentPage} of {totalPages} ({totalRecords} Total Records)
          </span>
        </div>
        <div className="col-sm-12 col-xl-7">
          <div className="rounded h-100 p-2">
            <div className="btn-toolbar" role="toolbar" style={{ justifyContent: 'flex-end', alignItems: 'center', gap: '4px' }}>
              {safeCurrentPage > 1 ? (
                <button
                  type="button"
                  className="btn btn-outline-primary"
                  onClick={() => onPageChange(1)}
                >
                  First Page
                </button>
              ) : (
                <span className="btn btn-outline-secondary disabled" aria-disabled="true">
                  First Page
                </span>
              )}

              {startPage > 1 && (
                <span className="px-2 text-muted font-weight-bold" aria-hidden="true">
                  ...
                </span>
              )}

              {pages.map((page) =>
                safeCurrentPage === page ? (
                  <span className="btn btn-primary active" aria-current="page" key={page}>
                    {page}
                  </span>
                ) : (
                  <button
                    type="button"
                    className="btn btn-outline-primary"
                    key={page}
                    onClick={() => onPageChange(page)}
                  >
                    {page}
                  </button>
                )
              )}

              {endPage < totalPages && (
                <span className="px-2 text-muted font-weight-bold" aria-hidden="true">
                  ...
                </span>
              )}

              {safeCurrentPage < totalPages ? (
                <button
                  type="button"
                  className="btn btn-outline-primary"
                  onClick={() => onPageChange(totalPages)}
                >
                  Last Page
                </button>
              ) : (
                <span className="btn btn-outline-secondary disabled" aria-disabled="true">
                  Last Page
                </span>
              )}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
