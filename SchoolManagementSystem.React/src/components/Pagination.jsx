export default function Pagination({ currentPage, totalPages, totalRecords, onPageChange }) {
  if (!totalPages || totalPages <= 1) {
    return null;
  }

  const pages = Array.from({ length: totalPages }, (_, index) => index + 1);

  return (
    <div className="container-fluid pt-4 px-4">
      <div className="row g-4 align-items-center">
        <div className="col-sm-12 col-xl-6">
          <span className="text-muted">
            Page {currentPage} of {totalPages} ({totalRecords} Total Records)
          </span>
        </div>
        <div className="col-sm-12 col-xl-6">
          <div className="rounded h-100 p-2">
            <div className="btn-toolbar" role="toolbar" style={{ justifyContent: 'flex-end' }}>
              {pages.map((page) => (
                <div className="btn-group me-2" role="group" key={page}>
                  {currentPage === page ? (
                    <span className="btn btn-primary active" style={{ marginRight: '2px' }}>
                      {page}
                    </span>
                  ) : (
                    <button
                      type="button"
                      className="btn btn-outline-primary"
                      style={{ marginRight: '2px' }}
                      onClick={() => onPageChange(page)}
                    >
                      {page}
                    </button>
                  )}
                </div>
              ))}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
