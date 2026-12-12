document.addEventListener('DOMContentLoaded', function () {
    const forms = document.querySelectorAll('form');

    forms.forEach(form => {
        const actionUrl = form.getAttribute('action') || "";

        if (actionUrl.includes('/CapNhatQuyen') || actionUrl.includes('/ThemTaiKhoan')) {
            form.addEventListener('submit', function () {
                const btn = form.querySelector('button[type="submit"]');
                if (btn) {
                    btn.innerHTML = '<i class="spinner-border spinner-border-sm"></i> Đang lưu...';
                    btn.disabled = true;
                }

                setTimeout(function () {
                    location.reload();
                }, 800);
            });
        }
    });
});