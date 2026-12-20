const ConversationsPage = (() => {

    function initialize() {
        const form = document.getElementById('sendMessageForm');

        if (!form) return;

        const input = document.getElementById('messageText');
        const messages = document.getElementById('conversationMessages');
        const error = document.getElementById('sendMessageError');

        messages.scrollTop = messages.scrollHeight;

        form.addEventListener('submit', async (event) => {
            event.preventDefault();

            const text = input.value.trim();

            if (!text) return;

            const button = form.querySelector('button[type="submit"]');

            button.disabled = true;
            error.textContent = '';

            try {
                const token = form.querySelector('input[name="__RequestVerificationToken"]').value;

                const html = await MessageService.send(form.dataset.conversationId, text, token);

                document.getElementById('noMessages')?.remove();

                messages.insertAdjacentHTML('beforeend', html);

                input.value = '';

                messages.scrollTop = messages.scrollHeight;

            } catch (sendError) {
                error.textContent = sendError.message;
            } finally {
                button.disabled = false;
                input.focus();
            }
        });
    }

    function init() {
        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', initialize);
        } else {
            initialize();
        }
    }

    return { init };

})();