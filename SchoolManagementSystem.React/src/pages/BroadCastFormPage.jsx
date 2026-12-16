import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import api, { extractErrorMessage } from '../services/api';
import { useToast } from '../context/ToastContext';

function todayIso() {
  return new Date().toISOString().slice(0, 10);
}

function toDateInput(val) {
  if (!val) return todayIso();
  const d = new Date(val);
  if (Number.isNaN(d.getTime()) || d.getFullYear() <= 1) return todayIso();
  return d.toISOString().slice(0, 10);
}

export default function BroadCastFormPage() {
  const { id } = useParams();
  const isEdit = Boolean(id);
  const navigate = useNavigate();
  const { showToast } = useToast();
  const today = todayIso();

  const [form, setForm] = useState({
    broadCastId: 0,
    message: '',
    priority: 1,
    isTeacher: false,
    isStudent: false,
    startDate: today,
    endDate: today,
  });
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(isEdit);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    if (!isEdit) return;
    setLoading(true);
    api
      .get(`/api/BroadCasts/${id}`)
      .then(({ data }) => {
        setForm({
          broadCastId: data.broadCastId || Number(id),
          message: data.message || '',
          priority: data.priority || 1,
          isTeacher: Boolean(data.isTeacher),
          isStudent: Boolean(data.isStudent),
          startDate: toDateInput(data.startDate),
          endDate: toDateInput(data.endDate),
        });
      })
      .catch((err) => {
        showToast('error', extractErrorMessage(err, 'Failed to load broadcast.'));
        navigate('/broadcasts');
      })
      .finally(() => setLoading(false));
  }, [id, isEdit, navigate, showToast]);

  const handleStartDateChange = (val) => {
    const validStart = !val || val < today ? today : val;
    setForm((prev) => ({
      ...prev,
      startDate: validStart,
      endDate: !prev.endDate || prev.endDate < validStart ? validStart : prev.endDate,
    }));
  };

  const handleEndDateChange = (val) => {
    const minEnd = form.startDate > today ? form.startDate : today;
    setForm((prev) => ({
      ...prev,
      endDate: !val || val < minEnd ? minEnd : val,
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    const next = {};
    if (!form.message.trim()) next.message = 'Please enter Message';
    if (!form.startDate) next.startDate = 'Please select Start Date';
    if (!form.endDate) next.endDate = 'Please select End Date';
    setErrors(next);
    if (Object.keys(next).length > 0) return;

    const payload = {
      ...form,
      broadCastId: isEdit ? Number(id) : 0,
      priority: Number(form.priority),
    };

    try {
      setSubmitting(true);
      if (isEdit) {
        await api.put(`/api/BroadCasts/${id}`, payload);
        showToast('success', 'Broadcast updated successfully.');
      } else {
        await api.post('/api/BroadCasts', payload);
        showToast('success', 'Broadcast saved and notifications dispatched.');
      }
      navigate('/broadcasts');
    } catch (err) {
      showToast('error', extractErrorMessage(err, 'Failed to save broadcast.'));
    } finally {
      setSubmitting(false);
    }
  };

  const minEnd = form.startDate > today ? form.startDate : today;

  return (
    <div className="content-wrapper pt-4 px-4">
      <section className="content">
        <div className="container-fluid">
          <div className="row g-4">
            <div className="col-sm-12 col-xl-6">
              <div className="card card-primary rounded h-100 p-4">
                {loading ? (
                  <div className="py-4 text-center text-muted">Loading broadcast...</div>
                ) : (
                  <form onSubmit={handleSubmit} noValidate>
                    <div className="form-group">
                      <label className="form-label">Message</label>
                      <textarea
                        className="form-control"
                        rows={3}
                        placeholder="Enter ..."
                        value={form.message}
                        onChange={(e) => setForm((p) => ({ ...p, message: e.target.value }))}
                      />
                      {errors.message && <span className="text-danger small">{errors.message}</span>}
                    </div>

                    <div className="form-group">
                      <label className="control-label">Priority</label>
                      <select
                        className="form-control"
                        value={form.priority}
                        onChange={(e) => setForm((p) => ({ ...p, priority: Number(e.target.value) }))}
                      >
                        <option value={1}>High</option>
                        <option value={2}>Medium</option>
                        <option value={3}>Low</option>
                      </select>
                    </div>

                    <div className="form-group">
                      <label className="form-label d-block">Target Audience</label>
                      <div className="form-check">
                        <input
                          id="bcIsTeacher"
                          className="form-check-input"
                          type="checkbox"
                          checked={form.isTeacher}
                          onChange={(e) => setForm((p) => ({ ...p, isTeacher: e.target.checked }))}
                        />
                        <label htmlFor="bcIsTeacher" className="form-check-label">
                          Teacher
                        </label>
                      </div>
                      <div className="form-check">
                        <input
                          id="bcIsStudent"
                          className="form-check-input"
                          type="checkbox"
                          checked={form.isStudent}
                          onChange={(e) => setForm((p) => ({ ...p, isStudent: e.target.checked }))}
                        />
                        <label htmlFor="bcIsStudent" className="form-check-label">
                          Student
                        </label>
                      </div>
                      <small className="form-text text-muted">
                        Selected audience(s) will receive a live SignalR notification and an email.
                      </small>
                    </div>

                    <div className="form-group">
                      <label className="control-label">Start Date</label>
                      <input
                        type="date"
                        className="form-control"
                        min={today}
                        value={form.startDate}
                        onChange={(e) => handleStartDateChange(e.target.value)}
                      />
                      {errors.startDate && <span className="text-danger small">{errors.startDate}</span>}
                    </div>

                    <div className="form-group">
                      <label className="control-label">End Date</label>
                      <input
                        type="date"
                        className="form-control"
                        min={minEnd}
                        value={form.endDate}
                        onChange={(e) => handleEndDateChange(e.target.value)}
                      />
                      {errors.endDate && <span className="text-danger small">{errors.endDate}</span>}
                    </div>

                    <button type="submit" className="btn btn-primary mb-2" disabled={submitting}>
                      {submitting ? 'Saving...' : 'Save'}
                    </button>
                    <button
                      type="button"
                      onClick={() => navigate('/broadcasts')}
                      className="btn btn-primary mb-2"
                      style={{ float: 'right' }}
                    >
                      Back
                    </button>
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
