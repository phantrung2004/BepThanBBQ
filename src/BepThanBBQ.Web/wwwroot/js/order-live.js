// Read the same authorized GET page; update only the order region when its status changes.
(() => {
    let busy = false;
    async function refresh() {
        if (busy || document.hidden) return;
        const current = document.querySelector('[data-live-order-region]');
        if (!current) return;
        busy = true;
        try {
            const response = await fetch(window.location.href, {
                credentials: 'same-origin', cache: 'no-store', redirect: 'manual'
            });
            if (!response.ok) return;
            const nextDoc = new DOMParser().parseFromString(await response.text(), 'text/html');
            const next = nextDoc.querySelector('[data-live-order-region]');
            if (next && next.dataset.liveOrderRegion === current.dataset.liveOrderRegion &&
                next.dataset.orderVersion !== current.dataset.orderVersion) {
                current.replaceWith(document.importNode(next, true));
            }
        } catch (error) {
            // Temporary network error: retain current UI and retry on the next interval.
        } finally { busy = false; }
    }
    window.setInterval(refresh, 5000);
    document.addEventListener('visibilitychange', refresh);
    window.addEventListener('focus', refresh);
})();
