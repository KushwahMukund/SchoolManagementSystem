import { createContext, useCallback, useContext, useState } from 'react';

const ToastContext = createContext(null);

export function ToastProvider({ children }) {
  const [toasts, setToasts] = useState([]);

  const removeToast = useCallback((id) => {
    setToasts((prev) => prev.filter((t) => t.id !== id));
  }, []);

  const showToast = useCallback(
    (type, message, title = '') => {
      const id = `${Date.now()}_${Math.random().toString(36).slice(2, 8)}`;
      const normalizedType = ['success', 'error', 'warning', 'info'].includes(type) ? type : 'info';
      setToasts((prev) => [...prev, { id, type: normalizedType, message, title }]);
      window.setTimeout(() => {
        removeToast(id);
      }, 4500);
    },
    [removeToast]
  );

  return (
    <ToastContext.Provider value={{ showToast }}>
      {children}
      {toasts.length > 0 && (
        <div id="toast-container" className="toast-top-right" aria-live="polite">
          {toasts.map((toast) => (
            <div
              key={toast.id}
              className={`toast toast-${toast.type}`}
              style={{ display: 'block', cursor: 'pointer', opacity: 0.96 }}
              onClick={() => removeToast(toast.id)}
            >
              <button
                type="button"
                className="toast-close-button"
                aria-label="Close"
                onClick={(e) => {
                  e.stopPropagation();
                  removeToast(toast.id);
                }}
              >
                &times;
              </button>
              {toast.title && <div className="toast-title">{toast.title}</div>}
              <div className="toast-message">{toast.message}</div>
            </div>
          ))}
        </div>
      )}
    </ToastContext.Provider>
  );
}

export function useToast() {
  const ctx = useContext(ToastContext);
  if (!ctx) {
    throw new Error('useToast must be used within a ToastProvider');
  }
  return ctx;
}
