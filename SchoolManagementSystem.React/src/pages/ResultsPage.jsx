import { useNavigate } from 'react-router-dom';
import ListToolbar from '../components/ListToolbar';
import Pagination from '../components/Pagination';
import { SCREEN_IDS, useAuth } from '../context/AuthContext';
import usePagedList from '../hooks/usePagedList';

export default function ResultsPage() {
  const navigate = useNavigate();
  const { getScreenPermission } = useAuth();
  const perms = getScreenPermission(SCREEN_IDS.Result);

  const {
    items,
    currentPage,
    totalPages,
    totalRecords,
    search,
    setSearch,
    setPageNo,
    loading,
    handleDelete,
    handleExport,
  } = usePagedList('/api/Results');

  return (
    <div className="content-wrapper pt-4 px-4">
      <ListToolbar
        search={search}
        onSearchChange={setSearch}
        searchPlaceholder="Search result..."
        onExport={() => handleExport('Result.xlsx')}
        addLabel="Add Result"
        onAdd={() => navigate('/results/create')}
        canAdd={perms.isAdd}
      />

      <div className="row g-4">
        <div className="col-sm-12 col-xl-12">
          <div className="card card-body rounded h-100 p-4">
            <div className="table-responsive">
              <table className="table">
                <thead>
                  <tr>
                    <th>Student Name</th>
                    <th>Subject Name</th>
                    <th>Exam</th>
                    <th>Marks</th>
                    <th>Action</th>
                  </tr>
                </thead>
                <tbody>
                  {loading ? (
                    <tr>
                      <td colSpan={5} className="text-center text-muted py-3">
                        Loading results...
                      </td>
                    </tr>
                  ) : items.length > 0 ? (
                    items.map((item) => (
                      <tr key={item.resultId}>
                        <td>{item.studentName}</td>
                        <td>{item.subjectName || item.subjcetName || '-'}</td>
                        <td>{item.examTypeDescription || item.examName || '-'}</td>
                        <td>{item.marks}</td>
                        <td>
                          {perms.isDelete && (
                            <a
                              href="#delete"
                              title="Delete"
                              onClick={(e) => {
                                e.preventDefault();
                                handleDelete(item.resultId, 'Result');
                              }}
                            >
                              <i className="fas fa-trash" />
                            </a>
                          )}
                        </td>
                      </tr>
                    ))
                  ) : (
                    <tr>
                      <td colSpan={5} className="text-center text-muted py-3">
                        No results found.
                      </td>
                    </tr>
                  )}
                </tbody>
              </table>
            </div>

            <Pagination
              currentPage={currentPage}
              totalPages={totalPages}
              totalRecords={totalRecords}
              onPageChange={setPageNo}
            />
          </div>
        </div>
      </div>
    </div>
  );
}
