// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

(function () {
    function hidePreloader() {
        var $preloader = $('.preloader');
        if ($preloader.length && $preloader.height() > 0) {
            $preloader.css('height', 0);
            setTimeout(function () {
                $preloader.children().hide();
            }, 200);
        }
    }

    $(document).ready(function () {
        if (document.readyState === 'complete') {
            hidePreloader();
        } else {
            setTimeout(hidePreloader, 800);
        }
    });

    $(window).on('load', hidePreloader);
})();

(function () {
    function configureToastr() {
        if (typeof toastr === 'undefined') {
            return false;
        }

        toastr.options = Object.assign({}, toastr.options, {
            closeButton: true,
            progressBar: true,
            newestOnTop: true,
            preventDuplicates: true,
            positionClass: 'toast-top-right',
            timeOut: 4000,
            extendedTimeOut: 1500
        });
        return true;
    }

    window.showSmsToast = function (type, message) {
        if (!message || !String(message).trim()) {
            return;
        }

        if (!configureToastr()) {
            return;
        }

        var normalizedType = String(type || 'info').toLowerCase();
        if (normalizedType === 'danger') {
            normalizedType = 'error';
        } else if (normalizedType === 'information') {
            normalizedType = 'info';
        }

        if (typeof toastr[normalizedType] === 'function') {
            toastr[normalizedType](String(message).trim());
        } else {
            toastr.info(String(message).trim());
        }
    };

    window.flushSmsToasts = function () {
        if (!configureToastr()) {
            return;
        }

        var nodes = document.querySelectorAll('.sms-toast-message');
        nodes.forEach(function (el) {
            var type = el.getAttribute('data-toast-type');
            var message = el.getAttribute('data-toast-message');
            if (message && message.trim()) {
                window.showSmsToast(type, message);
            }
            if (el.parentNode) {
                el.parentNode.removeChild(el);
            }
        });
    };

    function convertInlineAlertsInContainer(container) {
        if (!container) {
            return;
        }

        var alertMap = [
            { selector: '.alert-success', type: 'success' },
            { selector: '.alert-danger', type: 'error' },
            { selector: '.alert-warning', type: 'warning' },
            { selector: '.alert-info', type: 'info' }
        ];

        alertMap.forEach(function (entry) {
            var alerts = container.querySelectorAll(entry.selector);
            alerts.forEach(function (alertEl) {
                var text = (alertEl.textContent || '').trim();
                if (text) {
                    window.showSmsToast(entry.type, text);
                }
                if (alertEl.parentNode) {
                    alertEl.parentNode.removeChild(alertEl);
                }
            });
        });
    }

    function observeMessagePartial() {
        var container = document.getElementById('MessagePartial');
        if (!container || typeof MutationObserver === 'undefined') {
            return;
        }

        convertInlineAlertsInContainer(container);
        window.flushSmsToasts();

        var observer = new MutationObserver(function () {
            window.flushSmsToasts();
            convertInlineAlertsInContainer(container);
        });
        observer.observe(container, { childList: true, subtree: true });
    }

    if (typeof jQuery !== 'undefined') {
        jQuery.ajaxPrefilter(function (options, originalOptions, jqXHR) {
            var method = (options.type || originalOptions.type || 'GET').toUpperCase();
            if (method === 'GET' || method === 'HEAD' || method === 'OPTIONS' || method === 'TRACE') {
                return;
            }
            if (options.crossDomain) {
                return;
            }
            var tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
            if (tokenInput && tokenInput.value) {
                jqXHR.setRequestHeader('RequestVerificationToken', tokenInput.value);
            }
        });

        jQuery(function () {
            window.flushSmsToasts();
            observeMessagePartial();
        });
    } else if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', function () {
            window.flushSmsToasts();
            observeMessagePartial();
        });
    } else {
        window.flushSmsToasts();
        observeMessagePartial();
    }
})();
