$(document).ready(function () {

    // 1. Show/Hide Register Link
    $('#userRole').on('change', function () {
        if ($(this).val() === 'customer') {
            $('#registerSection').slideDown();
        } else {
            $('#registerSection').slideUp();
        }
    });

    // 2. Handle Login Redirection
    $('#unifiedLoginForm').on('submit', function (e) {
        e.preventDefault();

        const username = $('#username').val();
        const password = $('#password').val();
        const role = $('#userRole').val();

        if (!role) {
            alert("Please select your role first.");
            return;
        }

        if (username && password) {
            console.log(`Logging in as ${role}...`);

            // --- UPDATED FOR ASP.NET MVC ROUTES ---
            if (role === 'customer') {
                // Controller: BookingController, Action: booking
                window.location.href = '/Booking/booking';
            } else if (role === 'driver') {
                // Controller: DriverController, Action: DriverDashboard
                window.location.href = '/Driver/driver_dashboard';
            } else if (role === 'manager') {
                // Controller: ManagerController, Action: manager_dashboard
                window.location.href = '/Manager/manager_dashboard';
            } else if (role === 'admin') {
                // Controller: AdminController, Action: admin_dashboard
                window.location.href = '/Admin/admin_dashboard';
            }
        } else {
            alert("Please enter both username and password.");
        }
    });
});