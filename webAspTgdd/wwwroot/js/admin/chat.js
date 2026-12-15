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
                const hadFile = fileInput.files.length > 0;
                const sentText = noiDung.trim();
                document.getElementById('noiDung').value = '';
                fileInput.value = '';
                document.getElementById('fileName').innerText = '';
                btnSend.innerHTML = originalText;
                btnSend.disabled = false;

                if (!hadFile && sentText && chatBox) {
                    const now = new Date();
                    const timeStr = String(now.getHours()).padStart(2, '0') + ':' + String(now.getMinutes()).padStart(2, '0');
                    const div = document.createElement('div');
                    div.className = 'd-flex justify-content-end mb-3';
                    div.innerHTML = `<div class="bg-primary text-white p-3 rounded-3 shadow-sm" style="max-width:75%;"><div>${sentText.replace(/&/g,'&amp;').replace(/</g,'&lt;').replace(/>/g,'&gt;')}</div><div class="text-end opacity-75 mt-1" style="font-size:11px;">${timeStr}</div></div>`;
                    chatBox.appendChild(div);
                    chatBox.scrollTop = chatBox.scrollHeight;
                    const dataMoi = await fetchJsonIfChanged('admin-chat-data', adminChatData);
                    if (dataMoi) adminChatData = dataMoi;
                } else {
                    location.reload();
                }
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
    try {
        const res = await fetch(window.location.pathname + window.location.search, {
            method: 'GET',
            cache: 'no-store',
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        });
        if (!res.ok) return;
        const html = await res.text();
        const doc = new DOMParser().parseFromString(html, 'text/html');
        const dataEl = doc.getElementById('admin-chat-data');
        if (!dataEl) return;
        const dataMoi = JSON.parse(dataEl.textContent);
        if (JSON.stringify(dataMoi) === JSON.stringify(adminChatData)) return;

        adminChatData = dataMoi;
        const newChatBox = doc.getElementById('chatBox');
        if (newChatBox && chatBox) {
            chatBox.innerHTML = newChatBox.innerHTML;
            chatBox.scrollTop = chatBox.scrollHeight;
        }
    } catch {}
}

document.addEventListener('DOMContentLoaded', function () {
    registerVisibilityRefresh(kiemTraChatMoi);
    registerPollingRefresh(kiemTraChatMoi, 2000, true);
});