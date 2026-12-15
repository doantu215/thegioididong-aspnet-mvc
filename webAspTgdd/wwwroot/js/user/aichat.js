// aichat.js - Trợ lý ảo AI TechStore (Groq) 2 luồng: Tư vấn sản phẩm (SQL) & Chat tự do
(function () {
    if (window.location.pathname.startsWith('/admin')) return;

    const style = document.createElement('style');
    style.textContent = `
        #aiChatBtn {
            position: fixed; bottom: 24px; right: 24px; z-index: 9998;
            width: 58px; height: 58px; border-radius: 50%; border: none;
            background: linear-gradient(135deg, #0d6efd, #198754); color: #fff;
            box-shadow: 0 6px 20px rgba(13, 110, 253, .38); cursor: pointer;
            display: flex; align-items: center; justify-content: center; font-size: 26px;
        }
        #aiChatBox {
            position: fixed; bottom: 92px; right: 24px; z-index: 9999;
            width: 370px; max-width: calc(100vw - 32px); height: 520px; max-height: calc(100vh - 120px);
            background: #fff; border-radius: 16px; overflow: hidden;
            box-shadow: 0 12px 36px rgba(0,0,0,.22); display: none; flex-direction: column;
            border: 1px solid #e5e7eb; font-family: system-ui, -apple-system, sans-serif;
        }
        #aiChatBox.open { display: flex; }
        .ai-header {
            background: linear-gradient(135deg, #198754, #0d6efd); color: #fff;
            padding: 12px 16px; display: flex; align-items: center; justify-content: space-between;
        }
        .ai-header-title { display: flex; align-items: center; gap: 10px; }
        .ai-avatar {
            width: 34px; height: 34px; border-radius: 50%; background: rgba(255,255,255,.22);
            display: flex; align-items: center; justify-content: center; font-weight: 700; font-size: 14px;
        }
        .ai-modes {
            display: flex; gap: 6px; padding: 8px 10px; background: #f8fafc; border-bottom: 1px solid #e5e7eb;
        }
        .ai-mode-btn {
            flex: 1; border: 1px solid #cbd5e1; background: #fff; color: #334155;
            border-radius: 8px; padding: 6px 8px; font-size: 12px; font-weight: 600; cursor: pointer;
        }
        .ai-mode-btn.active {
            background: #0d6efd; color: #fff; border-color: #0d6efd;
        }
        .ai-messages {
            flex: 1; overflow-y: auto; padding: 12px; background: #f1f5f9; display: flex; flex-direction: column; gap: 10px;
        }
        .ai-msg {
            max-width: 85%; padding: 9px 12px; border-radius: 12px; font-size: 13.5px; line-height: 1.5; white-space: pre-wrap; word-break: break-word;
        }
        .ai-msg.bot { background: #fff; color: #1e293b; align-self: flex-start; border: 1px solid #e2e8f0; }
        .ai-msg.user { background: #0d6efd; color: #fff; align-self: flex-end; }
        .ai-msg a { color: #0d6efd; font-weight: 600; text-decoration: underline; }
        .ai-suggestions {
            display: flex; flex-wrap: wrap; gap: 6px; padding: 6px 10px; background: #f8fafc; border-top: 1px solid #e5e7eb;
        }
        .ai-chip {
            font-size: 11.5px; background: #e0f2fe; color: #0369a1; border: none;
            border-radius: 20px; padding: 4px 10px; cursor: pointer;
        }
        .ai-input-wrap {
            display: flex; gap: 8px; padding: 10px; background: #fff; border-top: 1px solid #e5e7eb;
        }
        .ai-input-wrap input {
            flex: 1; border: 1px solid #cbd5e1; border-radius: 20px; padding: 8px 14px; font-size: 13.5px; outline: none;
        }
        .ai-input-wrap button {
            width: 38px; height: 38px; border-radius: 50%; border: none;
            background: #0d6efd; color: #fff; cursor: pointer; display: flex; align-items: center; justify-content: center;
        }
        .ai-online-dot {
            display: inline-block; width: 8px; height: 8px; border-radius: 50%;
            background: #4ade80; box-shadow: 0 0 6px #4ade80, 0 0 12px #22c55e;
            margin-right: 4px; vertical-align: middle;
        }
    `;
    document.head.appendChild(style);

    const wrap = document.createElement('div');
    wrap.innerHTML = `
        <button id="aiChatBtn" title="Trợ lý ảo AI TechStore"><i class="bi bi-chat-dots-fill"></i></button>
        <div id="aiChatBox">
            <div class="ai-header">
                <div class="ai-header-title">
                    <div class="ai-avatar">AI</div>
                    <div>
                        <div style="font-weight:700;font-size:14px;">Trợ lý ảo TechStore</div>
                        <div style="font-size:11.5px;opacity:.95;"><span class="ai-online-dot"></span>Trực tuyến</div>
                    </div>
                </div>
                <button id="aiChatClose" style="background:none;border:none;color:#fff;font-size:18px;cursor:pointer;">✕</button>
            </div>
            <div class="ai-modes">
                <button type="button" class="ai-mode-btn active" data-mode="sanpham">🛍️ Tư vấn sản phẩm</button>
                <button type="button" class="ai-mode-btn" data-mode="tudo">💬 Chat tự do</button>
            </div>
            <div class="ai-messages" id="aiMessages">
                <div class="ai-msg bot">Xin chào! Mình là Trợ lý AI của <b>TechStore</b> 👋\nBạn đang ở chế độ <b>Tư vấn sản phẩm</b> (lấy dữ liệu thật từ kho). Bạn cần tìm điện thoại, laptop, phụ kiện hay hỏi địa chỉ cửa hàng nào?</div>
            </div>
            <div class="ai-suggestions" id="aiSuggestions">
                <button type="button" class="ai-chip">Sản phẩm HOT hiện tại?</button>
                <button type="button" class="ai-chip">Điện thoại dưới 20 triệu</button>
                <button type="button" class="ai-chip">Địa chỉ cửa hàng?</button>
            </div>
            <div id="aiImgPreviewWrap" style="display:none;padding:6px 10px;background:#f8fafc;border-top:1px solid #e5e7eb;flex-wrap:wrap;gap:6px;align-items:center;"></div>
            <form class="ai-input-wrap" id="aiChatForm">
                <input type="file" id="aiChatFile" accept="image/*" multiple style="display:none;" />
                <button type="button" id="aiChatImgBtn" title="Gửi nhiều ảnh" style="background:#f1f5f9;color:#334155;border:1px solid #cbd5e1;"><i class="bi bi-images"></i></button>
                <input type="text" id="aiChatInput" placeholder="Hỏi về sản phẩm, giá, địa chỉ..." autocomplete="off" />
                <button type="submit" id="aiChatSend"><i class="bi bi-send-fill"></i></button>
            </form>
        </div>
    `;
    document.body.appendChild(wrap);

    let currentMode = 'sanpham';
    let selectedImages = [];
    const box = document.getElementById('aiChatBox');
    const msgs = document.getElementById('aiMessages');
    const input = document.getElementById('aiChatInput');
    const sugg = document.getElementById('aiSuggestions');
    const fileInput = document.getElementById('aiChatFile');
    const previewWrap = document.getElementById('aiImgPreviewWrap');

    function renderImagePreviews() {
        previewWrap.innerHTML = '';
        if (!selectedImages.length) {
            previewWrap.style.display = 'none';
            return;
        }
        previewWrap.style.display = 'flex';
        selectedImages.forEach((src, idx) => {
            const item = document.createElement('div');
            item.style.cssText = 'position:relative;display:inline-block;';
            item.innerHTML = `<img src="${src}" style="width:44px;height:44px;object-fit:cover;border-radius:6px;border:1px solid #cbd5e1;" />` +
                `<button type="button" data-idx="${idx}" style="position:absolute;top:-5px;right:-5px;width:16px;height:16px;border-radius:50%;border:none;background:#dc3545;color:#fff;font-size:10px;line-height:1;cursor:pointer;padding:0;">✕</button>`;
            previewWrap.appendChild(item);
        });
    }

    previewWrap.addEventListener('click', e => {
        const btn = e.target.closest('button[data-idx]');
        if (!btn) return;
        selectedImages.splice(Number(btn.dataset.idx), 1);
        renderImagePreviews();
    });

    document.getElementById('aiChatBtn').addEventListener('click', () => {
        box.classList.toggle('open');
        if (box.classList.contains('open')) input.focus();
    });
    document.getElementById('aiChatClose').addEventListener('click', () => box.classList.remove('open'));
    document.getElementById('aiChatImgBtn').addEventListener('click', () => fileInput.click());

    fileInput.addEventListener('change', async () => {
        const files = Array.from(fileInput.files || []).filter(f => f.type.startsWith('image/'));
        for (const file of files) {
            if (selectedImages.length >= 5) {
                alert('Chỉ hỗ trợ gửi tối đa 5 ảnh mỗi lần!');
                break;
            }
            try {
                const bitmap = await createImageBitmap(file);
                const scale = Math.min(1, 512 / Math.max(bitmap.width, bitmap.height));
                const canvas = document.createElement('canvas');
                canvas.width = Math.max(64, Math.round(bitmap.width * scale));
                canvas.height = Math.max(64, Math.round(bitmap.height * scale));
                canvas.getContext('2d').drawImage(bitmap, 0, 0, canvas.width, canvas.height);
                bitmap.close();
                selectedImages.push(canvas.toDataURL('image/jpeg', 0.75));
            } catch {}
        }
        fileInput.value = '';
        renderImagePreviews();
    });

    document.querySelectorAll('.ai-mode-btn').forEach(btn => {
        btn.addEventListener('click', () => {
            document.querySelectorAll('.ai-mode-btn').forEach(b => b.classList.remove('active'));
            btn.classList.add('active');
            currentMode = btn.dataset.mode;
            if (currentMode === 'sanpham') {
                input.placeholder = 'Hỏi về sản phẩm, giá, địa chỉ...';
                sugg.style.display = 'flex';
                appendMsg('bot', 'Đã chuyển sang luồng 🛍️ Tư vấn sản phẩm & cửa hàng TechStore (hỗ trợ gửi nhiều ảnh tìm mẫu).');
            } else {
                input.placeholder = 'Hỏi bất kỳ điều gì hoặc gửi nhiều ảnh...';
                sugg.style.display = 'none';
                appendMsg('bot', 'Đã chuyển sang luồng 💬 Chat AI tự do (hỗ trợ gửi nhiều ảnh). Bạn muốn hỏi gì nào?');
            }
        });
    });

    sugg.addEventListener('click', e => {
        const chip = e.target.closest('.ai-chip');
        if (!chip) return;
        input.value = chip.textContent;
        document.getElementById('aiChatForm').dispatchEvent(new Event('submit'));
    });

    function formatReply(text) {
        let safe = String(text || '')
            .replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
        safe = safe.replace(/\[([^\]]+)\]\((\/[^\s)]+)\)/g, '<a href="$2">$1</a>');
        safe = safe.replace(/(^|[\s(])(\/chi-tiet-san-pham\/\d+)/g, '$1<a href="$2">Xem chi tiết</a>');
        return safe;
    }

    function appendMsg(role, text, imgUrls) {
        const div = document.createElement('div');
        div.className = 'ai-msg ' + role;
        let html = '';
        if (Array.isArray(imgUrls) && imgUrls.length) {
            html += '<div style="display:flex;flex-wrap:wrap;gap:6px;margin-bottom:' + (text ? '6px' : '0') + ';">' +
                imgUrls.map(u => `<img src="${u}" style="max-width:110px;max-height:110px;object-fit:cover;border-radius:8px;" />`).join('') +
                '</div>';
        }
        if (role === 'bot') html += formatReply(text);
        else html += String(text || '').replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
        div.innerHTML = html;
        msgs.appendChild(div);
        msgs.scrollTop = msgs.scrollHeight;
        return div;
    }

    document.getElementById('aiChatForm').addEventListener('submit', async e => {
        e.preventDefault();
        const text = input.value.trim();
        const imgsToSend = selectedImages.slice();
        if (!text && !imgsToSend.length) return;

        appendMsg('user', text || 'Tìm/phân tích giúp mình các ảnh này', imgsToSend);
        input.value = '';
        selectedImages = [];
        renderImagePreviews();

        const loadingEl = appendMsg('bot', 'Đang phân tích...');

        try {
            const res = await fetch('/api/ai-chat', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ message: text, mode: currentMode, imagesBase64: imgsToSend })
            });
            const data = await res.json();
            loadingEl.innerHTML = formatReply(data.reply || 'Xin lỗi, có lỗi xảy ra.');
        } catch {
            loadingEl.textContent = 'Không thể kết nối tới trợ lý AI!';
        }
        msgs.scrollTop = msgs.scrollHeight;
    });
})();
