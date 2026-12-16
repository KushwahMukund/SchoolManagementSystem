import { Link, useNavigate } from 'react-router-dom';
import ListToolbar from '../components/ListToolbar';
import Pagination from '../components/Pagination';
import { SCREEN_IDS, useAuth } from '../context/AuthContext';
import usePagedList from '../hooks/usePagedList';

export default function SubjectsPage() {
  const navigate = useNavigate();
  const { getScreenPermission } = useAuth();
  const perms = getScreenPermission(SCREEN_IDS.Subject);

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
  } = usePagedList('/api/Subjects');

  return (
    <div className="content-wrapper pt-4 px-4">
      <ListToolbar
        search={search}
        onSearchChange={setSearch}
        searchPlaceholder="Search subject..."
        onExport={() => handleExport('Subject.xlsx')}
        addLabel="Add Subject"
        onAdd={() => navigate('/subjects/create')}
        canAdd={perms.isAdd}
      />

      <div className="row g-4">
        <div className="col-sm-12 col-xl-12">
          <div className="card card-body rounded h-100 p-4">
            <div className="table-responsive">
              <table className="table">
                <thead>
                  <tr>
                    <th>Subject Code</th>
                    <th>Subject</th>
                    <th>Grade</th>
                    <th>Subject Type</th>
                    <th>Status</th>
                    <th>Description</th>
                    <th>Action</th>
                  </tr>
                </thead>
                <tbody>
                  {loading ? (
                    <tr>
                      <td colSpan={7} className="text-center text-muted py-3">
                        Loading subjects...
                      </td>
                    </tr>
                  ) : items.length > 0 ? (
                    items.map((item) => (
                      <tr key={item.subjectId}>
                        <td>{item.subjectCode}</td>
                        <td>{item.name}</td>
                        <td>{item.grade}</td>
                        <td>{item.subjectType}</td>
                        <td>
                          <span
                            className={`badge ${
                              item.status === 'Inactive' ? 'badge-secondary' : 'badge-success'
                            }`}
                          >
                            {item.status || 'Active'}
                          </span>
                        </td>
                        <td>{item.description}</td>
                        <td>
                          {perms.isEdit && (
                            <Link to={`/subjects/edit/${item.subjectId}`} title="Edit">
                              <i className="fas fa-edit" />
                            </Link>
                          )}
                          {perms.isEdit && perms.isDelete && <span> | </span>}
                          {perms.isDelete && (
                            <a
                              href="#delete"
                              title="Delete"
                              onClick={(e) => {
                                e.preventDefault();
                                handleDelete(item.subjectId, 'Subject');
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
                      <td colSpan={7} className="text-center text-muted py-3">
                        No subjects found.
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
