/* ==========================================================================
   BẾP THAN BBQ — AJAX CART INTERACTIONS
   ========================================================================== */
(() => {
  'use strict';

  function getAntiForgeryToken() {
    const form = document.getElementById('bbq-antiforgery-form');
    if (!form) return '';
    const input = form.querySelector('input[name="__RequestVerificationToken"]');
    return input ? input.value : '';
  }

  function formatVnd(amount) {
    return `${Math.round(Number(amount || 0)).toLocaleString('vi-VN')}đ`;
  }

  function updateHeaderBadge(totalCount) {
    const badges = document.querySelectorAll('.js-cart-count-badge');
    badges.forEach(badge => {
      badge.textContent = totalCount;
      badge.classList.toggle('d-none', totalCount <= 0);
      badge.classList.remove('cart-badge-bump');
      void badge.offsetWidth;
      badge.classList.add('cart-badge-bump');
    });
  }

  async function postForm(url, params) {
    const token = getAntiForgeryToken();
    const response = await fetch(url, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8',
        'RequestVerificationToken': token
      },
      body: params.toString()
    });
    const data = await response.json();
    return { ok: response.ok, data };
  }

  function syncCartPageSummary(data) {
    if (!data) return;

    if (data.isEmpty) {
      window.location.reload();
      return;
    }

    const subEl = document.getElementById('cart-subtotal');
    const shipEl = document.getElementById('cart-shipping');
    const discRow = document.getElementById('cart-discount-row');
    const discEl = document.getElementById('cart-discount');
    const totalEl = document.getElementById('cart-total');
    const freeMsg = document.getElementById('cart-freeship-text');
    const freeBar = document.getElementById('cart-freeship-bar');

    if (subEl) subEl.textContent = formatVnd(data.subTotal);
    if (shipEl) shipEl.textContent = data.shippingFee <= 0 ? 'Miễn phí' : formatVnd(data.shippingFee);
    if (totalEl) totalEl.textContent = formatVnd(data.totalAmount);

    if (discRow && discEl) {
      discRow.classList.toggle('d-none', data.discountAmount <= 0);
      discEl.textContent = `-${formatVnd(data.discountAmount)}`;
    }

    if (freeMsg && freeBar && data.freeShippingThreshold > 0) {
      const pct = Math.min(100, Math.round((data.subTotal / data.freeShippingThreshold) * 100));
      freeBar.style.width = `${pct}%`;
      if (data.remainingForFreeShip <= 0) {
        freeMsg.innerHTML = '<strong class="text-success">Đơn hàng của bạn đã được Miễn phí giao hàng!</strong>';
      } else {
        freeMsg.innerHTML = `Mua thêm <strong>${formatVnd(data.remainingForFreeShip)}</strong> để được <strong>Miễn phí giao hàng</strong>`;
      }
    }

    const appliedBox = document.getElementById('cart-applied-voucher-box');
    const appliedCodeText = document.getElementById('cart-applied-voucher-code');
    if (appliedBox && appliedCodeText) {
      if (data.appliedVoucherCode) {
        appliedCodeText.textContent = data.appliedVoucherCode;
        appliedBox.classList.remove('d-none');
      } else {
        appliedBox.classList.add('d-none');
      }
    }
  }

  // 1. Add to cart from Dish Card or Dish Details
  document.addEventListener('click', async (e) => {
    const btn = e.target.closest('.js-add-to-cart');
    if (!btn) return;

    e.preventDefault();
    const dishId = parseInt(btn.dataset.dishId || '0', 10);
    if (!dishId) return;

    let quantity = parseInt(btn.dataset.quantity || '1', 10);
    const qtySelector = btn.dataset.qtyInput;
    if (qtySelector) {
      const qtyEl = document.querySelector(qtySelector);
      if (qtyEl) quantity = Math.max(1, parseInt(qtyEl.value || '1', 10));
    }

    let note = '';
    const noteSelector = btn.dataset.noteInput;
    if (noteSelector) {
      const noteEl = document.querySelector(noteSelector);
      if (noteEl) note = noteEl.value.trim();
    }

    btn.disabled = true;
    try {
      const body = new URLSearchParams();
      body.append('dishId', String(dishId));
      body.append('quantity', String(quantity));
      if (note) body.append('note', note);

      const { ok, data } = await postForm('/Cart/AddAjax', body);
      if (ok && data.success) {
        updateHeaderBadge(data.totalCount);
        window.BBQToast?.show(data.message || 'Đã thêm món vào giỏ hàng!', 'success');
      } else {
        window.BBQToast?.show(data.message || 'Không thể thêm món vào giỏ hàng.', 'error');
      }
    } catch {
      window.BBQToast?.show('Kết nối gián đoạn, vui lòng thử lại.', 'error');
    } finally {
      btn.disabled = false;
    }
  });

  // 2. Cart Page Quantity +/- & Remove
  document.addEventListener('click', async (e) => {
    const qtyBtn = e.target.closest('.js-cart-qty-btn');
    if (qtyBtn) {
      const row = qtyBtn.closest('.js-cart-row');
      const itemId = parseInt(row?.dataset.itemId || '0', 10);
      const input = row?.querySelector('.js-cart-qty-input');
      if (!itemId || !row || !input) return;

      const delta = qtyBtn.dataset.delta === 'inc' ? 1 : -1;
      const nextQty = Math.max(0, parseInt(input.value || '1', 10) + delta);

      qtyBtn.disabled = true;
      try {
        const body = new URLSearchParams({ cartItemId: String(itemId), quantity: String(nextQty) });
        const { ok, data } = await postForm('/Cart/UpdateQuantityAjax', body);
        if (ok && data.success) {
          updateHeaderBadge(data.totalCount);
          if (data.itemRemoved) {
            row.remove();
          } else {
            input.value = String(data.itemQuantity);
            const lineEl = row.querySelector('.js-cart-line-total');
            if (lineEl) lineEl.textContent = formatVnd(data.itemLineTotal);
          }
          syncCartPageSummary(data);
        }
      } catch {
        window.BBQToast?.show('Không thể cập nhật số lượng.', 'error');
      } finally {
        qtyBtn.disabled = false;
      }
      return;
    }

    const removeBtn = e.target.closest('.js-cart-remove-btn');
    if (removeBtn) {
      const row = removeBtn.closest('.js-cart-row');
      const itemId = parseInt(row?.dataset.itemId || '0', 10);
      if (!itemId) return;

      removeBtn.disabled = true;
      try {
        const body = new URLSearchParams({ cartItemId: String(itemId) });
        const { ok, data } = await postForm('/Cart/RemoveAjax', body);
        if (ok && data.success) {
          row?.remove();
          updateHeaderBadge(data.totalCount);
          syncCartPageSummary(data);
          window.BBQToast?.show(data.message, 'success');
        }
      } catch {
        window.BBQToast?.show('Không thể xóa món.', 'error');
      } finally {
        removeBtn.disabled = false;
      }
    }
  });

  // 3. Apply & Remove Voucher on Cart Page
  document.addEventListener('submit', async (e) => {
    const voucherForm = e.target.closest('#cart-voucher-form');
    if (!voucherForm) return;
    e.preventDefault();

    const codeInput = document.getElementById('cart-voucher-input');
    const code = codeInput?.value.trim() || '';
    if (!code) {
      window.BBQToast?.show('Vui lòng nhập mã khuyến mãi.', 'error');
      return;
    }

    try {
      const body = new URLSearchParams({ code });
      const { ok, data } = await postForm('/Cart/ApplyVoucherAjax', body);
      if (ok && data.success) {
        syncCartPageSummary(data);
        window.BBQToast?.show(data.message, 'success');
      } else {
        window.BBQToast?.show(data.message || 'Mã khuyến mãi không hợp lệ.', 'error');
      }
    } catch {
      window.BBQToast?.show('Không thể kiểm tra mã khuyến mãi.', 'error');
    }
  });

  document.addEventListener('click', async (e) => {
    const quickBtn = e.target.closest('.js-quick-apply-voucher');
    if (quickBtn) {
      const code = quickBtn.dataset.code || '';
      const input = document.getElementById('cart-voucher-input');
      const form = document.getElementById('cart-voucher-form');
      if (input && form && code) {
        input.value = code;
        form.dispatchEvent(new Event('submit', { cancelable: true, bubbles: true }));
      }
      return;
    }

    const removeVoucherBtn = e.target.closest('#cart-remove-voucher-btn');
    if (removeVoucherBtn) {
      try {
        const { ok, data } = await postForm('/Cart/RemoveVoucherAjax', new URLSearchParams());
        if (ok && data.success) {
          const input = document.getElementById('cart-voucher-input');
          if (input) input.value = '';
          syncCartPageSummary(data);
          window.BBQToast?.show(data.message, 'success');
        }
      } catch {
        window.BBQToast?.show('Không thể gỡ mã khuyến mãi.', 'error');
      }
    }
  });
})();
