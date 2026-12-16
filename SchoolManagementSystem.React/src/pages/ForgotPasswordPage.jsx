import { useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import LoginLayout from '../components/LoginLayout';
import api, { extractErrorMessage } from '../services/api';
import { useToast } from '../context/ToastContext';

export default function ForgotPasswordPage() {
  const navigate = useNavigate();
  const { showToast } = useToast();

  const [step, setStep] = useState(1); // 1: VerifyEmail, 2: VerifyOtp, 3: ResetPassword
  const [email, setEmail] = useState('');
  const [otp, setOtp] = useState('');
  const [challengeToken, setChallengeToken] = useState('');
  const [resetToken, setResetToken] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [remainingSeconds, setRemainingSeconds] = useState(0);
  const [submitting, setSubmitting] = useState(false);
  const [errorMsg, setErrorMsg] = useState('');

  useEffect(() => {
    if (step !== 2 || remainingSeconds <= 0) return undefined;
    const timer = window.setInterval(() => {
      setRemainingSeconds((prev) => Math.max(0, prev - 1));
    }, 1000);
    return () => window.clearInterval(timer);
  }, [step, remainingSeconds]);

  const formatCountdown = (sec) => {
    const mins = Math.floor(sec / 60);
    const rem = sec % 60;
    return `${String(mins).padStart(2, '0')}:${String(rem).padStart(2, '0')}`;
  };

  const handleSendOtp = async (e) => {
    e?.preventDefault();
    setErrorMsg('');
    if (!email.trim()) {
      setErrorMsg('Please enter your email address.');
      return;
    }

    try {
      setSubmitting(true);
      const { data } = await api.post('/api/Auth/forgot-password/send-otp', {
        email: email.trim(),
      });
      setChallengeToken(data.challengeToken);
      setRemainingSeconds(data.expiresInSeconds || 300);
      setStep(2);
      showToast('success', data.message || 'OTP sent to your email.');
    } catch (err) {
      const msg = extractErrorMessage(err, 'Failed to send OTP.');
      setErrorMsg(msg);
      showToast('error', msg);
    } finally {
      setSubmitting(false);
    }
  };

  const handleVerifyOtp = async (e) => {
    e.preventDefault();
    setErrorMsg('');
    if (!otp.trim() || otp.trim().length !== 6) {
      setErrorMsg('Please enter the 6-digit OTP.');
      return;
    }

    try {
      setSubmitting(true);
      const { data } = await api.post('/api/Auth/forgot-password/verify-otp', {
        email: email.trim(),
        otp: otp.trim(),
        challengeToken,
      });
      setResetToken(data.resetToken);
      setStep(3);
      showToast('success', data.message || 'OTP verified.');
    } catch (err) {
      const msg = extractErrorMessage(err, 'Invalid or expired OTP.');
      setErrorMsg(msg);
      showToast('error', msg);
    } finally {
      setSubmitting(false);
    }
  };

  const handleResetPassword = async (e) => {
    e.preventDefault();
    setErrorMsg('');
    if (newPassword.length < 6) {
      setErrorMsg('Password must be at least 6 characters.');
      return;
    }
    if (newPassword !== confirmPassword) {
      setErrorMsg('Passwords do not match.');
      return;
    }

    try {
      setSubmitting(true);
      const { data } = await api.post('/api/Auth/forgot-password/reset-password', {
        email: email.trim(),
        newPassword,
        confirmPassword,
        resetToken,
      });
      showToast('success', data.message || 'Password reset successfully.');
      navigate('/login', { replace: true });
    } catch (err) {
      const msg = extractErrorMessage(err, 'Failed to reset password.');
      setErrorMsg(msg);
      showToast('error', msg);
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <LoginLayout>
      <div className="card">
        <div className="card-body login-card-body">
          {step === 1 && (
            <p className="login-box-msg">Enter your registered email address to receive an OTP.</p>
          )}
          {step === 2 && (
            <p className="login-box-msg">
              Enter the 6-digit OTP sent to <strong>{email}</strong>.
            </p>
          )}
          {step === 3 && (
            <p className="login-box-msg">
              OTP verified for <strong>{email}</strong>. Enter your new password below.
            </p>
          )}

          {errorMsg && <div className="alert alert-danger py-2 small">{errorMsg}</div>}

          {step === 1 && (
            <form onSubmit={handleSendOtp}>
              <div className="mb-3">
                <div className="input-group">
                  <input
                    type="email"
                    className="form-control"
                    placeholder="name@example.com"
                    value={email}
                    onChange={(e) => setEmail(e.target.value)}
                    autoFocus
                  />
                  <div className="input-group-append">
                    <div className="input-group-text">
                      <span className="fas fa-envelope" />
                    </div>
                  </div>
                </div>
              </div>
              <button type="submit" className="btn btn-primary btn-block" disabled={submitting}>
                {submitting ? 'Sending...' : 'Verify Email & Send OTP'}
              </button>
            </form>
          )}

          {step === 2 && (
            <>
              <div className="text-center mb-3">
                <span
                  className={`badge ${remainingSeconds > 0 ? 'badge-info' : 'badge-danger'} px-3 py-2`}
                  style={{ fontSize: '0.9rem' }}
                >
                  <i className="far fa-clock mr-1" />
                  {remainingSeconds > 0 ? (
                    <span>
                      OTP valid for: <strong>{formatCountdown(remainingSeconds)}</strong>
                    </span>
                  ) : (
                    <span>OTP expired. Please resend OTP.</span>
                  )}
                </span>
              </div>

              <form onSubmit={handleVerifyOtp}>
                <div className="mb-3">
                  <div className="input-group">
                    <input
                      type="text"
                      className="form-control"
                      placeholder="Enter 6-digit OTP"
                      maxLength={6}
                      inputMode="numeric"
                      value={otp}
                      onChange={(e) => setOtp(e.target.value)}
                      autoFocus
                    />
                    <div className="input-group-append">
                      <div className="input-group-text">
                        <span className="fas fa-key" />
                      </div>
                    </div>
                  </div>
                </div>
                <button type="submit" className="btn btn-primary btn-block mb-2" disabled={submitting}>
                  {submitting ? 'Verifying...' : 'Verify OTP'}
                </button>
              </form>

              {remainingSeconds === 0 && (
                <button
                  type="button"
                  className="btn btn-outline-secondary btn-sm btn-block mt-2"
                  onClick={handleSendOtp}
                  disabled={submitting}
                >
                  Resend OTP
                </button>
              )}

              <p className="mt-2 mb-0 text-center">
                <button
                  type="button"
                  className="btn btn-link btn-sm p-0"
                  onClick={() => {
                    setStep(1);
                    setOtp('');
                    setErrorMsg('');
                  }}
                >
                  Use a different email
                </button>
              </p>
            </>
          )}

          {step === 3 && (
            <form onSubmit={handleResetPassword}>
              <div className="mb-3">
                <div className="input-group">
                  <input
                    type="password"
                    className="form-control"
                    placeholder="New Password"
                    value={newPassword}
                    onChange={(e) => setNewPassword(e.target.value)}
                    autoFocus
                  />
                  <div className="input-group-append">
                    <div className="input-group-text">
                      <span className="fas fa-lock" />
                    </div>
                  </div>
                </div>
              </div>
              <div className="mb-3">
                <div className="input-group">
                  <input
                    type="password"
                    className="form-control"
                    placeholder="Confirm Password"
                    value={confirmPassword}
                    onChange={(e) => setConfirmPassword(e.target.value)}
                  />
                  <div className="input-group-append">
                    <div className="input-group-text">
                      <span className="fas fa-lock" />
                    </div>
                  </div>
                </div>
              </div>
              <button type="submit" className="btn btn-primary btn-block" disabled={submitting}>
                {submitting ? 'Resetting...' : 'Reset Password'}
              </button>
            </form>
          )}

          <p className="mt-3 mb-0 text-center">
            <Link to="/login" className="small">
              Back to Login
            </Link>
          </p>
        </div>
      </div>
    </LoginLayout>
  );
}
