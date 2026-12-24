import { NavLink, Link } from 'react-router-dom';
import { SCREEN_IDS, useAuth } from '../hooks/useAuth';

export default function Sidebar({ onNavigate }) {
  const { user, role, isAdmin, isTeacher, isStudent, getScreenPermission } = useAuth();

  const userName = user?.name || role || 'User';
  const userImage = user?.image;

  const avatarSrc = (() => {
    if (isAdmin || userImage === 'Admin') return '/dist/img/Admin.png';
    if (!userImage || userImage === 'null.jpg') return '/dist/img/avtar.jpg';
    return `/dist/img/${userImage}`;
  })();

  const adminItems = [
    { to: '/', label: 'Dashboard', icon: 'fa-tachometer-alt', end: true },
    { to: '/subjects', label: 'Subject', icon: 'fa-book' },
    { to: '/broadcasts', label: 'Broad Cast', icon: 'fa-bullhorn' },
    { to: '/teachers', label: 'Teacher', icon: 'fa-chalkboard-teacher' },
    { to: '/students', label: 'Student', icon: 'fa-user-graduate' },
    { to: '/attendance', label: 'Attendence', icon: 'fa-calendar-check' },
    { to: '/timetable', label: 'TimeTable', icon: 'fa-table' },
    { to: '/issues', label: 'Issue', icon: 'fa-exclamation-triangle' },
    { to: '/results', label: 'Result', icon: 'fa-poll' },
    { to: '/teacher-attendance', label: 'Teacher Attendence', icon: 'fa-user-check' },
    { to: '/exams', label: 'Exam', icon: 'fa-file-alt' },
    { to: '/classrooms', label: 'Class', icon: 'fa-school' },
    { to: '/classroom-students', label: 'Student Class', icon: 'fa-users' },
    { to: '/bulk-import', label: 'Bulk Import', icon: 'fa-file-import' },
    { to: '/role-management', label: 'Role Management', icon: 'fa-user-shield' },
  ];

  const teacherItems = [
    { to: '/', label: 'Dashboard', icon: 'fa-tachometer-alt', end: true, show: true },
    { to: '/subjects', label: 'Subject', icon: 'fa-book', show: getScreenPermission(SCREEN_IDS.Subject).hasAccess },
    { to: '/broadcasts/create', label: 'Broad Cast', icon: 'fa-bullhorn', show: true },
    { to: '/teachers', label: 'Teacher', icon: 'fa-chalkboard-teacher', show: getScreenPermission(SCREEN_IDS.Teacher).hasAccess },
    { to: '/students', label: 'Student', icon: 'fa-user-graduate', show: getScreenPermission(SCREEN_IDS.Student).hasAccess },
    { to: '/attendance', label: 'Attendence', icon: 'fa-calendar-check', show: getScreenPermission(SCREEN_IDS.Attendence).hasAccess },
    { to: '/timetable', label: 'TimeTable', icon: 'fa-table', show: getScreenPermission(SCREEN_IDS.TimeTable).hasAccess },
    { to: '/issues', label: 'Issue', icon: 'fa-exclamation-triangle', show: getScreenPermission(SCREEN_IDS.Issue).hasAccess },
    { to: '/results', label: 'Result', icon: 'fa-poll', show: getScreenPermission(SCREEN_IDS.Result).hasAccess },
    { to: '/teacher-attendance', label: 'Teacher Attendence', icon: 'fa-user-check', show: getScreenPermission(SCREEN_IDS.TeacherAttendence).hasAccess },
    { to: '/exams', label: 'Exam', icon: 'fa-file-alt', show: getScreenPermission(SCREEN_IDS.Exam).hasAccess },
    { to: '/classrooms', label: 'Class', icon: 'fa-school', show: getScreenPermission(SCREEN_IDS.Class).hasAccess },
    { to: '/classroom-students', label: 'Student Class', icon: 'fa-users', show: getScreenPermission(SCREEN_IDS.StudentClass).hasAccess },
  ].filter((i) => i.show);

  const studentItems = [
    { to: '/', label: 'Dashboard', icon: 'fa-tachometer-alt', end: true, show: true },
    { to: '/subjects', label: 'Subject', icon: 'fa-book', show: getScreenPermission(SCREEN_IDS.Subject).hasAccess },
    { to: '/students', label: 'Student', icon: 'fa-user-graduate', show: getScreenPermission(SCREEN_IDS.Student).hasAccess },
    { to: '/attendance', label: 'Attendence', icon: 'fa-calendar-check', show: getScreenPermission(SCREEN_IDS.Attendence).hasAccess },
    { to: '/timetable', label: 'TimeTable', icon: 'fa-table', show: getScreenPermission(SCREEN_IDS.TimeTable).hasAccess },
    { to: '/issues', label: 'Issue', icon: 'fa-exclamation-triangle', show: getScreenPermission(SCREEN_IDS.Issue).hasAccess },
    { to: '/results', label: 'Result', icon: 'fa-poll', show: getScreenPermission(SCREEN_IDS.Result).hasAccess },
    { to: '/exams', label: 'Exam', icon: 'fa-file-alt', show: getScreenPermission(SCREEN_IDS.Exam).hasAccess },
    { to: '/classrooms', label: 'Class', icon: 'fa-school', show: getScreenPermission(SCREEN_IDS.Class).hasAccess },
    { to: '/classroom-students', label: 'Student Class', icon: 'fa-users', show: getScreenPermission(SCREEN_IDS.StudentClass).hasAccess },
  ].filter((i) => i.show);

  const menuItems = isTeacher ? teacherItems : isStudent ? studentItems : adminItems;

  return (
    <aside className="main-sidebar sidebar-dark-primary elevation-4">
      {/* Brand Logo */}
      <Link to="/" className="brand-link" onClick={onNavigate}>
        <img
          src="/dist/img/SchoolLogo.png"
          alt="SMS Logo"
          className="brand-image img-circle elevation-3"
          style={{ opacity: 0.8 }}
        />
        <span className="brand-text font-weight-light">
          <b>SMS</b>
        </span>
      </Link>

      {/* Sidebar */}
      <div className="sidebar" style={{ overflowY: 'auto' }}>
        {/* Sidebar user panel */}
        <div className="user-panel mt-3 pb-3 mb-3 d-flex align-items-center">
          <div className="image">
            <img
              className="rounded-circle me-lg-2"
              src={avatarSrc}
              alt={userName}
              style={{ width: '40px', height: '40px', objectFit: 'cover' }}
              onError={(e) => {
                e.currentTarget.onerror = null;
                e.currentTarget.src = '/dist/img/avtar.jpg';
              }}
            />
          </div>
          <div className="info">
            <span className="d-block font-weight-bold text-white">{userName}</span>
            <small className="text-muted text-uppercase">{role || 'User'}</small>
          </div>
        </div>

        {/* Sidebar Menu */}
        <nav className="mt-2">
          <ul className="nav nav-pills nav-sidebar flex-column" role="menu">
            {menuItems.map((item) => (
              <li className="nav-item" key={item.to}>
                <NavLink
                  to={item.to}
                  end={item.end}
                  onClick={onNavigate}
                  className={({ isActive }) => `nav-link ${isActive ? 'active' : ''}`}
                >
                  <i className={`nav-icon fa ${item.icon} me-2`} />
                  <p>{item.label}</p>
                </NavLink>
              </li>
            ))}
          </ul>
        </nav>
      </div>
    </aside>
  );
}
