import { useEffect, useState } from 'react';
import { Outlet } from 'react-router-dom';
import Navbar from './Navbar';
import Sidebar from './Sidebar';
import ChatbotWidget from './ChatbotWidget';

export default function AdminLayout() {
  const [sidebarCollapsed, setSidebarCollapsed] = useState(false);
  const [mobileSidebarOpen, setMobileSidebarOpen] = useState(false);
  const [chatbotOpen, setChatbotOpen] = useState(false);

  useEffect(() => {
    document.body.className = [
      'hold-transition',
      'sidebar-mini',
      'layout-fixed',
      sidebarCollapsed ? 'sidebar-collapse' : '',
      mobileSidebarOpen ? 'sidebar-open' : '',
    ]
      .filter(Boolean)
      .join(' ');
  }, [sidebarCollapsed, mobileSidebarOpen]);

  const handleToggleSidebar = () => {
    if (window.innerWidth < 992) {
      setMobileSidebarOpen((prev) => !prev);
    } else {
      setSidebarCollapsed((prev) => !prev);
    }
  };

  return (
    <div className="wrapper">
      <Navbar
        onToggleSidebar={handleToggleSidebar}
        onOpenChatbot={() => setChatbotOpen(true)}
      />

      <Sidebar onNavigate={() => setMobileSidebarOpen(false)} />

      {mobileSidebarOpen && (
        <div
          className="sms-sidebar-overlay"
          onClick={() => setMobileSidebarOpen(false)}
          aria-hidden="true"
        />
      )}

      <Outlet />

      <ChatbotWidget
        isOpen={chatbotOpen}
        onToggle={() => setChatbotOpen((prev) => !prev)}
        onClose={() => setChatbotOpen(false)}
      />
    </div>
  );
}
