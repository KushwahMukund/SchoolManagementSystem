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
  if (status === 'Transferred') return 'badge-warning';
  return 'badge-success';
}

export default function StudentsPage() {
  const navigate = useNavigate();
  const { getScreenPermission } = useAuth();
  const { showToast } = useToast();
  const perms = getScreenPermission(SCREEN_IDS.Student);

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
  } = usePagedList('/api/Students');

  const [detailsModal, setDetailsModal] = useState({ open: false, loading: false, student: null });

  const openDetails = async (id) => {
    setDetailsModal({ open: true, loading: true, student: null });
    try {
      const { data } = await api.get(`/api/Students/${id}`);
      setDetailsModal({ open: true, loading: false, student: data });
    } catch (err) {
      setDetailsModal({ open: false, loading: false, student: null });
      showToast('error', extractErrorMessage(err, 'Unable to load student details.'));
    }
  };

  const student = detailsModal.student;
  const studentImage = student?.image ? `/dist/img/${student.image}` : '/dist/img/avtar.jpg';

  return (
    <div className="content-wrapper pt-4 px-4">
      <ListToolbar
        search={search}
        onSearchChange={setSearch}
        searchPlaceholder="Search student..."
        onExport={() => handleExport('Student.xlsx')}
        addLabel="Add Student"
        onAdd={() => navigate('/students/create')}
        canAdd={perms.isAdd}
      />

      <div className="row g-4">
        <div className="col-sm-12 col-xl-12">
          <div className="card card-body rounded h-100 p-4">
            <div className="table-responsive">
              <table className="table">
                <thead>
                  <tr>
                    <th>Admission No.</th>
                    <th>Name</th>
                    <th>Class</th>
                    <th>Section</th>
                    <th>Email</th>
                    <th>Phone</th>
                    <th>Status</th>
                    <th>Action</th>
                  </tr>
                </thead>
                <tbody>
                  {loading ? (
                    <tr>
                      <td colSpan={8} className="text-center text-muted py-3">
                        Loading students...
                      </td>
                    </tr>
                  ) : items.length > 0 ? (
                    items.map((item) => (
                      <tr key={item.studentId}>
                        <td>{item.admissionNumber || '-'}</td>
                        <td>{item.name}</td>
                        <td>{item.class || '-'}</td>
                        <td>{item.section || '-'}</td>
                        <td>{item.email}</td>
                        <td>{item.phone}</td>
                        <td>
                          <span className={`badge ${statusBadgeClass(item.studentStatus)}`}>
                            {item.studentStatus || 'Active'}
                          </span>
                        </td>
                        <td>
                          <button
                            type="button"
                            className="btn btn-sm btn-info mr-1"
                            title="Full Details"
                            onClick={() => openDetails(item.studentId)}
                          >
                            <i className="fas fa-eye" /> Full Details
                          </button>
                          {perms.isEdit && (
                            <Link to={`/students/edit/${item.studentId}`} title="Edit">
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
                                handleDelete(item.studentId, 'Student');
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
                      <td colSpan={8} className="text-center text-muted py-3">
                        No students found.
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

      {/* Student Full Details Modal */}
      {detailsModal.open && (
        <div
          className="sms-modal-backdrop"
          onClick={() => setDetailsModal({ open: false, loading: false, student: null })}
        >
          <div className="modal fade show" tabIndex={-1} role="dialog">
            <div className="modal-dialog modal-lg" onClick={(e) => e.stopPropagation()}>
              <div className="modal-content">
                <div className="modal-header bg-primary text-white">
                  <h5 className="modal-title">Student Full Details</h5>
                  <button
                    type="button"
                    className="close text-white"
                    aria-label="Close"
                    onClick={() => setDetailsModal({ open: false, loading: false, student: null })}
                  >
                    <span aria-hidden="true">&times;</span>
                  </button>
                </div>
                <div className="modal-body">
                  {detailsModal.loading || !student ? (
                    <div className="py-4 text-center text-muted">Loading student details...</div>
                  ) : (
                    <>
                      <div className="d-flex align-items-center mb-3 pb-3 border-bottom">
                        <img
                          src={studentImage}
                          alt={student.name}
                          className="rounded-circle mr-3"
                          style={{ width: '64px', height: '64px', objectFit: 'cover' }}
                          onError={(e) => {
                            e.currentTarget.onerror = null;
                            e.currentTarget.src = '/dist/img/avtar.jpg';
                          }}
                        />
                        <div>
                          <h5 className="mb-1">{student.name}</h5>
                          <div className="text-muted">
                            {student.class || student.section ? (
                              <span>
                                {student.class} {student.section ? `(${student.section})` : ''}
                              </span>
                            ) : (
                              <span>Student</span>
                            )}
                            {student.admissionNumber && (
                              <span> &bull; Admission No: {student.admissionNumber}</span>
                            )}
                          </div>
                          <span className={`badge ${statusBadgeClass(student.studentStatus)} mt-1`}>
                            {student.studentStatus || 'Active'}
                          </span>
                        </div>
                      </div>

                      <div className="row">
                        <div className="col-md-6 mb-2">
                          <strong>Admission Number:</strong>
                          <br />
                          <span>{student.admissionNumber || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Admission Date:</strong>
                          <br />
                          <span>{formatDate(student.admissionDate)}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Class:</strong>
                          <br />
                          <span>{student.class || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Section:</strong>
                          <br />
                          <span>{student.section || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Roll Number:</strong>
                          <br />
                          <span>{student.rollNumber || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Academic Year:</strong>
                          <br />
                          <span>{student.academicYear || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Name:</strong>
                          <br />
                          <span>{student.name}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Parents:</strong>
                          <br />
                          <span>{student.parentName || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Email:</strong>
                          <br />
                          <span>{student.email}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Phone:</strong>
                          <br />
                          <span>{student.phone || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Gender:</strong>
                          <br />
                          <span>{student.sex || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Date Of Birth:</strong>
                          <br />
                          <span>{formatDate(student.dateOfBirth)}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Father Phone:</strong>
                          <br />
                          <span>{student.fatherPhone || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Mother Phone:</strong>
                          <br />
                          <span>{student.motherPhone || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Guardian Name:</strong>
                          <br />
                          <span>{student.guardianName || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Guardian Relationship:</strong>
                          <br />
                          <span>{student.guardianRelationship || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Emergency Contact:</strong>
                          <br />
                          <span>{student.emergencyContact || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Blood Group:</strong>
                          <br />
                          <span>{student.bloodGroup || '-'}</span>
                        </div>
                        <div className="col-md-6 mb-2">
                          <strong>Previous School:</strong>
                          <br />
                          <span>{student.previousSchool || '-'}</span>
                        </div>
                        <div className="col-12 mt-2">
                          <strong>Address:</strong>
                          <br />
                          <span>{student.address || '-'}</span>
                        </div>
                      </div>
                    </>
                  )}
                </div>
                <div className="modal-footer">
                  <button
                    type="button"
                    className="btn btn-secondary"
                    onClick={() => setDetailsModal({ open: false, loading: false, student: null })}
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
