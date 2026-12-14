let homeData = JSON.parse(document.getElementById('home-product-data').textContent);
let allProducts = homeData.tatCaSanPham;
let allHotProducts = homeData.tatCaSanPhamHot;

let currentPage = 1; const itemsPerPage = 8;
let hotCurrentPage = 1; const hotItemsPerPage = 4;

function generateProductCard(sp) {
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
                        <img src="${imgUrl}" alt="${sp.TenSanPham}" onerror="this.onerror=null; this.src='https://via.placeholder.com/300x300?text=No+Image';">
                    </a>
                </div>
                <div class="product-info">
                    <h6 class="product-name">
                        <a href="/chi-tiet-san-pham/${sp.MaSanPham}">${sp.TenSanPham}</a>
                    </h6>
                    <div class="product-price">${formatNumber(sp.DonGia)}đ</div>
                    <a href="/chi-tiet-san-pham/${sp.MaSanPham}" class="btn-detail">
                        <i class="fa-solid fa-eye me-1"></i> Xem chi tiết
                    </a>
                </div>
            </div>
        </div>
    `;
}

function renderPagination(items, itemsPerPage, paginationId, onPageChange, currentPage) {
    const totalPages = Math.ceil(items.length / itemsPerPage);
    const pagination = document.getElementById(paginationId);
    pagination.innerHTML = '';
    if (totalPages <= 1) return;

    let prevLi = document.createElement('li');
    prevLi.className = `page-item ${currentPage === 1 ? 'disabled' : ''}`;
    prevLi.innerHTML = `<button type="button" class="page-link">«</button>`;
    prevLi.querySelector('button').onclick = (e) => { e.preventDefault(); if (currentPage > 1) onPageChange(currentPage - 1); };
    pagination.appendChild(prevLi);

    for (let i = 1; i <= totalPages; i++) {
        let li = document.createElement('li');
        li.className = `page-item ${i === currentPage ? 'active' : ''}`;
        li.innerHTML = `<button type="button" class="page-link">${i}</button>`;
        li.querySelector('button').onclick = (e) => { e.preventDefault(); onPageChange(i); };
        pagination.appendChild(li);
    }

    let nextLi = document.createElement('li');
    nextLi.className = `page-item ${currentPage === totalPages ? 'disabled' : ''}`;
    nextLi.innerHTML = `<button type="button" class="page-link">»</button>`;
    nextLi.querySelector('button').onclick = (e) => { e.preventDefault(); if (currentPage < totalPages) onPageChange(currentPage + 1); };
    pagination.appendChild(nextLi);
}

function displayProducts(page) {
    currentPage = page;
    const paginatedItems = allProducts.slice((page - 1) * itemsPerPage, page * itemsPerPage);
    document.getElementById('product-list').innerHTML = paginatedItems.map(generateProductCard).join('');
    renderPagination(allProducts, itemsPerPage, 'product-pagination', displayProducts, currentPage);
}

function displayHotProducts(page) {
    hotCurrentPage = page;
    const paginatedItems = allHotProducts.slice((page - 1) * hotItemsPerPage, page * hotItemsPerPage);
    document.getElementById('hot-product-list').innerHTML = paginatedItems.map(generateProductCard).join('');
    renderPagination(allHotProducts, hotItemsPerPage, 'hot-product-pagination', displayHotProducts, hotCurrentPage);
}

async function kiemTraSanPhamMoi() {
    const dataMoi = await fetchJsonIfChanged('home-product-data', homeData);
    if (!dataMoi) return;

    homeData = dataMoi;
    allProducts = dataMoi.tatCaSanPham;
    allHotProducts = dataMoi.tatCaSanPhamHot;

    if (allProducts.length > 0) {
        if (currentPage > Math.ceil(allProducts.length / itemsPerPage)) currentPage = 1;
        displayProducts(currentPage);
    }

    if (allHotProducts.length > 0) {
        if (hotCurrentPage > Math.ceil(allHotProducts.length / hotItemsPerPage)) hotCurrentPage = 1;
        displayHotProducts(hotCurrentPage);
    }
}

document.addEventListener('DOMContentLoaded', function () {
    if (allProducts.length > 0) displayProducts(1);
    if (allHotProducts.length > 0) displayHotProducts(1);

    registerVisibilityRefresh(kiemTraSanPhamMoi);

    registerPollingRefresh(kiemTraSanPhamMoi, 2000, true);
});