import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import ListToolbar from '../components/ListToolbar';
import Pagination from '../components/Pagination';
import { SCREEN_IDS, useAuth } from '../context/AuthContext';
import usePagedList from '../hooks/usePagedList';
import api, { extractErrorMessage } from '../services/api';
import { useToast } from '../context/ToastContext';

function formatDate(val) {
  if (!val) return '-';
  const d = new Date(val);
  if (Number.isNaN(d.getTime()) || d.getFullYear() <= 1) return '-';
  const day = String(d.getDate()).padStart(2, '0');
  const month = String(d.getMonth() + 1).padStart(2, '0');
  return `${day}-${month}-${d.getFullYear()}`;
}

function statusBadgeClass(status) {
  if (status === 'Inactive') return 'badge-secondary';
  if (status === 'On Leave') return 'badge-warning';
  return 'badge-success';
}

export default function TeachersPage() {
  const navigate = useNavigate();
  const { getScreenPermission } = useAuth();
  const { showToast } = useToast();
  const perms = getScreenPermission(SCREEN_IDS.Teacher);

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
  } = usePagedList('/api/Teachers');

  const [detailsModal, setDetailsModal] = useState({ open: false, loading: false, teacher: null });

  const openDetails = async (id) => {
    setDetailsModal({ open: true, loading: true, teacher: null });
    try {
      const { data } = await api.get(`/api/Teachers/${id}`);
      setDetailsModal({ open: true, loading: false, teacher: data });
    } catch (err) {
      setDetailsModal({ open: false, loading: false, teacher: null });
      showToast('error', extractErrorMessage(err, 'Unable to load teacher information.'));
    }
  };

  const teacher = detailsModal.teacher;
  const teacherImage = teacher?.image ? `/dist/img/${teacher.image}` : '/dist/img/avtar.jpg';

  return (
    <div className="content-wrapper pt-4 px-4">
      <ListToolbar
        search={search}
        onSearchChange={setSearch}
        searchPlaceholder="Search teacher..."
        onExport={() => handleExport('Teacher.xlsx')}
        addLabel="Add Teacher"
        onAdd={() => navigate('/teachers/create')}
        canAdd={perms.isAdd}
      />

      <div className="row g-4">
        <div className="col-sm-12 col-xl-12">
          <div className="card card-body rounded h-100 p-4">
            <div className="table-responsive">
              <table className="table">
                <thead>
                  <tr>
                    <th>Employee ID</th>
                    <th>Name</th>
                    <th>Subject</th>
                    <th>Email</th>
                    <th>Status</th>
                    <th>Action</th>
                  </tr>
                </thead>
                <tbody>
                  {loading ? (
                    <tr>
                      <td colSpan={6} className="text-center text-muted py-3">
                        Loading teachers...
                      </td>
                    </tr>
                  ) : items.length > 0 ? (
                    items.map((item) => (
                      <tr key={item.teacherId}>
                        <td>{item.employeeId || '-'}</td>
                        <td>{item.name}</td>
                        <td>{item.specialization || '-'}</td>
                        <td>{item.email}</td>
                        <td>
                          <span className={`badge ${statusBadgeClass(item.status)}`}>
                            {item.status || 'Active'}
                          </span>
                        </td>
                        <td>
                          <button
                            type="button"
                            className="btn btn-sm btn-info mr-1"
                            title="Full Information"
                            onClick={() => openDetails(item.teacherId)}
                          >
                            <i className="fas fa-eye" />
                          </button>
                          {perms.isEdit && (
                            <Link to={`/teachers/edit/${item.teacherId}`} title="Edit">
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
                                handleDelete(item.teacherId, 'Teacher');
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
                      <td colSpan={6} className="text-center text-muted py-3">
                        No teachers found.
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

      {/* Teacher Full Information Modal */}
      {detailsModal.open && (
        <div
          className="sms-modal-backdrop"
          onClick={() => setDetailsModal({ open: false, loading: false, teacher: null })}
        >
          <div className="modal fade show" tabIndex={-1} role="dialog">
            <div className="modal-dialog modal-lg" onClick={(e) => e.stopPropagation()}>
              <div className="modal-content">
                <div className="modal-header bg-primary text-white">
                  <h5 className="modal-title">Teacher Full Information</h5>
                  <button
                    type="button"
                    className="close text-white"
                    aria-label="Close"
                    onClick={() => setDetailsModal({ open: false, loading: false, teacher: null })}
                  >
                    <span aria-hidden="true">&times;</span>
                  </button>
                </div>
                <div className="modal-body">
                  {detailsModal.loading || !teacher ? (
                    <div className="py-4 text-center text-muted">Loading teacher details...</div>
                  ) : (
                    <>
                      <div className="d-flex align-items-center mb-3 pb-3 border-bottom">
                        <img
                          src={teacherImage}
                          alt={teacher.name}
                          className="rounded-circle mr-3"
                          style={{ width: '64px', height: '64px', objectFit: 'cover' }}
                          onError={(e) => {
                            e.currentTarget.onerror = null;
                            e.currentTarget.src = '/dist/img/avtar.jpg';
                          }}
                        />
                        <div>
                          <h5 className="mb-1">{teacher.name}</h5>
                          <div className="text-muted">
                            {teacher.designation || 'Teacher'}
                            {teacher.employeeId && <span> &bull; ID: {teacher.employeeId}</span>}
                          </div>
                          <span className={`badge ${statusBadgeClass(teacher.status)} mt-1`}>
                            {teacher.status || 'Active'}
                          </span>
                        </div>
                      </div>

                      <div className="row">
                        <div className="col-md-6 mb-2">
                          <strong>Employee ID:</strong>
                          <br />
                          <span>{teacher.employeeId || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Name:</strong>
                          <br />
                          <span>{teacher.name}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Email:</strong>
                          <br />
                          <span>{teacher.email}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Phone:</strong>
                          <br />
                          <span>{teacher.phone || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Gender:</strong>
                          <br />
                          <span>{teacher.sex || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Date Of Birth:</strong>
                          <br />
                          <span>{formatDate(teacher.dateOfBirth)}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Designation:</strong>
                          <br />
                          <span>{teacher.designation || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Subject / Specialization:</strong>
                          <br />
                          <span>{teacher.specialization || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Qualification:</strong>
                          <br />
                          <span>{teacher.qualification || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Employment Type:</strong>
                          <br />
                          <span>{teacher.employmentType || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Status:</strong>
                          <br />
                          <span>{teacher.status || 'Active'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Emergency Contact:</strong>
                          <br />
                          <span>{teacher.emergencyContact || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Blood Group:</strong>
                          <br />
                          <span>{teacher.bloodGroup || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Date Of Joining:</strong>
                          <br />
                          <span>{formatDate(teacher.dateOfJoining)}</span>
                        </div>
                        <div className="col-12 mt-2">
                          <strong>Address:</strong>
                          <br />
                          <span>{teacher.address || '-'}</span>
                        </div>
                      </div>
                    </>
                  )}
                </div>
                <div className="modal-footer">
                  <button
                    type="button"
                    className="btn btn-secondary"
                    onClick={() => setDetailsModal({ open: false, loading: false, teacher: null })}
                  >
                    Close
                  </button>
                </div>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
