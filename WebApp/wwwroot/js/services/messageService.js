const MessageService = (() => {

    async function send(conversationId, text, token) {

        const response = await fetch(
            `/Conversations/SendMessage?conversationId=${conversationId}`,
            {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded',
                    'RequestVerificationToken': token
                },
                body: new URLSearchParams({
                    text: text
                })
            }
        );

        if (!response.ok) {
            const result = await response.json();
            throw new Error(result.message || 'Unable to send message.');
        }

        return await response.text();
    }

    return { send };

})();