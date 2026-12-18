document.getElementById('sidebarToggle')?.addEventListener('click', () => {
    document.getElementById('sidebar').classList.toggle('open');
});

(() => {
    const user = Auth.getUser();
    if (!user) return;

    document.getElementById('userEmail').textContent = user.email;
    document.getElementById('userRole').textContent = user.roles.join(', ');

    // On a temporary password there is nowhere to go except the change-password page.
    if (user.mustChangePassword) {
        document.querySelector('.sidebar-nav')?.classList.add('d-none');
    }

    document.querySelectorAll('[data-roles]').forEach(el => {
        const allowed = el.dataset.roles.split(',');
        if (!user.roles.some(r => allowed.includes(r))) el.classList.add('d-none');
    });

    // Highlight the menu item for the page we're on
    document.querySelectorAll('.nav-item-link').forEach(link => {
        const href = link.getAttribute('href');
        const active = href === '/'
            ? location.pathname === '/'
            : href !== '#' && location.pathname.startsWith(href);
        link.classList.toggle('active', active);
    });
})();

document.getElementById('logoutButton')?.addEventListener('click', () => Auth.logout());