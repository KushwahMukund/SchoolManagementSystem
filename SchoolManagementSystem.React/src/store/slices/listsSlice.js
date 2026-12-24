import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import api, { extractErrorMessage } from '../../services/api';
import { logout } from './authSlice';

const DEFAULT_LIST_ENTRY = {
  items: [],
  currentPage: 1,
  totalPages: 1,
  totalRecords: 0,
  search: '',
  debouncedSearch: '',
  pageNo: 1,
  loading: true,
};

function ensureEntry(state, endpoint) {
  if (!state.byEndpoint[endpoint]) {
    state.byEndpoint[endpoint] = { ...DEFAULT_LIST_ENTRY };
  }
  return state.byEndpoint[endpoint];
}

export const fetchPagedList = createAsyncThunk(
  'lists/fetchPagedList',
  async ({ endpoint, pageNo, pageSize, search }, { rejectWithValue }) => {
    try {
      const { data: res } = await api.get(endpoint, {
        params: {
          pageNo,
          pageSize,
          search: search?.trim() || undefined,
        },
      });
      return {
        endpoint,
        items: res?.results || [],
        currentPage: res?.currentPage || 1,
        totalPages: res?.totalPages || 1,
        totalRecords: res?.totalRecords || 0,
      };
    } catch (err) {
      return rejectWithValue({
        endpoint,
        message: extractErrorMessage(err, 'Failed to load records.'),
      });
    }
  }
);

export const deletePagedItem = createAsyncThunk(
  'lists/deletePagedItem',
  async ({ endpoint, id, itemLabel = 'record' }, { rejectWithValue }) => {
    try {
      await api.delete(`${endpoint}/${id}`);
      return { endpoint, id, itemLabel };
    } catch (err) {
      return rejectWithValue(extractErrorMessage(err, `Unable to delete ${itemLabel}.`));
    }
  }
);

const initialState = {
  byEndpoint: {},
};

const listsSlice = createSlice({
  name: 'lists',
  initialState,
  reducers: {
    initList(state, action) {
      const { endpoint, initialSearch = '' } = action.payload;
      if (!state.byEndpoint[endpoint]) {
        state.byEndpoint[endpoint] = {
          ...DEFAULT_LIST_ENTRY,
          search: initialSearch,
          debouncedSearch: initialSearch,
        };
      }
    },
    setListSearch(state, action) {
      const { endpoint, search } = action.payload;
      const entry = ensureEntry(state, endpoint);
      entry.search = search;
    },
    setListDebouncedSearch(state, action) {
      const { endpoint, debouncedSearch } = action.payload;
      const entry = ensureEntry(state, endpoint);
      entry.debouncedSearch = debouncedSearch;
      entry.pageNo = 1;
    },
    syncListSearchFromUrl(state, action) {
      const { endpoint, urlSearch } = action.payload;
      const entry = ensureEntry(state, endpoint);
      entry.search = urlSearch;
      entry.debouncedSearch = urlSearch;
      entry.pageNo = 1;
    },
    setListPage(state, action) {
      const { endpoint, pageNo } = action.payload;
      const entry = ensureEntry(state, endpoint);
      entry.pageNo = pageNo;
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(fetchPagedList.pending, (state, action) => {
        const entry = ensureEntry(state, action.meta.arg.endpoint);
        entry.loading = true;
      })
      .addCase(fetchPagedList.fulfilled, (state, action) => {
        const { endpoint, items, currentPage, totalPages, totalRecords } = action.payload;
        const entry = ensureEntry(state, endpoint);
        entry.loading = false;
        entry.items = items;
        entry.currentPage = currentPage;
        entry.totalPages = totalPages;
        entry.totalRecords = totalRecords;
      })
      .addCase(fetchPagedList.rejected, (state, action) => {
        const endpoint = action.payload?.endpoint || action.meta.arg.endpoint;
        const entry = ensureEntry(state, endpoint);
        entry.loading = false;
      })
      .addCase(logout, () => initialState);
  },
});

export const {
  initList,
  setListSearch,
  setListDebouncedSearch,
  syncListSearchFromUrl,
  setListPage,
} = listsSlice.actions;

export const selectListByEndpoint = (endpoint) => (state) =>
  state.lists.byEndpoint[endpoint] || DEFAULT_LIST_ENTRY;

export default listsSlice.reducer;
