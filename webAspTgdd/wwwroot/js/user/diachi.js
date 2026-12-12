// diachi.js - Tích hợp API Tỉnh/Thành phố & Phường/Xã (provinces.open-api.vn v2)
window.initDiaChiSelector = function ({
    tinhSelectId,
    xaSelectId,
    chiTietInputId,
    hiddenDiaChiId
}) {
    const tinhEl = document.getElementById(tinhSelectId);
    const xaEl = document.getElementById(xaSelectId);
    const chiTietEl = document.getElementById(chiTietInputId);
    const hiddenEl = document.getElementById(hiddenDiaChiId);

    if (!tinhEl || !xaEl || !chiTietEl || !hiddenEl) return;

    function capNhatDiaChiDayDu() {
        const chiTiet = chiTietEl.value.trim();
        const xa = xaEl.selectedOptions[0]?.dataset?.name || '';
        const tinh = tinhEl.selectedOptions[0]?.dataset?.name || '';

        const parts = [chiTiet, xa, tinh].filter(Boolean);
        if (parts.length > 0 && (tinh || xa)) {
            hiddenEl.value = parts.join(', ');
        } else if (chiTiet) {
            hiddenEl.value = chiTiet;
        }
    }

    // Tải danh sách Tỉnh / Thành phố
    fetch('https://provinces.open-api.vn/api/v2/p/')
        .then(res => res.json())
        .then(data => {
            if (!Array.isArray(data)) return;
            data.forEach(p => {
                const opt = document.createElement('option');
                opt.value = p.code;
                opt.textContent = p.name;
                opt.dataset.name = p.name;
                tinhEl.appendChild(opt);
            });
        })
        .catch(err => console.error('Lỗi tải tỉnh/thành phố:', err));

    // Khi chọn Tỉnh -> tải Phường / Xã
    tinhEl.addEventListener('change', function () {
        const maTinh = this.value;
        xaEl.innerHTML = '<option value="">-- Chọn Phường / Xã --</option>';
        xaEl.disabled = !maTinh;
        capNhatDiaChiDayDu();

        if (!maTinh) return;

        fetch(`https://provinces.open-api.vn/api/v2/w/?province=${encodeURIComponent(maTinh)}`)
            .then(res => res.json())
            .then(data => {
                if (!Array.isArray(data)) return;
                data.forEach(w => {
                    const opt = document.createElement('option');
                    opt.value = w.code;
                    opt.textContent = w.name;
                    opt.dataset.name = w.name;
                    xaEl.appendChild(opt);
                });
            })
            .catch(err => console.error('Lỗi tải phường/xã:', err));
    });

    xaEl.addEventListener('change', capNhatDiaChiDayDu);
    chiTietEl.addEventListener('input', capNhatDiaChiDayDu);

    const form = hiddenEl.closest('form');
    if (form) {
        form.addEventListener('submit', capNhatDiaChiDayDu);
    }
};
