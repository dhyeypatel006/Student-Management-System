(function () {
    'use strict';

    // Mobile sidebar drawer toggle
    const sidebar = document.getElementById('appSidebar');
    const backdrop = document.getElementById('sidebarBackdrop');
    const openBtn = document.getElementById('sidebarToggleBtn');
    const closeBtn = document.getElementById('sidebarCloseBtn');

    function openSidebar() {
        if (!sidebar || !backdrop) return;
        sidebar.classList.add('open');
        backdrop.classList.add('show');
        document.body.style.overflow = 'hidden';
    }

    function closeSidebar() {
        if (!sidebar || !backdrop) return;
        sidebar.classList.remove('open');
        backdrop.classList.remove('show');
        document.body.style.overflow = '';
    }

    if (openBtn) openBtn.addEventListener('click', openSidebar);
    if (closeBtn) closeBtn.addEventListener('click', closeSidebar);
    if (backdrop) backdrop.addEventListener('click', closeSidebar);

    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape') closeSidebar();
    });

    // Auto-dismiss transient success/info alerts
    document.querySelectorAll('[data-auto-dismiss]').forEach(function (alertEl) {
        const delay = parseInt(alertEl.getAttribute('data-auto-dismiss') || '5000', 10);
        setTimeout(function () {
            if (window.bootstrap && alertEl.isConnected) {
                const instance = bootstrap.Alert.getOrCreateInstance(alertEl);
                instance.close();
            }
        }, delay);
    });

    // Reusable Delete Confirmation Modal wiring
    const deleteModalEl = document.getElementById('confirmDeleteModal');
    if (deleteModalEl && window.bootstrap) {
        const deleteModal = bootstrap.Modal.getOrCreateInstance(deleteModalEl);
        const form = document.getElementById('confirmDeleteForm');
        const titleEl = document.getElementById('confirmDeleteModalLabel');
        const msgEl = document.getElementById('confirmDeleteMessage');
        const itemNameEl = document.getElementById('confirmDeleteItemName');
        const itemCodeEl = document.getElementById('confirmDeleteItemCode');
        const warnBox = document.getElementById('confirmDeleteWarning');
        const warnText = document.getElementById('confirmDeleteWarningText');
        const submitBtn = document.getElementById('confirmDeleteSubmitBtn');

        document.addEventListener('click', function (e) {
            const trigger = e.target.closest('[data-delete-trigger]');
            if (!trigger) return;

            e.preventDefault();
            const actionUrl = trigger.getAttribute('data-delete-url') || '';
            const itemName = trigger.getAttribute('data-delete-name') || 'this item';
            const itemCode = trigger.getAttribute('data-delete-code') || '';
            const modalTitle = trigger.getAttribute('data-delete-title') || 'Confirm Deletion';
            const modalMessage = trigger.getAttribute('data-delete-message') || 'Are you sure you want to permanently delete this record?';
            const warningMessage = trigger.getAttribute('data-delete-warning') || '';
            const blockDelete = trigger.getAttribute('data-delete-blocked') === 'true';

            if (form) form.setAttribute('action', actionUrl);
            if (titleEl) titleEl.textContent = modalTitle;
            if (msgEl) msgEl.textContent = modalMessage;
            if (itemNameEl) itemNameEl.textContent = itemName;
            if (itemCodeEl) {
                itemCodeEl.textContent = itemCode;
                itemCodeEl.style.display = itemCode ? 'inline-block' : 'none';
            }

            if (warnBox && warnText) {
                if (warningMessage) {
                    warnText.textContent = warningMessage;
                    warnBox.classList.remove('d-none');
                } else {
                    warnBox.classList.add('d-none');
                }
            }

            if (submitBtn) {
                submitBtn.disabled = blockDelete;
            }

            deleteModal.show();
        });
    }

    // Password visibility toggle buttons
    document.querySelectorAll('[data-toggle-password]').forEach(function (btn) {
        btn.addEventListener('click', function () {
            const targetId = btn.getAttribute('data-toggle-password');
            const input = targetId ? document.getElementById(targetId) : null;
            if (!input) return;

            const icon = btn.querySelector('i');
            if (input.type === 'password') {
                input.type = 'text';
                if (icon) {
                    icon.classList.remove('bi-eye');
                    icon.classList.add('bi-eye-slash');
                }
                btn.setAttribute('aria-label', 'Hide password');
            } else {
                input.type = 'password';
                if (icon) {
                    icon.classList.remove('bi-eye-slash');
                    icon.classList.add('bi-eye');
                }
                btn.setAttribute('aria-label', 'Show password');
            }
        });
    });

    // Quick fill demo credentials on Login page
    const demoFillBtn = document.getElementById('fillDemoCredsBtn');
    if (demoFillBtn) {
        demoFillBtn.addEventListener('click', function () {
            const emailInput = document.getElementById('Email');
            const passwordInput = document.getElementById('Password');
            if (emailInput) emailInput.value = 'admin@sms.edu';
            if (passwordInput) passwordInput.value = 'Admin@12345';
            if (passwordInput) passwordInput.focus();
        });
    }

    // Auto-submit filter dropdowns with data-autosubmit
    document.querySelectorAll('select[data-autosubmit]').forEach(function (selectEl) {
        selectEl.addEventListener('change', function () {
            if (selectEl.form) {
                const pageInput = selectEl.form.querySelector('input[name="page"]');
                if (pageInput) pageInput.value = '1';
                selectEl.form.submit();
            }
        });
    });
})();
