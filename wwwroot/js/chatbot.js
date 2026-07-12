/**
 * CHATBOT WIDGET — ĐiệnMáy Pro
 * Gemini AI powered customer support
 */

(function () {
    'use strict';

    // ── State ────────────────────────────────────────────────────────
    let isOpen = false;
    let isWaiting = false;
    let conversationHistory = []; // { role: 'user'|'model', content: string }
    let antiForgeryToken = '';

    // ── Suggestions ──────────────────────────────────────────────────
    const SUGGESTIONS = [
        '🛒 Tôi cần mua tivi',
        '❄️ Tủ lạnh rẻ nhất?',
        '💻 Laptop tầm 15 triệu',
        '🚚 Chính sách giao hàng',
        '🔧 Bảo hành bao lâu?',
    ];

    // ── Init ─────────────────────────────────────────────────────────
    document.addEventListener('DOMContentLoaded', function () {
        antiForgeryToken = window.__chatbotCsrfToken
            || document.querySelector('#chatbot-csrf-token')?.value
            || document.querySelector('input[name="__RequestVerificationToken"]')?.value
            || document.querySelector('meta[name="request-verification-token"]')?.content
            || '';

        initWidget();
    });

    function initWidget() {
        const toggle = document.getElementById('chatbot-toggle');
        const window_ = document.getElementById('chatbot-window');
        const closeBtn = document.getElementById('chatbot-close-btn');
        const sendBtn = document.getElementById('chatbot-send-btn');
        const input = document.getElementById('chatbot-input');
        const suggestionsEl = document.getElementById('chatbot-suggestions');

        if (!toggle) return;

        // Render suggestion chips
        if (suggestionsEl) {
            SUGGESTIONS.forEach(text => {
                const chip = document.createElement('button');
                chip.className = 'suggestion-chip';
                chip.textContent = text;
                chip.addEventListener('click', () => {
                    sendMessage(text);
                    clearSuggestions();
                });
                suggestionsEl.appendChild(chip);
            });
        }

        // Toggle open/close
        toggle.addEventListener('click', function () {
            isOpen ? closeChat() : openChat();
        });

        // Close button
        if (closeBtn) {
            closeBtn.addEventListener('click', closeChat);
        }

        // Send button
        if (sendBtn) {
            sendBtn.addEventListener('click', handleSend);
        }

        // Input keydown (Enter gửi, Shift+Enter xuống dòng)
        if (input) {
            input.addEventListener('keydown', function (e) {
                if (e.key === 'Enter' && !e.shiftKey) {
                    e.preventDefault();
                    handleSend();
                }
            });
            // Auto resize textarea
            input.addEventListener('input', function () {
                this.style.height = 'auto';
                this.style.height = Math.min(this.scrollHeight, 100) + 'px';
            });
        }
    }

    // ── Open / Close ─────────────────────────────────────────────────
    function openChat() {
        const window_ = document.getElementById('chatbot-window');
        const toggle = document.getElementById('chatbot-toggle');
        const badge = document.getElementById('chatbot-badge');

        isOpen = true;
        window_?.classList.add('visible');
        toggle?.classList.add('open');
        toggle.textContent = '✕';
        if (badge) badge.style.display = 'none';

        // Show welcome message nếu chưa có tin nhắn
        const messages = document.getElementById('chatbot-messages');
        if (messages && messages.children.length === 0) {
            showWelcome();
        }

        // Focus vào input
        setTimeout(() => document.getElementById('chatbot-input')?.focus(), 300);
    }

    function closeChat() {
        const window_ = document.getElementById('chatbot-window');
        const toggle = document.getElementById('chatbot-toggle');

        isOpen = false;
        window_?.classList.remove('visible');
        toggle?.classList.remove('open');
        toggle.innerHTML = '💬 <span id="chatbot-badge" style="display:none"></span>';
    }

    // ── Welcome Message ───────────────────────────────────────────────
    function showWelcome() {
        const messagesEl = document.getElementById('chatbot-messages');
        if (!messagesEl) return;

        const welcomeDiv = document.createElement('div');
        welcomeDiv.className = 'welcome-banner';
        welcomeDiv.innerHTML = `
            <span class="welcome-emoji">🤖</span>
            <div class="welcome-title">Xin chào! Tôi là AI tư vấn của ĐiệnMáy Pro</div>
            <div class="welcome-sub">Hỏi tôi về sản phẩm, giá cả hoặc chính sách cửa hàng nhé!</div>
        `;
        messagesEl.appendChild(welcomeDiv);

        // Bot greeting
        setTimeout(() => {
            appendMessage('bot', '👋 Chào bạn! Bạn cần tư vấn gì hôm nay? Tôi có thể giúp bạn tìm kiếm sản phẩm điện máy phù hợp, so sánh giá và hướng dẫn đặt hàng! 😊');
        }, 400);
    }

    // ── Handle Send ───────────────────────────────────────────────────
    function handleSend() {
        const input = document.getElementById('chatbot-input');
        if (!input) return;

        const msg = input.value.trim();
        if (!msg || isWaiting) return;

        input.value = '';
        input.style.height = 'auto';
        clearSuggestions();
        sendMessage(msg);
    }

    async function sendMessage(message) {
        if (isWaiting) return;

        // Hiện tin nhắn user
        appendMessage('user', message);

        // Thêm vào history
        conversationHistory.push({ role: 'user', content: message });

        // Hiện typing indicator
        isWaiting = true;
        const sendBtn = document.getElementById('chatbot-send-btn');
        if (sendBtn) sendBtn.disabled = true;

        const typingId = showTyping();

        try {
            const response = await fetch('/Chatbot/SendMessage', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': antiForgeryToken
                },
                body: JSON.stringify({
                    message: message,
                    history: conversationHistory.slice(-10) // Gửi 10 tin nhắn gần nhất
                })
            });

            removeTyping(typingId);

            if (!response.ok) {
                throw new Error('Network error');
            }

            const data = await response.json();

            if (data.success) {
                appendMessage('bot', data.message);
                // Thêm bot response vào history
                conversationHistory.push({ role: 'model', content: data.message });
            } else {
                appendMessage('bot', '⚠️ ' + (data.message || 'Đã xảy ra lỗi. Vui lòng thử lại.'));
            }
        } catch (err) {
            removeTyping(typingId);
            appendMessage('bot', '⚠️ Không thể kết nối. Vui lòng kiểm tra kết nối mạng và thử lại.');
        } finally {
            isWaiting = false;
            if (sendBtn) sendBtn.disabled = false;
            document.getElementById('chatbot-input')?.focus();
        }
    }

    // ── UI Helpers ────────────────────────────────────────────────────
    function appendMessage(role, text) {
        const messagesEl = document.getElementById('chatbot-messages');
        if (!messagesEl) return;

        const msgEl = document.createElement('div');
        msgEl.className = `chat-msg ${role}`;

        const avatarEl = document.createElement('div');
        avatarEl.className = 'msg-avatar';
        avatarEl.textContent = role === 'bot' ? '🤖' : '👤';

        const bubbleEl = document.createElement('div');
        bubbleEl.className = 'msg-bubble';
        // Render markdown-like formatting
        bubbleEl.innerHTML = formatMessage(text);

        msgEl.appendChild(avatarEl);
        msgEl.appendChild(bubbleEl);
        messagesEl.appendChild(msgEl);

        // Auto scroll xuống cuối
        scrollToBottom();
    }

    function showTyping() {
        const messagesEl = document.getElementById('chatbot-messages');
        if (!messagesEl) return null;

        const id = 'typing-' + Date.now();
        const msgEl = document.createElement('div');
        msgEl.className = 'chat-msg bot';
        msgEl.id = id;

        const avatarEl = document.createElement('div');
        avatarEl.className = 'msg-avatar';
        avatarEl.textContent = '🤖';

        const typingEl = document.createElement('div');
        typingEl.className = 'typing-indicator';
        typingEl.innerHTML = `
            <div class="typing-dot"></div>
            <div class="typing-dot"></div>
            <div class="typing-dot"></div>
        `;

        msgEl.appendChild(avatarEl);
        msgEl.appendChild(typingEl);
        messagesEl.appendChild(msgEl);
        scrollToBottom();

        return id;
    }

    function removeTyping(id) {
        if (id) {
            document.getElementById(id)?.remove();
        }
    }

    function scrollToBottom() {
        const messagesEl = document.getElementById('chatbot-messages');
        if (messagesEl) {
            messagesEl.scrollTop = messagesEl.scrollHeight;
        }
    }

    function clearSuggestions() {
        const suggestionsEl = document.getElementById('chatbot-suggestions');
        if (suggestionsEl) {
            suggestionsEl.style.display = 'none';
        }
    }

    // Simple markdown-like formatting
    function formatMessage(text) {
        if (!text) return '';
        return text
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/\*\*(.*?)\*\*/g, '<strong>$1</strong>')
            .replace(/\*(.*?)\*/g, '<em>$1</em>')
            .replace(/`(.*?)`/g, '<code style="background:rgba(102,126,234,0.2);padding:1px 5px;border-radius:4px;font-size:12px">$1</code>')
            .replace(/\n/g, '<br>');
    }

})();
