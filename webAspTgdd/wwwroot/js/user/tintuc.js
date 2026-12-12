let danhSachTinTuc = JSON.parse(document.getElementById('news-data').textContent);

function generateNewsCard(item) {
    const imgUrl = item.Anh ? item.Anh : "https://via.placeholder.com/400x250";

    return `
        <div class="col-lg-4 col-md-6">
            <div class="card h-100 border shadow-sm rounded-3 overflow-hidden">
                <a href="/tin-tuc/chi-tiet/${item.MaTinTuc}">
                    <img src="${imgUrl}" class="card-img-top" style="height: 220px; object-fit: cover;">
                </a>
                <div class="card-body p-3 d-flex flex-column">
                    <div class="meta-text mb-1">
                        <i class="bi bi-calendar3 me-1"></i> ${new Date(item.NgayDang).toLocaleString('vi-VN')}
                    </div>
                    
                    <h4 class="news-title">
                        <a href="/tin-tuc/chi-tiet/${item.MaTinTuc}" class="text-decoration-none">${item.TieuDe}</a>
                    </h4>
                    
                    <p class="news-desc mb-0">
                        ${item.NoiDungRutGon}
                    </p>
                </div>
                <div class="card-footer bg-white border-0 p-3 pt-0 mt-auto">
                    <a href="/tin-tuc/chi-tiet/${item.MaTinTuc}" class="btn btn-read w-100 fw-semibold py-2">
                        Đọc tiếp <i class="bi bi-arrow-right ms-1"></i>
                    </a>
                </div>
            </div>
        </div>
    `;
}

async function kiemTraTinTucMoi() {
    const dataMoi = await fetchJsonIfChanged('news-data', danhSachTinTuc);
    if (!dataMoi) return;

    danhSachTinTuc = dataMoi;

    const container = document.getElementById('news-list');
    if (!container) {
        location.reload();
        return;
    }

    if (danhSachTinTuc.length === 0) {
        location.reload();
    } else {
        container.innerHTML = danhSachTinTuc.map(generateNewsCard).join('');
    }
}

document.addEventListener('DOMContentLoaded', function () {
    registerVisibilityRefresh(kiemTraTinTucMoi);
});