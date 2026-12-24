import { configureStore } from '@reduxjs/toolkit';
import authReducer from './slices/authSlice';
import toastReducer from './slices/toastSlice';
import uiReducer from './slices/uiSlice';
import broadcastsReducer from './slices/broadcastsSlice';
import dashboardReducer from './slices/dashboardSlice';
import chatbotReducer from './slices/chatbotSlice';
import listsReducer from './slices/listsSlice';

export const store = configureStore({
  reducer: {
    auth: authReducer,
    toast: toastReducer,
    ui: uiReducer,
    broadcasts: broadcastsReducer,
    dashboard: dashboardReducer,
    chatbot: chatbotReducer,
    lists: listsReducer,
  },
});

export default store;
