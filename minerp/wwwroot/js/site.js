(function () {
    "use strict";

    const csrf = window.__CSRF__;
    const correlationId = document.querySelector('meta[name="request-id"]')?.content;

    // Wrap fetch to auto-include headers
    const _fetch = window.fetch;
    window.fetch = function (input, init) {
        init = init || {};
        init.headers = init.headers || {};
        init.headers["X-CSRF-TOKEN"] = csrf;
        if (correlationId) init.headers["X-Correlation-ID"] = correlationId;
        return _fetch(input, init);
    };

    // Accessibility: focus visible polyfill-ish effect
    document.addEventListener('keydown', function (e) {
        if (e.key === 'Tab') document.documentElement.classList.add('user-is-tabbing');
    });
})();
