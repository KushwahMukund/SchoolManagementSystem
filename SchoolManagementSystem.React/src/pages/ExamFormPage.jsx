import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import api, { extractErrorMessage } from '../services/api';
import { useToast } from '../context/ToastContext';

const EXAM_TYPES = [
  { id: 1, name: 'Final' },
  { id: 2, name: 'HalfYearl' },
  { id: 3, name: 'Quarterly' },
  { id: 4, name: 'Monthly' },
  { id: 5, name: 'Weekly' },
];

function toDateInput(val) {
  if (!val) return '';
  const d = new Date(val);
  if (Number.isNaN(d.getTime()) || d.getFullYear() <= 1) return '';
  return d.toISOString().slice(0, 10);
}

export default function ExamFormPage() {
  const { id } = useParams();
  const isEdit = Boolean(id);
  const navigate = useNavigate();
  const { showToast } = useToast();

  const [examTypes, setExamTypes] = useState(EXAM_TYPES);
  const [form, setForm] = useState({ examId: 0, name: '', date: '', type: 1 });
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(isEdit);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    api
      .get('/api/Exams/types')
      .then(({ data }) => {
        if (Array.isArray(data) && data.length > 0) setExamTypes(data);
      })
      .catch(() => {});

    if (isEdit) {
      setLoading(true);
      api
        .get(`/api/Exams/${id}`)
        .then(({ data }) => {
          setForm({
            examId: data.examId || Number(id),
            name: data.name || '',
            date: toDateInput(data.date),
            type: data.type || 1,
          });
        })
        .catch((err) => {
          showToast('error', extractErrorMessage(err, 'Failed to load exam.'));
          navigate('/exams');
        })
        .finally(() => setLoading(false));
    }
  }, [id, isEdit, navigate, showToast]);

  const handleSubmit = async (e) => {
    e.preventDefault();
    const next = {};
    if (!form.name.trim()) next.name = 'Please enter Exam Name';
    if (!form.date) next.date = 'Please select Exam Date';
    if (!form.type) next.type = 'Please select Exam Type';
    setErrors(next);
    if (Object.keys(next).length > 0) return;

    const payload = {
      ...form,
      examId: isEdit ? Number(id) : 0,
      type: Number(form.type),
    };

    try {
      setSubmitting(true);
      if (isEdit) {
        await api.put(`/api/Exams/${id}`, payload);
        showToast('success', 'Exam updated successfully.');
      } else {
        await api.post('/api/Exams', payload);
        showToast('success', 'Exam created successfully.');
      }
      navigate('/exams');
    } catch (err) {
      showToast('error', extractErrorMessage(err, 'Failed to save exam.'));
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
                  <div className="py-4 text-center text-muted">Loading exam...</div>
                ) : (
                  <form onSubmit={handleSubmit} noValidate>
                    <div className="form-group">
                      <label className="control-label">Name</label>
                      <input
                        className="form-control"
                        value={form.name}
                        onChange={(e) => setForm((p) => ({ ...p, name: e.target.value }))}
                      />
                      {errors.name && <span className="text-danger small">{errors.name}</span>}
                    </div>

                    <div className="form-group">
                      <label className="control-label d-block">Date</label>
                      <input
                        type="date"
                        className="form-control"
                        value={form.date}
                        onChange={(e) => setForm((p) => ({ ...p, date: e.target.value }))}
                      />
                      {errors.date && <span className="text-danger small">{errors.date}</span>}
                    </div>

                    <div className="form-group">
                      <label className="control-label">Type</label>
                      <select
                        className="form-control"
                        value={form.type}
                        onChange={(e) => setForm((p) => ({ ...p, type: Number(e.target.value) }))}
                      >
                        {examTypes.map((t) => (
                          <option key={t.id} value={t.id}>
                            {t.name}
                          </option>
                        ))}
                      </select>
                      {errors.type && <span className="text-danger small">{errors.type}</span>}
                    </div>

                    <div className="form-group mt-3">
                      <button type="submit" className="btn btn-primary" disabled={submitting}>
                        {submitting ? 'Saving...' : 'Save'}
                      </button>
                      <button
                        type="button"
                        onClick={() => navigate('/exams')}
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
