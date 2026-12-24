import { useEffect } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import AdminLayout from './components/AdminLayout';
import ProtectedRoute from './components/ProtectedRoute';
import ToastContainer from './components/ToastContainer';
import {
  fetchCurrentUser,
  SCREEN_IDS,
  selectToken,
  selectUser,
} from './store/slices/authSlice';
import AccessDeniedPage from './pages/AccessDeniedPage';
import AttendancePage from './pages/AttendancePage';
import BroadCastFormPage from './pages/BroadCastFormPage';
import BroadCastsPage from './pages/BroadCastsPage';
import BulkImportPage from './pages/BulkImportPage';
import ClassRoomFormPage from './pages/ClassRoomFormPage';
import ClassRoomsPage from './pages/ClassRoomsPage';
import ClassRoomStudentFormPage from './pages/ClassRoomStudentFormPage';
import ClassRoomStudentsPage from './pages/ClassRoomStudentsPage';
import DashboardPage from './pages/DashboardPage';
import ExamFormPage from './pages/ExamFormPage';
import ExamsPage from './pages/ExamsPage';
import ForgotPasswordPage from './pages/ForgotPasswordPage';
import IssueFormPage from './pages/IssueFormPage';
import IssuesPage from './pages/IssuesPage';
import LoginPage from './pages/LoginPage';
import ResultFormPage from './pages/ResultFormPage';
import ResultsPage from './pages/ResultsPage';
import RoleManagementPage from './pages/RoleManagementPage';
import StudentFormPage from './pages/StudentFormPage';
import StudentsPage from './pages/StudentsPage';
import SubjectFormPage from './pages/SubjectFormPage';
import SubjectsPage from './pages/SubjectsPage';
import TeacherAttendancePage from './pages/TeacherAttendancePage';
import TeacherFormPage from './pages/TeacherFormPage';
import TeachersPage from './pages/TeachersPage';
import TimeTableFormPage from './pages/TimeTableFormPage';
import TimeTablesPage from './pages/TimeTablesPage';

export default function App() {
  const dispatch = useDispatch();
  const token = useSelector(selectToken);
  const user = useSelector(selectUser);

  useEffect(() => {
    if (token && !user) {
      dispatch(fetchCurrentUser());
    }
  }, [dispatch, token, user]);

  return (
    <>
      <ToastContainer />
      <BrowserRouter>
        <Routes>
            <Route path="/login" element={<LoginPage />} />
            <Route path="/forgot-password" element={<ForgotPasswordPage />} />

            <Route
              element={
                <ProtectedRoute>
                  <AdminLayout />
                </ProtectedRoute>
              }
            >
              <Route path="/" element={<DashboardPage />} />
              <Route path="/access-denied" element={<AccessDeniedPage />} />

              <Route
                path="/subjects"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Subject}>
                    <SubjectsPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/subjects/create"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Subject}>
                    <SubjectFormPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/subjects/edit/:id"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Subject}>
                    <SubjectFormPage />
                  </ProtectedRoute>
                }
              />

              <Route
                path="/broadcasts"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.BroadCast}>
                    <BroadCastsPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/broadcasts/create"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.BroadCast}>
                    <BroadCastFormPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/broadcasts/edit/:id"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.BroadCast}>
                    <BroadCastFormPage />
                  </ProtectedRoute>
                }
              />

              <Route
                path="/teachers"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Teacher}>
                    <TeachersPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/teachers/create"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Teacher}>
                    <TeacherFormPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/teachers/edit/:id"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Teacher}>
                    <TeacherFormPage />
                  </ProtectedRoute>
                }
              />

              <Route
                path="/students"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Student}>
                    <StudentsPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/students/create"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Student}>
                    <StudentFormPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/students/edit/:id"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Student}>
                    <StudentFormPage />
                  </ProtectedRoute>
                }
              />

              <Route
                path="/attendance"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Attendence}>
                    <AttendancePage />
                  </ProtectedRoute>
                }
              />

              <Route
                path="/timetable"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.TimeTable}>
                    <TimeTablesPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/timetable/create"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.TimeTable}>
                    <TimeTableFormPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/timetable/edit/:id"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.TimeTable}>
                    <TimeTableFormPage />
                  </ProtectedRoute>
                }
              />

              <Route
                path="/issues"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Issue}>
                    <IssuesPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/issues/create"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Issue}>
                    <IssueFormPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/issues/edit/:id"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Issue}>
                    <IssueFormPage />
                  </ProtectedRoute>
                }
              />

              <Route
                path="/results"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Result}>
                    <ResultsPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/results/create"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Result}>
                    <ResultFormPage />
                  </ProtectedRoute>
                }
              />

              <Route
                path="/teacher-attendance"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.TeacherAttendence}>
                    <TeacherAttendancePage />
                  </ProtectedRoute>
                }
              />

              <Route
                path="/exams"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Exam}>
                    <ExamsPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/exams/create"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Exam}>
                    <ExamFormPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/exams/edit/:id"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Exam}>
                    <ExamFormPage />
                  </ProtectedRoute>
                }
              />

              <Route
                path="/classrooms"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Class}>
                    <ClassRoomsPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/classrooms/create"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Class}>
                    <ClassRoomFormPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/classrooms/edit/:id"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.Class}>
                    <ClassRoomFormPage />
                  </ProtectedRoute>
                }
              />

              <Route
                path="/classroom-students"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.StudentClass}>
                    <ClassRoomStudentsPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/classroom-students/create"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.StudentClass}>
                    <ClassRoomStudentFormPage />
                  </ProtectedRoute>
                }
              />
              <Route
                path="/classroom-students/edit/:id"
                element={
                  <ProtectedRoute screenId={SCREEN_IDS.StudentClass}>
                    <ClassRoomStudentFormPage />
                  </ProtectedRoute>
                }
              />

              <Route
                path="/bulk-import"
                element={
                  <ProtectedRoute adminOnly>
                    <BulkImportPage />
                  </ProtectedRoute>
                }
              />

              <Route
                path="/role-management"
                element={
                  <ProtectedRoute adminOnly>
                    <RoleManagementPage />
                  </ProtectedRoute>
                }
              />
            </Route>

            <Route path="*" element={<Navigate to="/" replace />} />
          </Routes>
        </BrowserRouter>
      </>
  );
}
