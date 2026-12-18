const Auth = (() => {
    const TOKEN_KEY = 'ums_token';
    const ROLE_CLAIM = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';
    const EMAIL_CLAIM = 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress';

    const getToken = () => sessionStorage.getItem(TOKEN_KEY);
    const setToken = (token) => sessionStorage.setItem(TOKEN_KEY, token);

    const parse = (token) => {
        try {
            const payload = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
            return JSON.parse(atob(payload));
        } catch {
            return null;
        }
    };

    const getUser = () => {
        const token = getToken();
        if (!token) return null;

        const claims = parse(token);
        if (!claims || claims.exp * 1000 < Date.now()) return null;

        const roles = claims[ROLE_CLAIM];
        return {
            email: claims[EMAIL_CLAIM],
            roles: Array.isArray(roles) ? roles : roles ? [roles] : [],
            mustChangePassword: claims.mustChangePassword === 'true'
        };
    };

    const isLoggedIn = () => getUser() !== null;

    const logout = () => {
        sessionStorage.removeItem(TOKEN_KEY);
        window.location.replace('/Account/Login');
    };

    const requireLogin = () => {
        if (!isLoggedIn()) logout();
    };

    // A user on a temporary password is sent to the change-password page and kept there.
    const enforcePasswordChange = () => {
        const user = getUser();
        if (user?.mustChangePassword && window.location.pathname !== '/change-password') {
            window.location.replace('/change-password');
        }
    };

    const login = async (email, password) => {
        const res = await fetch('/api/auth/login', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ email, password })
        });

        if (res.status === 401) throw new Error('Invalid email or password.');
        if (res.status === 429) throw new Error(await res.text());
        if (!res.ok) throw new Error('Something went wrong. Please try again.');

        const data = await res.json();
        setToken(data.token);
    };

    const apiFetch = async (url, options = {}) => {
        const res = await fetch(url, {
            ...options,
            headers: { ...(options.headers || {}), Authorization: 'Bearer ' + getToken() }
        });

        if (res.status === 401) logout();
        return res;
    };

    return {
        getToken, setToken, getUser, isLoggedIn,
        login, logout, requireLogin, enforcePasswordChange, apiFetch
    };
})();