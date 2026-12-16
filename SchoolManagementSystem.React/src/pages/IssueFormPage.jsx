import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import api, { extractErrorMessage } from '../services/api';
import { useToast } from '../context/ToastContext';

export default function IssueFormPage() {
  const { id } = useParams();
  const isEdit = Boolean(id);
  const navigate = useNavigate();
  const { showToast } = useToast();

  const [students, setStudents] = useState([]);
  const [form, setForm] = useState({ studentId: '', type: '', details: '', isResolved: false });
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(isEdit);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    api
      .get('/api/Students/all')
      .then(({ data }) => {
        if (Array.isArray(data)) setStudents(data);
      })
      .catch(() => {});

    if (isEdit) {
      setLoading(true);
      api
        .get(`/api/Issues/${id}`)
        .then(({ data }) => {
          setForm({
            studentId: data.studentId ? String(data.studentId) : '',
            type: data.type || '',
            details: data.details || '',
            isResolved: Boolean(data.isResolved),
          });
        })
        .catch((err) => {
          showToast('error', extractErrorMessage(err, 'Failed to load issue.'));
          navigate('/issues');
        })
        .finally(() => setLoading(false));
    }
  }, [id, isEdit, navigate, showToast]);

  const handleSubmit = async (e) => {
    e.preventDefault();
    const next = {};
    if (!form.studentId) next.studentId = 'Please select a valid Student';
    if (!form.type.trim()) next.type = 'Please enter Issue Type';
    if (!form.details.trim()) next.details = 'Please enter Details';
    setErrors(next);
    if (Object.keys(next).length > 0) return;

    const payload = {
      studentId: Number(form.studentId),
      type: form.type.trim(),
      details: form.details.trim(),
      isResolved: Boolean(form.isResolved),
    };

    try {
      setSubmitting(true);
      if (isEdit) {
        await api.put(`/api/Issues/${id}`, payload);
        showToast('success', 'Issue updated successfully.');
      } else {
        await api.post('/api/Issues', payload);
        showToast('success', 'Issue created successfully.');
      }
      navigate('/issues');
    } catch (err) {
      showToast('error', extractErrorMessage(err, 'Failed to save issue.'));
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
                  <div className="py-4 text-center text-muted">Loading issue...</div>
                ) : (
                  <form onSubmit={handleSubmit} noValidate>
                    <div className="form-group">
                      <label className="control-label">Student Name</label>
                      <select
                        className="form-control"
                        value={form.studentId}
                        onChange={(e) => setForm((p) => ({ ...p, studentId: e.target.value }))}
                      >
                        <option value="">--Select Student--</option>
                        {students.map((s) => (
                          <option key={s.studentId} value={s.studentId}>
                            {s.name}
                          </option>
                        ))}
                      </select>
                      {errors.studentId && <span className="text-danger small">{errors.studentId}</span>}
                    </div>

                    <div className="form-group">
                      <label className="control-label">Type</label>
                      <input
                        className="form-control"
                        autoComplete="off"
                        value={form.type}
                        onChange={(e) => setForm((p) => ({ ...p, type: e.target.value }))}
                      />
                      {errors.type && <span className="text-danger small">{errors.type}</span>}
                    </div>

                    <div className="form-group">
                      <label className="control-label">Details</label>
                      <textarea
                        className="form-control"
                        autoComplete="off"
                        value={form.details}
                        onChange={(e) => setForm((p) => ({ ...p, details: e.target.value }))}
                      />
                      {errors.details && <span className="text-danger small">{errors.details}</span>}
                    </div>

                    <div className="form-group form-check mt-3">
                      <input
                        id="issueResolvedCheck"
                        type="checkbox"
                        className="form-check-input"
                        checked={form.isResolved}
                        onChange={(e) => setForm((p) => ({ ...p, isResolved: e.target.checked }))}
                      />
                      <label htmlFor="issueResolvedCheck" className="form-check-label">
                        Resolve
                      </label>
                    </div>

                    <div className="form-group mt-3">
                      <button type="submit" className="btn btn-primary" disabled={submitting}>
                        {submitting ? 'Saving...' : 'Save'}
                      </button>
                      <button
                        type="button"
                        onClick={() => navigate('/issues')}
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
