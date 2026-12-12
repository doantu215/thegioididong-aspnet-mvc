let danhSachDonHangAdmin = JSON.parse(document.getElementById('admin-order-data').textContent);

async function kiemTraDonHangMoiAdmin() {
    const dataMoi = await fetchJsonIfChanged('admin-order-data', danhSachDonHangAdmin);
    if (!dataMoi) return;

    danhSachDonHangAdmin = dataMoi;
    location.reload();
}

async function xemChiTiet(maDonHang) {
    try {
        const response = await fetch('/admin/donHangAdmin/ChiTiet/' + maDonHang);
        if (!response.ok) throw new Error('Lỗi tải dữ liệu');

        const data = await response.json();

        document.getElementById('modalMaDon').textContent = '#' + data.maDonHang;
        document.getElementById('modalNguoiNhan').textContent = data.nguoiNhan;
        document.getElementById('modalSDT').textContent = data.soDienThoai;
        document.getElementById('modalDiaChi').textContent = data.diaChi;
        document.getElementById('modalGhiChu').textContent = data.ghiChu || 'Không có';
        document.getElementById('modalPTTT').textContent = data.phuongThucThanhToan === 'cod' ? 'Thanh toán khi nhận hàng' : 'Chuyển khoản';

        const dateObj = new Date(data.ngayDat);
        document.getElementById('modalNgayDat').textContent = dateObj.toLocaleString('vi-VN');

        let statusText = data.trangThai === 'cho_xac_nhan' ? "Chờ xác nhận" :
            data.trangThai === 'dang_dong_hang' ? "Đang đóng hàng" :
                data.trangThai === 'dang_giao' ? "Đang giao hàng" : "Giao thành công";
        document.getElementById('modalTrangThai').textContent = statusText;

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

        var myModal = new bootstrap.Modal(document.getElementById('modalChiTiet'));
        myModal.show();

    } catch (error) {
        console.error(error);
        alert('Không thể tải chi tiết đơn hàng!');
    }
}

async function capNhatTrangThai(maDonHang, selectElement) {
    const trangThaiMoi = selectElement.value;
    selectElement.disabled = true;

    const formData = new FormData();
    formData.append('id', maDonHang);
    formData.append('trangThai', trangThaiMoi);

    try {
        const response = await fetch('/admin/donHangAdmin/CapNhatTrangThai', {
            method: 'POST',
            body: formData
        });

        const data = await response.json();

        if (data.success) {
            const badge = document.getElementById('badge-' + maDonHang);
            let newText = "";
            let newClass = "status-badge ";

            if (trangThaiMoi === 'cho_xac_nhan') { newText = "Chờ xác nhận"; newClass += "status-cho"; }
            else if (trangThaiMoi === 'dang_dong_hang') { newText = "Đang đóng hàng"; newClass += "status-dong-hang"; }
            else if (trangThaiMoi === 'dang_giao') { newText = "Đang giao hàng"; newClass += "status-dang-giao"; }
            else if (trangThaiMoi === 'da_giao') { newText = "Giao thành công"; newClass += "status-da-giao"; }

            if (badge) {
                badge.textContent = newText;
                badge.className = newClass;
            }

            danhSachDonHangAdmin.forEach(dh => {
                if (dh.MaDonHang === maDonHang) dh.TrangThai = trangThaiMoi;
            });

        } else {
            alert('Có lỗi xảy ra khi cập nhật!');
            location.reload();
        }
    } catch (error) {
        alert('Lỗi kết nối đến server!');
        location.reload();
    } finally {
        selectElement.disabled = false;
    }
}

document.addEventListener('DOMContentLoaded', function () {
    registerVisibilityRefresh(kiemTraDonHangMoiAdmin);
    registerPollingRefresh(kiemTraDonHangMoiAdmin, 3000);
});