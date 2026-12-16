import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import api, { extractErrorMessage } from '../services/api';
import { useToast } from '../context/ToastContext';

export default function ResultFormPage() {
  const navigate = useNavigate();
  const { showToast } = useToast();

  const [classRooms, setClassRooms] = useState([]);
  const [exams, setExams] = useState([]);
  const [students, setStudents] = useState([]);
  const [subjects, setSubjects] = useState([]);

  const [classRoomId, setClassRoomId] = useState('');
  const [studentId, setStudentId] = useState('');
  const [examId, setExamId] = useState('');
  const [marksMap, setMarksMap] = useState({});
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    Promise.all([api.get('/api/ClassRooms/all'), api.get('/api/Exams/all')])
      .then(([clsRes, examRes]) => {
        if (Array.isArray(clsRes.data)) setClassRooms(clsRes.data);
        if (Array.isArray(examRes.data)) {
          setExams(examRes.data);
          if (examRes.data.length > 0) {
            setExamId(String(examRes.data[0].examId));
          }
        }
      })
      .catch((err) => {
        showToast('error', extractErrorMessage(err, 'Failed to load classrooms or exams.'));
      });
  }, [showToast]);

  const handleClassRoomChange = async (newClassRoomId) => {
    setClassRoomId(newClassRoomId);
    setStudentId('');
    setStudents([]);
    setSubjects([]);
    setMarksMap({});
    if (!newClassRoomId) return;

    try {
      const [stuRes, subRes] = await Promise.all([
        api.get(`/api/classroom-students/by-classroom/${newClassRoomId}/results`),
        api.get(`/api/Subjects/by-classroom/${newClassRoomId}`),
      ]);
      if (Array.isArray(stuRes.data)) setStudents(stuRes.data);
      if (Array.isArray(subRes.data)) {
        setSubjects(subRes.data);
        const initialMarks = {};
        subRes.data.forEach((s) => {
          initialMarks[s.subjectId] = '';
        });
        setMarksMap(initialMarks);
      }
    } catch (err) {
      showToast('error', extractErrorMessage(err, 'Failed to load students or subjects for class.'));
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!classRoomId || !studentId || !examId) {
      showToast('warning', 'Please select Class Room, Student, and Exam.');
      return;
    }

    const subjectPayload = subjects
      .filter((s) => marksMap[s.subjectId] !== '' && marksMap[s.subjectId] !== undefined)
      .map((s) => ({
        subjectId: s.subjectId,
        marks: Number(marksMap[s.subjectId]),
      }));

    if (subjectPayload.length === 0) {
      showToast('warning', 'Please enter marks for at least one subject.');
      return;
    }

    try {
      setSubmitting(true);
      const { data } = await api.post('/api/Results/bulk', {
        classRoomId: Number(classRoomId),
        studentId: Number(studentId),
        examId: Number(examId),
        subjects: subjectPayload,
      });
      showToast('success', `${data?.message || 'Marks saved.'} (${data?.savedCount ?? subjectPayload.length} saved)`);
      navigate('/results');
    } catch (err) {
      showToast('error', extractErrorMessage(err, 'Failed to save marks.'));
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
                <form onSubmit={handleSubmit}>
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

                  {classRoomId && (
                    <div className="form-group">
                      <label className="control-label">Student</label>
                      <select
                        className="form-control"
                        value={studentId}
                        onChange={(e) => setStudentId(e.target.value)}
                      >
                        <option value="">--Select Student--</option>
                        {students.map((st) => (
                          <option key={st.studentId} value={st.studentId}>
                            {st.name}
                          </option>
                        ))}
                      </select>
                    </div>
                  )}

                  <div className="form-group">
                    <label className="control-label">Exam</label>
                    <select
                      className="form-control"
                      value={examId}
                      onChange={(e) => setExamId(e.target.value)}
                    >
                      <option value="">--Select Exam--</option>
                      {exams.map((ex) => (
                        <option key={ex.examId} value={ex.examId}>
                          {ex.name}
                        </option>
                      ))}
                    </select>
                  </div>

                  {subjects.length > 0 && (
                    <div className="table-responsive mt-3">
                      <table className="table table-bordered">
                        <thead>
                          <tr>
                            <th>Subject</th>
                            <th style={{ width: '140px' }}>Marks (0-100)</th>
                          </tr>
                        </thead>
                        <tbody>
                          {subjects.map((sub) => (
                            <tr key={sub.subjectId}>
                              <td>{sub.name}</td>
                              <td>
                                <input
                                  type="number"
                                  min={0}
                                  max={100}
                                  className="form-control form-control-sm"
                                  value={marksMap[sub.subjectId] ?? ''}
                                  onChange={(e) =>
                                    setMarksMap((prev) => ({
                                      ...prev,
                                      [sub.subjectId]: e.target.value,
                                    }))
                                  }
                                />
                              </td>
                            </tr>
                          ))}
                        </tbody>
                      </table>
                    </div>
                  )}

                  <div className="form-group mt-3">
                    <button type="submit" className="btn btn-primary" disabled={submitting}>
                      {submitting ? 'Saving...' : 'Save'}
                    </button>
                    <button
                      type="button"
                      onClick={() => navigate('/results')}
                      className="btn btn-primary mb-2"
                      style={{ float: 'right' }}
                    >
                      Back
                    </button>
                  </div>
                </form>
              </div>
            </div>
          </div>
        </div>
      </section>
    </div>
  );
}
