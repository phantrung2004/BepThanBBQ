/* ==========================================================================
   BẾP THAN BBQ — RESERVATION TIME SLOTS & ZONE CARDS
   ========================================================================== */
(() => {
  'use strict';

  document.addEventListener('DOMContentLoaded', () => {
    const timeInput = document.getElementById('ReservationTime');
    const timePills = document.querySelectorAll('.js-time-pill');

    if (timeInput && timePills.length) {
      const syncPills = () => {
        const current = (timeInput.value || '').slice(0, 5);
        timePills.forEach(pill => {
          pill.classList.toggle('active', pill.dataset.time === current);
        });
      };

      timePills.forEach(pill => {
        pill.addEventListener('click', () => {
          timeInput.value = pill.dataset.time || '18:30';
          syncPills();
        });
      });

      timeInput.addEventListener('change', syncPills);
      syncPills();
    }

    const zoneCards = document.querySelectorAll('.js-zone-card');
    if (zoneCards.length) {
      const syncZones = () => {
        zoneCards.forEach(card => {
          const radio = card.querySelector('input[type="radio"]');
          card.classList.toggle('is-selected', Boolean(radio?.checked));
        });
      };

      zoneCards.forEach(card => {
        const radio = card.querySelector('input[type="radio"]');
        radio?.addEventListener('change', syncZones);
      });
      syncZones();
    }
  });
})();
