let danhSachDonHang = JSON.parse(document.getElementById('user-order-data').textContent);

function renderDanhSachDonHang(list) {
    const container = document.getElementById('order-list');
    if (!container) return;

    if (list.length === 0) {
        location.reload();
        return;
    }

    container.innerHTML = list.map(item => {
        let statusClass = "status-cho";
        let statusText = "Chờ xác nhận";
        if (item.TrangThai === "dang_dong_hang") { statusClass = "status-dong-hang"; statusText = "Đang đóng hàng"; }
        else if (item.TrangThai === "dang_giao") { statusClass = "status-dang-giao"; statusText = "Đang giao hàng"; }
        else if (item.TrangThai === "da_giao") { statusClass = "status-da-giao"; statusText = "Giao hàng thành công"; }
        else if (item.TrangThai === "da_huy") { statusClass = "status-huy"; statusText = "Đã hủy"; }

        let btnHuy = item.TrangThai === "cho_xac_nhan" ?
            `<button type="button" class="btn btn-huy" onclick="huyDonHang(${item.MaDonHang})">Hủy đơn</button>` : '';

        return `
            <div class="col-12 mb-4" id="order-${item.MaDonHang}">
                <div class="order-card">
                    <div class="order-header d-flex justify-content-between align-items-center flex-wrap gap-3 p-4">
                        <div>
                            <span class="fw-bold fs-5 text-dark me-3">Đơn hàng #${item.MaDonHang}</span>
                            <span class="text-muted" style="font-size: 14px;">
                                <i class="bi bi-clock me-1"></i> ${new Date(item.NgayDat).toLocaleString('vi-VN')}
                            </span>
                        </div>
                        <span class="status-badge ${statusClass}">${statusText}</span>
                    </div>
                    
                    <div class="order-body p-4 pt-0">
                        <div class="row align-items-center">
                            <div class="col-md-8 mb-3 mb-md-0">
                                <div class="row">
                                    <div class="col-sm-6 mb-2">
                                        <div class="info-label">Người nhận</div>
                                        <div class="info-value">${item.NguoiNhan} - ${item.SoDienThoai}</div>
                                    </div>
                                    <div class="col-sm-6">
                                        <div class="info-label">Địa chỉ giao hàng</div>
                                        <div class="info-value"><i class="bi bi-geo-alt text-muted me-1"></i> ${item.DiaChi}</div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-4 text-md-end">
                                <div class="info-label mb-1">Tổng thanh toán</div>
                                <div class="total-price mb-3">${formatNumber(item.TongThanhToan)}đ</div>
                                
                                <div class="d-flex justify-content-md-end align-items-center gap-2">
                                    <a href="/tai-khoan/chi-tiet-don-hang/${item.MaDonHang}" class="btn btn-primary btn-detail">
                                        Xem chi tiết
                                    </a>
                                    ${btnHuy}
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        `;
    }).join('');
}

async function kiemTraDonHangMoi() {
    const dataMoi = await fetchJsonIfChanged('user-order-data', danhSachDonHang);
    if (!dataMoi) return;

    danhSachDonHang = dataMoi;
    renderDanhSachDonHang(danhSachDonHang);
}

async function huyDonHang(maDonHang) {
    if (!confirm('Bạn có chắc chắn muốn hủy đơn hàng này không? Số lượng sản phẩm sẽ được hoàn lại kho.')) return;

    const formData = new FormData();
    formData.append('id', maDonHang);

    try {
        const response = await fetch('/don-hang/huydonhang', { method: 'POST', body: formData });
        const data = await response.json();

        if (data.success) {
            danhSachDonHang = danhSachDonHang.filter(x => x.MaDonHang !== maDonHang);
            renderDanhSachDonHang(danhSachDonHang);
        } else {
            alert('Không thể hủy đơn hàng này!');
        }
    } catch (error) {
        alert('Có lỗi kết nối đến server!');
    }
}

document.addEventListener('DOMContentLoaded', function () {
    registerVisibilityRefresh(kiemTraDonHangMoi);
    registerPollingRefresh(kiemTraDonHangMoi, 3000);
});