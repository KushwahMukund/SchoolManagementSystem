import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import api, { extractErrorMessage } from '../services/api';
import { useToast } from '../context/ToastContext';

export default function SubjectFormPage() {
  const { id } = useParams();
  const isEdit = Boolean(id);
  const navigate = useNavigate();
  const { showToast } = useToast();

  const [form, setForm] = useState({
    subjectId: 0,
    subjectCode: '',
    name: '',
    grade: '',
    subjectType: 'Core',
    status: 'Active',
    description: '',
  });
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(isEdit);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    if (!isEdit) return;
    setLoading(true);
    api
      .get(`/api/Subjects/${id}`)
      .then(({ data }) => {
        setForm({
          subjectId: data.subjectId || Number(id),
          subjectCode: data.subjectCode || '',
          name: data.name || '',
          grade: data.grade ?? '',
          subjectType: data.subjectType || 'Core',
          status: data.status || 'Active',
          description: data.description || '',
        });
      })
      .catch((err) => {
        showToast('error', extractErrorMessage(err, 'Failed to load subject.'));
        navigate('/subjects');
      })
      .finally(() => setLoading(false));
  }, [id, isEdit, navigate, showToast]);

  const setField = (field, value) => setForm((prev) => ({ ...prev, [field]: value }));

  const validate = () => {
    const next = {};
    if (!form.subjectCode.trim()) next.subjectCode = 'Subject Code is required';
    if (!form.name.trim()) next.name = 'Subject Name is required';
    if (!form.grade && form.grade !== 0) next.grade = 'Grade is required';
    if (!form.subjectType) next.subjectType = 'Subject Type is required';
    if (!form.status) next.status = 'Status is required';
    if (!form.description.trim()) next.description = 'Description is required';
    setErrors(next);
    return Object.keys(next).length === 0;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!validate()) return;

    const payload = {
      ...form,
      subjectId: isEdit ? Number(id) : 0,
      grade: Number(form.grade),
    };

    try {
      setSubmitting(true);
      if (isEdit) {
        await api.put(`/api/Subjects/${id}`, payload);
        showToast('success', 'Subject updated successfully.');
      } else {
        await api.post('/api/Subjects', payload);
        showToast('success', 'Subject created successfully.');
      }
      navigate('/subjects');
    } catch (err) {
      showToast('error', extractErrorMessage(err, 'Failed to save subject.'));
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
                  <div className="py-4 text-center text-muted">Loading subject...</div>
                ) : (
                  <form onSubmit={handleSubmit} noValidate>
                    <div className="mb-3">
                      <label className="form-label">Subject Code</label>
                      <input
                        className="form-control"
                        placeholder="e.g. SUB101"
                        value={form.subjectCode}
                        onChange={(e) => setField('subjectCode', e.target.value)}
                      />
                      {errors.subjectCode && <span className="text-danger small">{errors.subjectCode}</span>}
                    </div>
                    <div className="mb-3">
                      <label className="form-label">Subject</label>
                      <input
                        className="form-control"
                        value={form.name}
                        onChange={(e) => setField('name', e.target.value)}
                      />
                      {errors.name && <span className="text-danger small">{errors.name}</span>}
                    </div>
                    <div className="mb-3">
                      <label className="form-label">Grade</label>
                      <input
                        type="number"
                        className="form-control"
                        value={form.grade}
                        onChange={(e) => setField('grade', e.target.value)}
                      />
                      {errors.grade && <span className="text-danger small">{errors.grade}</span>}
                    </div>
                    <div className="mb-3">
                      <label className="form-label">Subject Type</label>
                      <select
                        className="form-control"
                        value={form.subjectType}
                        onChange={(e) => setField('subjectType', e.target.value)}
                      >
                        <option value="">-- Select Subject Type --</option>
                        <option value="Core">Core</option>
                        <option value="Optional">Optional</option>
                      </select>
                      {errors.subjectType && <span className="text-danger small">{errors.subjectType}</span>}
                    </div>
                    <div className="mb-3">
                      <label className="form-label">Status</label>
                      <select
                        className="form-control"
                        value={form.status}
                        onChange={(e) => setField('status', e.target.value)}
                      >
                        <option value="">-- Select Status --</option>
                        <option value="Active">Active</option>
                        <option value="Inactive">Inactive</option>
                      </select>
                      {errors.status && <span className="text-danger small">{errors.status}</span>}
                    </div>
                    <div className="mb-3">
                      <label className="form-label">Description</label>
                      <textarea
                        className="form-control"
                        value={form.description}
                        onChange={(e) => setField('description', e.target.value)}
                      />
                      {errors.description && <span className="text-danger small">{errors.description}</span>}
                    </div>

                    <button type="submit" className="btn btn-primary mb-2" disabled={submitting}>
                      {submitting ? 'Saving...' : 'Save'}
                    </button>
                    <button
                      type="button"
                      onClick={() => navigate('/subjects')}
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
