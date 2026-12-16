const ROUTE_MAP = {
  '/home/index': '/',
  '/home': '/',
  '/login/index': '/login',
  '/login/forgotpassword': '/forgot-password',
  '/subject/index': '/subjects',
  '/subject/create': '/subjects/create',
  '/broadcast/index': '/broadcasts',
  '/broadcast/create': '/broadcasts/create',
  '/teacher/index': '/teachers',
  '/teacher/create': '/teachers/create',
  '/student/index': '/students',
  '/student/create': '/students/create',
  '/attendence/create': '/attendance',
  '/attendence/index': '/attendance',
  '/timetable/index': '/timetable',
  '/timetable/create': '/timetable/create',
  '/issue/index': '/issues',
  '/issue/create': '/issues/create',
  '/result/index': '/results',
  '/result/create': '/results/create',
  '/teacherattendence/index': '/teacher-attendance',
  '/exam/index': '/exams',
  '/exam/create': '/exams/create',
  '/classroom/index': '/classrooms',
  '/classroom/create': '/classrooms/create',
  '/classroomstudent/index': '/classroom-students',
  '/classroomstudent/create': '/classroom-students/create',
  '/rolemanagement/create': '/role-management',
};

export function mapMvcUrlToReactRoute(url) {
  if (!url || typeof url !== 'string') return '/';
  if (!url.startsWith('/') || url.startsWith('//')) return '/';

  const [rawPath, query] = url.split('?');
  const normalized = rawPath.toLowerCase().replace(/\/+$/, '') || '/';
  const mappedPath = ROUTE_MAP[normalized] || rawPath;
  return query ? `${mappedPath}?${query}` : mappedPath;
}
