let danhSachSanPhamAdmin = JSON.parse(document.getElementById('admin-product-data').textContent);

function initQuillEditors() {
    if (document.getElementById('editorThem')) {
        var quillThem = new Quill('#editorThem', { theme: 'snow' });
        document.getElementById('formThem').addEventListener('submit', function() {
            document.getElementById('inputMoTaThem').value = quillThem.root.innerHTML;
        });
    }

    document.querySelectorAll('.form-sua').forEach(function(form) {
        const modalEl = form.closest('.modal');
        if (!modalEl) return;

        let quillInstance = null;
        let inputHiddenRef = null;

        modalEl.addEventListener('show.bs.modal', function () {
            if (form.dataset.quillInit) return;
            form.dataset.quillInit = '1';

            let actionUrl = form.getAttribute('action');
            let id = actionUrl.split('/').pop();
            let editorDiv = document.getElementById('editorSua_' + id);
            inputHiddenRef = document.getElementById('inputMoTaSua_' + id);

            if (editorDiv && inputHiddenRef) {
                quillInstance = new Quill(editorDiv, { theme: 'snow' });
                if (inputHiddenRef.value) {
                    quillInstance.root.innerHTML = inputHiddenRef.value;
                }
            }
        }, { once: true });

        form.addEventListener('submit', async function (e) {
            e.preventDefault();
            if (quillInstance && inputHiddenRef) {
                inputHiddenRef.value = quillInstance.root.innerHTML;
            }

            const btn = form.querySelector('button[type="submit"]');
            const oldHtml = btn ? btn.innerHTML : '';
            if (btn) {
                btn.disabled = true;
                btn.innerHTML = '<span class="spinner-border spinner-border-sm"></span> Đang lưu...';
            }

            try {
                const formData = new FormData(form);
                const fileInput = form.querySelector('input[type="file"]');
                if (fileInput && fileInput.files.length > 0) {
                    let f = fileInput.files[0];
                    if (f.type.startsWith('image/') && typeof nenAnh === 'function') {
                        f = await nenAnh(f);
                    }
                    formData.set(fileInput.name, f);
                }

                const res = await fetch(form.getAttribute('action'), {
                    method: 'POST',
                    headers: { 'X-Requested-With': 'XMLHttpRequest' },
                    body: formData
                });

                const contentType = res.headers.get('content-type') || '';
                if (!contentType.includes('application/json')) {
                    location.reload();
                    return;
                }

                const json = await res.json();
                if (json.success) {
                    const id = form.getAttribute('action').split('/').pop();
                    const triggerBtn = document.querySelector(`button[data-bs-target="#modalSua_${id}"]`);
                    const tr = triggerBtn ? triggerBtn.closest('tr') : null;
                    if (tr) {
                        const tds = tr.querySelectorAll('td');
                        if (json.anh && tds[1]) {
                            tds[1].innerHTML = `<img src="${json.anh}" class="img-thumbnail" style="width:50px; height:50px; object-fit:contain;" loading="lazy" decoding="async" />`;
                        }
                        if (tds[2]) tds[2].textContent = formData.get('TenSanPham') || '';
                        const nhomSel = form.querySelector('select[name="MaNhom"]');
                        if (nhomSel && tds[3]) tds[3].textContent = nhomSel.selectedOptions[0]?.textContent || '';
                        if (tds[4]) tds[4].textContent = formData.get('SoLuong') || '0';
                        if (tds[5]) tds[5].textContent = Number(formData.get('DonGia') || 0).toLocaleString('en-US');
                        const isHot = form.querySelector('input[name="LaHot"]')?.checked;
                        if (tds[6]) {
                            tds[6].innerHTML = isHot
                                ? '<span class="badge bg-danger">Hot</span>'
                                : '<span class="badge bg-secondary">Thường</span>';
                        }
                    }

                    const modalInstance = bootstrap.Modal.getInstance(modalEl);
                    if (modalInstance) modalInstance.hide();
                    if (fileInput) fileInput.value = '';
                } else {
                    alert('Cập nhật thất bại!');
                }
            } catch (err) {
                console.error(err);
                alert('Lỗi kết nối khi lưu sản phẩm!');
            } finally {
                if (btn) {
                    btn.disabled = false;
                    btn.innerHTML = oldHtml;
                }
            }
        });
    });
}

function initPagination() {
    const rowsPerPage = 10;
    const tableBody = document.getElementById('productTableBody');
    const rows = tableBody.querySelectorAll('.product-row');
    const pagination = document.getElementById('pagination');
    const totalRows = rows.length;

    if (totalRows > rowsPerPage) {
        const totalPages = Math.ceil(totalRows / rowsPerPage);

        function showPage(page) {
            rows.forEach(row => row.style.display = 'none');
            const start = (page - 1) * rowsPerPage;
            const end = start + rowsPerPage;
            for (let i = start; i < end && i < totalRows; i++) {
                rows[i].style.display = '';
            }

            pagination.innerHTML = '';
            for (let i = 1; i <= totalPages; i++) {
                let li = document.createElement('li');
                li.className = `page-item ${i === page ? 'active' : ''}`;
                li.innerHTML = `<a class="page-link" href="#">${i}</a>`;
                li.onclick = (e) => { e.preventDefault(); showPage(i); };
                pagination.appendChild(li);
            }
        }
        showPage(1);
    }
}

async function kiemTraSanPhamMoiAdmin() {
    const dataMoi = await fetchJsonIfChanged('admin-product-data', danhSachSanPhamAdmin);
    if (!dataMoi) return;

    danhSachSanPhamAdmin = dataMoi;
    location.reload();
}

document.addEventListener('DOMContentLoaded', function () {
    initQuillEditors();
    initPagination();

    registerVisibilityRefresh(kiemTraSanPhamMoiAdmin);
    registerPollingRefresh(kiemTraSanPhamMoiAdmin, 5000);
});