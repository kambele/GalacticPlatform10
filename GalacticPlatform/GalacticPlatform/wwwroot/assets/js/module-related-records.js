(() => {
    const banner = document.querySelector("[data-module-related-banner]");
    if (!banner) return;

    const menu = banner.querySelector("#MenuSection");
    const controls = banner.querySelector("[data-module-related-controls]");
    const previous = controls.querySelector('[data-module-related-scroll="-1"]');
    const next = controls.querySelector('[data-module-related-scroll="1"]');
    const sidebar = document.querySelector("[data-module-detail-sidebar]");
    let list;
    let opening = false;
    let workspaceOpen = false;
    const refreshCount = sidebar ? initializeSidebar() : () => {};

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
        if (banner.hasAttribute("data-workboard-related-banner")) banner.hidden = !list;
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

    document.addEventListener("click", async event => {
        if (!(event.target instanceof Element)) return;
        const card = event.target.closest("[data-module-related-url]");
        if (!card || !window.GalacticModuleSearch || opening || workspaceOpen) return;
        const surface = card.closest("[data-module-related-banner], [data-module-detail-sidebar]");
        if (!surface) return;
        const error = surface.querySelector("[data-module-related-error]");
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
                refreshCount(card.closest("[data-module-detail-relation]"));
                (card.isConnected ? card : surface.querySelector("[data-module-related-url]"))?.focus({ preventScroll: true });
            });
        } catch {
            error.textContent = "The related records could not be opened. Try opening the card again.";
            error.hidden = false;
        } finally {
            opening = false;
            card.removeAttribute("aria-busy");
        }
    });

    function initializeSidebar() {
        const rows = [...sidebar.querySelectorAll("[data-module-detail-relation]")];
        const search = sidebar.querySelector("[data-module-detail-related-search]");
        const input = search?.querySelector("input");
        const empty = sidebar.querySelector("[data-module-detail-related-empty]");
        const actions = sidebar.querySelector("[data-module-detail-actions]");
        const tabs = new Map([...document.querySelectorAll('#detail-container a[data-bs-toggle="tab"][href^="#vertical-left-tab-"]')]
            .map(link => [link.hash.slice(1), link]));
        const queue = new Set();
        const pending = new Set();

        for (const button of actions?.querySelectorAll("[data-module-detail-tab]") ?? []) {
            button.hidden = !tabs.has(button.dataset.moduleDetailTab);
        }
        if (actions) actions.hidden = !actions.querySelector("button:not([hidden])");

        sidebar.addEventListener("click", event => {
            const button = event.target.closest("[data-module-detail-tab]");
            const tab = tabs.get(button?.dataset.moduleDetailTab);
            if (!tab) return;
            tab.click();
            if (sidebar.classList.contains("sidebar-mobile-expanded"))
                sidebar.querySelector(".sidebar-mobile-end-toggle")?.click();
            tab.focus({ preventScroll: true });
        });

        function showMatches() {
            const query = input?.value.trim().toLocaleLowerCase() ?? "";
            let matches = 0;
            let available = 0;
            for (const row of rows) {
                const unavailable = row.hasAttribute("data-module-relation-unavailable");
                row.hidden = unavailable || !row.dataset.moduleRelatedLabel.toLocaleLowerCase().includes(query);
                if (!unavailable) available++;
                if (!row.hidden) matches++;
            }
            if (!search || !empty) return;
            search.hidden = available < 5 && !query;
            empty.hidden = matches > 0;
            empty.textContent = available === 0 ? "No related modules available." : "No related modules match your search.";
        }

        async function loadCount(row) {
            pending.add(row);
            const badge = row.querySelector("[data-module-related-count]");
            try {
                const response = await fetch(row.dataset.moduleRelatedCountUrl);
                if (response.status === 403 || response.status === 404) {
                    row.setAttribute("data-module-relation-unavailable", "");
                    showMatches();
                    return;
                }
                if (!response.ok || response.redirected) throw new Error("Record count unavailable.");
                const { count } = await response.json();
                if (!Number.isSafeInteger(count) || count < 0) throw new Error("Invalid record count.");
                badge.textContent = count.toLocaleString();
                badge.title = count === 1 ? "1 related record" : badge.textContent + " related records";
                badge.removeAttribute("aria-hidden");
            } catch {
                badge.textContent = "–";
                badge.title = "Record count unavailable";
                badge.setAttribute("aria-hidden", "true");
            } finally {
                pending.delete(row);
                loadQueued();
            }
        }

        function loadQueued() {
            for (const row of queue) {
                if (pending.size >= 4) break;
                queue.delete(row);
                loadCount(row);
            }
        }

        function enqueue(row) {
            if (!row || pending.has(row)) return;
            queue.add(row);
            loadQueued();
        }

        input?.addEventListener("input", showMatches);
        showMatches();
        if (window.IntersectionObserver) {
            const observer = new IntersectionObserver(entries => {
                for (const entry of entries) {
                    if (!entry.isIntersecting) continue;
                    observer.unobserve(entry.target);
                    enqueue(entry.target);
                }
            });
            rows.forEach(row => observer.observe(row));
        } else rows.forEach(enqueue);

        return enqueue;
    }

    new MutationObserver(connectList).observe(menu, { childList: true });
    document.fonts?.ready.then(updateControls);
    connectList();
})();
