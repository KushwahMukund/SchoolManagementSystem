import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import api, { extractErrorMessage } from '../services/api';
import { useToast } from '../context/ToastContext';

const DAYS = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'];
const TIME_SLOTS = [
  '9:00-10:00',
  '10:00-11:00',
  '11:00-12:00',
  '12:00-1:00',
  '1:00-2:00',
  '2:00-3:00',
  '3:00-4:00',
  '4:00-5:00',
  '5:00-6:00',
];

export default function TimeTableFormPage() {
  const { id } = useParams();
  const isEdit = Boolean(id);
  const navigate = useNavigate();
  const { showToast } = useToast();

  const [teachers, setTeachers] = useState([]);
  const [subjects, setSubjects] = useState([]);
  const [form, setForm] = useState({
    timeTableId: 0,
    teacherId: '',
    day: '',
    time: '',
    subjectId: '',
  });
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(isEdit);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    Promise.all([api.get('/api/Teachers/all'), api.get('/api/Subjects/all')])
      .then(([tRes, sRes]) => {
        if (Array.isArray(tRes.data)) setTeachers(tRes.data);
        if (Array.isArray(sRes.data)) setSubjects(sRes.data);
      })
      .catch(() => {});

    if (isEdit) {
      setLoading(true);
      api
        .get(`/api/TimeTables/${id}`)
        .then(({ data }) => {
          setForm({
            timeTableId: data.timeTableId || Number(id),
            teacherId: data.teacherId ? String(data.teacherId) : '',
            day: data.day || '',
            time: data.time || '',
            subjectId: data.subjectId ? String(data.subjectId) : '',
          });
        })
        .catch((err) => {
          showToast('error', extractErrorMessage(err, 'Failed to load timetable entry.'));
          navigate('/timetable');
        })
        .finally(() => setLoading(false));
    }
  }, [id, isEdit, navigate, showToast]);

  const handleSubmit = async (e) => {
    e.preventDefault();
    const next = {};
    if (!form.teacherId) next.teacherId = 'Please select Teacher';
    if (!form.day) next.day = 'Please select Day';
    if (!form.time) next.time = 'Please select Time';
    if (!form.subjectId) next.subjectId = 'Please select Subject';
    setErrors(next);
    if (Object.keys(next).length > 0) return;

    const payload = {
      timeTableId: isEdit ? Number(id) : 0,
      teacherId: Number(form.teacherId),
      day: form.day,
      time: form.time,
      subjectId: Number(form.subjectId),
    };

    try {
      setSubmitting(true);
      if (isEdit) {
        await api.put(`/api/TimeTables/${id}`, payload);
        showToast('success', 'TimeTable updated successfully.');
      } else {
        await api.post('/api/TimeTables', payload);
        showToast('success', 'TimeTable created successfully.');
      }
      navigate('/timetable');
    } catch (err) {
      showToast('error', extractErrorMessage(err, 'Failed to save timetable.'));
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
                  <div className="py-4 text-center text-muted">Loading timetable...</div>
                ) : (
                  <form onSubmit={handleSubmit} noValidate>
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

                    <div className="form-group">
                      <label className="control-label">Day</label>
                      <select
                        className="form-control"
                        value={form.day}
                        onChange={(e) => setForm((p) => ({ ...p, day: e.target.value }))}
                      >
                        <option value="">--Select Day--</option>
                        {DAYS.map((d) => (
                          <option key={d} value={d}>
                            {d}
                          </option>
                        ))}
                      </select>
                      {errors.day && <span className="text-danger small">{errors.day}</span>}
                    </div>

                    <div className="form-group">
                      <label className="control-label">Time</label>
                      <select
                        className="form-control"
                        value={form.time}
                        onChange={(e) => setForm((p) => ({ ...p, time: e.target.value }))}
                      >
                        <option value="">--Select Time--</option>
                        {TIME_SLOTS.map((slot) => (
                          <option key={slot} value={slot}>
                            {slot}
                          </option>
                        ))}
                      </select>
                      {errors.time && <span className="text-danger small">{errors.time}</span>}
                    </div>

                    <div className="form-group">
                      <label className="control-label">Subject</label>
                      <select
                        className="form-control"
                        value={form.subjectId}
                        onChange={(e) => setForm((p) => ({ ...p, subjectId: e.target.value }))}
                      >
                        <option value="">--Select Subject--</option>
                        {subjects.map((s) => (
                          <option key={s.subjectId} value={s.subjectId}>
                            {s.name}
                          </option>
                        ))}
                      </select>
                      {errors.subjectId && <span className="text-danger small">{errors.subjectId}</span>}
                    </div>

                    <div className="form-group mt-3">
                      <button type="submit" className="btn btn-primary" disabled={submitting}>
                        {submitting ? 'Saving...' : 'Save'}
                      </button>
                      <button
                        type="button"
                        onClick={() => navigate('/timetable')}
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
