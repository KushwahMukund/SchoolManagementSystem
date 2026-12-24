import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import api, { extractErrorMessage } from '../../services/api';
import { logout } from './authSlice';

export const fetchDashboard = createAsyncThunk(
  'dashboard/fetchDashboard',
  async (examType, { rejectWithValue }) => {
    try {
      const { data } = await api.get('/api/Dashboard', {
        params: { examType },
      });
      return {
        selectedExamType: data?.selectedExamType ?? examType,
        dashboard: data?.dashboard || null,
        results: Array.isArray(data?.results) ? data.results : [],
      };
    } catch (err) {
      return rejectWithValue(extractErrorMessage(err, 'Failed to load dashboard data.'));
    }
  }
);

export const fetchTopperMarksheet = createAsyncThunk(
  'dashboard/fetchTopperMarksheet',
  async ({ studentId, examType }, { rejectWithValue }) => {
    try {
      const { data } = await api.get(`/api/Dashboard/topper-marksheet/${studentId}`, {
        params: { examType },
      });
      return Array.isArray(data) ? data : [];
    } catch (err) {
      return rejectWithValue(extractErrorMessage(err, 'Unable to load marksheet details.'));
    }
  }
);

const initialState = {
  selectedExamType: 3,
  dashboard: null,
  results: [],
  showDetails: false,
  loading: true,
  marksheetModal: {
    open: false,
    loading: false,
    items: [],
  },
};

const dashboardSlice = createSlice({
  name: 'dashboard',
  initialState,
  reducers: {
    setSelectedExamType(state, action) {
      state.selectedExamType = Number(action.payload);
    },
    toggleShowDetails(state) {
      state.showDetails = !state.showDetails;
    },
    closeMarksheetModal(state) {
      state.marksheetModal = { open: false, loading: false, items: [] };
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(fetchDashboard.pending, (state) => {
        state.loading = true;
      })
      .addCase(fetchDashboard.fulfilled, (state, action) => {
        state.loading = false;
        state.selectedExamType = action.payload.selectedExamType;
        state.dashboard = action.payload.dashboard;
        state.results = action.payload.results;
      })
      .addCase(fetchDashboard.rejected, (state) => {
        state.loading = false;
      })
      .addCase(fetchTopperMarksheet.pending, (state) => {
        state.marksheetModal = { open: true, loading: true, items: [] };
      })
      .addCase(fetchTopperMarksheet.fulfilled, (state, action) => {
        state.marksheetModal = { open: true, loading: false, items: action.payload };
      })
      .addCase(fetchTopperMarksheet.rejected, (state) => {
        state.marksheetModal = { open: false, loading: false, items: [] };
      })
      .addCase(logout, () => initialState);
  },
});

export const { setSelectedExamType, toggleShowDetails, closeMarksheetModal } = dashboardSlice.actions;

export const selectDashboardState = (state) => state.dashboard;

export default dashboardSlice.reducer;
