import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import api, { extractErrorMessage } from '../services/api';
import { useToast } from '../context/ToastContext';

export default function ClassRoomStudentFormPage() {
  const { id } = useParams();
  const isEdit = Boolean(id);
  const navigate = useNavigate();
  const { showToast } = useToast();

  const [students, setStudents] = useState([]);
  const [classRooms, setClassRooms] = useState([]);
  const [selectedStudentIds, setSelectedStudentIds] = useState([]);
  const [classRoomId, setClassRoomId] = useState('');
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(isEdit);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    Promise.all([api.get('/api/Students/all'), api.get('/api/ClassRooms/all')])
      .then(([stuRes, clsRes]) => {
        if (Array.isArray(stuRes.data)) setStudents(stuRes.data);
        if (Array.isArray(clsRes.data)) setClassRooms(clsRes.data);
      })
      .catch(() => {});

    if (isEdit) {
      setLoading(true);
      api
        .get(`/api/classroom-students/${id}`)
        .then(({ data }) => {
          setClassRoomId(data.classRoomId ? String(data.classRoomId) : '');
          if (Array.isArray(data.studentIds) && data.studentIds.length > 0) {
            setSelectedStudentIds(data.studentIds.map(String));
          } else if (data.studentId) {
            setSelectedStudentIds([String(data.studentId)]);
          }
        })
        .catch((err) => {
          showToast('error', extractErrorMessage(err, 'Failed to load assignment.'));
          navigate('/classroom-students');
        })
        .finally(() => setLoading(false));
    }
  }, [id, isEdit, navigate, showToast]);

  const handleMultiSelectChange = (e) => {
    const selected = Array.from(e.target.selectedOptions).map((opt) => opt.value);
    setSelectedStudentIds(selected);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    const next = {};
    if (selectedStudentIds.length === 0) next.studentIds = 'Please select at least one Student';
    if (!classRoomId) next.classRoomId = 'Please select a valid Class Room';
    setErrors(next);
    if (Object.keys(next).length > 0) return;

    const payload = {
      classRoomId: Number(classRoomId),
      studentIds: selectedStudentIds,
    };

    try {
      setSubmitting(true);
      if (isEdit) {
        await api.put(`/api/classroom-students/${id}`, payload);
        showToast('success', 'Student class assignment updated.');
      } else {
        await api.post('/api/classroom-students', payload);
        showToast('success', 'Students assigned to class successfully.');
      }
      navigate('/classroom-students');
    } catch (err) {
      showToast('error', extractErrorMessage(err, 'Failed to save assignment.'));
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="content-wrapper pt-4 px-4">
      <section className="content">
        <div className="container-fluid">
          <div className="row g-4">
            <div className="col-sm-12 col-xl-6">
              <div className="card card-primary rounded h-100 p-4">
                {loading ? (
                  <div className="py-4 text-center text-muted">Loading...</div>
                ) : (
                  <form onSubmit={handleSubmit} noValidate>
                    <div className="form-group">
                      <label className="control-label">Student Name</label>
                      <select
                        multiple
                        className="form-control"
                        style={{ minHeight: '160px' }}
                        value={selectedStudentIds}
                        onChange={handleMultiSelectChange}
                      >
                        {students.map((st) => (
                          <option key={st.studentId} value={String(st.studentId)}>
                            {st.name}
                          </option>
                        ))}
                      </select>
                      <small className="form-text text-muted">
                        Hold Ctrl (or Cmd) to select multiple students.
                      </small>
                      {errors.studentIds && <span className="text-danger small">{errors.studentIds}</span>}
                    </div>

                    <div className="form-group">
                      <label className="control-label">Class Room</label>
                      <select
                        className="form-control"
                        value={classRoomId}
                        onChange={(e) => setClassRoomId(e.target.value)}
                      >
                        <option value="">--Select Class Room--</option>
                        {classRooms.map((cr) => (
                          <option key={cr.classRoomId} value={cr.classRoomId}>
                            {cr.section} {cr.grade}
                          </option>
                        ))}
                      </select>
                      {errors.classRoomId && <span className="text-danger small">{errors.classRoomId}</span>}
                    </div>

                    <div className="form-group mt-3">
                      <button type="submit" className="btn btn-primary" disabled={submitting}>
                        {submitting ? 'Saving...' : 'Save'}
                      </button>
                      <button
                        type="button"
                        onClick={() => navigate('/classroom-students')}
                        className="btn btn-primary mb-2"
                        style={{ float: 'right' }}
                      >
                        Back
                      </button>
                    </div>
                  </form>
                )}
              </div>
            </div>
          </div>
        </div>
      </section>
    </div>
  );
}
