import { useDispatch, useSelector } from 'react-redux';
import { removeToast, selectToasts } from '../store/slices/toastSlice';

export default function ToastContainer() {
  const dispatch = useDispatch();
  const toasts = useSelector(selectToasts);

  if (toasts.length === 0) {
    return null;
  }

  return (
    <div id="toast-container" className="toast-top-right" aria-live="polite">
      {toasts.map((toast) => (
        <div
          key={toast.id}
          className={`toast toast-${toast.type}`}
          style={{ display: 'block', cursor: 'pointer', opacity: 0.96 }}
          onClick={() => dispatch(removeToast(toast.id))}
        >
          <button
            type="button"
            className="toast-close-button"
            aria-label="Close"
            onClick={(e) => {
              e.stopPropagation();
              dispatch(removeToast(toast.id));
            }}
          >
            &times;
          </button>
          {toast.title && <div className="toast-title">{toast.title}</div>}
          <div className="toast-message">{toast.message}</div>
        </div>
      ))}
    </div>
  );
}
