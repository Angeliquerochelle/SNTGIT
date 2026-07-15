"use strict";

(function () {
    var sidebarStorageKey = "adminHMD.sidebarMini";
    var themeStorageKey = "adminHMD.colorTheme";
    var desktopMedia = "(min-width: 992px)";

    function onReady(callback) {
        if (document.readyState === "loading") {
            document.addEventListener("DOMContentLoaded", callback);
            return;
        }
        callback();
    }

    function isDesktop() {
        return window.matchMedia(desktopMedia).matches;
    }

    function canUseStorage() {
        try {
            var testKey = sidebarStorageKey + ".test";
            window.localStorage.setItem(testKey, "1");
            window.localStorage.removeItem(testKey);
            return true;
        } catch (error) {
            return false;
        }
    }

    function getSavedMiniState(storageAvailable) {
        if (!storageAvailable) { return false; }
        return window.localStorage.getItem(sidebarStorageKey) === "true";
    }

    function saveMiniState(storageAvailable, isMini) {
        if (storageAvailable) {
            window.localStorage.setItem(sidebarStorageKey, String(isMini));
        }
    }

    function getPreferredTheme(storageAvailable) {
        var savedTheme = storageAvailable ? window.localStorage.getItem(themeStorageKey) : "";
        if (savedTheme === "dark" || savedTheme === "light") { return savedTheme; }
        if (window.matchMedia && window.matchMedia("(prefers-color-scheme: dark)").matches) { return "dark"; }
        return "light";
    }

    var boundThemeToggles = typeof WeakSet !== "undefined" ? new WeakSet() : null;
    var boundSidebarElements = typeof WeakSet !== "undefined" ? new WeakSet() : null;

    function isElementBound(set, element) {
        if (set) {
            if (set.has(element)) { return true; }
            set.add(element);
            return false;
        }
        if (element.getAttribute("data-listener-bound") === "true") { return true; }
        element.setAttribute("data-listener-bound", "true");
        return false;
    }

    onReady(function () {
        var body = document.body;
        var sidebarToggle = document.querySelector("[data-sidebar-toggle]");
        var themeToggles = document.querySelectorAll("[data-theme-toggle]");
        var themeIcons = document.querySelectorAll("[data-theme-icon]");
        var closeButtons = document.querySelectorAll("[data-sidebar-close]");
        var sidebarLinks = document.querySelectorAll(".sidebar-nav .nav-link");
        var mediaQuery = window.matchMedia(desktopMedia);
        var storageAvailable = canUseStorage();
        var breakpointHandlerBound = false;

        function initValidation() {
            var forms = document.querySelectorAll(".needs-validation");
            Array.prototype.forEach.call(forms, function (form) {
                form.addEventListener("submit", function (event) {
                    if (!form.checkValidity()) {
                        event.preventDefault();
                        event.stopPropagation();
                    }
                    form.classList.add("was-validated");
                });
            });
        }

        function initTableSearch() {
            var searchInputs = document.querySelectorAll("[data-table-search]");
            Array.prototype.forEach.call(searchInputs, function (input) {
                var tableId = input.getAttribute("data-table-search");
                var table = document.getElementById(tableId);
                if (!table) { return; }
                input.addEventListener("input", function () {
                    var query = input.value.trim().toLowerCase();
                    var rows = table.querySelectorAll("tbody tr");
                    Array.prototype.forEach.call(rows, function (row) {
                        row.hidden = query !== "" && row.textContent.toLowerCase().indexOf(query) === -1;
                    });
                });
            });
        }

        function updateThemeControls(theme) {
            var nextTheme = theme === "dark" ? "light" : "dark";
            var label = "Switch to " + nextTheme + " mode";
            var iconClass = theme === "dark" ? "bi bi-sun" : "bi bi-moon-stars";
            Array.prototype.forEach.call(themeToggles, function (button) {
                button.setAttribute("aria-label", label);
                button.setAttribute("title", label);
            });
            Array.prototype.forEach.call(themeIcons, function (icon) {
                icon.className = iconClass;
            });
        }

        function applyTheme(theme) {
            document.documentElement.setAttribute("data-theme", theme);
            document.documentElement.setAttribute("data-bs-theme", theme);
            if (storageAvailable) {
                window.localStorage.setItem(themeStorageKey, theme);
            }
            updateThemeControls(theme);
        }

        function initThemeToggle() {
            // Re-query in case Blazor re-rendered the DOM.
            themeToggles = document.querySelectorAll("[data-theme-toggle]");
            themeIcons = document.querySelectorAll("[data-theme-icon]");

            // FIX: Only read the current <html> attribute set by the early
            // inline script in <head>. Do NOT call applyTheme() here — that
            // would overwrite whatever the inline script already set correctly,
            // causing the flash back to light mode on every navigation.
            var currentTheme = document.documentElement.getAttribute("data-theme") || getPreferredTheme(storageAvailable);
            updateThemeControls(currentTheme);

            Array.prototype.forEach.call(themeToggles, function (button) {
                if (isElementBound(boundThemeToggles, button)) { return; }
                button.addEventListener("click", function () {
                    var active = document.documentElement.getAttribute("data-theme") === "dark" ? "dark" : "light";
                    applyTheme(active === "dark" ? "light" : "dark");
                });
            });
        }

        initValidation();
        initTableSearch();
        initThemeToggle();

        window.adminHMD = window.adminHMD || {};
        window.adminHMD.initThemeToggle = initThemeToggle;
        window.adminHMD.initTableSearch = initTableSearch;
        window.adminHMD.applyTheme = applyTheme;
        function setClass(element, className, enabled) {
            if (enabled) { element.classList.add(className); } else { element.classList.remove(className); }
        }

        function initSidebar() {
            sidebarToggle = document.querySelector("[data-sidebar-toggle]");
            closeButtons = document.querySelectorAll("[data-sidebar-close]");
            sidebarLinks = document.querySelectorAll(".sidebar-nav .nav-link");

            if (!sidebarToggle) { return; }

            function setToggleExpanded() {
                var expanded = isDesktop()
                    ? !body.classList.contains("sidebar-mini")
                    : body.classList.contains("sidebar-open");
                sidebarToggle.setAttribute("aria-expanded", String(expanded));
            }

            function closeMobileSidebar() {
                body.classList.remove("sidebar-open");
                setToggleExpanded();
            }

            function toggleSidebar() {
                if (isDesktop()) {
                    body.classList.toggle("sidebar-mini");
                    saveMiniState(storageAvailable, body.classList.contains("sidebar-mini"));
                } else {
                    body.classList.toggle("sidebar-open");
                }
                setToggleExpanded();
            }

            function addCloseHandlers(items) {
                Array.prototype.forEach.call(items, function (item) {
                    if (isElementBound(boundSidebarElements, item)) { return; }
                    item.addEventListener("click", function () {
                        if (!isDesktop()) { closeMobileSidebar(); }
                    });
                });
            }

            if (getSavedMiniState(storageAvailable) && isDesktop()) {
                body.classList.add("sidebar-mini");
            }

            if (!isElementBound(boundSidebarElements, sidebarToggle)) {
                sidebarToggle.addEventListener("click", toggleSidebar);
            }

            addCloseHandlers(closeButtons);

            var realNavLinks = Array.prototype.filter.call(sidebarLinks, function (link) {
                return link.getAttribute("data-bs-toggle") !== "collapse";
            });
            addCloseHandlers(realNavLinks);
            setToggleExpanded();

            function handleBreakpointChange() {
                if (isDesktop()) {
                    body.classList.remove("sidebar-open");
                    setClass(body, "sidebar-mini", getSavedMiniState(storageAvailable));
                } else {
                    body.classList.remove("sidebar-mini");
                }
                setToggleExpanded();
            }

            if (!breakpointHandlerBound) {
                breakpointHandlerBound = true;
                if (mediaQuery.addEventListener) {
                    mediaQuery.addEventListener("change", handleBreakpointChange);
                } else if (mediaQuery.addListener) {
                    mediaQuery.addListener(handleBreakpointChange);
                }
            }
        }

        initSidebar();
        window.adminHMD.initSidebar = initSidebar;
    });
})();