let productDetail = JSON.parse(
    document.getElementById('product-detail-data').textContent
);

function changeQty(delta) {
    const input = document.getElementById('qty');
    if (!input || input.disabled) return;
    const max = parseInt(input.getAttribute('max')) || 99;
    let val = parseInt(input.value) || 1;
    val += delta;
    if (val > max) val = max;
    if (val < 1) val = 1;
    input.value = val;
}

function renderRelatedCard(sp) {
    const imgUrl = sp.Anh ? sp.Anh : "https://via.placeholder.com/300x300?text=No+Image";
    const badgeNhom = sp.TenNhom ? `<span class="badge-left">${sp.TenNhom}</span>` : '';
    const badgeHot = sp.LaHot ? `<span class="badge-right">HOT</span>` : '';
    return `
            <div class="col">
                <div class="product-card">
                    <div class="product-thumb">
                        ${badgeNhom}
                        ${badgeHot}
                        <a href="/chi-tiet-san-pham/${sp.MaSanPham}"><img src="${imgUrl}" alt="${sp.TenSanPham}" referrerpolicy="no-referrer" onerror="this.onerror=null; this.src='https://via.placeholder.com/300x300?text=No+Image';"></a>
                    </div>
                    <div class="product-info">
                        <h6 class="product-name"><a href="/chi-tiet-san-pham/${sp.MaSanPham}">${sp.TenSanPham}</a></h6>
                        <div class="product-price">${formatNumber(sp.DonGia)}đ</div>
                        <a href="/chi-tiet-san-pham/${sp.MaSanPham}" class="btn-detail"><i class="fa-solid fa-eye me-1"></i> Xem chi tiết</a>
                    </div>
                </div>
            </div>
        `;
}

function renderMainProduct(sp) {
    if (!sp) return;

    const img = document.getElementById('product-img');
    const title = document.getElementById('product-title');
    const breadcrumbTen = document.getElementById('breadcrumb-ten');
    const breadcrumbNhom = document.getElementById('breadcrumb-nhom');

    if (img) {
        img.src = sp.Anh ? sp.Anh : "https://via.placeholder.com/400x400?text=No+Image";
        img.alt = sp.TenSanPham;
    }
    if (title) title.textContent = sp.TenSanPham;
    if (breadcrumbTen) breadcrumbTen.textContent = sp.TenSanPham;
    if (breadcrumbNhom) {
        breadcrumbNhom.textContent = sp.TenNhom || '';
        breadcrumbNhom.href = '/san-pham/theo-nhom/' + sp.MaNhom;
    }

    const priceEl = document.getElementById('product-price');
    if (priceEl) priceEl.textContent = formatNumber(sp.DonGia) + 'đ';

    const badges = document.getElementById('product-badges');
    if (badges) {
        let html = '';
        if (sp.TenNhom) html += `<span class="badge-nhom" id="badge-nhom">${sp.TenNhom}</span>`;
        if (sp.LaHot) html += `<span class="badge-hot" id="badge-hot">HOT</span>`;
        badges.innerHTML = html;
    }

    const stockText = document.getElementById('stock-text');
    const stockDisplay = document.getElementById('stock-display');
    const qtyInput = document.getElementById('qty');
    const btnAdd = document.getElementById('btn-add-cart');
    const btnBuyNow = document.getElementById('btn-buy-now');

    if (stockText) {
        stockText.classList.remove('low', 'out');
        if (sp.SoLuong <= 0) stockText.classList.add('out');
        else if (sp.SoLuong <= 5) stockText.classList.add('low');
    }
    if (stockDisplay) {
        stockDisplay.textContent = sp.SoLuong > 0
            ? 'Số lượng: ' + sp.SoLuong + ' sản phẩm'
            : 'Hết hàng';
    }
    if (qtyInput) {
        qtyInput.setAttribute('max', sp.SoLuong);
        if (parseInt(qtyInput.value) > sp.SoLuong) {
            qtyInput.value = sp.SoLuong > 0 ? 1 : 1;
        }
    }
    if (btnAdd) btnAdd.disabled = sp.SoLuong <= 0;
    if (btnBuyNow) btnBuyNow.disabled = sp.SoLuong <= 0;

    const descBox = document.getElementById('product-desc-box');
    const descContent = document.getElementById('product-desc-content');
    const hasMoTa = sp.MoTa && sp.MoTa.trim() !== '' && sp.MoTa.trim() !== '<p><br></p>';
    if (descBox && descContent) {
        if (hasMoTa) {
            descContent.innerHTML = sp.MoTa;
            descBox.style.display = '';
        } else {
            descBox.style.display = 'none';
        }
    }
}

