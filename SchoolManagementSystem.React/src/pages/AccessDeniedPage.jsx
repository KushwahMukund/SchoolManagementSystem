import { Link } from 'react-router-dom';

export default function AccessDeniedPage() {
  return (
    <div className="content-wrapper pt-4 px-4">
      <div className="container-fluid">
        <div className="card card-danger">
          <div className="card-header">
            <h3 className="card-title">
              <i className="fas fa-shield-alt mr-2" />
              Access Denied
            </h3>
          </div>
          <div className="card-body">
            <h4>403 - Forbidden</h4>
            <p>You do not have the necessary permissions or role to access this requested resource.</p>
            <Link to="/" className="btn btn-primary mt-2">
              <i className="fas fa-arrow-left mr-1" /> Return to Dashboard
            </Link>
          </div>
        </div>
      </div>
    </div>
  );
}
