import { useState } from 'react';
import { Link, Navigate, useNavigate } from 'react-router-dom';
import LoginLayout from '../components/LoginLayout';
import { LOGIN_ROLES, useAuth } from '../context/AuthContext';
import { useToast } from '../context/ToastContext';
import { extractErrorMessage } from '../services/api';

export default function LoginPage() {
  const { isAuthenticated, login } = useAuth();
  const { showToast } = useToast();
  const navigate = useNavigate();

  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [role, setRole] = useState('');
  const [errors, setErrors] = useState({});
  const [submitting, setSubmitting] = useState(false);

  if (isAuthenticated) {
    return <Navigate to="/" replace />;
  }

  const validate = () => {
    const nextErrors = {};
    if (!email.trim()) nextErrors.email = 'Please enter Email Address';
    if (!password) nextErrors.password = 'Please enter Password';
    if (!role) nextErrors.role = 'Please select Role';
    setErrors(nextErrors);
    return Object.keys(nextErrors).length === 0;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!validate()) return;

    try {
      setSubmitting(true);
      await login({ email: email.trim(), password, role: Number(role) });
      showToast('success', 'Logged in successfully.');
      navigate('/', { replace: true });
    } catch (err) {
      showToast('error', extractErrorMessage(err, 'Invalid email, password, or role.'));
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <LoginLayout>
      <div className="card">
        <div className="card-body login-card-body">
          <p className="login-box-msg">Sign in to start your session</p>

          <form className="form-horizontal" onSubmit={handleSubmit} noValidate>
            <div className="mb-3">
              <div className="input-group">
                <input
                  type="email"
                  className="form-control"
                  id="floatingInput"
                  placeholder="name@example.com"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                />
                <div className="input-group-append">
                  <div className="input-group-text">
                    <span className="fas fa-envelope" />
                  </div>
                </div>
              </div>
              {errors.email && <span className="text-danger small">{errors.email}</span>}
            </div>

            <div className="mb-3">
              <div className="input-group">
                <input
                  type="password"
                  className="form-control"
                  id="floatingPassword"
                  placeholder="Password"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                />
                <div className="input-group-append">
                  <div className="input-group-text">
                    <span className="fas fa-lock" />
                  </div>
                </div>
              </div>
              {errors.password && <span className="text-danger small">{errors.password}</span>}
            </div>

            <div className="form-group mb-3">
              <select
                name="Role"
                className="form-control"
                value={role}
                onChange={(e) => setRole(e.target.value)}
              >
                <option value="">-Select Role--</option>
                <option value={LOGIN_ROLES.Admin}>Admin</option>
                <option value={LOGIN_ROLES.Teacher}>Teacher</option>
                <option value={LOGIN_ROLES.Student}>Student</option>
              </select>
              {errors.role && <span className="text-danger small">{errors.role}</span>}
            </div>

            <div className="row align-items-center">
              <div className="col-5">
                <button type="submit" className="btn btn-primary btn-block" disabled={submitting}>
                  {submitting ? 'Logging in...' : 'Login In'}
                </button>
              </div>
              <div className="col-7 text-right">
                <Link to="/forgot-password">Forgot Password?</Link>
              </div>
            </div>
          </form>
        </div>
      </div>
    </LoginLayout>
  );
}
