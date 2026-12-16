import { useEffect, useRef, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import * as signalR from '@microsoft/signalr';
import api from '../services/api';
import { useAuth } from '../context/AuthContext';
import { useToast } from '../context/ToastContext';

export default function Navbar({ onToggleSidebar, onOpenChatbot }) {
  const { token, logout } = useAuth();
  const { showToast } = useToast();
  const navigate = useNavigate();

  const [broadcasts, setBroadcasts] = useState([]);
  const [dropdownOpen, setDropdownOpen] = useState(false);
  const dropdownRef = useRef(null);

  useEffect(() => {
    let mounted = true;

    async function loadActiveBroadcasts() {
      try {
        const { data } = await api.get('/api/BroadCasts/active');
        if (mounted && Array.isArray(data)) {
          setBroadcasts(data);
        }
      } catch {
        // Ignore initial broadcast load failures
      }
    }

    loadActiveBroadcasts();

    return () => {
      mounted = false;
    };
  }, []);

  useEffect(() => {
    if (!token) return undefined;

    const hubBase = import.meta.env.VITE_API_BASE_URL || '';
    const connection = new signalR.HubConnectionBuilder()
      .withUrl(`${hubBase}/broadcastHub`, {
        accessTokenFactory: () => localStorage.getItem('sms_token') || '',
      })
      .withAutomaticReconnect()
      .build();

    connection.on('ReceiveBroadCast', (payload) => {
      if (!payload) return;
      const incoming = {
        broadCastId: payload.broadCastId || Date.now(),
        message: payload.message || '',
        priority: payload.priority ?? 3,
        completeTime: payload.completeTime || 'Just now',
      };
      setBroadcasts((prev) => [incoming, ...prev]);

      const priorityLabel = payload.priorityLabel ? `[${payload.priorityLabel}] ` : '';
      const toastType = payload.priority === 1 ? 'warning' : 'info';
      showToast(toastType, `New Broadcast ${priorityLabel}: ${payload.message || ''}`);
    });

    connection.start().catch(() => {
      // Automatic reconnect or next mount will retry
    });

    return () => {
      connection.stop().catch(() => {});
    };
  }, [token, showToast]);

  useEffect(() => {
    function handleOutsideClick(e) {
      if (dropdownRef.current && !dropdownRef.current.contains(e.target)) {
        setDropdownOpen(false);
      }
    }
    document.addEventListener('mousedown', handleOutsideClick);
    return () => document.removeEventListener('mousedown', handleOutsideClick);
  }, []);

  const handleLogout = (e) => {
    e.preventDefault();
    logout();
    navigate('/login', { replace: true });
  };

  const renderPriorityStar = (priority) => {
    if (priority === 1) {
      return (
        <span className="float-right text-sm text-danger">
          <i className="fas fa-star" />
        </span>
      );
    }
    if (priority === 2) {
      return (
        <span className="float-right text-sm text-warning">
          <i className="fas fa-star" />
        </span>
      );
    }
    return (
      <span className="float-right text-sm text-muted">
        <i className="fas fa-star" />
      </span>
    );
  };

  return (
    <nav className="main-header navbar navbar-expand navbar-white navbar-light">
      {/* Left navbar links */}
      <ul className="navbar-nav">
        <li className="nav-item">
          <a
            className="nav-link"
            href="#toggle-sidebar"
            role="button"
            aria-label="Toggle navigation"
            onClick={(e) => {
              e.preventDefault();
              onToggleSidebar();
            }}
          >
            <i className="fas fa-bars" />
          </a>
        </li>
      </ul>

      {/* Right navbar links */}
      <ul className="navbar-nav ml-auto">
        {/* Messages Dropdown Menu */}
        <li className={`nav-item dropdown ${dropdownOpen ? 'show' : ''}`} ref={dropdownRef}>
          <a
            className="nav-link"
            href="#broadcasts"
            aria-expanded={dropdownOpen}
            onClick={(e) => {
              e.preventDefault();
              setDropdownOpen((prev) => !prev);
            }}
          >
            <i className="far fa-comments" />
            <span id="smsBroadcastBadge" className="badge badge-danger navbar-badge">
              {broadcasts.length}
            </span>
          </a>
          <div className={`dropdown-menu dropdown-menu-lg dropdown-menu-right ${dropdownOpen ? 'show' : ''}`}>
            <div id="smsBroadcastList" style={{ maxHeight: '320px', overflowY: 'auto' }}>
              {broadcasts.length === 0 ? (
                <span className="dropdown-item text-muted text-sm">No active broadcasts</span>
              ) : (
                broadcasts.map((item, idx) => (
                  <div key={item.broadCastId || idx}>
                    <Link
                      to="/broadcasts"
                      className="dropdown-item"
                      onClick={() => setDropdownOpen(false)}
                    >
                      <div className="media">
                        <img
                          src="/dist/img/user1-128x128.jpg"
                          alt="User Avatar"
                          className="img-size-50 mr-3 img-circle"
                        />
                        <div className="media-body">
                          <h3 className="dropdown-item-title">{renderPriorityStar(item.priority)}</h3>
                          <p className="text-sm">{item.message}</p>
                          <p className="text-sm text-muted">
                            <i className="far fa-clock mr-1" />
                            {item.completeTime || 'Just now'} Ago
                          </p>
                        </div>
                      </div>
                    </Link>
                    <div className="dropdown-divider" />
                  </div>
                ))
              )}
            </div>
            <Link
              to="/broadcasts"
              className="dropdown-item dropdown-footer"
              onClick={() => setDropdownOpen(false)}
            >
              See All Messages
            </Link>
          </div>
        </li>

        {/* Chatbot Quick Launcher */}
        <li className="nav-item">
          <a
            href="#help-bot"
            id="smsChatbotNavbarBtn"
            className="nav-link text-primary font-weight-semibold"
            title="Open SMS Help Assistant"
            onClick={(e) => {
              e.preventDefault();
              onOpenChatbot();
            }}
          >
            <i className="fas fa-robot mr-1" />
            <span className="d-none d-sm-inline">Help Bot</span>
          </a>
        </li>

        {/* Logout */}
        <li className="nav-item">
          <a
            href="#logout"
            className="nav-link text-danger font-weight-bold"
            onClick={handleLogout}
          >
            <i className="fas fa-sign-out-alt mr-1" /> Log Out
          </a>
        </li>
      </ul>
    </nav>
  );
}
