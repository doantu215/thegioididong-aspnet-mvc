document.addEventListener('DOMContentLoaded', function () {
    async function checkQuyen() {
        if (!document.hidden) {
            try {
                const response = await fetch('/admin/taiKhoanAdmin/CheckQuyen?t=' + Date.now(), {
                    cache: 'no-store'
                });

                if (response.ok) {
                    const data = await response.json();
                    if (data.coThayDoi) {
                        location.reload();
                        return;
                    }
                }
            } catch (error) {
                console.error(error);
            }
        }
        setTimeout(checkQuyen, 3000);
    }

    document.addEventListener('visibilitychange', function () {
        if (!document.hidden) checkQuyen();
    });

    setTimeout(checkQuyen, 3000);
});