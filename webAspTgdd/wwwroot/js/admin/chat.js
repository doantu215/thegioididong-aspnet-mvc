let adminChatData = JSON.parse(document.getElementById('admin-chat-data').textContent);

const chatBox = document.getElementById('chatBox');
if (chatBox) chatBox.scrollTop = chatBox.scrollHeight;

function updateFileName() {
    const file = document.getElementById('fileDinhKem').files[0];
    document.getElementById('fileName').innerText = file ? "Đã chọn: " + file.name : "";
}

const form = document.getElementById('chatForm');
if (form) {
    form.addEventListener('submit', async function(e) {
        e.preventDefault();
        const maUser = document.getElementById('maUser').value;
        const noiDung = document.getElementById('noiDung').value;
        const fileInput = document.getElementById('fileDinhKem');
        const btnSend = document.getElementById('btnSend');
        const originalText = btnSend.innerHTML;

        if (noiDung.trim() === "" && fileInput.files.length === 0) return;

        btnSend.innerHTML = '<i class="bi bi-hourglass-split"></i>';
        btnSend.disabled = true;

        const formData = new FormData();
        formData.append('maUser', maUser);
        formData.append('noiDung', noiDung);
        if (fileInput.files.length > 0) {
            let f = fileInput.files[0];
            if (f.type.startsWith('image/') && typeof nenAnh === 'function') {
                f = await nenAnh(f);
            }
            formData.append('fileDinhKem', f);
        }

        try {
            const res = await fetch('/admin/chat/Send', { method: 'POST', body: formData });
            const data = await res.json();

            if (data.success) {
                document.getElementById('noiDung').value = '';
                fileInput.value = '';
                document.getElementById('fileName').innerText = '';
                location.reload();
            } else {
                alert('Có lỗi xảy ra!');
                btnSend.innerHTML = originalText;
                btnSend.disabled = false;
            }
        } catch (error) {
            console.error(error);
            alert('Lỗi kết nối!');
            btnSend.innerHTML = originalText;
            btnSend.disabled = false;
        }
    });
}

async function kiemTraChatMoi() {
    const dataMoi = await fetchJsonIfChanged('admin-chat-data', adminChatData);
    if (!dataMoi) return;

    adminChatData = dataMoi;
    location.reload();
}

document.addEventListener('DOMContentLoaded', function () {
    registerVisibilityRefresh(kiemTraChatMoi);
    registerPollingRefresh(kiemTraChatMoi, 2000, true);
});