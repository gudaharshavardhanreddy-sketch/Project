document.addEventListener("DOMContentLoaded", function () {
    function safeShowModal(buttonId, modalId) {
        const btn = document.getElementById(buttonId);
        const modalEl = document.getElementById(modalId);

        if (!btn) {
            console.warn(`Notification: button '${buttonId}' not found.`);
            return;
        }

        if (!modalEl) {
            console.warn(`Notification: modal '${modalId}' not found.`);
            btn.addEventListener('click', () => alert('Notification modal unavailable.'));
            return;
        }

        btn.addEventListener('click', async function (e) {
            e.preventDefault();
            try {
                // optional: reload modal body via fetch if you have an endpoint
                // await refreshModalContent(modalId);

                // Use Bootstrap's Modal API to show the modal reliably
                const bsModal = bootstrap.Modal.getOrCreateInstance(modalEl);
                bsModal.show();
            } catch (err) {
                console.error('Failed to open modal', modalId, err);
                alert('Unable to open notification. See console for details.');
            }
        });
    }

    safeShowModal('inquiryBtn', 'inquiryModal');
    safeShowModal('maintBtn', 'maintenanceRequestsModal');

    // Debug helper: show if Bootstrap is available
    if (typeof bootstrap === 'undefined') {
        console.error('Bootstrap JS is not loaded. Ensure bootstrap.bundle.min.js is included once on the page.');
    }
});