(() => {
    const storageKey = "planner.theme";
    const selector = "[data-theme-choice]";

    function readTheme() {
        try {
            return localStorage.getItem(storageKey) === "light" ? "light" : "dark";
        } catch {
            return "dark";
        }
    }

    let theme = readTheme();

    function applyTheme() {
        document.documentElement.dataset.theme = theme;
        document.documentElement.dataset.bsTheme = theme;
        for (const button of document.querySelectorAll(selector)) {
            button.setAttribute("aria-pressed", String(button.dataset.themeChoice === theme));
        }
    }

    applyTheme();
    document.addEventListener("DOMContentLoaded", () => {
        applyTheme();
        window.Blazor?.addEventListener("enhancedload", applyTheme);
    });

    document.addEventListener("click", event => {
        const choice = event.target?.closest?.(selector)?.dataset.themeChoice;
        if (choice !== "light" && choice !== "dark") return;

        theme = choice;
        try {
            localStorage.setItem(storageKey, choice);
        } catch {
            // The current page still supports changing theme when storage is unavailable.
        }
        applyTheme();
    });

    window.addEventListener("storage", event => {
        if (event.key === storageKey || event.key === null) {
            theme = readTheme();
            applyTheme();
        }
    });
})();
