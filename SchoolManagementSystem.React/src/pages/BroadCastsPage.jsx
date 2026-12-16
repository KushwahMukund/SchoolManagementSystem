import { Link, useNavigate } from 'react-router-dom';
import ListToolbar from '../components/ListToolbar';
import Pagination from '../components/Pagination';
import { SCREEN_IDS, useAuth } from '../context/AuthContext';
import usePagedList from '../hooks/usePagedList';

function formatDate(val) {
  if (!val) return '-';
  const d = new Date(val);
  if (Number.isNaN(d.getTime()) || d.getFullYear() <= 1) return '-';
  const day = String(d.getDate()).padStart(2, '0');
  const month = String(d.getMonth() + 1).padStart(2, '0');
  return `${day}-${month}-${d.getFullYear()}`;
}

export default function BroadCastsPage() {
  const navigate = useNavigate();
  const { getScreenPermission } = useAuth();
  const perms = getScreenPermission(SCREEN_IDS.BroadCast);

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
  } = usePagedList('/api/BroadCasts');

  return (
    <div className="content-wrapper pt-4 px-4">
      <ListToolbar
        search={search}
        onSearchChange={setSearch}
        searchPlaceholder="Search broadcast..."
        addLabel="Add BroadCast"
        onAdd={() => navigate('/broadcasts/create')}
        canAdd={perms.isAdd}
      />

      <div className="row g-4">
        <div className="col-sm-12 col-xl-12">
          <div className="card card-body rounded h-100 p-4">
            <div className="table-responsive">
              <table className="table">
                <thead>
                  <tr>
                    <th>Message</th>
                    <th>IsTeacher</th>
                    <th>IsStudent</th>
                    <th>Priority</th>
                    <th>Start Date</th>
                    <th>End Date</th>
                    <th>Action</th>
                  </tr>
                </thead>
                <tbody>
                  {loading ? (
                    <tr>
                      <td colSpan={7} className="text-center text-muted py-3">
                        Loading broadcasts...
                      </td>
                    </tr>
                  ) : items.length > 0 ? (
                    items.map((item) => (
                      <tr key={item.broadCastId}>
                        <td>{item.message}</td>
                        <td>
                          <input type="checkbox" className="form-check-input ml-2" checked={Boolean(item.isTeacher)} disabled />
                        </td>
                        <td>
                          <input type="checkbox" className="form-check-input ml-2" checked={Boolean(item.isStudent)} disabled />
                        </td>
                        <td>{item.messagePriorityTypeDescription || item.priority}</td>
                        <td>{formatDate(item.startDate)}</td>
                        <td>{formatDate(item.endDate)}</td>
                        <td>
                          {perms.isEdit && (
                            <Link to={`/broadcasts/edit/${item.broadCastId}`} title="Edit">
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
                                handleDelete(item.broadCastId, 'Broadcast');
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
                        No broadcasts found.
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
