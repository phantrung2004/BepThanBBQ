(() => {
  'use strict';
  const root = document.getElementById('bbq-chat'); if (!root) return;
  const toggle = document.getElementById('bbq-chat-toggle'), panel = document.getElementById('bbq-chat-panel'), log = document.getElementById('bbq-chat-log'), form = document.getElementById('bbq-chat-form'), input = document.getElementById('bbq-chat-input'), mode = document.getElementById('bbq-chat-mode'), send = form.querySelector('button');
  let busy = false; const history = [];
  function open(value) { panel.hidden = !value; toggle.setAttribute('aria-expanded', String(value)); if (value) input.focus(); else toggle.focus(); }
  toggle.addEventListener('click', () => open(panel.hidden)); document.getElementById('bbq-chat-close').addEventListener('click', () => open(false));
  panel.addEventListener('keydown', e => { if (e.key === 'Escape') open(false); });
  function add(text, role) { const el = document.createElement('div'); el.className = 'bbq-chat-msg ' + role; el.textContent = text; log.append(el); log.scrollTop = log.scrollHeight; return el; }
  async function ask(text) {
    text = text.trim(); if (busy || !text || text.length > 1000) return;
    busy = true; send.disabled = true; input.value = ''; add(text, 'user'); const waiting = add('Đang tư vấn…', 'bot');
    try {
      const token = document.querySelector('#bbq-antiforgery-form input[name="__RequestVerificationToken"]').value;
      const res = await fetch(root.dataset.endpoint || '/chat/ask', { method:'POST', headers:{'Content-Type':'application/json','RequestVerificationToken':token}, body:JSON.stringify({message:text,history:history.slice(-8)}) });
      if (res.status === 429) throw new Error('Bạn gửi hơi nhanh. Vui lòng thử lại sau một phút.');
      if (!res.ok) throw new Error('Không kết nối được trợ lý. Vui lòng thử lại.');
      const data = await res.json(); waiting.textContent = data.reply; mode.textContent = data.mode === 'ai' ? 'Gemini AI · Đang kết nối' : 'Chế độ tư vấn dự phòng';
      history.push({role:'user',text},{role:'model',text:data.reply.slice(0,2000)}); if (history.length > 8) history.splice(0,history.length-8);
    } catch(e) { waiting.textContent = e.message || 'Có lỗi kết nối.'; mode.textContent = 'Chưa kết nối'; }
    finally { busy = false; send.disabled = false; log.scrollTop = log.scrollHeight; if (!panel.hidden) input.focus(); }
  }
  form.addEventListener('submit', e => { e.preventDefault(); ask(input.value); });
  root.querySelectorAll('.bbq-chat-quick button').forEach(b => b.addEventListener('click', () => ask(b.textContent)));
})();
