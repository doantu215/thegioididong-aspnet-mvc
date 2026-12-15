let danhSachDonHangAdmin = JSON.parse(document.getElementById('admin-order-data').textContent);

async function kiemTraDonHangMoiAdmin() {
    const dataMoi = await smoothSwapIfChanged('admin-order-data', danhSachDonHangAdmin, 'table tbody');
    if (!dataMoi) return;
    danhSachDonHangAdmin = dataMoi;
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

function xuatHoaDonPdf() {
    const maDon = document.getElementById('modalMaDon')?.textContent || '';
    const nguoiNhan = document.getElementById('modalNguoiNhan')?.textContent || '';
    const sdt = document.getElementById('modalSDT')?.textContent || '';
    const diaChi = document.getElementById('modalDiaChi')?.textContent || '';
    const ghiChu = document.getElementById('modalGhiChu')?.textContent || 'Không có';
    const pttt = document.getElementById('modalPTTT')?.textContent || '';
    const ngayDat = document.getElementById('modalNgayDat')?.textContent || '';
    const trangThai = document.getElementById('modalTrangThai')?.textContent || '';
    const tamTinh = document.getElementById('modalTamTinh')?.textContent || '0đ';
    const phiShip = document.getElementById('modalPhiShip')?.textContent || '0đ';
    const tongCong = document.getElementById('modalTongCong')?.textContent || '0đ';

    const rowsHtml = Array.from(document.querySelectorAll('#modalDanhSachSP tr')).map((tr, idx) => {
        const imgSrc = tr.querySelector('img')?.src || '';
        const ten = tr.querySelector('.fw-semibold')?.textContent || '';
        const gia = tr.querySelector('.text-muted.small')?.textContent || '';
        const sl = tr.children[1]?.textContent?.trim() || '';
        const tt = tr.children[2]?.textContent?.trim() || '';
        const imgHtml = imgSrc ? `<img src="${imgSrc}" style="width:42px;height:42px;object-fit:contain;border-radius:4px;border:1px solid #eee;flex-shrink:0;" />` : '';
        return `<tr>
            <td style="text-align:center;">${idx + 1}</td>
            <td>
                <div style="display:flex;align-items:center;gap:10px;">
                    ${imgHtml}
                    <div>
                        <div style="font-weight:600;">${ten}</div>
                        <div style="font-size:12px;color:#666;">Đơn giá: ${gia}</div>
                    </div>
                </div>
            </td>
            <td style="text-align:center;">${sl}</td>
            <td style="text-align:right;font-weight:600;">${tt}</td>
        </tr>`;
    }).join('');

    const w = window.open('', '_blank', 'width=850,height=700');
    if (!w) { alert('Vui lòng cho phép mở cửa sổ bật lên (pop-up) để xuất PDF!'); return; }

    w.document.write(`<!DOCTYPE html>
<html lang="vi">
<head>
<meta charset="utf-8" />
<title>Hóa đơn ${maDon} - TechStore</title>
<style>
    body { font-family: Arial, sans-serif; color: #222; padding: 28px; max-width: 780px; margin: 0 auto; }
    .header { display: flex; justify-content: space-between; border-bottom: 2px solid #0d6efd; padding-bottom: 12px; margin-bottom: 18px; }
    .brand { font-size: 22px; font-weight: 700; color: #0d6efd; }
    .title { text-align: center; font-size: 20px; font-weight: 700; margin: 14px 0 18px; text-transform: uppercase; }
    .info { display: flex; justify-content: space-between; gap: 20px; margin-bottom: 18px; font-size: 14px; line-height: 1.6; }
    .info div { flex: 1; }
    table { width: 100%; border-collapse: collapse; margin-top: 10px; font-size: 14px; }
    th, td { border: 1px solid #dee2e6; padding: 10px; vertical-align: middle; }
    th { background: #f1f3f5; }
    .summary { width: 320px; margin-left: auto; margin-top: 16px; font-size: 14px; }
    .summary .row { display: flex; justify-content: space-between; padding: 5px 0; }
    .summary .total { border-top: 2px solid #222; margin-top: 6px; padding-top: 8px; font-size: 17px; font-weight: 700; color: #dc3545; }
    .footer { margin-top: 36px; text-align: center; font-size: 13px; color: #666; }
    @media print { body { padding: 0; } }
</style>
</head>
<body>
    <div class="header">
        <div>
            <div class="brand">TechStore - TGDD</div>
            <div style="font-size:13px;color:#555;">Hệ thống bán lẻ thiết bị công nghệ</div>
        </div>
        <div style="text-align:right;font-size:13px;">
            <div><strong>Mã đơn:</strong> ${maDon}</div>
            <div><strong>Ngày đặt:</strong> ${ngayDat}</div>
        </div>
    </div>
    <div class="title">HÓA ĐƠN BÁN HÀNG</div>
    <div class="info">
        <div>
            <div><strong>Người nhận:</strong> ${nguoiNhan}</div>
            <div><strong>Điện thoại:</strong> ${sdt}</div>
            <div><strong>Địa chỉ:</strong> ${diaChi}</div>
            <div><strong>Ghi chú:</strong> ${ghiChu}</div>
        </div>
        <div>
            <div><strong>Phương thức TT:</strong> ${pttt}</div>
        </div>
    </div>
    <table>
        <thead>
            <tr>
                <th style="width:45px;">STT</th>
                <th>Sản phẩm</th>
                <th style="width:70px;">SL</th>
                <th style="width:140px;text-align:right;">Thành tiền</th>
            </tr>
        </thead>
        <tbody>${rowsHtml}</tbody>
    </table>
    <div class="summary">
        <div class="row"><span>Tạm tính:</span><span>${tamTinh}</span></div>
        <div class="row"><span>Phí vận chuyển:</span><span>${phiShip}</span></div>
        <div class="row total"><span>Tổng cộng:</span><span>${tongCong}</span></div>
    </div>
    <div class="footer">Cảm ơn quý khách đã mua hàng tại TechStore!</div>
    <script>window.onload = function () { window.print(); };<\/script>
</body>
</html>`);
    w.document.close();
}