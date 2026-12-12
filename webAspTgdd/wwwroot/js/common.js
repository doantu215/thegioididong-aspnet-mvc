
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

function registerPollingRefresh(callback, intervalMs = 5000) {
    let dangCapNhat = false;
    let timerId = null;

    async function run() {
        if (!document.hidden && !dangCapNhat && !document.querySelector('.modal.show')) {
            dangCapNhat = true;
            try {
                await callback();
            } finally {
                dangCapNhat = false;
            }
        }
        timerId = setTimeout(run, intervalMs);
    }

    timerId = setTimeout(run, intervalMs);
    return () => clearTimeout(timerId);
}