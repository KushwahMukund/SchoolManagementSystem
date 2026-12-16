import { useEffect } from 'react';
import { Link } from 'react-router-dom';

export default function LoginLayout({ children }) {
  useEffect(() => {
    document.body.className = 'hold-transition login-page';
  }, []);

  return (
    <div className="login-box">
      <div className="login-logo">
        <Link to="/login">
          <b>School Management System</b>
        </Link>
      </div>
      {children}
    </div>
  );
}
