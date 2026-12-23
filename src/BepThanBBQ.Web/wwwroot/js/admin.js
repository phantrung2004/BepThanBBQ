/* ==========================================================================
   BẾP THAN BBQ — ADMIN PORTAL JS (Sidebar, Image Preview, Chart.js)
   ========================================================================== */
(() => {
  'use strict';

  document.addEventListener('DOMContentLoaded', () => {
    // 1. Mobile Sidebar Toggle
    const sidebar = document.getElementById('admin-sidebar');
    const backdrop = document.getElementById('admin-backdrop');
    const toggleBtn = document.getElementById('admin-sidebar-toggle');

    const closeSidebar = () => {
      sidebar?.classList.remove('is-open');
      backdrop?.classList.remove('is-open');
    };

    toggleBtn?.addEventListener('click', () => {
      sidebar?.classList.toggle('is-open');
      backdrop?.classList.toggle('is-open');
    });

    backdrop?.addEventListener('click', closeSidebar);

    // 2. Instant Image Upload Preview
    document.querySelectorAll('input[type="file"][data-preview-target]').forEach(input => {
      input.addEventListener('change', () => {
        const targetSelector = input.dataset.previewTarget;
        const previewImg = targetSelector ? document.querySelector(targetSelector) : null;
        const file = input.files?.[0];
        if (!previewImg || !file) return;

        const reader = new FileReader();
        reader.onload = (ev) => {
          if (typeof ev.target?.result === 'string') {
            previewImg.src = ev.target.result;
          }
        };
        reader.readAsDataURL(file);
      });
    });

    // 3. Chart.js Initializer
    if (typeof window.Chart !== 'undefined') {
      document.querySelectorAll('canvas[data-chart-type]').forEach(canvas => {
        const type = canvas.dataset.chartType || 'bar';
        const labels = JSON.parse(canvas.dataset.labels || '[]');
        const values = JSON.parse(canvas.dataset.values || '[]');
        const label = canvas.dataset.seriesLabel || 'Doanh thu (VNĐ)';

        if (type === 'doughnut') {
          new window.Chart(canvas, {
            type: 'doughnut',
            data: {
              labels,
              datasets: [{
                data: values,
                backgroundColor: ['#E6A23C', '#17A2B8', '#9D3427', '#C99B54', '#198754', '#6C757D'],
                borderWidth: 1
              }]
            },
            options: {
              responsive: true,
              maintainAspectRatio: false,
              plugins: {
                legend: { position: 'bottom' }
              }
            }
          });
        } else {
          new window.Chart(canvas, {
            type: type === 'line' ? 'line' : 'bar',
            data: {
              labels,
              datasets: [{
                label,
                data: values,
                backgroundColor: type === 'line' ? 'rgba(157, 52, 39, 0.16)' : 'rgba(157, 52, 39, 0.85)',
                borderColor: '#9D3427',
                borderWidth: 2,
                borderRadius: 6,
                tension: 0.35,
                fill: type === 'line'
              }]
            },
            options: {
              responsive: true,
              maintainAspectRatio: false,
              plugins: {
                legend: { display: false }
              },
              scales: {
                y: {
                  beginAtZero: true,
                  ticks: {
                    callback: (val) => `${Number(val).toLocaleString('vi-VN')}đ`
                  }
                }
              }
            }
          });
        }
      });
    }

    // 4. Auto-dismiss alert banners
    document.querySelectorAll('.js-auto-dismiss').forEach(el => {
      setTimeout(() => {
        el.style.transition = 'opacity 0.4s ease';
        el.style.opacity = '0';
        setTimeout(() => el.remove(), 420);
      }, 4500);
    });
  });
})();
