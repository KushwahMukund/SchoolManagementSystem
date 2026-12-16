import { useCallback, useEffect, useState } from 'react';
import { useSearchParams } from 'react-router-dom';
import api, { downloadExcelFile, extractErrorMessage } from '../services/api';
import { useToast } from '../context/ToastContext';

export default function usePagedList(endpoint, { pageSize = 10 } = {}) {
  const [searchParams] = useSearchParams();
  const initialSearch = searchParams.get('search') || '';

  const [search, setSearch] = useState(initialSearch);
  const [debouncedSearch, setDebouncedSearch] = useState(initialSearch);
  const [pageNo, setPageNo] = useState(1);
  const [data, setData] = useState({
    results: [],
    currentPage: 1,
    totalPages: 1,
    totalRecords: 0,
  });
  const [loading, setLoading] = useState(true);
  const { showToast } = useToast();

  useEffect(() => {
    const urlSearch = searchParams.get('search') || '';
    if (urlSearch !== search) {
      setSearch(urlSearch);
      setDebouncedSearch(urlSearch);
      setPageNo(1);
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [searchParams]);

  useEffect(() => {
    const timer = window.setTimeout(() => {
      setDebouncedSearch(search);
      setPageNo(1);
    }, 300);
    return () => window.clearTimeout(timer);
  }, [search]);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      const { data: res } = await api.get(endpoint, {
        params: {
          pageNo,
          pageSize,
          search: debouncedSearch.trim() || undefined,
        },
      });
      setData({
        results: res?.results || [],
        currentPage: res?.currentPage || 1,
        totalPages: res?.totalPages || 1,
        totalRecords: res?.totalRecords || 0,
      });
    } catch (err) {
      showToast('error', extractErrorMessage(err, 'Failed to load records.'));
    } finally {
      setLoading(false);
    }
  }, [endpoint, pageNo, pageSize, debouncedSearch, showToast]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleDelete = useCallback(
    async (id, itemLabel = 'record') => {
      if (!window.confirm('Are you sure you want to delete?')) return;
      try {
        await api.delete(`${endpoint}/${id}`);
        showToast('success', `${itemLabel} deleted successfully.`);
        await loadData();
      } catch (err) {
        showToast('error', extractErrorMessage(err, `Unable to delete ${itemLabel}.`));
      }
    },
    [endpoint, loadData, showToast]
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
    items: data.results,
    currentPage: data.currentPage,
    totalPages: data.totalPages,
    totalRecords: data.totalRecords,
    search,
    setSearch,
    setPageNo,
    loading,
    reload: loadData,
    handleDelete,
    handleExport,
  };
}
