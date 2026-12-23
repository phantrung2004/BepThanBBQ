/* ==========================================================================
   BẾP THAN BBQ — MENU FILTER & DISH DETAIL INTERACTIONS
   ========================================================================== */
(() => {
  'use strict';

  // Gallery Thumbnail Switcher on Dish Details
  function initGallery() {
    const mainImg = document.getElementById('detail-main-image');
    const thumbBtns = document.querySelectorAll('.js-gallery-thumb');
    if (!mainImg || !thumbBtns.length) return;

    thumbBtns.forEach(btn => {
      btn.addEventListener('click', () => {
        const src = btn.dataset.imageSrc;
        if (!src) return;
        mainImg.src = src;
        thumbBtns.forEach(b => b.classList.remove('active'));
        btn.classList.add('active');
      });
    });
  }

  // Quantity Stepper on Dish Details
  function initQtyStepper() {
    document.querySelectorAll('.js-qty-stepper').forEach(stepper => {
      const input = stepper.querySelector('input');
      const dec = stepper.querySelector('[data-step="dec"]');
      const inc = stepper.querySelector('[data-step="inc"]');
      if (!input) return;

      dec?.addEventListener('click', () => {
        const current = parseInt(input.value || '1', 10);
        input.value = String(Math.max(1, current - 1));
      });

      inc?.addEventListener('click', () => {
        const current = parseInt(input.value || '1', 10);
        input.value = String(Math.min(50, current + 1));
      });
    });
  }

  // Auto-submit filter selects on Menu page
  function initMenuAutoSubmit() {
    const filterForm = document.getElementById('menu-filter-form');
    if (!filterForm) return;

    filterForm.querySelectorAll('.js-auto-submit').forEach(select => {
      select.addEventListener('change', () => filterForm.submit());
    });
  }

  document.addEventListener('DOMContentLoaded', () => {
    initGallery();
    initQtyStepper();
    initMenuAutoSubmit();
  });
})();
