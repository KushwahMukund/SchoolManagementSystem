import { useEffect } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { Outlet } from 'react-router-dom';
import {
  closeChatbot,
  closeMobileSidebar,
  openChatbot,
  selectChatbotOpen,
  selectMobileSidebarOpen,
  selectSidebarCollapsed,
  toggleChatbot,
  toggleMobileSidebar,
  toggleSidebarCollapsed,
} from '../store/slices/uiSlice';
import Navbar from './Navbar';
import Sidebar from './Sidebar';
import ChatbotWidget from './ChatbotWidget';

export default function AdminLayout() {
  const dispatch = useDispatch();
  const sidebarCollapsed = useSelector(selectSidebarCollapsed);
  const mobileSidebarOpen = useSelector(selectMobileSidebarOpen);
  const chatbotOpen = useSelector(selectChatbotOpen);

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
      dispatch(toggleMobileSidebar());
    } else {
      dispatch(toggleSidebarCollapsed());
    }
  };

  return (
    <div className="wrapper">
      <Navbar
        onToggleSidebar={handleToggleSidebar}
        onOpenChatbot={() => dispatch(openChatbot())}
      />

      <Sidebar onNavigate={() => dispatch(closeMobileSidebar())} />

      {mobileSidebarOpen && (
        <div
          className="sms-sidebar-overlay"
          onClick={() => dispatch(closeMobileSidebar())}
          aria-hidden="true"
        />
      )}

      <Outlet />

      <ChatbotWidget
        isOpen={chatbotOpen}
        onToggle={() => dispatch(toggleChatbot())}
        onClose={() => dispatch(closeChatbot())}
      />
    </div>
  );
}
