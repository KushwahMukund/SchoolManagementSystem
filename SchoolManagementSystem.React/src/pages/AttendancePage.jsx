import { useEffect, useState } from 'react';
import api, { extractErrorMessage } from '../services/api';
import { useToast } from '../context/ToastContext';

function formatToday() {
  const d = new Date();
  return `${String(d.getDate()).padStart(2, '0')}-${String(d.getMonth() + 1).padStart(2, '0')}-${d.getFullYear()}`;
}

export default function AttendancePage() {
  const { showToast } = useToast();
  const [classRooms, setClassRooms] = useState([]);
  const [classRoomId, setClassRoomId] = useState('');
  const [students, setStudents] = useState([]);
  const [loadingStudents, setLoadingStudents] = useState(false);
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    api
      .get('/api/ClassRooms/all')
      .then(({ data }) => {
        if (Array.isArray(data)) setClassRooms(data);
      })
      .catch((err) => showToast('error', extractErrorMessage(err, 'Failed to load classrooms.')));
  }, [showToast]);

  const handleClassRoomChange = async (selectedId) => {
    setClassRoomId(selectedId);
    setStudents([]);
    if (!selectedId || selectedId === '0') return;

    try {
      setLoadingStudents(true);
      const { data } = await api.get(`/api/Attendance/classroom/${selectedId}/students`);
      if (Array.isArray(data)) {
        setStudents(
          data.map((s) => ({
            studentId: s.studentId,
            name: s.name,
            status: Boolean(s.status),
          }))
        );
      }
    } catch (err) {
      showToast('error', extractErrorMessage(err, 'Failed to load students.'));
    } finally {
      setLoadingStudents(false);
    }
  };

  const toggleStudent = (studentId) => {
    setStudents((prev) =>
      prev.map((s) => (s.studentId === studentId ? { ...s, status: !s.status } : s))
    );
  };

  const handleSave = async () => {
    if (!classRoomId || students.length === 0) {
      showToast('warning', 'Please select a class room with students.');
      return;
    }

    try {
      setSaving(true);
      await api.post('/api/Attendance', {
        classRoomId: Number(classRoomId),
        students: students.map((s) => ({ studentId: s.studentId, status: s.status })),
      });
      showToast('success', 'Attendance recorded successfully.');
    } catch (err) {
      showToast('error', extractErrorMessage(err, 'Failed to save attendance.'));
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="content-wrapper pt-4 px-4">
      <section className="content">
        <div className="container-fluid">
          <div className="row g-4">
            <div className="col-sm-12 col-xl-6">
              <div className="card card-primary rounded h-100 p-4">
                <div className="form-group">
                  <label className="control-label">ClassRooms</label>
                  <select
                    className="form-control"
                    value={classRoomId}
                    onChange={(e) => handleClassRoomChange(e.target.value)}
                  >
                    <option value="">--Select Class Room--</option>
                    {classRooms.map((item) => (
                      <option key={item.classRoomId} value={item.classRoomId}>
                        {item.section} {item.grade}
                      </option>
                    ))}
                  </select>
                </div>

                <div className="mb-3 font-weight-semibold">Date : {formatToday()}</div>

                {loadingStudents ? (
                  <div className="py-3 text-muted">Loading students...</div>
                ) : (
                  students.length > 0 && (
                    <table className="table">
                      <thead>
                        <tr>
                          <th>Student Name</th>
                          <th>Attendence</th>
                        </tr>
                      </thead>
                      <tbody>
                        {students.map((st) => (
                          <tr key={st.studentId}>
                            <td>{st.name}</td>
                            <td>
                              <input
                                type="checkbox"
                                className="form-check-input ml-2"
                                checked={st.status}
                                onChange={() => toggleStudent(st.studentId)}
                              />
                            </td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  )
                )}

                <div className="form-group mt-3">
                  <button
                    type="button"
                    className="btn btn-primary"
                    onClick={handleSave}
                    disabled={saving || students.length === 0}
                  >
                    {saving ? 'Saving...' : 'Save'}
                  </button>
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>
    </div>
  );
}
