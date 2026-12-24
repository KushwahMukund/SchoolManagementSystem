import { useCallback, useEffect, useRef, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { Link, useLocation } from 'react-router-dom';
import { useAuth } from '../hooks/useAuth';
import {
  clearChatSession,
  initChatSession,
  loadChatbotWelcome,
  sendChatbotQuery,
} from '../store/slices/chatbotSlice';
import { mapMvcUrlToReactRoute } from '../utils/urlMapper';

const EMPTY_MESSAGES = [];

export default function ChatbotWidget({ isOpen, onToggle, onClose }) {
  const dispatch = useDispatch();
  const { user, role } = useAuth();
  const location = useLocation();

  const userKey = `${role || 'User'}_${user?.name || 'user'}`;
  const messages = useSelector((state) => state.chatbot.messagesByUser[userKey] ?? EMPTY_MESSAGES);
  const suggestionsLoaded = useSelector(
    (state) => Boolean(state.chatbot.suggestionsLoadedByUser[userKey])
  );
  const isSending = useSelector((state) => state.chatbot.isSending);

  const [inputValue, setInputValue] = useState('');

  const messagesEndRef = useRef(null);
  const inputRef = useRef(null);

  useEffect(() => {
    dispatch(initChatSession(userKey));
  }, [dispatch, userKey]);

  useEffect(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  }, [messages]);

  const loadWelcome = useCallback(() => {
    if (suggestionsLoaded) return;
    dispatch(
      loadChatbotWelcome({
        userKey,
        currentPage: location.pathname,
        fallbackName: user?.name,
      })
    );
  }, [dispatch, suggestionsLoaded, userKey, location.pathname, user?.name]);

  useEffect(() => {
    if (isOpen) {
      if (messages.length === 0) {
        loadWelcome();
      }
      window.setTimeout(() => {
        inputRef.current?.focus();
      }, 150);
    }
  }, [isOpen, messages.length, loadWelcome]);

  const sendQuery = (queryText) => {
    const trimmed = queryText.trim();
    if (!trimmed || isSending) return;

    setInputValue('');
    dispatch(
      sendChatbotQuery({
        userKey,
        message: trimmed,
        currentPage: location.pathname,
      })
    );
  };

  const handleClear = () => {
    dispatch(clearChatSession(userKey));
    window.setTimeout(() => {
      dispatch(
        loadChatbotWelcome({
          userKey,
          currentPage: location.pathname,
          fallbackName: user?.name,
        })
      );
    }, 50);
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    sendQuery(inputValue);
  };

  return (
    <div id="smsChatbotContainer" data-user-key={userKey}>
      <button
        type="button"
        id="smsChatbotLauncher"
        className="sms-chatbot-launcher"
        aria-label="Open SMS Help Assistant"
        aria-expanded={isOpen}
        aria-controls="smsChatbotWindow"
        title="Need help? Ask SMS Assistant"
        onClick={onToggle}
      >
        <i className="fas fa-robot" />
        <span className="sms-chatbot-launcher-text">Help Assistant</span>
      </button>

      <section
        id="smsChatbotWindow"
        className={`sms-chatbot-window ${isOpen ? 'is-open' : ''}`}
        role="dialog"
        aria-label="SMS Help Assistant"
        aria-modal="false"
      >
        <header className="sms-chatbot-header">
          <div className="sms-chatbot-header-info">
            <div className="sms-chatbot-avatar">
              <i className="fas fa-robot" />
            </div>
            <div>
              <h2 className="sms-chatbot-title">SMS Help Assistant</h2>
              <p className="sms-chatbot-subtitle">Instant solutions &amp; quick search</p>
            </div>
          </div>
          <div className="sms-chatbot-header-actions">
            <button
              type="button"
              id="smsChatbotClearBtn"
              className="sms-chatbot-icon-btn"
              title="Clear conversation"
              aria-label="Clear conversation"
              onClick={handleClear}
            >
              <i className="fas fa-redo-alt" />
            </button>
            <button
              type="button"
              id="smsChatbotCloseBtn"
              className="sms-chatbot-icon-btn"
              title="Close assistant"
              aria-label="Close assistant"
              onClick={onClose}
            >
              <i className="fas fa-times" />
            </button>
          </div>
        </header>

        <div id="smsChatbotMessages" className="sms-chatbot-messages" aria-live="polite">
          {messages.map((entry, idx) => (
            <div
              key={idx}
              className={`sms-chatbot-msg ${entry.sender === 'user' ? 'sms-chatbot-msg--user' : 'sms-chatbot-msg--bot'}`}
            >
              <div className="sms-chatbot-bubble">
                {entry.sender === 'bot' && entry.category && entry.category !== 'General' && (
                  <div className="sms-chatbot-category">{entry.category}</div>
                )}
                <div>{entry.text}</div>

                {entry.sender === 'bot' && Array.isArray(entry.actions) && entry.actions.length > 0 && (
                  <div className="sms-chatbot-actions">
                    {entry.actions.map((action, aIdx) => (
                      <Link
                        key={aIdx}
                        to={mapMvcUrlToReactRoute(action.url)}
                        className="sms-chatbot-action-btn"
                        onClick={onClose}
                      >
                        <i className={action.iconClass || 'fas fa-arrow-right'} />
                        <span>{action.label || 'Open'}</span>
                      </Link>
                    ))}
                  </div>
                )}
              </div>

              {entry.sender === 'bot' && Array.isArray(entry.suggestions) && entry.suggestions.length > 0 && (
                <div className="sms-chatbot-suggestions">
                  {entry.suggestions.map((question, qIdx) => (
                    <button
                      key={qIdx}
                      type="button"
                      className="sms-chatbot-chip"
                      onClick={() => sendQuery(question)}
                    >
                      {question}
                    </button>
                  ))}
                </div>
              )}
            </div>
          ))}

          {isSending && (
            <div className="sms-chatbot-msg sms-chatbot-msg--bot">
              <div className="sms-chatbot-typing">
                <span />
                <span />
                <span />
              </div>
            </div>
          )}
          <div ref={messagesEndRef} />
        </div>

        <form id="smsChatbotForm" className="sms-chatbot-form" autoComplete="off" onSubmit={handleSubmit}>
          <input
            ref={inputRef}
            type="text"
            id="smsChatbotInput"
            className="sms-chatbot-input"
            maxLength={500}
            placeholder="Ask a question or search records..."
            aria-label="Ask the assistant a question"
            value={inputValue}
            onChange={(e) => setInputValue(e.target.value)}
          />
          <button
            type="submit"
            id="smsChatbotSendBtn"
            className="sms-chatbot-send-btn"
            title="Send message"
            aria-label="Send message"
            disabled={isSending}
          >
            <i className="fas fa-paper-plane" />
          </button>
        </form>
      </section>
    </div>
  );
}
