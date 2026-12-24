import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import api from '../../services/api';
import { logout } from './authSlice';

export const fetchActiveBroadcasts = createAsyncThunk(
  'broadcasts/fetchActive',
  async (_, { rejectWithValue }) => {
    try {
      const { data } = await api.get('/api/BroadCasts/active');
      return Array.isArray(data) ? data : [];
    } catch {
      return rejectWithValue([]);
    }
  }
);

const initialState = {
  items: [],
  loading: false,
};

const broadcastsSlice = createSlice({
  name: 'broadcasts',
  initialState,
  reducers: {
    receiveBroadcast(state, action) {
      const payload = action.payload;
      if (!payload) return;
      const incoming = {
        broadCastId: payload.broadCastId || Date.now(),
        message: payload.message || '',
        priority: payload.priority ?? 3,
        completeTime: payload.completeTime || 'Just now',
      };
      state.items.unshift(incoming);
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(fetchActiveBroadcasts.pending, (state) => {
        state.loading = true;
      })
      .addCase(fetchActiveBroadcasts.fulfilled, (state, action) => {
        state.loading = false;
        state.items = action.payload;
      })
      .addCase(fetchActiveBroadcasts.rejected, (state) => {
        state.loading = false;
      })
      .addCase(logout, () => initialState);
  },
});

export const { receiveBroadcast } = broadcastsSlice.actions;

export const selectBroadcasts = (state) => state.broadcasts.items;

export default broadcastsSlice.reducer;
