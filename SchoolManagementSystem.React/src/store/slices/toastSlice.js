import { createSlice } from '@reduxjs/toolkit';

const VALID_TYPES = ['success', 'error', 'warning', 'info'];

const toastSlice = createSlice({
  name: 'toast',
  initialState: {
    items: [],
  },
  reducers: {
    addToast(state, action) {
      state.items.push(action.payload);
    },
    removeToast(state, action) {
      state.items = state.items.filter((t) => t.id !== action.payload);
    },
    clearToasts(state) {
      state.items = [];
    },
  },
});

export const { addToast, removeToast, clearToasts } = toastSlice.actions;

export const showToast = (type, message, title = '') => (dispatch) => {
  const id = `${Date.now()}_${Math.random().toString(36).slice(2, 8)}`;
  const normalizedType = VALID_TYPES.includes(type) ? type : 'info';
  dispatch(addToast({ id, type: normalizedType, message, title }));
  window.setTimeout(() => {
    dispatch(removeToast(id));
  }, 4500);
};

export const selectToasts = (state) => state.toast.items;

export default toastSlice.reducer;
