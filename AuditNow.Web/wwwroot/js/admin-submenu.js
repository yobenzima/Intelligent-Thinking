/**
 * admin-submenu.js
 *
 * JavaScript to open/close nested Bootstrap dropdown submenus.
 */

(function () {
    'use strict';

    var globalHooksAttached = false;

    function isMobileViewport() {
        return window.matchMedia('(max-width: 991.98px)').matches;
    }

    function closest(el, selector) {
        while (el && el !== document) {
            if (el.matches && el.matches(selector)) {
                return el;
            }
            el = el.parentNode;
        }
        return null;
    }

    function closeAllSubmenus(container) {
        var root = container || document;
        var openSubmenus = root.querySelectorAll('.dropdown-submenu .dropdown-menu.show');
        openSubmenus.forEach(function (menu) {
            menu.classList.remove('show');
            var toggle = menu.previousElementSibling;
            if (toggle && toggle.classList.contains('dropdown-toggle')) {
                toggle.setAttribute('aria-expanded', 'false');
            }
        });
    }

    function closeSiblingSubmenus(toggle) {
        var parentMenu = closest(toggle, '.dropdown-menu');
        if (!parentMenu) {
            return;
        }

        var siblings = parentMenu.querySelectorAll(':scope > .dropdown-submenu > .dropdown-menu.show');
        siblings.forEach(function (siblingMenu) {
            if (siblingMenu === (toggle.nextElementSibling || null)) {
                return;
            }

            siblingMenu.classList.remove('show');
            var sibToggle = siblingMenu.previousElementSibling;
            if (sibToggle && sibToggle.classList.contains('dropdown-toggle')) {
                sibToggle.setAttribute('aria-expanded', 'false');
            }
        });
    }

    function toggleSubmenu(toggle, open) {
        var submenu = toggle.nextElementSibling;
        if (!submenu || !submenu.classList.contains('dropdown-menu')) {
            return;
        }

        if (open === undefined) {
            open = !submenu.classList.contains('show');
        }

        if (open) {
            closeSiblingSubmenus(toggle);
            submenu.classList.add('show');
            toggle.setAttribute('aria-expanded', 'true');

            if (isMobileViewport()) {
                submenu.style.left = '';
                submenu.style.right = '';
            } else {
                var rect = submenu.getBoundingClientRect();
                if (rect.right > (window.innerWidth || document.documentElement.clientWidth)) {
                    submenu.style.left = 'auto';
                    submenu.style.right = '100%';
                } else {
                    submenu.style.left = '100%';
                    submenu.style.right = 'auto';
                }
            }
        } else {
            submenu.classList.remove('show');
            toggle.setAttribute('aria-expanded', 'false');
            submenu.style.left = '';
            submenu.style.right = '';
            closeAllSubmenus(submenu);
        }
    }

    function onToggleClick(e) {
        var toggle = e.currentTarget;
        e.preventDefault();
        e.stopPropagation();
        toggleSubmenu(toggle);
    }

    function initSubmenuToggles() {
        var toggles = document.querySelectorAll('.dropdown-submenu > .dropdown-toggle');
        toggles.forEach(function (toggle) {
            toggle.setAttribute('aria-haspopup', 'true');
            if (!toggle.hasAttribute('aria-expanded')) {
                toggle.setAttribute('aria-expanded', 'false');
            }

            if (!toggle._submenuInit) {
                toggle.addEventListener('click', onToggleClick);
                toggle.addEventListener('keydown', function (e) {
                    var code = e.key;
                    if (code === 'Enter' || code === ' ') {
                        e.preventDefault();
                        e.stopPropagation();
                        toggleSubmenu(toggle, true);
                        var first = (toggle.nextElementSibling || {}).querySelector && toggle.nextElementSibling.querySelector('a, button, [tabindex]:not([tabindex="-1"])');
                        if (first) {
                            first.focus();
                        }
                    } else if (code === 'ArrowRight') {
                        e.preventDefault();
                        toggleSubmenu(toggle, true);
                        var firstRight = (toggle.nextElementSibling || {}).querySelector && toggle.nextElementSibling.querySelector('a, button, [tabindex]:not([tabindex="-1"])');
                        if (firstRight) {
                            firstRight.focus();
                        }
                    } else if (code === 'ArrowLeft') {
                        e.preventDefault();
                        toggleSubmenu(toggle, false);
                        var parentToggle = closest(toggle, '.dropdown-submenu');
                        if (parentToggle && parentToggle.parentElement) {
                            var parentLink = parentToggle.parentElement.querySelector(':scope > .dropdown-toggle');
                            if (parentLink) {
                                parentLink.focus();
                            }
                        }
                    } else if (code === 'Escape') {
                        e.preventDefault();
                        toggleSubmenu(toggle, false);
                        var topDropdown = closest(toggle, '.dropdown');
                        if (topDropdown) {
                            closeAllSubmenus(topDropdown);
                        }
                    }
                });
                toggle._submenuInit = true;
            }
        });
    }

    function attachBootstrapDropdownHooks() {
        if (globalHooksAttached) {
            return;
        }

        var topDropdowns = document.querySelectorAll('.dropdown');
        topDropdowns.forEach(function (dd) {
            dd.addEventListener('hidden.bs.dropdown', function () {
                closeAllSubmenus(dd);
            });
        });

        globalHooksAttached = true;
    }

    function attachDocumentClickClose() {
        document.addEventListener('click', function (e) {
            if (closest(e.target, '.dropdown')) {
                return;
            }
            closeAllSubmenus();
        });
    }

    function observeMutations() {
        var observer = new MutationObserver(function () {
            clearTimeout(observer._t);
            observer._t = setTimeout(function () {
                initSubmenuToggles();
            }, 50);
        });

        observer.observe(document.body, { childList: true, subtree: true });
    }

    function init() {
        initSubmenuToggles();
        attachBootstrapDropdownHooks();
        attachDocumentClickClose();
        observeMutations();
    }

    window.auditNowAdminSubmenuInit = function () {
        initSubmenuToggles();
        attachBootstrapDropdownHooks();
    };

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();
