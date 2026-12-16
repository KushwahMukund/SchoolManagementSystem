import { Navigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function ProtectedRoute({ children, adminOnly = false, screenId = null }) {
  const { isAuthenticated, isAdmin, getScreenPermission } = useAuth();

  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }

  if (adminOnly && !isAdmin) {
    return <Navigate to="/access-denied" replace />;
  }

  if (screenId != null && !getScreenPermission(screenId).hasAccess) {
    return <Navigate to="/access-denied" replace />;
  }

  return children;
}
