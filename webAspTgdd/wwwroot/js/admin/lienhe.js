let danhSachLienHe = JSON.parse(document.getElementById('admin-contact-data').textContent);

async function kiemTraLienHeMoi() {
    const dataMoi = await fetchJsonIfChanged('admin-contact-data', danhSachLienHe);
    if (!dataMoi) return;

    danhSachLienHe = dataMoi;
    location.reload();
}

async function capNhatTrangThai(maLienHe, trangThaiMoi) {
    const formData = new FormData();
    formData.append('id', maLienHe);
    formData.append('trangThai', trangThaiMoi);

    try {
        const res = await fetch('/admin/lienHeAdmin/CapNhatTrangThai', {
            method: 'POST',
            body: formData
        });
        const data = await res.json();

        if (data.success) {
            const selectElement = document.querySelector(`select[onchange="capNhatTrangThai(${maLienHe}, this.value)"]`);
            if (selectElement) {
                if (trangThaiMoi === 'chua_xu_ly') {
                    selectElement.classList.remove('text-success', 'border-success');
                    selectElement.classList.add('text-warning', 'border-warning');
                } else {
                    selectElement.classList.remove('text-warning', 'border-warning');
                    selectElement.classList.add('text-success', 'border-success');
                }
            }
        } else {
            alert('Cập nhật thất bại!');
        }
    } catch (error) {
        console.error(error);
        alert('Lỗi kết nối!');
    }
}

document.addEventListener('DOMContentLoaded', function () {
    registerVisibilityRefresh(kiemTraLienHeMoi);
    registerPollingRefresh(kiemTraLienHeMoi, 3000);
});