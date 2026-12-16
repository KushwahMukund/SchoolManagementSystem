import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import api, { extractErrorMessage } from '../services/api';
import { useToast } from '../context/ToastContext';

const GRADES = ['A', 'B', 'C', 'D', 'E', 'F', 'G', 'H'];

export default function ClassRoomFormPage() {
  const { id } = useParams();
  const isEdit = Boolean(id);
  const navigate = useNavigate();
  const { showToast } = useToast();

  const [teachers, setTeachers] = useState([]);
  const [form, setForm] = useState({ section: '', grade: '', teacherId: '' });
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(isEdit);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    api
      .get('/api/Teachers/all')
      .then(({ data }) => {
        if (Array.isArray(data)) setTeachers(data);
      })
      .catch(() => {});

    if (isEdit) {
      setLoading(true);
      api
        .get(`/api/ClassRooms/${id}`)
        .then(({ data }) => {
          setForm({
            section: data.section || '',
            grade: data.grade || '',
            teacherId: data.teacherId ? String(data.teacherId) : '',
          });
        })
        .catch((err) => {
          showToast('error', extractErrorMessage(err, 'Failed to load classroom.'));
          navigate('/classrooms');
        })
        .finally(() => setLoading(false));
    }
  }, [id, isEdit, navigate, showToast]);

  const handleSubmit = async (e) => {
    e.preventDefault();
    const next = {};
    if (!form.section.trim()) next.section = 'Please enter Section';
    if (!form.grade) next.grade = 'Please select Grade';
    if (!form.teacherId) next.teacherId = 'Please select a valid Teacher';
    setErrors(next);
    if (Object.keys(next).length > 0) return;

    const payload = {
      section: form.section.trim(),
      grade: form.grade,
      teacherId: Number(form.teacherId),
    };

    try {
      setSubmitting(true);
      if (isEdit) {
        await api.put(`/api/ClassRooms/${id}`, payload);
        showToast('success', 'Class updated successfully.');
      } else {
        await api.post('/api/ClassRooms', payload);
        showToast('success', 'Class created successfully.');
      }
      navigate('/classrooms');
    } catch (err) {
      showToast('error', extractErrorMessage(err, 'Failed to save class.'));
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
                  <div className="py-4 text-center text-muted">Loading class...</div>
                ) : (
                  <form onSubmit={handleSubmit} noValidate>
                    <div className="form-group">
                      <label className="control-label">Section</label>
                      <input
                        className="form-control"
                        value={form.section}
                        onChange={(e) => setForm((p) => ({ ...p, section: e.target.value }))}
                      />
                      {errors.section && <span className="text-danger small">{errors.section}</span>}
                    </div>

                    <div className="form-group">
                      <label className="control-label">Grade</label>
                      <select
                        className="form-control"
                        value={form.grade}
                        onChange={(e) => setForm((p) => ({ ...p, grade: e.target.value }))}
                      >
                        <option value="">-select Grade-</option>
                        {GRADES.map((g) => (
                          <option key={g} value={g}>
                            {g}
                          </option>
                        ))}
                      </select>
                      {errors.grade && <span className="text-danger small">{errors.grade}</span>}
                    </div>

                    <div className="form-group">
                      <label className="control-label">Teacher</label>
                      <select
                        className="form-control"
                        value={form.teacherId}
                        onChange={(e) => setForm((p) => ({ ...p, teacherId: e.target.value }))}
                      >
                        <option value="">--Select Teacher--</option>
                        {teachers.map((t) => (
                          <option key={t.teacherId} value={t.teacherId}>
                            {t.name}
                          </option>
                        ))}
                      </select>
                      {errors.teacherId && <span className="text-danger small">{errors.teacherId}</span>}
                    </div>

                    <div className="form-group mt-3">
                      <button type="submit" className="btn btn-info" disabled={submitting}>
                        {submitting ? 'Saving...' : 'Save'}
                      </button>
                      <button
                        type="button"
                        onClick={() => navigate('/classrooms')}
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
