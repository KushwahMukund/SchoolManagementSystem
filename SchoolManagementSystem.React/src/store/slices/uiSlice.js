import { createSlice } from '@reduxjs/toolkit';
import { logout } from './authSlice';

const initialState = {
  sidebarCollapsed: false,
  mobileSidebarOpen: false,
  chatbotOpen: false,
  broadcastDropdownOpen: false,
};

const uiSlice = createSlice({
  name: 'ui',
  initialState,
  reducers: {
    toggleSidebarCollapsed(state) {
      state.sidebarCollapsed = !state.sidebarCollapsed;
    },
    setSidebarCollapsed(state, action) {
      state.sidebarCollapsed = Boolean(action.payload);
    },
    toggleMobileSidebar(state) {
      state.mobileSidebarOpen = !state.mobileSidebarOpen;
    },
    closeMobileSidebar(state) {
      state.mobileSidebarOpen = false;
    },
    toggleChatbot(state) {
      state.chatbotOpen = !state.chatbotOpen;
    },
    openChatbot(state) {
      state.chatbotOpen = true;
    },
    closeChatbot(state) {
      state.chatbotOpen = false;
    },
    toggleBroadcastDropdown(state) {
      state.broadcastDropdownOpen = !state.broadcastDropdownOpen;
    },
    closeBroadcastDropdown(state) {
      state.broadcastDropdownOpen = false;
    },
  },
  extraReducers: (builder) => {
    builder.addCase(logout, () => initialState);
  },
});

export const {
  toggleSidebarCollapsed,
  setSidebarCollapsed,
  toggleMobileSidebar,
  closeMobileSidebar,
  toggleChatbot,
  openChatbot,
  closeChatbot,
  toggleBroadcastDropdown,
  closeBroadcastDropdown,
} = uiSlice.actions;

export const selectSidebarCollapsed = (state) => state.ui.sidebarCollapsed;
export const selectMobileSidebarOpen = (state) => state.ui.mobileSidebarOpen;
export const selectChatbotOpen = (state) => state.ui.chatbotOpen;
export const selectBroadcastDropdownOpen = (state) => state.ui.broadcastDropdownOpen;

export default uiSlice.reducer;
