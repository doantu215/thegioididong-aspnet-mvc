let danhSachKhachHang = JSON.parse(document.getElementById('admin-customer-data').textContent);

function getStatusInfo(trangThai) {
    if (trangThai === 'cho_xac_nhan') return { text: "Chờ xác nhận", class: "status-cho" };
    if (trangThai === 'dang_dong_hang') return { text: "Đang đóng hàng", class: "status-dong-hang" };
    if (trangThai === 'dang_giao') return { text: "Đang giao hàng", class: "status-dang-giao" };
    if (trangThai === 'da_giao') return { text: "Giao thành công", class: "status-da-giao" };
    return { text: "Không xác định", class: "bg-secondary text-white" };
}

async function xemDonHang(maUser, hoTen) {
    document.getElementById('tenKhachHang').textContent = hoTen;
    const khung = document.getElementById('khungDonHang');
    const tbody = document.getElementById('bodyDonHang');

    khung.style.display = 'block';
    tbody.innerHTML = '<tr><td colspan="5" class="text-center py-4 text-muted">Đang tải dữ liệu...</td></tr>';

    try {
        const response = await fetch('/admin/khachHangAdmin/GetDonHangsByUser?maUser=' + maUser);
        const data = await response.json();

        tbody.innerHTML = '';

        if (data.length === 0) {
            tbody.innerHTML = '<tr><td colspan="5" class="text-center py-4 text-muted">Khách hàng này chưa có đơn hàng nào.</td></tr>';
            return;
        }

        data.forEach(don => {
            let totalFormat = new Intl.NumberFormat('vi-VN').format(don.tongThanhToan) + 'đ';
            let dateObj = new Date(don.ngayDat);
            let dateStr = dateObj.toLocaleString('vi-VN');

            let status = getStatusInfo(don.trangThai);

            tbody.innerHTML += `
                <tr>
                    <td class="px-4 fw-bold text-primary">#${don.maDonHang}</td>
                    <td>${dateStr}</td>
                    <td class="fw-bold text-danger">${totalFormat}</td>
                    <td><span class="status-badge ${status.class}">${status.text}</span></td>
                    <td class="text-center">
                        <button class="btn btn-sm btn-xem-chi-tiet fw-semibold" onclick="xemChiTietDon(${don.maDonHang})">
                            <i class="bi bi-eye"></i> Xem chi tiết
                        </button>
                    </td>
                </tr>
            `;
        });
    } catch (error) {
        console.error(error);
        tbody.innerHTML = '<tr><td colspan="5" class="text-center py-4 text-danger">Lỗi tải dữ liệu!</td></tr>';
    }
}

async function xemChiTietDon(maDonHang) {
    try {
        const response = await fetch('/admin/donHangAdmin/ChiTiet/' + maDonHang);
        if (!response.ok) throw new Error('Lỗi tải dữ liệu');

        const data = await response.json();

        document.getElementById('modalMaDon').textContent = '#' + data.maDonHang;
        document.getElementById('modalNguoiNhan').textContent = data.nguoiNhan;
        document.getElementById('modalSDT').textContent = data.soDienThoai;
        document.getElementById('modalDiaChi').textContent = data.diaChi;
        document.getElementById('modalPTTT').textContent = data.phuongThucThanhToan === 'cod' ? 'Thanh toán khi nhận hàng' : 'Chuyển khoản';
        document.getElementById('modalNgayDat').textContent = new Date(data.ngayDat).toLocaleString('vi-VN');

        let status = getStatusInfo(data.trangThai);
        let spanTrangThai = document.getElementById('modalTrangThai');
        spanTrangThai.textContent = status.text;
        spanTrangThai.className = `status-badge ${status.class}`;

        const tbody = document.getElementById('modalDanhSachSP');
        tbody.innerHTML = '';

        data.chiTiet.forEach(sp => {
            let anh = sp.anh ? sp.anh : "https://via.placeholder.com/50";
            let thanhTien = new Intl.NumberFormat('vi-VN').format(sp.donGia * sp.soLuong) + 'đ';
            let donGiaFormat = new Intl.NumberFormat('vi-VN').format(sp.donGia) + 'đ';

            tbody.innerHTML += `
                <tr>
                    <td class="px-3">
                        <div class="d-flex align-items-center gap-2">
                            <img src="${anh}" style="width: 40px; height: 40px; object-fit: cover; border-radius: 5px;">
                            <div>
                                <div class="fw-semibold text-dark">${sp.tenSanPham}</div>
                                <div class="text-muted small">${donGiaFormat}</div>
                            </div>
                        </div>
                    </td>
                    <td class="text-center fw-bold text-danger">x${sp.soLuong}</td>
                    <td class="text-end fw-semibold px-3">${thanhTien}</td>
                </tr>
            `;
        });

        document.getElementById('modalTamTinh').textContent = new Intl.NumberFormat('vi-VN').format(data.tongTienSanPham) + 'đ';
        document.getElementById('modalPhiShip').textContent = new Intl.NumberFormat('vi-VN').format(data.phiVanChuyen) + 'đ';
        document.getElementById('modalTongCong').textContent = new Intl.NumberFormat('vi-VN').format(data.tongThanhToan) + 'đ';

        var myModal = new bootstrap.Modal(document.getElementById('modalChiTietDonHang'));
        myModal.show();

    } catch (error) {
        console.error(error);
        alert('Không thể tải chi tiết đơn hàng!');
    }
}

async function kiemTraKhachHangMoi() {
    const dataMoi = await fetchJsonIfChanged('admin-customer-data', danhSachKhachHang);
    if (!dataMoi) return;

    danhSachKhachHang = dataMoi;
    location.reload();
}

document.addEventListener('DOMContentLoaded', function () {
    registerVisibilityRefresh(kiemTraKhachHangMoi);
    registerPollingRefresh(kiemTraKhachHangMoi, 3000);
});