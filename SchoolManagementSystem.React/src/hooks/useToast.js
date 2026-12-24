import { useCallback } from 'react';
import { useDispatch } from 'react-redux';
import { showToast as showToastAction } from '../store/slices/toastSlice';

export function useToast() {
  const dispatch = useDispatch();

  const showToast = useCallback(
    (type, message, title = '') => {
      dispatch(showToastAction(type, message, title));
    },
    [dispatch]
  );

  return { showToast };
}
