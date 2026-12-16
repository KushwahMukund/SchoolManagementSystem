import { useEffect, useState } from 'react';
import api, { extractErrorMessage } from '../services/api';
import { useToast } from '../context/ToastContext';

function formatToday() {
  const d = new Date();
  return `${String(d.getDate()).padStart(2, '0')}-${String(d.getMonth() + 1).padStart(2, '0')}-${d.getFullYear()}`;
}

export default function TeacherAttendancePage() {
  const { showToast } = useToast();
  const [teachers, setTeachers] = useState([]);
  const [search, setSearch] = useState('');
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    api
      .get('/api/teacher-attendance')
      .then(({ data }) => {
        const list = data?.teachers || [];
        setTeachers(
          list.map((t) => ({
            teacherId: t.teacherId,
            name: t.name,
            status: Boolean(t.attendanceStatus),
          }))
        );
      })
      .catch((err) => showToast('error', extractErrorMessage(err, 'Failed to load teacher attendance.')))
      .finally(() => setLoading(false));
  }, [showToast]);

  const toggleTeacher = (teacherId) => {
    setTeachers((prev) =>
      prev.map((t) => (t.teacherId === teacherId ? { ...t, status: !t.status } : t))
    );
  };

  const handleSave = async () => {
    if (teachers.length === 0) return;
    try {
      setSaving(true);
      await api.post('/api/teacher-attendance', {
        teachers: teachers.map((t) => ({ teacherId: t.teacherId, status: t.status })),
      });
      showToast('success', 'Teacher attendance saved successfully.');
    } catch (err) {
      showToast('error', extractErrorMessage(err, 'Failed to save teacher attendance.'));
    } finally {
      setSaving(false);
    }
  };

  const filtered = teachers.filter((t) =>
    (t.name || '').toLowerCase().includes(search.trim().toLowerCase())
  );

  return (
    <div className="content-wrapper pt-4 px-4">
      <div className="row mb-2 align-items-center">
        <div className="col-sm-12 col-xl-6 d-flex flex-wrap align-items-center justify-content-between">
          <div className="input-group mb-2" style={{ width: '280px' }}>
            <div className="input-group-prepend">
              <span className="input-group-text">
                <i className="fas fa-search" />
              </span>
            </div>
            <input
              type="search"
              className="form-control"
              placeholder="Search teacher..."
              aria-label="Search teachers for attendance"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
          </div>
        </div>
      </div>

      <div className="row g-4">
        <div className="col-sm-12 col-xl-6">
          <div className="card card-body rounded h-100 p-4">
            <div className="mb-2">Date : {formatToday()}</div>
            <table className="table">
              <thead>
                <tr>
                  <th>Teacher Name</th>
                  <th>Attendence</th>
                </tr>
              </thead>
              <tbody>
                {loading ? (
                  <tr>
                    <td colSpan={2} className="text-center text-muted py-3">
                      Loading teachers...
                    </td>
                  </tr>
                ) : filtered.length === 0 ? (
                  <tr>
                    <td colSpan={2} className="text-center text-muted py-3">
                      No Records Found
                    </td>
                  </tr>
                ) : (
                  filtered.map((t) => (
                    <tr key={t.teacherId}>
                      <td>{t.name}</td>
                      <td>
                        <input
                          type="checkbox"
                          className="form-check-input ml-2"
                          checked={t.status}
                          onChange={() => toggleTeacher(t.teacherId)}
                        />
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>

            <div className="form-group mt-3">
              <button
                type="button"
                className="btn btn-primary"
                onClick={handleSave}
                disabled={saving || teachers.length === 0}
              >
                {saving ? 'Saving...' : 'Save'}
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
