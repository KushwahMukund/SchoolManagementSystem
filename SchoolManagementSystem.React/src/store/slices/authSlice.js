import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import api, { extractErrorMessage } from '../../services/api';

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

function readStoredUser() {
  try {
    const raw = localStorage.getItem('sms_user');
    return raw ? JSON.parse(raw) : null;
  } catch {
    return null;
  }
}

export function getPermissionForUser(user, screenId) {
  const role = user?.role || '';
  if (role.toLowerCase() === 'admin') {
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
}

export const loginUser = createAsyncThunk(
  'auth/loginUser',
  async ({ email, password, role }, { rejectWithValue }) => {
    try {
      const { data } = await api.post('/api/Auth/login', {
        email,
        password,
        role: Number(role),
      });
      const authToken = data?.token || data?.Token;
      const authUser = data?.user || data?.User;
      if (!authToken) {
        return rejectWithValue('Authentication token was not returned by the server.');
      }
      localStorage.setItem('sms_token', authToken);
      if (authUser) {
        localStorage.setItem('sms_user', JSON.stringify(authUser));
      } else {
        localStorage.removeItem('sms_user');
      }
      return { token: authToken, user: authUser || null, raw: data };
    } catch (err) {
      return rejectWithValue(extractErrorMessage(err, 'Invalid email, password, or role.'));
    }
  }
);

export const fetchCurrentUser = createAsyncThunk(
  'auth/fetchCurrentUser',
  async (_, { rejectWithValue }) => {
    if (!localStorage.getItem('sms_token')) {
      return null;
    }
    try {
      const { data } = await api.get('/api/Auth/me');
      localStorage.setItem('sms_user', JSON.stringify(data));
      return data;
    } catch (err) {
      return rejectWithValue(extractErrorMessage(err, 'Failed to fetch current user.'));
    }
  }
);

const initialState = {
  token: localStorage.getItem('sms_token'),
  user: readStoredUser(),
  loading: false,
  error: null,
};

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    logout(state) {
      localStorage.removeItem('sms_token');
      localStorage.removeItem('sms_user');
      state.token = null;
      state.user = null;
      state.loading = false;
      state.error = null;
    },
    clearAuthError(state) {
      state.error = null;
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(loginUser.pending, (state) => {
        state.loading = true;
        state.error = null;
      })
      .addCase(loginUser.fulfilled, (state, action) => {
        state.loading = false;
        state.token = action.payload.token;
        state.user = action.payload.user;
      })
      .addCase(loginUser.rejected, (state, action) => {
        state.loading = false;
        state.error = action.payload || 'Login failed.';
      })
      .addCase(fetchCurrentUser.pending, (state) => {
        state.loading = true;
      })
      .addCase(fetchCurrentUser.fulfilled, (state, action) => {
        state.loading = false;
        if (action.payload) {
          state.user = action.payload;
        }
      })
      .addCase(fetchCurrentUser.rejected, (state) => {
        state.loading = false;
      });
  },
});

export const { logout, clearAuthError } = authSlice.actions;

export const selectToken = (state) => state.auth.token;
export const selectUser = (state) => state.auth.user;
export const selectAuthLoading = (state) => state.auth.loading;
export const selectIsAuthenticated = (state) => Boolean(state.auth.token);
export const selectUserRole = (state) => state.auth.user?.role || '';
export const selectIsAdmin = (state) => selectUserRole(state).toLowerCase() === 'admin';
export const selectIsTeacher = (state) => selectUserRole(state).toLowerCase() === 'teacher';
export const selectIsStudent = (state) => selectUserRole(state).toLowerCase() === 'student';

export default authSlice.reducer;
