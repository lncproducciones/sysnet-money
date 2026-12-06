window.sysnetTheme = {
    _mediaQuery: null,
    _listener: null,

    applyResolvedTheme: function (mode) {
        const normalized = (mode === 'dark' || mode === 'light' || mode === 'system') ? mode : 'system';
        let resolved = normalized;

        if (normalized === 'system') {
            const prefersDark = window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches;
            resolved = prefersDark ? 'dark' : 'light';
        }

        document.documentElement.setAttribute('data-coreui-theme', resolved);
        document.documentElement.setAttribute('data-sysnet-theme-mode', normalized);
        return normalized;
    },

    setTheme: function (mode) {
        const normalized = (mode === 'dark' || mode === 'light' || mode === 'system') ? mode : 'system';
        localStorage.setItem('sysnet_money_theme_mode', normalized);
        return this.applyResolvedTheme(normalized);
    },

    getTheme: function () {
        const saved = localStorage.getItem('sysnet_money_theme_mode') || 'system';
        const applied = this.applyResolvedTheme(saved);

        if (window.matchMedia && !this._listener) {
            this._mediaQuery = window.matchMedia('(prefers-color-scheme: dark)');
            this._listener = () => {
                const currentMode = localStorage.getItem('sysnet_money_theme_mode') || 'system';
                if (currentMode === 'system') {
                    this.applyResolvedTheme('system');
                }
            };
            this._mediaQuery.addEventListener('change', this._listener);
        }

        return applied;
    }
};

window.sysnetSidebar = {
    isDesktop: function () {
        return window.innerWidth >= 992;
    },
    setDesktopCollapsed: function (collapsed) {
        const el = document.querySelector('#sidebar');
        if (!el) return;
        el.classList.toggle('sysnet-sidebar-hidden', Boolean(collapsed));
    },
    setMobileOpen: function (open) {
        const el = document.querySelector('#sidebar');
        if (!el) return;
        el.classList.toggle('show', Boolean(open));
    }
};