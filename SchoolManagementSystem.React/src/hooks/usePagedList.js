import { useCallback, useEffect } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { useSearchParams } from 'react-router-dom';
import { downloadExcelFile, extractErrorMessage } from '../services/api';
import {
  deletePagedItem,
  fetchPagedList,
  initList,
  selectListByEndpoint,
  setListDebouncedSearch,
  setListPage,
  setListSearch,
  syncListSearchFromUrl,
} from '../store/slices/listsSlice';
import { useToast } from './useToast';

export default function usePagedList(endpoint, { pageSize = 10 } = {}) {
  const dispatch = useDispatch();
  const [searchParams] = useSearchParams();
  const urlSearch = searchParams.get('search') || '';
  const { showToast } = useToast();

  const listState = useSelector(selectListByEndpoint(endpoint));
  const { items, currentPage, totalPages, totalRecords, search, debouncedSearch, pageNo, loading } =
    listState;

  useEffect(() => {
    dispatch(initList({ endpoint, initialSearch: urlSearch }));
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [dispatch, endpoint]);

  useEffect(() => {
    if (urlSearch && urlSearch !== search) {
      dispatch(syncListSearchFromUrl({ endpoint, urlSearch }));
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [urlSearch, endpoint, dispatch]);

  useEffect(() => {
    if (search === debouncedSearch) return undefined;
    const timer = window.setTimeout(() => {
      dispatch(setListDebouncedSearch({ endpoint, debouncedSearch: search }));
    }, 300);
    return () => window.clearTimeout(timer);
  }, [dispatch, endpoint, search, debouncedSearch]);

  const loadData = useCallback(async () => {
    const resultAction = await dispatch(
      fetchPagedList({ endpoint, pageNo, pageSize, search: debouncedSearch })
    );
    if (fetchPagedList.rejected.match(resultAction)) {
      showToast('error', resultAction.payload?.message || 'Failed to load records.');
    }
  }, [dispatch, endpoint, pageNo, pageSize, debouncedSearch, showToast]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const setSearch = useCallback(
    (value) => {
      dispatch(setListSearch({ endpoint, search: value }));
    },
    [dispatch, endpoint]
  );

  const setPageNo = useCallback(
    (nextPage) => {
      dispatch(setListPage({ endpoint, pageNo: nextPage }));
    },
    [dispatch, endpoint]
  );

  const handleDelete = useCallback(
    async (id, itemLabel = 'record') => {
      if (!window.confirm('Are you sure you want to delete?')) return;
      const resultAction = await dispatch(deletePagedItem({ endpoint, id, itemLabel }));
      if (deletePagedItem.fulfilled.match(resultAction)) {
        showToast('success', `${itemLabel} deleted successfully.`);
        await loadData();
      } else {
        showToast('error', resultAction.payload || `Unable to delete ${itemLabel}.`);
      }
    },
    [dispatch, endpoint, loadData, showToast]
  );

  const handleExport = useCallback(
    async (fileName) => {
      try {
        await downloadExcelFile(`${endpoint}/export`, fileName);
      } catch (err) {
        showToast('error', extractErrorMessage(err, 'Failed to export Excel file.'));
      }
    },
    [endpoint, showToast]
  );

  return {
    items,
    currentPage,
    totalPages,
    totalRecords,
    search,
    setSearch,
    setPageNo,
    loading,
    reload: loadData,
    handleDelete,
    handleExport,
  };
}
