import { createContext, useCallback, useContext, useEffect, useMemo, useState } from 'react';
import api from '../services/api';

// Matches SchoolManagementSystem2.Models.RoleManagementEnum
export const SCREEN_IDS = {
  Teacher: 1,
  TeacherAttendence: 2,
  Student: 3,
  StudentClass: 4,
  Class: 5,
  Subject: 6,
  Attendence: 7,
  TimeTable: 8,
  Exam: 9,
  Result: 10,
  Issue: 11,
  BroadCast: 12,
};

export const LOGIN_ROLES = {
  Admin: 1,
  Teacher: 2,
  Student: 3,
};

const AuthContext = createContext(null);

function readStoredUser() {
  try {
    const raw = localStorage.getItem('sms_user');
    return raw ? JSON.parse(raw) : null;
  } catch {
    return null;
  }
}

export function AuthProvider({ children }) {
  const [token, setToken] = useState(() => localStorage.getItem('sms_token'));
  const [user, setUser] = useState(() => readStoredUser());
  const [loading, setLoading] = useState(false);

  const persistAuth = useCallback((newToken, newUser) => {
    if (newToken) {
      localStorage.setItem('sms_token', newToken);
    } else {
      localStorage.removeItem('sms_token');
    }
    if (newUser) {
      localStorage.setItem('sms_user', JSON.stringify(newUser));
    } else {
      localStorage.removeItem('sms_user');
    }
    setToken(newToken);
    setUser(newUser);
  }, []);

  const refreshMe = useCallback(async () => {
    if (!localStorage.getItem('sms_token')) return;
    try {
      setLoading(true);
      const { data } = await api.get('/api/Auth/me');
      setUser(data);
      localStorage.setItem('sms_user', JSON.stringify(data));
    } catch {
      // Interceptor handles 401
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    if (token && !user) {
      refreshMe();
    }
  }, [token, user, refreshMe]);

  const login = useCallback(
    async ({ email, password, role }) => {
      const { data } = await api.post('/api/Auth/login', {
        email,
        password,
        role: Number(role),
      });
      const authToken = data?.token || data?.Token;
      const authUser = data?.user || data?.User;
      if (!authToken) {
        throw new Error('Authentication token was not returned by the server.');
      }
      persistAuth(authToken, authUser);
      return data;
    },
    [persistAuth]
  );

  const logout = useCallback(() => {
    persistAuth(null, null);
  }, [persistAuth]);

  const role = user?.role || '';
  const isAdmin = role.toLowerCase() === 'admin';
  const isTeacher = role.toLowerCase() === 'teacher';
  const isStudent = role.toLowerCase() === 'student';

  const getScreenPermission = useCallback(
    (screenId) => {
      if (isAdmin) {
        return { isAdd: true, isEdit: true, isDelete: true, hasAccess: true };
      }
      const permissions = user?.permissions || [];
      const found = permissions.find((p) => Number(p.screenId) === Number(screenId));
      if (!found) {
        // Matches MVC _SideMenu logic when no explicit restriction row exists
        return { isAdd: true, isEdit: true, isDelete: true, hasAccess: true };
      }
      const hasAccess = Boolean(found.isAdd || found.isEdit || found.isDelete);
      return {
        isAdd: Boolean(found.isAdd),
        isEdit: Boolean(found.isEdit),
        isDelete: Boolean(found.isDelete),
        hasAccess,
      };
    },
    [isAdmin, user]
  );

  const value = useMemo(
    () => ({
      token,
      user,
      loading,
      isAuthenticated: Boolean(token),
      role,
      isAdmin,
      isTeacher,
      isStudent,
      login,
      logout,
      refreshMe,
      getScreenPermission,
    }),
    [token, user, loading, role, isAdmin, isTeacher, isStudent, login, logout, refreshMe, getScreenPermission]
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return ctx;
}
