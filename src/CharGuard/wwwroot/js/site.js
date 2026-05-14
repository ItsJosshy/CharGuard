(() => {
    if (window.CharGuardTheme && typeof window.CharGuardTheme.initialize === "function") {
        window.CharGuardTheme.initialize();
    }

    const storageKey = "charguard-theme";
    const root = document.documentElement;

    const getSystemTheme = () => {
        if (!window.matchMedia) {
            return "light";
        }

        return window.matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "light";
    };

    const getStoredTheme = () => {
        try {
            const theme = localStorage.getItem(storageKey);
            return theme === "light" || theme === "dark" ? theme : null;
        } catch {
            return null;
        }
    };

    const persistTheme = (theme) => {
        try {
            localStorage.setItem(storageKey, theme);
        } catch {
            // Theme persistence is a progressive enhancement.
        }
    };

    const applyTheme = (theme, toggle) => {
        root.dataset.theme = theme;
        root.style.colorScheme = theme;

        if (!toggle) {
            return;
        }

        const isDark = theme === "dark";
        toggle.setAttribute("aria-pressed", String(isDark));
        toggle.setAttribute("aria-label", isDark ? "Switch to light mode" : "Switch to dark mode");

        toggle.querySelectorAll("[data-theme-option]").forEach((option) => {
            option.classList.toggle("is-active", option.dataset.themeOption === theme);
        });
    };

    const initializeThemeToggle = () => {
        const toggle = document.querySelector("[data-theme-toggle]");
        const initialTheme = root.dataset.theme === "dark" || root.dataset.theme === "light"
            ? root.dataset.theme
            : getStoredTheme() ?? getSystemTheme();

        applyTheme(initialTheme, toggle);

        if (!toggle || toggle.dataset.themeInitialized === "true") {
            return;
        }

        toggle.dataset.themeInitialized = "true";
        toggle.addEventListener("click", () => {
            const nextTheme = root.dataset.theme === "dark" ? "light" : "dark";
            applyTheme(nextTheme, toggle);
            persistTheme(nextTheme);
        });
    };

    initializeThemeToggle();

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", initializeThemeToggle);
    }
})();
