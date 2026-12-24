import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import api from '../../services/api';
import { logout } from './authSlice';

function getStorageKey(userKey) {
  return `sms_chatbot_history_${userKey}`;
}

function readChatHistory(userKey) {
  try {
    const raw = sessionStorage.getItem(getStorageKey(userKey));
    const parsed = raw ? JSON.parse(raw) : [];
    return Array.isArray(parsed) ? parsed : [];
  } catch {
    return [];
  }
}

function saveChatHistory(userKey, messages) {
  try {
    sessionStorage.setItem(getStorageKey(userKey), JSON.stringify(messages.slice(-30)));
  } catch {
    // Ignore storage quota errors
  }
}

export const loadChatbotWelcome = createAsyncThunk(
  'chatbot/loadWelcome',
  async ({ userKey, currentPage, fallbackName }) => {
    try {
      const { data } = await api.get('/api/ChatBot/suggestions', {
        params: { currentPage },
      });
      return {
        userKey,
        message: {
          sender: 'bot',
          category: 'Welcome',
          text: `Hi ${data?.userName || fallbackName || 'there'}! I am the SMS Help Assistant. Ask me anything about using the School Management System or search students, teachers, exams, or timetables.`,
          suggestions: data?.suggestions || [],
        },
      };
    } catch {
      return {
        userKey,
        message: {
          sender: 'bot',
          category: 'Welcome',
          text: 'Hi! I am the SMS Help Assistant. Ask me a question or search records.',
          suggestions: [],
        },
      };
    }
  }
);

export const sendChatbotQuery = createAsyncThunk(
  'chatbot/sendQuery',
  async ({ userKey, message, currentPage }) => {
    try {
      const { data } = await api.post('/api/ChatBot/ask', {
        message,
        currentPage,
      });
      return {
        userKey,
        botMessage: {
          sender: 'bot',
          category: data?.category || 'General',
          text: data?.reply || 'Sorry, I could not understand that.',
          actions: Array.isArray(data?.actions) ? data.actions : [],
          suggestions: Array.isArray(data?.suggestedQuestions) ? data.suggestedQuestions : [],
        },
      };
    } catch {
      return {
        userKey,
        botMessage: {
          sender: 'bot',
          category: 'Error',
          text: 'Unable to reach the assistant right now. Please try again.',
        },
      };
    }
  }
);

const initialState = {
  messagesByUser: {},
  suggestionsLoadedByUser: {},
  isSending: false,
};

const chatbotSlice = createSlice({
  name: 'chatbot',
  initialState,
  reducers: {
    initChatSession(state, action) {
      const userKey = action.payload;
      if (!state.messagesByUser[userKey]) {
        state.messagesByUser[userKey] = readChatHistory(userKey);
      }
    },
    clearChatSession(state, action) {
      const userKey = action.payload;
      sessionStorage.removeItem(getStorageKey(userKey));
      state.messagesByUser[userKey] = [];
      state.suggestionsLoadedByUser[userKey] = false;
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(loadChatbotWelcome.pending, (state, action) => {
        const { userKey } = action.meta.arg;
        state.suggestionsLoadedByUser[userKey] = true;
      })
      .addCase(loadChatbotWelcome.fulfilled, (state, action) => {
        const { userKey, message } = action.payload;
        const current = state.messagesByUser[userKey] || [];
        if (current.length === 0) {
          state.messagesByUser[userKey] = [message];
          saveChatHistory(userKey, state.messagesByUser[userKey]);
        }
      })
      .addCase(sendChatbotQuery.pending, (state, action) => {
        const { userKey, message } = action.meta.arg;
        state.isSending = true;
        if (!state.messagesByUser[userKey]) {
          state.messagesByUser[userKey] = [];
        }
        state.messagesByUser[userKey].push({ sender: 'user', text: message });
        saveChatHistory(userKey, state.messagesByUser[userKey]);
      })
      .addCase(sendChatbotQuery.fulfilled, (state, action) => {
        const { userKey, botMessage } = action.payload;
        state.isSending = false;
        if (!state.messagesByUser[userKey]) {
          state.messagesByUser[userKey] = [];
        }
        state.messagesByUser[userKey].push(botMessage);
        saveChatHistory(userKey, state.messagesByUser[userKey]);
      })
      .addCase(sendChatbotQuery.rejected, (state) => {
        state.isSending = false;
      })
      .addCase(logout, () => initialState);
  },
});

export const { initChatSession, clearChatSession } = chatbotSlice.actions;

export default chatbotSlice.reducer;
