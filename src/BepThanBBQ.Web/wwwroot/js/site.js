/* ==========================================================================
   BẾP THAN BBQ — SITE INTERACTIONS & ANIMATION ENGINE
   ========================================================================== */
(() => {
  'use strict';

  const prefersReducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

  // 1. Toast Notification Helper
  const toastStack = () => document.getElementById('bbq-toast-stack');

  function showToast(message, type = 'success') {
    const stack = toastStack();
    if (!stack || !message) return;

    const toast = document.createElement('div');
    toast.className = `bbq-toast bbq-toast-enter ${type === 'error' ? 'bbq-toast--error' : ''}`;
    toast.setAttribute('role', 'status');

    const icon = type === 'error' ? '!' : '✓';
    const iconColor = type === 'error' ? '#E05246' : '#C99B54';

    toast.innerHTML = `
      <span style="display:inline-flex;align-items:center;justify-content:center;width:22px;height:22px;border-radius:50%;background:${iconColor};color:#171717;font-weight:700;font-size:0.8rem;flex-shrink:0;margin-top:1px;">${icon}</span>
      <div class="flex-grow-1">${escapeHtml(message)}</div>
      <button type="button" class="bbq-toast__close" aria-label="Đóng">&times;</button>
    `;

    const closeBtn = toast.querySelector('.bbq-toast__close');
    closeBtn.addEventListener('click', () => toast.remove());

    stack.appendChild(toast);
    setTimeout(() => {
      toast.style.transition = 'opacity 0.28s ease, transform 0.28s ease';
      toast.style.opacity = '0';
      toast.style.transform = 'translateX(20px)';
      setTimeout(() => toast.remove(), 300);
    }, 3600);
  }

  function escapeHtml(text) {
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
  }

  window.BBQToast = { show: showToast };

  // 2. Sticky Header & Back-to-Top
  function initScrollChrome() {
    const header = document.getElementById('bbq-main-header');
    const backTop = document.getElementById('bbq-back-to-top');

    const onScroll = () => {
      const y = window.scrollY || window.pageYOffset;
      if (header) {
        header.classList.toggle('is-scrolled', y > 24);
      }
      if (backTop) {
        backTop.classList.toggle('is-visible', y > 420);
      }
    };

    window.addEventListener('scroll', onScroll, { passive: true });
    onScroll();

    if (backTop) {
      backTop.addEventListener('click', () => {
        window.scrollTo({ top: 0, behavior: prefersReducedMotion ? 'auto' : 'smooth' });
      });
    }
  }

  // 3. Scroll Reveal Observer (with safety fallback so elements never stay hidden)
  function initScrollReveal() {
    const revealEls = document.querySelectorAll('[data-reveal]');
    if (!revealEls.length) return;

    if (prefersReducedMotion || !('IntersectionObserver' in window)) {
      revealEls.forEach(el => el.classList.add('is-revealed'));
      return;
    }

    const observer = new IntersectionObserver((entries) => {
      entries.forEach(entry => {
        if (entry.isIntersecting) {
          entry.target.classList.add('is-revealed');
          observer.unobserve(entry.target);
        }
      });
    }, { threshold: 0.12, rootMargin: '0px 0px -30px 0px' });

    revealEls.forEach(el => observer.observe(el));

    // Safety fallback for fast jumps / tall pages
    setTimeout(() => {
      revealEls.forEach(el => {
        const rect = el.getBoundingClientRect();
        if (rect.top < window.innerHeight + 120) {
          el.classList.add('is-revealed');
        }
      });
    }, 900);
  }

  // 4. Animated Stat Counters
  function initCounters() {
    const counters = document.querySelectorAll('[data-counter]');
    if (!counters.length) return;

    const animateValue = (el) => {
      if (el.dataset.counted === '1') return;
      el.dataset.counted = '1';

      const target = parseInt(el.dataset.counter || '0', 10);
      const suffix = el.dataset.suffix || '';
      if (prefersReducedMotion || target <= 0) {
        el.textContent = target.toLocaleString('vi-VN') + suffix;
        return;
      }

      const duration = 1200;
      const start = performance.now();

      const step = (now) => {
        const progress = Math.min((now - start) / duration, 1);
        const eased = 1 - Math.pow(1 - progress, 3);
        const current = Math.round(target * eased);
        el.textContent = current.toLocaleString('vi-VN') + suffix;
        if (progress < 1) {
          requestAnimationFrame(step);
        }
      };
      requestAnimationFrame(step);
    };

    if (!('IntersectionObserver' in window)) {
      counters.forEach(animateValue);
      return;
    }

    const obs = new IntersectionObserver((entries) => {
      entries.forEach(entry => {
        if (entry.isIntersecting) {
          animateValue(entry.target);
          obs.unobserve(entry.target);
        }
      });
    }, { threshold: 0.25 });

    counters.forEach(el => obs.observe(el));
  }

  // 5. Floating Charcoal Embers on Hero
  function initEmberParticles() {
    if (prefersReducedMotion) return;
    const canvas = document.getElementById('hero-ember-canvas');
    if (!canvas) return;

    const count = 18;
    for (let i = 0; i < count; i++) {
      const ember = document.createElement('span');
      ember.className = 'ember-particle';
      const size = (Math.random() * 4 + 2.5).toFixed(1);
      ember.style.width = `${size}px`;
      ember.style.height = `${size}px`;
      ember.style.left = `${(Math.random() * 92 + 4).toFixed(1)}%`;
      ember.style.setProperty('--ember-duration', `${(Math.random() * 5 + 5.5).toFixed(2)}s`);
      ember.style.setProperty('--ember-delay', `${(Math.random() * 5).toFixed(2)}s`);
      ember.style.setProperty('--ember-drift', `${((Math.random() - 0.5) * 60).toFixed(0)}px`);
      canvas.appendChild(ember);
    }
  }

  // 6. Copy Voucher Code Buttons
  function initCopyVoucherButtons() {
    document.addEventListener('click', async (e) => {
      const btn = e.target.closest('.js-copy-code');
      if (!btn) return;

      const code = btn.dataset.code;
      if (!code) return;

      try {
        if (navigator.clipboard && navigator.clipboard.writeText) {
          await navigator.clipboard.writeText(code);
        } else {
          const temp = document.createElement('input');
          temp.value = code;
          document.body.appendChild(temp);
          temp.select();
          document.execCommand('copy');
          temp.remove();
        }

        const original = btn.innerHTML;
        btn.innerHTML = '✓ Đã sao chép';
        btn.classList.add('btn-bbq-gold');
        showToast(`Đã sao chép mã ưu đãi ${code}`, 'success');

        setTimeout(() => {
          btn.innerHTML = original;
          btn.classList.remove('btn-bbq-gold');
        }, 1800);
      } catch {
        showToast(`Mã ưu đãi của bạn: ${code}`, 'success');
      }
    });
  }

  // 7. Show server TempData toasts on load
  function initServerToasts() {
    document.querySelectorAll('[data-server-toast]').forEach(el => {
      const msg = el.dataset.serverToast;
      const type = el.dataset.toastType || 'success';
      if (msg) {
        showToast(msg, type);
      }
    });
  }

  document.addEventListener('DOMContentLoaded', () => {
    initScrollChrome();
    // Decorative animations intentionally disabled; keep navigation and buttons active.
    initCopyVoucherButtons();
    initServerToasts();
  });
})();
