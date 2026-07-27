// ApexLearn UI Interactive Helper
document.addEventListener('DOMContentLoaded', function () {
    console.log('ApexLearn Web-Based Learning System Loaded');

    // Auto dismiss alert popups after 5 seconds
    const alerts = document.querySelectorAll('.alert-dismissible');
    alerts.forEach(function (alert) {
        setTimeout(function () {
            const bsAlert = new bootstrap.Alert(alert);
            bsAlert.close();
        }, 5000);
    });
});
