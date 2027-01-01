(() => {
    const banner = document.querySelector("[data-module-related-banner]");
    if (!banner) return;

    const menu = banner.querySelector("#MenuSection");
    const controls = banner.querySelector("[data-module-related-controls]");
    const previous = controls.querySelector('[data-module-related-scroll="-1"]');
    const next = controls.querySelector('[data-module-related-scroll="1"]');
    let list;

    function updateControls() {
        const range = list ? list.scrollWidth - list.clientWidth : 0;
        controls.hidden = range <= 1;
        if (!list) return;
        list.tabIndex = range > 1 ? 0 : -1;
        const offset = Math.abs(list.scrollLeft);
        previous.setAttribute("aria-disabled", String(offset <= 1));
        next.setAttribute("aria-disabled", String(offset >= range - 1));
    }

    const resize = window.ResizeObserver ? new ResizeObserver(updateControls) : null;
    if (!resize) window.addEventListener("resize", updateControls);

    function connectList() {
        if (list) {
            list.removeEventListener("scroll", updateControls);
            resize?.unobserve(list);
        }
        list = menu.querySelector("[data-module-related-list]:has(.module-related-item)");
        if (list) {
            list.id = "module-related-list";
            list.addEventListener("scroll", updateControls, { passive: true });
            resize?.observe(list);
        }
        updateControls();
    }

    controls.addEventListener("click", event => {
        const button = event.target.closest("[data-module-related-scroll]");
        if (!list || !button || button.getAttribute("aria-disabled") === "true") return;
        const direction = getComputedStyle(list).direction === "rtl" ? -1 : 1;
        list.scrollBy({
            left: direction * Number(button.dataset.moduleRelatedScroll) * list.clientWidth * .85,
            behavior: matchMedia("(prefers-reduced-motion: reduce)").matches ? "instant" : "smooth"
        });
    });

    new MutationObserver(connectList).observe(menu, { childList: true });
    document.fonts?.ready.then(updateControls);
    connectList();
})();
