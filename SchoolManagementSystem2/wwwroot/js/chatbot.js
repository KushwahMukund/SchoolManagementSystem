(function () {
    'use strict';

    var container = document.getElementById('smsChatbotContainer');
    if (!container) {
        return;
    }

    var launcher = document.getElementById('smsChatbotLauncher');
    var navbarBtn = document.getElementById('smsChatbotNavbarBtn');
    var windowEl = document.getElementById('smsChatbotWindow');
    var closeBtn = document.getElementById('smsChatbotCloseBtn');
    var clearBtn = document.getElementById('smsChatbotClearBtn');
    var messagesEl = document.getElementById('smsChatbotMessages');
    var formEl = document.getElementById('smsChatbotForm');
    var inputEl = document.getElementById('smsChatbotInput');
    var sendBtn = document.getElementById('smsChatbotSendBtn');

    var userKey = container.getAttribute('data-user-key') || 'default';
    var storageKey = 'sms_chatbot_history_' + userKey;
    var isSending = false;
    var suggestionsLoaded = false;

    function getAntiForgeryToken() {
        var tokenInput = container.querySelector('input[name="__RequestVerificationToken"]');
        return tokenInput ? tokenInput.value : '';
    }

    function isSafeInternalUrl(url) {
        return typeof url === 'string' && url.length > 0 && url.charAt(0) === '/' && url.charAt(1) !== '/';
    }

    function saveHistory(items) {
        try {
            sessionStorage.setItem(storageKey, JSON.stringify(items.slice(-30)));
        } catch (e) {
            // Ignore storage quota errors
        }
    }

    function loadHistory() {
        try {
            var raw = sessionStorage.getItem(storageKey);
            if (!raw) {
                return [];
            }
            var parsed = JSON.parse(raw);
            return Array.isArray(parsed) ? parsed : [];
        } catch (e) {
            return [];
        }
    }

    function scrollToBottom() {
        messagesEl.scrollTop = messagesEl.scrollHeight;
    }

    function renderMessage(entry, persist) {
        var wrapper = document.createElement('div');
        wrapper.className = 'sms-chatbot-msg ' + (entry.sender === 'user' ? 'sms-chatbot-msg--user' : 'sms-chatbot-msg--bot');

        var bubble = document.createElement('div');
        bubble.className = 'sms-chatbot-bubble';

        if (entry.sender === 'bot' && entry.category && entry.category !== 'General') {
            var badge = document.createElement('div');
            badge.className = 'sms-chatbot-category';
            badge.textContent = entry.category;
            bubble.appendChild(badge);
        }

        var textEl = document.createElement('div');
        textEl.textContent = entry.text || '';
        bubble.appendChild(textEl);

        if (entry.sender === 'bot' && Array.isArray(entry.actions) && entry.actions.length > 0) {
            var actionsWrap = document.createElement('div');
            actionsWrap.className = 'sms-chatbot-actions';

            entry.actions.forEach(function (action) {
                if (!action || !isSafeInternalUrl(action.url)) {
                    return;
                }
                var link = document.createElement('a');
                link.className = 'sms-chatbot-action-btn';
                link.href = action.url;

                var icon = document.createElement('i');
                icon.className = action.iconClass || 'fas fa-arrow-right';
                link.appendChild(icon);

                var labelSpan = document.createElement('span');
                labelSpan.textContent = action.label || 'Open';
                link.appendChild(labelSpan);

                actionsWrap.appendChild(link);
            });

            if (actionsWrap.childNodes.length > 0) {
                bubble.appendChild(actionsWrap);
            }
        }

        wrapper.appendChild(bubble);

        if (entry.sender === 'bot' && Array.isArray(entry.suggestions) && entry.suggestions.length > 0) {
            var suggWrap = document.createElement('div');
            suggWrap.className = 'sms-chatbot-suggestions';

            entry.suggestions.forEach(function (question) {
                if (!question) {
                    return;
                }
                var chip = document.createElement('button');
                chip.type = 'button';
                chip.className = 'sms-chatbot-chip';
                chip.textContent = question;
                chip.addEventListener('click', function () {
                    sendQuery(question);
                });
                suggWrap.appendChild(chip);
            });

            if (suggWrap.childNodes.length > 0) {
                wrapper.appendChild(suggWrap);
            }
        }

        messagesEl.appendChild(wrapper);
        scrollToBottom();

        if (persist) {
            var history = loadHistory();
            history.push(entry);
            saveHistory(history);
        }
    }

    function showTyping() {
        var wrapper = document.createElement('div');
        wrapper.id = 'smsChatbotTypingIndicator';
        wrapper.className = 'sms-chatbot-msg sms-chatbot-msg--bot';

        var typing = document.createElement('div');
        typing.className = 'sms-chatbot-typing';
        typing.innerHTML = '<span></span><span></span><span></span>';

        wrapper.appendChild(typing);
        messagesEl.appendChild(wrapper);
        scrollToBottom();
    }

    function hideTyping() {
        var existing = document.getElementById('smsChatbotTypingIndicator');
        if (existing && existing.parentNode) {
            existing.parentNode.removeChild(existing);
        }
    }

    function renderWelcome(suggestions) {
        messagesEl.innerHTML = '';
        var welcomeEntry = {
            sender: 'bot',
            category: 'Welcome',
            text: 'Hi! Ask me how to use any feature, troubleshoot an issue, or search live records (e.g., "find student Aarav", "today\'s attendance", "show open issues").',
            actions: [],
            suggestions: Array.isArray(suggestions) && suggestions.length > 0
                ? suggestions
                : [
                    "Today's attendance summary",
                    'How do I mark student attendance?',
                    'Show open issues',
                    'Upcoming exams'
                ]
        };
        renderMessage(welcomeEntry, false);
    }

    function loadStarterSuggestions() {
        if (suggestionsLoaded) {
            return;
        }
        suggestionsLoaded = true;

        var url = '/ChatBot/Suggestions?currentPage=' + encodeURIComponent(window.location.pathname || '/');
        fetch(url, {
            method: 'GET',
            credentials: 'same-origin'
        })
            .then(function (res) {
                if (!res.ok) {
                    throw new Error('Failed to load suggestions');
                }
                return res.json();
            })
            .then(function (data) {
                if (loadHistory().length === 0) {
                    renderWelcome(data && data.suggestions);
                }
            })
            .catch(function () {
                if (loadHistory().length === 0) {
                    renderWelcome([]);
                }
            });
    }

    function initializeMessages() {
        var history = loadHistory();
        if (history.length > 0) {
            messagesEl.innerHTML = '';
            history.forEach(function (item) {
                renderMessage(item, false);
            });
            suggestionsLoaded = true;
        } else {
            renderWelcome([]);
            loadStarterSuggestions();
        }
    }

    function openChat() {
        windowEl.classList.add('is-open');
        launcher.setAttribute('aria-expanded', 'true');
        if (messagesEl.childNodes.length === 0) {
            initializeMessages();
        } else {
            scrollToBottom();
        }
        setTimeout(function () {
            inputEl.focus();
        }, 60);
    }

    function closeChat() {
        windowEl.classList.remove('is-open');
        launcher.setAttribute('aria-expanded', 'false');
    }

    function toggleChat() {
        if (windowEl.classList.contains('is-open')) {
            closeChat();
        } else {
            openChat();
        }
    }

    function clearChat() {
        try {
            sessionStorage.removeItem(storageKey);
        } catch (e) {
            // Ignore
        }
        suggestionsLoaded = false;
        renderWelcome([]);
        loadStarterSuggestions();
    }

    function sendQuery(text) {
        var trimmed = (text || '').trim();
        if (!trimmed || isSending) {
            return;
        }

        isSending = true;
        sendBtn.disabled = true;
        inputEl.value = '';

        renderMessage({
            sender: 'user',
            text: trimmed
        }, true);

        showTyping();

        fetch('/ChatBot/Ask', {
            method: 'POST',
            credentials: 'same-origin',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': getAntiForgeryToken()
            },
            body: JSON.stringify({
                message: trimmed,
                currentPage: window.location.pathname || '/'
            })
        })
            .then(function (res) {
                if (!res.ok) {
                    throw new Error('Request failed with status ' + res.status);
                }
                return res.json();
            })
            .then(function (data) {
                hideTyping();
                renderMessage({
                    sender: 'bot',
                    category: (data && data.category) || 'General',
                    text: (data && data.reply) || 'I could not process that request right now.',
                    actions: (data && data.actions) || [],
                    suggestions: (data && data.suggestedQuestions) || []
                }, true);
            })
            .catch(function () {
                hideTyping();
                renderMessage({
                    sender: 'bot',
                    category: 'Error',
                    text: 'Unable to reach the assistant right now. Please refresh the page or visit the Dashboard.',
                    actions: [{ label: 'Open Dashboard', url: '/Home/Index', iconClass: 'fas fa-tachometer-alt' }],
                    suggestions: []
                }, false);
            })
            .finally(function () {
                isSending = false;
                sendBtn.disabled = false;
                inputEl.focus();
            });
    }

    launcher.addEventListener('click', toggleChat);
    if (navbarBtn) {
        navbarBtn.addEventListener('click', function (e) {
            e.preventDefault();
            openChat();
        });
    }
    closeBtn.addEventListener('click', closeChat);
    clearBtn.addEventListener('click', clearChat);

    formEl.addEventListener('submit', function (e) {
        e.preventDefault();
        sendQuery(inputEl.value);
    });

    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape' && windowEl.classList.contains('is-open')) {
            closeChat();
        }
    });
})();
