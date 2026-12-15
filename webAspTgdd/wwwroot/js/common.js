
// common.js
// Các hàm lõi dùng chung cho mọi trang...

function formatNumber(value) {
    return value ? Number(value).toLocaleString('vi-VN') : '0';
}

const formatPrice = formatNumber;

async function fetchJsonIfChanged(dataElementId, currentData) {
    try {
        const url = window.location.pathname + window.location.search;

        const response = await fetch(url, {
            method: 'GET',
            cache: 'no-store',
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        });

        if (!response.ok) return null;

        const html = await response.text();
        const doc = new DOMParser().parseFromString(html, 'text/html');
        const dataEl = doc.getElementById(dataElementId);

        if (!dataEl) return null;

        const newData = JSON.parse(dataEl.textContent);

        if (JSON.stringify(newData) === JSON.stringify(currentData)) return null;

        return newData;
    } catch (error) {
        console.error('Lỗi fetch dữ liệu:', error);
        return null;
    }
}

async function smoothSwapIfChanged(dataElementId, currentData, selector) {
    try {
        const url = window.location.pathname + window.location.search;
        const response = await fetch(url, {
            method: 'GET',
            cache: 'no-store',
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        });
        if (!response.ok) return null;

        const html = await response.text();
        const doc = new DOMParser().parseFromString(html, 'text/html');
        const dataEl = doc.getElementById(dataElementId);
        if (!dataEl) return null;

        const newData = JSON.parse(dataEl.textContent);
        if (JSON.stringify(newData) === JSON.stringify(currentData)) return null;

        const target = document.querySelector(selector);
        const source = doc.querySelector(selector);
        if (target && source) {
            target.innerHTML = source.innerHTML;
            return newData;
        }
        return null;
    } catch (error) {
        console.error('Lỗi cập nhật mượt:', error);
        return null;
    }
}

function registerVisibilityRefresh(callback) {
    let dangCapNhat = false;

    document.addEventListener('visibilitychange', async function () {
        if (document.visibilityState !== 'visible') return;
        if (dangCapNhat || document.hidden || document.querySelector('.modal.show')) return;

        dangCapNhat = true;
        try {
            await callback();
        } finally {
            dangCapNhat = false;
        }
    });
}

let _lastUserActivity = Date.now();
const _IDLE_LIMIT_MS = 15 * 60 * 1000; // 15 phút không thao tác -> tự ngủ polling

['mousemove', 'mousedown', 'keydown', 'scroll', 'touchstart'].forEach(evt => {
    window.addEventListener(evt, () => { _lastUserActivity = Date.now(); }, { passive: true });
});

window.isUserIdle = function () {
    return (Date.now() - _lastUserActivity) > _IDLE_LIMIT_MS;
};

function registerPollingRefresh(callback, intervalMs = 6000, allowFast = false) {
    const safeInterval = allowFast ? Math.max(intervalMs, 2000) : Math.max(intervalMs, 6000);
    let dangCapNhat = false;
    let timerId = null;

    async function run() {
        if (!document.hidden && !window.isUserIdle() && !dangCapNhat && !document.querySelector('.modal.show')) {
            dangCapNhat = true;
            try {
                await callback();
            } finally {
                dangCapNhat = false;
            }
        }
        timerId = setTimeout(run, safeInterval);
    }

    timerId = setTimeout(run, safeInterval);
    return () => clearTimeout(timerId);
}

async function nenAnh(file) {
    const bitmap = await createImageBitmap(file);
    const scale = Math.min(1, 160 / Math.max(bitmap.width, bitmap.height));
    const canvas = document.createElement('canvas');
    canvas.width = Math.max(1, Math.round(bitmap.width * scale));
    canvas.height = Math.max(1, Math.round(bitmap.height * scale));
    canvas.getContext('2d').drawImage(bitmap, 0, 0, canvas.width, canvas.height);
    bitmap.close();
    const blob = await new Promise(resolve => canvas.toBlob(resolve, 'image/webp', 0.2));
    if (!blob || blob.size >= file.size) return file;
    return new File([blob], file.name.replace(/\.[^.]+$/, '') + '.webp', { type: 'image/webp' });
}

document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('img:not([loading])').forEach(img => {
        img.loading = 'lazy';
        img.decoding = 'async';
    });

    document.querySelectorAll('form').forEach(form => {
        // Bỏ qua các form AJAX (như chatForm) để tránh gửi trùng 2 lần
        if (form.id === 'chatForm' || !form.getAttribute('action')) return;

        let ready = false;
        form.addEventListener('submit', async function (e) {
            if (ready) return;
            const inputs = [...form.querySelectorAll('input[type="file"]')].filter(i => i.files.length);
            if (!inputs.length) return;
            e.preventDefault();
            try {
                for (const input of inputs) {
                    const dt = new DataTransfer();
                    for (const file of input.files) {
                        dt.items.add(file.type.startsWith('image/') ? await nenAnh(file) : file);
                    }
                    input.files = dt.files;
                }
                ready = true;
                form.requestSubmit(e.submitter || undefined);
            } catch (error) {
                alert('Không thể xử lý ảnh. Vui lòng chọn lại ảnh.');
            } finally {
                ready = false;
            }
        });
    });
});