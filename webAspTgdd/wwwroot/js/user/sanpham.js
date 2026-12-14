// wwwroot/js/sanpham.js

// Đọc dữ liệu ban đầu
let allProducts = JSON.parse(
    document.getElementById('product-data').textContent
);

const itemsPerPage = 6;
let currentPage = 1;

function renderProductCard(sp) {
    const imgUrl = sp.Anh ? sp.Anh : "https://via.placeholder.com/300x300?text=No+Image";
    const badgeNhom = sp.TenNhom ? `<span class="badge-left">${sp.TenNhom}</span>` : '';
    const badgeHot = sp.LaHot ? `<span class="badge-right">HOT</span>` : '';

    return `
            <div class="col">
                <div class="product-card">
                    <div class="product-thumb">
                        ${badgeNhom}
                        ${badgeHot}
                        <a href="/chi-tiet-san-pham/${sp.MaSanPham}">
                            <img src="${imgUrl}" alt="${sp.TenSanPham}" onerror="this.src='https://via.placeholder.com/300x300?text=No+Image';">
                        </a>
                    </div>
                    <div class="product-info">
                        <h6 class="product-name">
                            <a href="/chi-tiet-san-pham/${sp.MaSanPham}" class="text-decoration-none">${sp.TenSanPham}</a>
                        </h6>
                        <div class="product-price">${formatNumber(sp.DonGia)}đ</div>
                        <a href="/chi-tiet-san-pham/${sp.MaSanPham}" class="btn-detail text-decoration-none">
                            <i class="fa-solid fa-eye me-1"></i> Xem chi tiết
                        </a>
                    </div>
                </div>
            </div>
        `;
}

function renderPagination() {
    const totalPages = Math.ceil(allProducts.length / itemsPerPage);
    const pagination = document.getElementById('product-pagination');
    pagination.innerHTML = '';
    if (totalPages <= 1) return;

    let prevLi = document.createElement('li');
    prevLi.className = `page-item ${currentPage === 1 ? 'disabled' : ''}`;
    prevLi.innerHTML = `<button type="button" class="page-link">« Trước</button>`;
    prevLi.querySelector('button').onclick = (e) => { e.preventDefault(); if (currentPage > 1) showPage(currentPage - 1); };
    pagination.appendChild(prevLi);

    for (let i = 1; i <= totalPages; i++) {
        let li = document.createElement('li');
        li.className = `page-item ${i === currentPage ? 'active' : ''}`;
        li.innerHTML = `<button type="button" class="page-link">${i}</button>`;
        li.querySelector('button').onclick = (e) => { e.preventDefault(); showPage(i); };
        pagination.appendChild(li);
    }

    let nextLi = document.createElement('li');
    nextLi.className = `page-item ${currentPage === totalPages ? 'disabled' : ''}`;
    nextLi.innerHTML = `<button type="button" class="page-link">Sau »</button>`;
    nextLi.querySelector('button').onclick = (e) => { e.preventDefault(); if (currentPage < totalPages) showPage(currentPage + 1); };
    pagination.appendChild(nextLi);
}

function showPage(page) {
    currentPage = page;
    const start = (page - 1) * itemsPerPage;
    const end = start + itemsPerPage;
    const paginatedItems = allProducts.slice(start, end);

    document.getElementById('product-list').innerHTML = paginatedItems.map(renderProductCard).join('');
    renderPagination();
}

// Hàm lấy dữ liệu mới khi user quay lại tab (Dùng hàm lõi từ common.js)
async function capNhatSanPham() {
    const productsMoi = await fetchJsonIfChanged('product-data', allProducts);

    if (!productsMoi) return; // Không có thay đổi

    // Có thay đổi thì cập nhật danh sách
    allProducts = productsMoi;

    const totalPages = Math.ceil(allProducts.length / itemsPerPage);
    currentPage = Math.min(currentPage, Math.max(totalPages, 1));

    const emptyBox = document.getElementById('empty-products');

    if (allProducts.length === 0) {
        document.getElementById('product-list').innerHTML = '';
        document.getElementById('product-pagination').innerHTML = '';
        emptyBox.style.display = 'block';
    } else {
        emptyBox.style.display = 'none';
        showPage(currentPage);
    }
}

// Khởi tạo
document.addEventListener('DOMContentLoaded', function () {
    if (allProducts.length > 0) {
        showPage(1);
    } else {
        document.getElementById('empty-products').style.display = 'block';
    }

    // Đăng ký sự kiện dùng hàm lõi từ common.js
    registerVisibilityRefresh(capNhatSanPham);
    registerPollingRefresh(capNhatSanPham, 2000, true);
    
});