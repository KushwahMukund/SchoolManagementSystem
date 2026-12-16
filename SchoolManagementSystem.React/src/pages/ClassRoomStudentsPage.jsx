import { Link, useNavigate } from 'react-router-dom';
import ListToolbar from '../components/ListToolbar';
import Pagination from '../components/Pagination';
import { SCREEN_IDS, useAuth } from '../context/AuthContext';
import usePagedList from '../hooks/usePagedList';

export default function ClassRoomStudentsPage() {
  const navigate = useNavigate();
  const { getScreenPermission } = useAuth();
  const perms = getScreenPermission(SCREEN_IDS.StudentClass);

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
  } = usePagedList('/api/classroom-students');

  return (
    <div className="content-wrapper pt-4 px-4">
      <ListToolbar
        search={search}
        onSearchChange={setSearch}
        searchPlaceholder="Search student class..."
        onExport={() => handleExport('ClassStudent.xlsx')}
        addLabel="Add Student Class"
        onAdd={() => navigate('/classroom-students/create')}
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
                    <th>Section</th>
                    <th>Grade</th>
                    <th>Action</th>
                  </tr>
                </thead>
                <tbody>
                  {loading ? (
                    <tr>
                      <td colSpan={4} className="text-center text-muted py-3">
                        Loading student classes...
                      </td>
                    </tr>
                  ) : items.length > 0 ? (
                    items.map((item) => (
                      <tr key={item.classRoomStudentId}>
                        <td>{item.name}</td>
                        <td>{item.section}</td>
                        <td>{item.grade}</td>
                        <td>
                          {perms.isEdit && (
                            <Link to={`/classroom-students/edit/${item.classRoomStudentId}`} title="Edit">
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
                                handleDelete(item.classRoomStudentId, 'Student Class');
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
                      <td colSpan={4} className="text-center text-muted py-3">
                        No student classes found.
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
