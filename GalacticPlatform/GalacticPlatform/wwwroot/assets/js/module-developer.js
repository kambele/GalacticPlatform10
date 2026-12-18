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
    const classic = document.querySelector("[data-mdev-classic]");
    const libraryToggle = workspace.querySelector("[data-mdev-toggle-library]");
    const narrow = matchMedia("(max-width: 800px)");
    const reducedMotion = matchMedia("(prefers-reduced-motion: reduce)");
    const drafts = new Map();
    let catalogueRequest;
    let catalogueFilter;
    let searchTimer;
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

    function showLibrary(expanded) {
        workspace.dataset.libraryExpanded = expanded;
        libraryToggle.setAttribute("aria-expanded", expanded);
    }

    async function loadCatalogue(page = 1) {
        clearTimeout(searchTimer);
        catalogueRequest?.abort();
        const controller = new AbortController();
        catalogueRequest = controller;
        const url = new URL(workspace.dataset.catalogueUrl, location.href);
        const query = search.elements.q.value.trim();
        const status = search.elements.status.value;
        const filter = JSON.stringify([query, status]);
        if (filter !== catalogueFilter) page = 1;
        url.searchParams.set("q", query);
        url.searchParams.set("status", status);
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
                    for (const item of added.children) item.classList.add("module-dev-enter");
                    current.append(...added.children);
                    catalogue.querySelector("[data-mdev-catalogue-footer]").replaceWith(footer);
                }
            } else {
                catalogue.innerHTML = html;
            }
            catalogueFilter = filter;
            announcement.textContent = catalogue.querySelector("[data-mdev-result-count]")?.dataset.mdevResultCount || "";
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
        showLibrary(true);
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
            if (options.push && new URL(workspaceUrl, location.href).href !== location.href) {
                history.pushState({ panelUrl }, "", workspaceUrl);
            }
            markSelection();
            prepareSort();
            if (options.collapseLibrary) showLibrary(false);
            if (options.focus) {
                const target = panel.querySelector(".module-dev-tabs [aria-current]") || panel.querySelector("h2");
                target?.focus({ preventScroll: true });
                if (narrow.matches) panel.scrollIntoView({ block: "start", behavior: reducedMotion.matches ? "instant" : "smooth" });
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
        drawerTitle.textContent = link.dataset.mdevTitle || link.textContent.trim();
        drawer.innerHTML = '<p class="module-dev-placeholder">Loading editor…</p>';
        drawer.setAttribute("aria-busy", "true");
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
        } finally {
            if (drawerRequest === controller) drawer.removeAttribute("aria-busy");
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
            } else if (inDrawer && dialog.open && form.isConnected) {
                const result = form.querySelector("[data-mdev-import-result]");
                if (result) {
                    result.innerHTML = await response.text();
                    result.focus({ preventScroll: true });
                    if (result.querySelector("[data-mdev-import-applied='true']")) {
                        await Promise.all([loadCatalogue(), currentPanel ? openPanel(currentPanel, location.href) : undefined]);
                    }
                } else {
                    drawer.innerHTML = await response.text();
                    drawer.querySelector(".input-validation-error, .validation-summary-errors")?.scrollIntoView({ block: "nearest" });
                }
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
        const reload = area.querySelector("[data-mdev-reload]");
        const summary = area.querySelector("[data-mdev-sort-feedback]");
        const preview = area.querySelector("[data-mdev-preview]");
        const slots = Array.from(area.querySelectorAll("[data-mdev-slot]"));
        const items = () => Array.from(list.children);
        const order = () => items().map(item => item.dataset.sortId);
        const previous = order();
        const normalMessage = summary.textContent;
        const sortUrl = area.dataset.mdevSort;
        const panelUrl = currentPanel;
        const positions = slots.map(slot => [slot.dataset.position, slot.getAttribute("style")]);
        let revision = JSON.stringify([previous, positions]);
        let message = "";
        let saving = false;
        let stale = false;
        let sortable;

        function arrange(ids) {
            const byId = new Map(items().map(item => [item.dataset.sortId, item]));
            list.append(...ids.map(id => byId.get(id)));
        }

        const draft = drafts.get(sortUrl);
        if (draft?.revision === revision) arrange(draft.order);
        else if (draft) {
            drafts.delete(sortUrl);
            message = "The saved order changed. Your previous draft was cleared.";
        }

        function refresh() {
            const records = items();
            const next = order();
            const changed = next.some((id, index) => id !== previous[index]);
            if (changed) drafts.set(sortUrl, { revision, order: next });
            else drafts.delete(sortUrl);

            records.forEach((item, index) => {
                for (const [direction, edge] of [["up", 0], ["down", records.length - 1]]) {
                    const button = item.querySelector(`[data-mdev-move='${direction}']`);
                    button.disabled = saving || index === edge;
                    button.title = `Move ${item.dataset.sortName} ${direction}`;
                }
                const slot = slots[index];
                if (!slot) return;
                slot.querySelector("[data-mdev-slot-name]").textContent = item.dataset.sortName;
                slot.querySelector("[data-mdev-slot-type]").textContent = item.dataset.sortType || "";
                slot.querySelector("[data-mdev-slot-control]").draggable = !saving && records.length > 1;
                item.querySelector("[data-mdev-position]").textContent = slot.dataset.position;
            });

            area.classList.toggle("has-draft", changed);
            save.disabled = saving || stale || !changed;
            reset.disabled = saving || !changed;
            reload.hidden = !stale;
            summary.textContent = saving ? "Saving order…" : message || (changed ? "Unsaved order" : normalMessage);
        }

        function moved(item) {
            if (!stale) message = "";
            refresh();
            if (item) announcement.textContent = `${item.dataset.sortName} moved to position ${items().indexOf(item) + 1}.`;
        }

        if (window.Sortable && previous.length > 1) {
            sortable = window.Sortable.create(list, {
                handle: ".module-dev-grip",
                animation: reducedMotion.matches ? 0 : 185,
                delay: 140, delayOnTouchOnly: true, touchStartThreshold: 4,
                chosenClass: "module-dev-chosen", ghostClass: "module-dev-ghost", dragClass: "module-dev-drag",
                onStart: () => area.classList.add("is-sorting"),
                onEnd: event => {
                    area.classList.remove("is-sorting");
                    moved(event.oldIndex !== event.newIndex ? event.item : null);
                }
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
            moved(item);
            const nextFocus = move.disabled ? item.querySelector("[data-mdev-move]:not(:disabled)") : move;
            nextFocus?.focus({ preventScroll: true });
        });

        if (preview && slots.length > 1) {
            let origin;
            let target;
            function highlight(slot) {
                target?.classList.remove("is-drop-target");
                target = slot;
                target?.classList.add("is-drop-target");
            }
            function finishDrag() {
                origin?.classList.remove("is-drag-origin");
                origin = null;
                highlight(null);
            }
            preview.addEventListener("dragstart", event => {
                const control = event.target.closest("[data-mdev-slot-control]");
                if (!control || saving) return;
                origin = control.closest("[data-mdev-slot]");
                event.dataTransfer.effectAllowed = "move";
                event.dataTransfer.setData("text/plain", "layout control");
                origin.classList.add("is-drag-origin");
            });
            preview.addEventListener("dragover", event => {
                const slot = event.target.closest("[data-mdev-slot]");
                if (!origin || !slot || slot === origin || saving) return;
                event.preventDefault();
                event.dataTransfer.dropEffect = "move";
                if (target !== slot) highlight(slot);
            });
            preview.addEventListener("dragleave", event => {
                if (target && !target.contains(event.relatedTarget)) highlight(null);
            });
            preview.addEventListener("drop", event => {
                const slot = event.target.closest("[data-mdev-slot]");
                if (!origin || !slot || slot === origin || saving) return;
                event.preventDefault();
                const from = slots.indexOf(origin);
                const to = slots.indexOf(slot);
                const ids = order();
                [ids[from], ids[to]] = [ids[to], ids[from]];
                arrange(ids);
                finishDrag();
                moved(items()[to]);
            });
            preview.addEventListener("dragend", finishDrag);
        }

        reset.addEventListener("click", () => {
            arrange(previous);
            if (!stale) message = "";
            refresh();
        });
        reload.addEventListener("click", () => {
            drafts.delete(sortUrl);
            openPanel(panelUrl, location.href, { focus: true });
        });
        save.addEventListener("click", async () => {
            const visiblePanelRequest = panelRequest;
            const submitted = order();
            saving = true;
            sortable?.option("disabled", true);
            refresh();
            try {
                const response = await fetch(sortUrl, {
                    method: "POST", credentials: "same-origin",
                    headers: { "Content-Type": "application/json", RequestVerificationToken: token },
                    body: JSON.stringify({ previous, order: submitted })
                });
                if (response.redirected) {
                    window.location.assign(response.url);
                    return;
                }
                if (response.status === 409) {
                    const problem = await response.json();
                    stale = true;
                    message = problem.message;
                    return;
                }
                if (!response.ok) throw new Error("The order could not be saved. Try again.");
                const result = await response.json();
                const pendingDraft = drafts.get(sortUrl);
                if (pendingDraft?.revision === revision && pendingDraft.order.every((id, index) => id === submitted[index])) {
                    drafts.delete(sortUrl);
                }
                if (!area.isConnected) return;
                previous.splice(0, previous.length, ...submitted);
                revision = JSON.stringify([previous, positions]);
                message = result.message;
                if (panelRequest === visiblePanelRequest && await openPanel(panelUrl, location.href)) {
                    feedback(panel, result.message, "success");
                    panel.querySelector(".module-dev-tabs [aria-current]")?.focus({ preventScroll: true });
                }
            } catch (error) {
                message = error.message;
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
        else openPanel(link.dataset.mdevOpen, link.href, { push: true, focus: true, collapseLibrary: link.hasAttribute("data-module-id") });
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
    libraryToggle.addEventListener("click", () => showLibrary(workspace.dataset.libraryExpanded !== "true"));
    search.elements.q.addEventListener("input", () => {
        clearTimeout(searchTimer);
        searchTimer = setTimeout(() => loadCatalogue(), 220);
    });
    search.elements.status.addEventListener("change", () => loadCatalogue());
    window.addEventListener("beforeunload", event => {
        if (!drafts.size) return;
        event.preventDefault();
        event.returnValue = "";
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