function renderRelatedList(list) {
    const section = document.getElementById('related-section');
    const listEl = document.getElementById('related-list');
    if (!listEl) return;

    if (!list || list.length === 0) {
        if (section) section.style.display = 'none';
        listEl.innerHTML = '';
        return;
    }

    if (section) section.style.display = '';
    listEl.innerHTML = list.map(renderRelatedCard).join('');
}

async function capNhatChiTietSanPham() {
    const dataMoi = await fetchJsonIfChanged('product-detail-data', productDetail);
    if (!dataMoi) return;

    productDetail = dataMoi;

    if (!productDetail.sanPham) {
        location.href = '/san-pham';
        return;
    }

    renderMainProduct(productDetail.sanPham);
    renderRelatedList(productDetail.sanPhamCungNhom);
}

async function addToCart(productId) {
    const qtyInput = document.getElementById('qty');
    const qty = parseInt(qtyInput.value) || 1;

    const formData = new FormData();
    formData.append('maSanPham', productId);
    formData.append('soLuong', qty);

    try {
        const response = await fetch('/gio-hang/them', {
            method: 'POST',
            body: formData
        });

        if (response.ok) {
            const data = await response.json();

            if (data.success) {
                alert('Đã thêm ' + qty + ' sản phẩm vào giỏ hàng!');

                const badge = document.querySelector('.cart-badge');
                if (badge) {
                    badge.textContent = data.newCount;
                    badge.style.display = 'inline-block';
                }

                if (data.newStock !== undefined) {
                    const stockDisplay = document.getElementById('stock-display');
                    const stockText = document.getElementById('stock-text');
                    const btnAdd = document.getElementById('btn-add-cart');
                    const btnBuyNow = document.getElementById('btn-buy-now');

                    qtyInput.setAttribute('max', data.newStock);
                    if (parseInt(qtyInput.value) > data.newStock) qtyInput.value = data.newStock;

                    if (stockText) {
                        stockText.classList.remove('low', 'out');
                        if (data.newStock <= 0) stockText.classList.add('out');
                        else if (data.newStock <= 5) stockText.classList.add('low');
                    }

                    if (data.newStock > 0) {
                        stockDisplay.textContent = 'Số lượng: ' + data.newStock + ' sản phẩm';
                    } else {
                        stockDisplay.textContent = 'Hết hàng';
                        btnAdd.disabled = true;
                        if (btnBuyNow) btnBuyNow.disabled = true;
                    }

                    if (productDetail && productDetail.sanPham) {
                        productDetail.sanPham.SoLuong = data.newStock;
                    }
                }
            } else if (data.requireLogin) {
                alert(data.message);
                window.location.href = '/dang-nhap';
            } else {
                alert(data.message || 'Có lỗi xảy ra khi thêm vào giỏ!');
            }
        } else {
            alert('Lỗi: Không tìm thấy chức năng thêm giỏ hàng trên Server!');
        }
    } catch (error) {
        console.error("Lỗi:", error);
        alert('Không thể kết nối đến server!');
    }
}

function buyNow(productId) {
    const qtyInput = document.getElementById('qty');
    const maxStock = parseInt(qtyInput?.max) || (productDetail?.sanPham?.SoLuong ?? 0);
    const qty = parseInt(qtyInput?.value) || 0;

    if (maxStock <= 0) {
        alert('Sản phẩm đã hết hàng!');
        return;
    }
    if (qty < 1) {
        alert('Vui lòng nhập số lượng tối thiểu là 1!');
        if (qtyInput) qtyInput.value = 1;
        return;
    }
    if (qty > maxStock) {
        alert(`Số lượng bạn nhập (${qty}) vượt quá tồn kho! Hiện chỉ còn ${maxStock} sản phẩm.`);
        if (qtyInput) qtyInput.value = maxStock;
        return;
    }

    window.location.href = `/thanh-toan?buyNow=true&maSanPham=${productId}&soLuong=${qty}`;
}

document.addEventListener('DOMContentLoaded', function () {
    const qtyInput = document.getElementById('qty');
    if (qtyInput) {
        qtyInput.addEventListener('change', function () {
            const maxStock = parseInt(qtyInput.max) || (productDetail?.sanPham?.SoLuong ?? 0);
            const val = parseInt(qtyInput.value) || 0;
            if (maxStock > 0 && val > maxStock) {
                alert(`Số lượng vượt quá tồn kho! Hiện chỉ còn ${maxStock} sản phẩm.`);
                qtyInput.value = maxStock;
            } else if (val < 1) {
                qtyInput.value = 1;
            }
        });
    }

    registerVisibilityRefresh(capNhatChiTietSanPham);
    registerPollingRefresh(capNhatChiTietSanPham, 3000);
});