/* ==========================================================================
   BẾP THAN BBQ — CHECKOUT ORDER TYPE & PAYMENT METHOD INTERACTIONS
   ========================================================================== */
(() => {
  'use strict';

  function formatVnd(amount) {
    return `${Math.round(Number(amount || 0)).toLocaleString('vi-VN')}đ`;
  }

  document.addEventListener('DOMContentLoaded', () => {
    const pricingData = document.getElementById('checkout-pricing-data');
    if (!pricingData) return;

    const subTotal = parseFloat(pricingData.dataset.subtotal || '0');
    const defaultShipping = parseFloat(pricingData.dataset.defaultShip || '30000');
    const freeThreshold = parseFloat(pricingData.dataset.freeThreshold || '500000');
    const discountAmount = parseFloat(pricingData.dataset.discount || '0');

    const addressBox = document.getElementById('checkout-delivery-address-box');
    const pickupBox = document.getElementById('checkout-pickup-info-box');
    const bankBox = document.getElementById('checkout-bank-info-box');
    const shipEl = document.getElementById('checkout-shipping-display');
    const totalEl = document.getElementById('checkout-total-display');

    const updateOrderTypeUI = () => {
      const selected = document.querySelector('input[name="OrderType"]:checked')?.value;
      const isDelivery = selected === '1' || selected === 'Delivery';

      if (addressBox) addressBox.classList.toggle('d-none', !isDelivery);
      if (pickupBox) pickupBox.classList.toggle('d-none', isDelivery);

      const shipFee = (isDelivery && subTotal < freeThreshold) ? defaultShipping : 0;
      const total = Math.max(0, subTotal + shipFee - discountAmount);

      if (shipEl) shipEl.textContent = shipFee <= 0 ? 'Miễn phí' : formatVnd(shipFee);
      if (totalEl) totalEl.textContent = formatVnd(total);
    };

    const updatePaymentUI = () => {
      const selected = document.querySelector('input[name="PaymentMethod"]:checked')?.value;
      const isBank = selected === '2' || selected === 'BankTransfer';
      if (bankBox) bankBox.classList.toggle('d-none', !isBank);
    };

    document.querySelectorAll('input[name="OrderType"]').forEach(r => r.addEventListener('change', updateOrderTypeUI));
    document.querySelectorAll('input[name="PaymentMethod"]').forEach(r => r.addEventListener('change', updatePaymentUI));

    updateOrderTypeUI();
    updatePaymentUI();
  });
})();
