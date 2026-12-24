import { useCallback } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import {
  fetchCurrentUser,
  getPermissionForUser,
  LOGIN_ROLES,
  loginUser,
  logout as logoutAction,
  SCREEN_IDS,
  selectAuthLoading,
  selectIsAdmin,
  selectIsAuthenticated,
  selectIsStudent,
  selectIsTeacher,
  selectToken,
  selectUser,
  selectUserRole,
} from '../store/slices/authSlice';

export { LOGIN_ROLES, SCREEN_IDS };

export function useAuth() {
  const dispatch = useDispatch();
  const token = useSelector(selectToken);
  const user = useSelector(selectUser);
  const loading = useSelector(selectAuthLoading);
  const isAuthenticated = useSelector(selectIsAuthenticated);
  const role = useSelector(selectUserRole);
  const isAdmin = useSelector(selectIsAdmin);
  const isTeacher = useSelector(selectIsTeacher);
  const isStudent = useSelector(selectIsStudent);

  const login = useCallback(
    async ({ email, password, role: loginRole }) => {
      const result = await dispatch(loginUser({ email, password, role: loginRole })).unwrap();
      return result.raw;
    },
    [dispatch]
  );

  const logout = useCallback(() => {
    dispatch(logoutAction());
  }, [dispatch]);

  const refreshMe = useCallback(async () => {
    await dispatch(fetchCurrentUser());
  }, [dispatch]);

  const getScreenPermission = useCallback(
    (screenId) => getPermissionForUser(user, screenId),
    [user]
  );

  return {
    token,
    user,
    loading,
    isAuthenticated,
    role,
    isAdmin,
    isTeacher,
    isStudent,
    login,
    logout,
    refreshMe,
    getScreenPermission,
  };
}
