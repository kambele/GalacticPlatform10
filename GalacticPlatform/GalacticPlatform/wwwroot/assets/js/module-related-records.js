(() => {
    const banner = document.querySelector("[data-module-related-banner]");
    if (!banner) return;

    const menu = banner.querySelector("#MenuSection");
    const controls = banner.querySelector("[data-module-related-controls]");
    const previous = controls.querySelector('[data-module-related-scroll="-1"]');
    const next = controls.querySelector('[data-module-related-scroll="1"]');
    const error = banner.querySelector("[data-module-related-error]");
    let list;
    let opening = false;
    let workspaceOpen = false;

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
            if (window.GalacticModuleSearch) {
                for (const card of list.querySelectorAll("[data-module-related-url]")) {
                    card.removeAttribute("onclick");
                    card.removeAttribute("data-bs-toggle");
                    card.removeAttribute("data-bs-target");
                    card.setAttribute("aria-haspopup", "dialog");
                }
            }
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

    menu.addEventListener("click", async event => {
        const card = event.target.closest("[data-module-related-url]");
        if (!card || !window.GalacticModuleSearch || opening || workspaceOpen) return;
        opening = true;
        card.setAttribute("aria-busy", "true");
        error.hidden = true;

        try {
            const url = new URL(card.dataset.moduleRelatedUrl, location.href);
            url.searchParams.set("return_url", location.pathname + location.search);
            const response = await fetch(url, { cache: "no-store" });
            if (response.redirected) {
                location.assign(response.url);
                return;
            }
            if (!response.ok) throw new Error("Related records unavailable.");
            const template = document.createElement("template");
            template.innerHTML = await response.text();
            const workspace = template.content.querySelector('[data-module-search-related="true"]');
            if (!workspace) throw new Error("Incomplete related-record workspace.");
            if (!card.isConnected) return;
            document.body.append(workspace);
            workspaceOpen = true;
            window.GalacticModuleSearch(workspace, () => {
                workspaceOpen = false;
                (card.isConnected ? card : menu.querySelector("[data-module-related-url]"))?.focus({ preventScroll: true });
            });
        } catch {
            error.textContent = "The related records could not be opened. Try opening the card again.";
            error.hidden = false;
        } finally {
            opening = false;
            card.removeAttribute("aria-busy");
        }
    });

    new MutationObserver(connectList).observe(menu, { childList: true });
    document.fonts?.ready.then(updateControls);
    connectList();
})();
