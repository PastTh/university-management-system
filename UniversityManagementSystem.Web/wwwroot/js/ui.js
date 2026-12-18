const UI = (() => {
    // Names come from users, so never put them into the page as raw HTML.
    const escapeHtml = (value) =>
        String(value ?? '').replace(/[&<>"']/g, c => ({
            '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;'
        }[c]));

    // Returns { departmentId: 'Department name' } so tables and forms can use names.
    const departmentNames = async () => {
        try {
            const res = await Auth.apiFetch('/api/departments');
            if (!res.ok) return {};
            const list = await res.json();
            return Object.fromEntries(list.map(d => [d.id, d.name]));
        } catch {
            return {};
        }
    };

    // A column is { value: item => text } for plain text,
    // or { html: item => '<button ...>' } for buttons (escape anything inside yourself).
    const dataTable = async ({ url, body, search, count, columns, emptyText, onAction }) => {
        let rows = [];
        let loaded = false;

        const message = (text, css) =>
            `<tr><td colspan="${columns.length}" class="text-center ${css} py-5">${text}</td></tr>`;

        const cell = (column, item) =>
            column.html ? column.html(item) : escapeHtml(column.value(item));

        const draw = (items) => {
            count.textContent = `${items.length} ${items.length === 1 ? 'record' : 'records'}`;

            if (items.length === 0) {
                body.innerHTML = message(emptyText, 'text-secondary');
                return;
            }

            body.innerHTML = items
                .map(item => '<tr>' + columns.map(c => `<td>${cell(c, item)}</td>`).join('') + '</tr>')
                .join('');
        };

        const applyFilter = () => {
            if (!loaded) return;
            const term = search.value.trim().toLowerCase();
            draw(rows.filter(r =>
                columns.some(c => c.value && String(c.value(r) ?? '').toLowerCase().includes(term))));
        };

        const load = async () => {
            body.innerHTML = message('Loading...', 'text-secondary');
            try {
                const res = await Auth.apiFetch(url);
                if (!res.ok) throw new Error();
                rows = await res.json();
                loaded = true;
            } catch {
                loaded = false;
                body.innerHTML = message('Could not load data. Please try again.', 'text-danger');
                return;
            }
            applyFilter();
        };

        search.addEventListener('input', applyFilter);

        // One listener for every button in the table, matched back to its row by id.
        body.addEventListener('click', (e) => {
            const button = e.target.closest('[data-action]');
            if (!button || !onAction) return;

            const item = rows.find(r => r.id === button.dataset.id);
            if (item) onAction(button.dataset.action, item);
        });

        await load();

        return { reload: load };
    };

    // Create-login and reset-password for a student or lecturer.
    // The page needs the shared credentials window: <partial name="_CredentialsModal" />
    // A "person" is { id, name, email }.
    const accounts = ({ role, showError }) => {
        const element = document.getElementById('credentialsModal');
        const modal = new bootstrap.Modal(element);
        const title = document.getElementById('credentialsModalLabel');
        const email = document.getElementById('credEmail');
        const password = document.getElementById('credPassword');
        const copyButton = document.getElementById('copyButton');

        copyButton.addEventListener('click', async () => {
            try {
                await navigator.clipboard.writeText(password.value);
                copyButton.textContent = 'Copied';
            } catch {
                password.select();
            }
        });

        // Wipe the password from the page as soon as the window closes.
        element.addEventListener('hidden.bs.modal', () => {
            password.value = '';
            copyButton.textContent = 'Copy';
        });

        const send = async (url, person, heading, question) => {
            if (!confirm(question)) return;

            try {
                const res = await Auth.apiFetch(url, {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ role, personId: person.id })
                });

                if (res.ok) {
                    const account = await res.json();
                    title.textContent = heading;
                    email.textContent = account.email;
                    password.value = account.temporaryPassword;
                    modal.show();
                } else if (res.status === 404 || res.status === 409) {
                    showError(await res.text());
                } else {
                    showError('That did not work. Please try again.');
                }
            } catch {
                showError('Could not reach the server. Please try again.');
            }
        };

        return {
            createLogin: (person) =>
                send('/api/accounts', person, 'Login created',
                    `Create a login for ${person.name} (${person.email})?`),

            resetPassword: (person) =>
                send('/api/accounts/reset-password', person, 'Password reset',
                    `Reset the password for ${person.name}? Their current password will stop working.`)
        };
    };

    return { escapeHtml, departmentNames, dataTable, accounts };
})();