(() => {
    const workspace = document.querySelector("[data-mdev-workspace]");
    if (!workspace) return;

    const catalogue = workspace.querySelector("[data-mdev-catalogue]");
    const panel = workspace.querySelector("[data-mdev-panel]");
    const search = workspace.querySelector("[data-mdev-search]");
    const dialog = workspace.querySelector("[data-mdev-dialog]");
    const drawer = workspace.querySelector("[data-mdev-drawer-body]");
    const drawerTitle = workspace.querySelector("[data-mdev-drawer-title]");
    const announcement = workspace.querySelector("[data-mdev-announcement]");
    const token = workspace.querySelector("[data-mdev-token] input").value;
    const emptyPanel = panel.innerHTML;
    const classic = document.querySelector(".module-dev-classic a");
    let catalogueRequest;
    let panelRequest;
    let drawerRequest;
    let drawerTrigger;
    let currentPanel;
    let sort;

    function feedback(container, message, kind = "danger") {
        const old = container.querySelector(":scope > [data-mdev-feedback]");
        old?.remove();
        const box = document.createElement("div");
        box.dataset.mdevFeedback = "";
        box.className = "alert alert-" + kind;
        box.setAttribute("role", kind === "success" ? "status" : "alert");
        box.textContent = message;
        container.prepend(box);
    }

    function request(url, options = {}) {
        return fetch(url, { cache: "no-store", ...options }).then(response => {
            if (response.redirected) {
                window.location.assign(response.url);
                throw new Error("The session has changed.");
            }
            if (!response.ok) throw new Error(
                response.status === 401 || response.status === 403 ? "Access to this action has expired or is unavailable." :
                    response.status === 404 ? "This record is no longer available." : "The request could not be completed. Try again.");
            return response;
        });
    }

    function markSelection() {
        const id = panel.querySelector("[data-mdev-module]")?.dataset.mdevModule;
        for (const link of catalogue.querySelectorAll("[data-module-id]")) {
            if (link.dataset.moduleId === id) link.setAttribute("aria-current", "page");
            else link.removeAttribute("aria-current");
        }
        const back = new URL(location.href);
        back.searchParams.set("classic", "true");
        classic.href = back;
    }

    async function loadCatalogue(page = 1) {
        catalogueRequest?.abort();
        const controller = new AbortController();
        catalogueRequest = controller;
        const url = new URL(workspace.dataset.catalogueUrl, location.href);
        url.searchParams.set("q", search.elements.q.value.trim());
        url.searchParams.set("p", page.toString());
        catalogue.setAttribute("aria-busy", "true");
        try {
            const response = await request(url, { signal: controller.signal });
            const html = await response.text();
            if (controller.signal.aborted) return;
            const current = catalogue.querySelector("[data-mdev-module-list]");
            if (page > 1 && current) {
                const next = document.createElement("template");
                next.innerHTML = html;
                const added = next.content.querySelector("[data-mdev-module-list]");
                const footer = next.content.querySelector("[data-mdev-catalogue-footer]");
                if (added && footer) {
                    current.append(...added.children);
                    catalogue.querySelector("[data-mdev-catalogue-footer]").replaceWith(footer);
                }
            } else {
                catalogue.innerHTML = html;
            }
            markSelection();
        } catch (error) {
            if (!controller.signal.aborted) feedback(catalogue, error.message);
        } finally {
            if (catalogueRequest === controller) catalogue.setAttribute("aria-busy", "false");
        }
    }

    function restoreEmpty() {
        panelRequest?.abort();
        sort?.destroy();
        sort = null;
        currentPanel = null;
        panel.innerHTML = emptyPanel;
        panel.setAttribute("aria-busy", "false");
        markSelection();
    }

    async function openPanel(panelUrl, workspaceUrl, options = {}) {
        panelUrl = panelUrl.toString();
        panelRequest?.abort();
        const controller = new AbortController();
        panelRequest = controller;
        panel.setAttribute("aria-busy", "true");
        try {
            const response = await request(panelUrl, { signal: controller.signal });
            const html = await response.text();
            if (controller.signal.aborted) return false;

            sort?.destroy();
            sort = null;
            panel.innerHTML = html;
            currentPanel = panelUrl;
            if (options.push) history.pushState({ panelUrl }, "", workspaceUrl);
            markSelection();
            prepareSort();
            if (options.focus) {
                const target = panel.querySelector(".module-dev-tabs [aria-current]") || panel.querySelector("h2");
                target?.focus({ preventScroll: true });
                if (matchMedia("(max-width: 800px)").matches) panel.scrollIntoView({ block: "start" });
            }
            return true;
        } catch (error) {
            if (!controller.signal.aborted) feedback(panel, error.message);
            return false;
        } finally {
            if (panelRequest === controller) panel.setAttribute("aria-busy", "false");
        }
    }

    async function openDrawer(link) {
        drawerRequest?.abort();
        const controller = new AbortController();
        drawerRequest = controller;
        if (!dialog.open) drawerTrigger = link;
        drawerTitle.textContent = link.textContent.trim();
        drawer.innerHTML = '<p class="module-dev-placeholder">Loading editor…</p>';
        if (!dialog.open) dialog.showModal();
        try {
            const response = await request(link.href, {
                headers: { "X-Module-Developer": "drawer" }, signal: controller.signal
            });
            const html = await response.text();
            if (controller.signal.aborted || !dialog.open) return;
            drawer.innerHTML = html;
            drawer.querySelector("input:not([readonly]):not([type=hidden]), select, textarea")?.focus();
        } catch (error) {
            if (!controller.signal.aborted) feedback(drawer, error.message);
        }
    }

    async function submitEditor(form, submitter) {
        if (form.dataset.submitting) return;
        const inDrawer = drawer.contains(form);
        const body = new FormData(form, submitter);
        form.dataset.submitting = "true";
        if (submitter) submitter.disabled = true;
        try {
            const response = await request(form.action, {
                method: "POST", body, headers: { "X-Module-Developer": "drawer" }
            });
            if (response.headers.get("Content-Type")?.includes("application/json")) {
                const result = await response.json();
                if (inDrawer && dialog.open) dialog.close();
                const samePage = new URL(result.workspaceUrl, location.href).href === location.href;
                if (await openPanel(result.panelUrl, result.workspaceUrl, { push: !samePage, focus: true })) {
                    feedback(panel, result.message, "success");
                }
                if (panel.querySelector("[data-mdev-tab='overview']")) await loadCatalogue();
            } else if (inDrawer && dialog.open) {
                drawer.innerHTML = await response.text();
                drawer.querySelector(".input-validation-error, .validation-summary-errors")?.scrollIntoView({ block: "nearest" });
            }
        } catch (error) {
            feedback(inDrawer && dialog.open ? drawer : panel, error.message);
        } finally {
            delete form.dataset.submitting;
            if (submitter) submitter.disabled = false;
        }
    }

    function prepareSort() {
        const area = panel.querySelector("[data-mdev-sort]");
        if (!area) return;

        const list = area.querySelector("[data-mdev-sort-list]");
        const save = area.querySelector("[data-mdev-save]");
        const reset = area.querySelector("[data-mdev-reset]");
        const summary = area.querySelector("[data-mdev-sort-feedback]");
        const items = () => Array.from(list.children);
        const order = () => items().map(item => item.dataset.sortId);
        const previous = order();
        const normalMessage = summary.textContent;
        let saving = false;
        let sortable;

        function refresh() {
            const records = items();
            const changed = order().some((id, index) => id !== previous[index]);
            records.forEach((item, index) => {
                item.querySelector("[data-mdev-move='up']").disabled = saving || index === 0;
                item.querySelector("[data-mdev-move='down']").disabled = saving || index === records.length - 1;
            });
            save.disabled = saving || !changed;
            reset.disabled = saving || !changed;
        }

        if (window.Sortable && previous.length > 1) {
            sortable = window.Sortable.create(list, {
                handle: ".module-dev-grip", animation: matchMedia("(prefers-reduced-motion: reduce)").matches ? 0 : 130,
                ghostClass: "module-dev-ghost", onEnd: refresh
            });
            sort = sortable;
        }
        area.querySelectorAll(".module-dev-grip").forEach(grip => { grip.hidden = !sortable; });
        area.addEventListener("click", event => {
            const move = event.target.closest("[data-mdev-move]");
            if (!move || saving) return;
            const item = move.closest("[data-sort-id]");
            const up = move.dataset.mdevMove === "up";
            if (up && item.previousElementSibling) item.previousElementSibling.before(item);
            if (!up && item.nextElementSibling) item.nextElementSibling.after(item);
            refresh();
            announcement.textContent = "Moved to position " + (items().indexOf(item) + 1) + ".";
            const nextFocus = move.disabled ? item.querySelector("[data-mdev-move]:not(:disabled)") : move;
            nextFocus?.focus();
        });
        reset.addEventListener("click", () => {
            const byId = new Map(items().map(item => [item.dataset.sortId, item]));
            list.append(...previous.map(id => byId.get(id)));
            summary.textContent = normalMessage;
            refresh();
        });
        save.addEventListener("click", async () => {
            const panelUrl = currentPanel;
            const visiblePanelRequest = panelRequest;
            saving = true;
            sortable?.option("disabled", true);
            refresh();
            summary.textContent = "Saving order…";
            try {
                const response = await fetch(area.dataset.mdevSort, {
                    method: "POST", credentials: "same-origin",
                    headers: { "Content-Type": "application/json", RequestVerificationToken: token },
                    body: JSON.stringify({ previous, order: order() })
                });
                if (response.redirected) {
                    window.location.assign(response.url);
                    return;
                }
                if (response.status === 409) {
                    const problem = await response.json();
                    summary.textContent = problem.message;
                    return;
                }
                if (!response.ok) throw new Error("The order could not be saved. Try again.");
                const result = await response.json();
                if (!area.isConnected) return;
                previous.splice(0, previous.length, ...order());
                summary.textContent = result.message;
                if (panelRequest === visiblePanelRequest && await openPanel(panelUrl, location.href)) {
                    feedback(panel, result.message, "success");
                    panel.querySelector(".module-dev-tabs [aria-current]")?.focus({ preventScroll: true });
                }
            } catch (error) {
                summary.textContent = error.message;
            } finally {
                saving = false;
                if (area.isConnected) {
                    sortable?.option("disabled", false);
                    refresh();
                }
            }
        });
        refresh();
    }

    document.addEventListener("click", event => {
        const element = event.target;
        if (!(element instanceof Element)) return;
        if (element.closest("[data-mdev-close]") || element.closest("[data-mdev-drawer-body] .admin-save a")) {
            event.preventDefault();
            dialog.close();
            return;
        }
        const more = element.closest("[data-mdev-more]");
        if (more) {
            more.disabled = true;
            loadCatalogue(Number(more.dataset.mdevMore)).finally(() => { more.disabled = false; });
            return;
        }
        if (event.button !== 0 || event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;
        const link = element.closest("a[data-mdev-open], a[data-mdev-drawer]");
        if (!link) return;
        if (link.hasAttribute("data-mdev-drawer") && !dialog.showModal) return;
        event.preventDefault();
        if (link.hasAttribute("data-mdev-drawer")) openDrawer(link);
        else openPanel(link.dataset.mdevOpen, link.href, { push: true, focus: true });
    });

    workspace.addEventListener("submit", event => {
        const form = event.target;
        if (form === search) {
            event.preventDefault();
            loadCatalogue();
        } else if (form.dataset.mdevPagePicker) {
            event.preventDefault();
            const pageId = form.elements.pageId.value;
            const panelUrl = new URL(form.dataset.mdevPagePicker, location.href);
            const workspaceUrl = new URL(form.action);
            panelUrl.searchParams.set("pageId", pageId);
            for (const [name, value] of new FormData(form)) workspaceUrl.searchParams.set(name, value);
            openPanel(panelUrl, workspaceUrl, { push: true, focus: true });
        } else if (drawer.contains(form) || form.hasAttribute("data-mdev-submit")) {
            event.preventDefault();
            submitEditor(form, event.submitter);
        }
    });

    dialog.addEventListener("close", () => {
        drawerRequest?.abort();
        if (drawerTrigger?.isConnected) drawerTrigger.focus({ preventScroll: true });
    });
    window.addEventListener("popstate", event => {
        if (event.state?.panelUrl) openPanel(event.state.panelUrl, location.href);
        else restoreEmpty();
    });
    const initialPanel = workspace.dataset.initialPanel || null;
    history.replaceState({ panelUrl: initialPanel }, "", location.href);
    loadCatalogue();
    if (initialPanel) openPanel(initialPanel, location.href);
})();
