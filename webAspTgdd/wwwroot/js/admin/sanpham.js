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

        modalEl.addEventListener('show.bs.modal', function () {
            if (form.dataset.quillInit) return;
            form.dataset.quillInit = '1';

            let actionUrl = form.getAttribute('action');
            let id = actionUrl.split('/').pop();
            let editorDiv = document.getElementById('editorSua_' + id);
            let inputHidden = document.getElementById('inputMoTaSua_' + id);

            if (editorDiv && inputHidden) {
                var quill = new Quill(editorDiv, { theme: 'snow' });
                if (inputHidden.value) {
                    quill.root.innerHTML = inputHidden.value;
                }
                form.addEventListener('submit', function() {
                    inputHidden.value = quill.root.innerHTML;
                });
            }
        }, { once: true });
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