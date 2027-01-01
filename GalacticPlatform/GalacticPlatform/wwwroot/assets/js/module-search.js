window.GalacticModuleSearch = function mountModuleSearch(workspace, onClose) {
    const embedded = workspace.dataset.moduleSearchEmbedded === "true" && window.parent !== window;
    const related = workspace.dataset.moduleSearchRelated === "true";
    const keepFilterOpen = embedded || related;
    const lifetime = new AbortController();
    if (embedded) document.documentElement.setAttribute("data-module-search-embedded", "");
    const rows = workspace.querySelector("[data-module-search-rows]");
    const results = workspace.querySelector("[data-module-results]");
    const toolbar = workspace.querySelector("[data-module-search-toolbar]");
    const status = workspace.querySelector("[data-module-search-status]");
    const errorBox = workspace.querySelector("[data-module-search-error]");
    const start = workspace.querySelector("[data-module-search-start]");
    const filtersButton = workspace.querySelector("[data-module-search-open-filters]");
    const filterModal = workspace.querySelector("[data-module-search-filter]");
    const filterBody = workspace.querySelector("[data-module-search-filter-body]");
    const filterFeedback = workspace.querySelector("[data-module-search-filter-feedback]");
    const resultsModal = workspace.querySelector("[data-module-search-results-modal]");
    const resultsButton = workspace.querySelector("[data-module-search-open-results]");
    const createSlot = workspace.querySelector("[data-module-search-create-slot]");
    const recordRows = new WeakMap();
    let rowsRequest;
    let filterRequest;
    let filtersLoaded = false;
    let filtersApplied = false;
    let presentingResults = false;
    let resultsOpened = false;
    let applied = new URLSearchParams();
    let appliedFilters = null;
    const showFullscreenResults = resultsModal ? initializeResultsModal() : null;

    function notifyLauncher(message) {
        if (embedded) window.parent.postMessage(message, location.origin);
    }

    async function request(url, options = {}) {
        const response = await fetch(url, { cache: "no-store", ...options });
        if (response.redirected) {
            location.assign(response.url);
            throw new Error("Your session has changed.");
        }
        if (!response.ok) throw new Error("The request could not be completed.");
        return response;
    }

    function showError(container, message, retry) {
        const button = document.createElement("button");
        button.type = "button";
        button.className = "btn btn-sm btn-light";
        button.textContent = "Try again";
        button.addEventListener("click", retry);
        container.classList.add("alert", "alert-danger");
        container.replaceChildren(document.createTextNode(message + " "), button);
        container.hidden = false;
    }

    function disposeRows() {
        for (const toggle of rows.querySelectorAll(".module-search-record-actions [data-bs-toggle='dropdown']")) {
            bootstrap.Dropdown.getInstance(toggle)?.dispose();
        }
        for (const modal of rows.querySelectorAll(".modal")) {
            bootstrap.Modal.getInstance(modal)?.dispose();
        }
    }

    async function loadRows(page, options = applied, focus = false, fullscreen = false, filters = appliedFilters) {
        rowsRequest?.abort();
        const controller = new AbortController();
        rowsRequest = controller;
        const url = new URL(workspace.dataset.rowsUrl, location.href);
        for (const [name, value] of options) if (value) url.searchParams.set(name, value);
        url.searchParams.set("resultPage", page);

        rows.setAttribute("aria-busy", "true");
        errorBox.hidden = true;
        start.hidden = true;
        status.textContent = "Loading records…";
        const loadingInFilter = keepFilterOpen && fullscreen && filterModal.classList.contains("show");
        if (loadingInFilter) {
            filterFeedback.classList.remove("alert", "alert-danger");
            filterFeedback.textContent = status.textContent;
            filterFeedback.hidden = false;
        }
        try {
            const response = await request(url, {
                signal: controller.signal,
                ...(filters ? { method: "POST", body: filters } : {})
            });
            const html = await response.text();
            if (controller.signal.aborted) return;
            const template = document.createElement("template");
            template.innerHTML = html;
            if (!template.content.querySelector("[data-module-search-page]")) throw new Error("Incomplete results.");

            const view = rows.querySelector(".galactic-dynamic-view")?.dataset.view;
            disposeRows();
            // The existing record renderer includes scripts for table/grid and its row modals.
            window.jQuery(rows).html(html);
            enhanceRecordTables();
            if (view === "grid") rows.querySelector("[data-galactic-view-mode='grid']")?.click();
            toolbar.hidden = false;
            applied = options;
            appliedFilters = filters;
            const clear = related && filterBody.querySelector("a[id^='filter-clear-']");
            if (clear) clear.style.display = filters ? "" : "none";
            status.textContent = rows.querySelector("[data-module-search-page]").dataset.moduleResultSummary;
            if (resultsButton) resultsButton.hidden = false;
            if (fullscreen) {
                if (loadingInFilter) {
                    presentingResults = true;
                    filterFeedback.hidden = true;
                    bootstrap.Modal.getInstance(filterModal)?.hide();
                    presentingResults = false;
                    // Let the filter handoff finish restoring the results card before reopening it.
                    await Promise.resolve();
                    if (controller.signal.aborted) return;
                }
                showFullscreenResults();
            }
            else if (focus) status.focus();
        } catch {
            if (controller.signal.aborted) return;
            status.textContent = loadingInFilter ? rows.querySelector("[data-module-search-page]")?.dataset.moduleResultSummary ?? "" : "";
            showError(loadingInFilter ? filterFeedback : errorBox,
                "The records could not be loaded.", () => loadRows(page, options, focus, fullscreen, filters));
        } finally {
            if (rowsRequest === controller) rows.removeAttribute("aria-busy");
        }
    }

    function initializeResultsModal() {
        const home = document.createComment("module results");
        results.before(home);
        const modalBody = resultsModal.querySelector("[data-module-search-results-body]");
        const dialog = bootstrap.Modal.getOrCreateInstance(resultsModal);
        let child = null;

        function show(focusTarget = status) {
            if (document.querySelector(".modal.show")) return;
            modalBody.append(results);
            dialog.show();
            resultsOpened = true;
            (focusTarget.getClientRects().length ? focusTarget : status).focus({ preventScroll: true });
        }

        resultsButton.addEventListener("click", () => show());
        resultsModal.addEventListener("hidden.bs.modal", event => {
            if (event.target !== resultsModal) return;
            // Bootstrap's dialog links hide the results before opening the next dialog.
            queueMicrotask(() => {
                if (child || resultsModal.classList.contains("show")) return;
                if (related) {
                    lifetime.abort();
                    rowsRequest?.abort();
                    filterRequest?.abort();
                    disposeRows();
                    bootstrap.Modal.getInstance(filterModal)?.dispose();
                    dialog.dispose();
                    workspace.remove();
                    onClose?.();
                    return;
                }
                home.after(results);
                notifyLauncher("galactic-search-close");
                resultsButton.focus({ preventScroll: true });
            });
        });

        document.addEventListener("show.bs.modal", event => {
            const next = event.target;
            const trigger = event.relatedTarget;
            if (next === resultsModal || !(trigger instanceof Element) || !resultsModal.contains(trigger)) return;

            child = next;
            const dropdown = trigger.closest(".dropdown-menu")?.parentElement.querySelector('[data-bs-toggle="dropdown"]');
            if (dropdown) bootstrap.Dropdown.getInstance(dropdown)?.hide();
            dialog.hide();

            // The record dialog already moves to the body in configureRecordModal.
            const position = resultsModal.contains(next) && !next.classList.contains("module-search-record-modal")
                ? document.createComment("result action dialog") : null;
            if (position) {
                next.before(position);
                document.body.append(next);
            }

            next.addEventListener("hidden.bs.modal", function resume(event) {
                if (event.target !== next) return;
                next.removeEventListener("hidden.bs.modal", resume);
                const replacingResults = next === filterModal && (keepFilterOpen ? presentingResults : filtersApplied);
                queueMicrotask(() => {
                    if (position) position.replaceWith(next);
                    child = null;
                    if (replacingResults) home.after(results);
                    else show(dropdown || trigger);
                });
            });
        }, { capture: true, signal: lifetime.signal });

        return show;
    }

    function enhanceRecordTables() {
        for (const table of rows.querySelectorAll(".module-search-paged-table")) {
            const scrollport = table.closest(".table-responsive");
            if (scrollport) {
                scrollport.classList.add("module-search-table-scroll");
                scrollport.tabIndex = 0;
                scrollport.setAttribute("role", "region");
                scrollport.setAttribute("aria-label", "Scrollable results table");
            }

            const header = table.tHead?.rows[0]?.cells[0];
            if (header?.dataset.filter === "false") {
                header.classList.add("module-search-record-actions");
                header.scope = "col";
                header.textContent = "Record";
            }

            addExcelButton(table, table.closest(".galactic-dynamic-view") || scrollport || table);

            for (const body of table.tBodies) {
                for (const row of body.rows) {
                    row.removeAttribute("onclick");
                    row.style.removeProperty("background-color");
                    row.style.removeProperty("cursor");
                    const actions = row.cells[0];
                    const show = actions?.querySelector('[data-bs-toggle="modal"][data-bs-target^="#Show_"]');
                    if (!show) continue;
                    const modal = rows.querySelector("#" + CSS.escape(show.dataset.bsTarget.slice(1)));
                    if (!modal) continue;

                    row.classList.add("module-search-record-row");
                    actions.classList.add("module-search-record-actions");

                    const toggle = actions.querySelector('[data-bs-toggle="dropdown"]');
                    if (toggle) {
                        toggle.setAttribute("aria-label", "Record actions");
                        toggle.title = "Record actions";
                        bootstrap.Dropdown.getOrCreateInstance(toggle, {
                            boundary: document.documentElement,
                            popperConfig: config => ({ ...config, strategy: "fixed" })
                        });
                    }

                    const title = modal.querySelector(".modal-title");
                    const open = document.createElement("button");
                    open.type = "button";
                    open.className = "btn btn-light btn-icon btn-sm module-search-open-record";
                    open.dataset.moduleOpenRecord = "";
                    open.title = "Open record";
                    open.setAttribute("aria-label", title ? "Open record — " + title.textContent.trim() : "Open record");
                    open.setAttribute("aria-haspopup", "dialog");
                    const icon = document.createElement("i");
                    icon.className = "ph-arrow-up-right";
                    icon.setAttribute("aria-hidden", "true");
                    open.append(icon);
                    actions.prepend(open);
                    recordRows.set(row, { modal, open });
                    configureRecordModal(modal, title, open, toggle);
                }
            }
        }
    }

    function addExcelButton(table, view) {
        const heading = table.tHead?.rows[0];
        if (!heading || !table.tBodies.length || !workspace.dataset.excelUrl) return;

        const button = document.createElement("button");
        button.type = "button";
        button.className = "btn btn-sm btn-outline-light ms-1";
        button.title = "Export the displayed rows to Excel";
        const icon = document.createElement("i");
        icon.className = "ph-file-xls me-1";
        icon.setAttribute("aria-hidden", "true");
        button.append(icon, "Excel");
        button.addEventListener("click", () => exportTable(table, heading, button));
        view.before(button);
    }

    async function exportTable(table, heading, button) {
        if (button.disabled) return;
        const displayed = element => !element.hidden && getComputedStyle(element).display !== "none";
        const columns = Array.from(heading.cells).filter(cell => cell.dataset.filter !== "false" && displayed(cell));
        const workbook = {
            columns: columns.map(cell => cell.innerText.trim()),
            rows: Array.from(table.tBodies).flatMap(body => Array.from(body.rows))
                .filter(row => row.cells.length === heading.cells.length && displayed(row))
                .map(row => columns.map(cell => row.cells[cell.cellIndex].innerText.trim()))
        };
        if (!workbook.columns.length || !workbook.rows.length) return;

        button.disabled = true;
        errorBox.hidden = true;
        try {
            const token = workspace.querySelector('input[name="__RequestVerificationToken"]').value;
            const response = await request(workspace.dataset.excelUrl, {
                method: "POST",
                headers: { "Content-Type": "application/json", RequestVerificationToken: token },
                body: JSON.stringify(workbook),
                signal: lifetime.signal
            });
            const url = URL.createObjectURL(await response.blob());
            const download = document.createElement("a");
            download.href = url;
            download.download = workspace.dataset.excelFilename;
            document.body.append(download);
            download.click();
            download.remove();
            setTimeout(() => URL.revokeObjectURL(url), 1000);
        } catch {
            if (!lifetime.signal.aborted)
                showError(errorBox, "The Excel file could not be downloaded.", () => button.click());
        } finally {
            button.disabled = false;
        }
    }

    function configureRecordModal(modal, title, open, dropdown) {
        let originalPosition;
        let focusTarget;
        modal.classList.add("module-search-record-modal");
        modal.tabIndex = -1;
        if (title) {
            title.id = modal.id + "-title";
            modal.setAttribute("aria-labelledby", title.id);
        }

        modal.addEventListener("show.bs.modal", event => {
            if (event.target !== modal) return;
            const trigger = event.relatedTarget;
            focusTarget = trigger?.closest(".dropdown-menu")?.parentElement.querySelector('[data-bs-toggle="dropdown"]') || open;
            if (dropdown) bootstrap.Dropdown.getInstance(dropdown)?.hide();
            if (focusTarget !== open) bootstrap.Dropdown.getInstance(focusTarget)?.hide();
            modal.querySelector(".modal-dialog")?.classList.add("modal-fullscreen");
            const fullscreenToggle = modal.querySelector("[data-modal-fullscreen-toggle]");
            if (fullscreenToggle) {
                fullscreenToggle.setAttribute("aria-label", "Restore modal");
                fullscreenToggle.title = "Restore modal";
                const icon = fullscreenToggle.querySelector("i");
                icon?.classList.replace("ph-corners-out", "ph-corners-in");
            }
            originalPosition = document.createComment("record modal");
            modal.before(originalPosition);
            document.body.append(modal);
        });

        modal.addEventListener("hidden.bs.modal", event => {
            if (event.target !== modal) return;
            if (originalPosition?.isConnected) originalPosition.replaceWith(modal);
            else {
                bootstrap.Modal.getInstance(modal)?.dispose();
                modal.remove();
            }
            (focusTarget?.isConnected ? focusTarget : status).focus({ preventScroll: true });
        });
    }

    function initializeFields(container, modal) {
        const select2 = window.jQuery.fn.select2;
        if (select2) window.jQuery(container).find("select.select2").not(".select2-hidden-accessible").select2({ dropdownParent: window.jQuery(modal) });
        for (const input of container.querySelectorAll("input.date, input.datetime")) {
            if (input._flatpickr) continue;
            const withTime = input.classList.contains("datetime");
            if (window.flatpickr) {
                window.flatpickr(input, { enableTime: withTime, dateFormat: withTime ? "Y-m-d H:i" : "Y-m-d", time_24hr: true });
            } else if (related) input.type = withTime ? "datetime-local" : "date";
        }
        container.dispatchEvent(new Event("module-filter:loaded", { bubbles: true }));
    }

    async function loadFilters() {
        if (filtersLoaded || filterRequest) return;
        const controller = new AbortController();
        filterRequest = controller;
        filterBody.classList.remove("alert", "alert-danger");
        filterBody.setAttribute("aria-busy", "true");
        filterBody.replaceChildren("Loading filters…");
        try {
            const response = await request(workspace.dataset.filtersUrl, { signal: controller.signal });
            const html = await response.text();
            if (controller.signal.aborted) return;
            window.jQuery(filterBody).html(html);
            const form = filterBody.querySelector("form");
            if (!form) throw new Error("Incomplete filters.");
            form.addEventListener("submit", applyFilters, true);
            const clear = form.querySelector("a[id^='filter-clear-']");
            if (related) {
                form.removeAttribute("onsubmit");
                form.action = workspace.dataset.rowsUrl;
                if (clear) {
                    clear.href = "#";
                    clear.addEventListener("click", event => {
                        event.preventDefault();
                        form.reset();
                        for (const input of form.querySelectorAll("input")) input._flatpickr?.clear();
                        window.jQuery(form).find("select.select2").trigger("change.select2");
                        loadRows(1, readToolbar(), false, true, null);
                    });
                }
            } else if (clear) {
                const url = new URL(clear.href);
                url.searchParams.set("return_url", location.pathname + location.search);
                clear.href = url;
            }
            initializeFields(filterBody, filterModal);
            filtersLoaded = true;
        } catch {
            if (!controller.signal.aborted) showError(filterBody, "The filters could not be loaded.", loadFilters);
        } finally {
            if (filterRequest === controller) {
                filterRequest = null;
                filterBody.removeAttribute("aria-busy");
            }
        }
    }

    function readToolbar() {
        return new URLSearchParams(new FormData(toolbar));
    }

    async function applyFilters(event) {
        event.preventDefault();
        event.stopImmediatePropagation();
        const form = event.currentTarget;
        const submit = form.querySelector("button[type=submit]");
        if (submit.disabled) return;
        submit.disabled = true;
        const previousError = form.querySelector("[data-filter-submit-error]");
        previousError?.remove();
        try {
            if (related) {
                toolbar.elements.q.value = "";
                toolbar.elements.field.value = "";
                await loadRows(1, readToolbar(), false, true, new FormData(form));
                return;
            }
            const response = await request(form.action, { method: "POST", body: new FormData(form) });
            const data = await response.json();
            if (data.status !== "success") throw new Error("Filters could not be applied.");
            if (embedded && !filterModal.classList.contains("show")) return;
            filtersApplied = true;
            if (!embedded) bootstrap.Modal.getInstance(filterModal)?.hide();
            const clear = form.querySelector("a[id^='filter-clear-']");
            if (clear) clear.style.display = "";
            toolbar.elements.q.value = "";
            toolbar.elements.field.value = "";
            const loading = loadRows(1, readToolbar(), false, Boolean(resultsModal));
            if (embedded) await loading;
        } catch {
            const message = document.createElement("p");
            message.className = "alert alert-danger";
            message.dataset.filterSubmitError = "";
            message.setAttribute("role", "alert");
            message.textContent = "The filters could not be applied. Try again.";
            form.prepend(message);
        } finally {
            submit.disabled = false;
        }
    }

    async function openCreate(event) {
        const button = event.currentTarget;
        button.disabled = true;
        button.setAttribute("aria-busy", "true");
        errorBox.hidden = true;
        try {
            const response = await request(workspace.dataset.createUrl);
            window.jQuery(createSlot).html(await response.text());
            const modal = document.getElementById(workspace.dataset.createId);
            if (!modal) throw new Error("Incomplete form.");
            modal.querySelector(".modal-dialog")?.classList.add("modal-dialog-scrollable");
            modal.addEventListener("hidden.bs.modal", () => {
                bootstrap.Modal.getInstance(modal)?.dispose();
                createSlot.replaceChildren();
                button.focus();
            }, { once: true });
            initializeFields(modal, modal);
            bootstrap.Modal.getOrCreateInstance(modal).show();
        } catch {
            showError(errorBox, "The Quick Add form could not be loaded.", () => button.click());
        } finally {
            button.disabled = false;
            button.removeAttribute("aria-busy");
        }
    }

    toolbar.addEventListener("submit", event => {
        event.preventDefault();
        loadRows(1, readToolbar());
    });
    toolbar.addEventListener("change", event => {
        if (event.target.matches("select")) loadRows(1, readToolbar());
    });
    rows.addEventListener("click", event => {
        if (!(event.target instanceof Element)) return;
        const button = event.target.closest("[data-module-result-page]");
        if (button && !button.disabled) {
            loadRows(Number(button.dataset.moduleResultPage), applied, true);
            return;
        }
        if (event.defaultPrevented || event.button !== 0 || event.altKey || event.ctrlKey || event.metaKey || event.shiftKey ||
            rows.getAttribute("aria-busy") === "true") return;
        const row = event.target.closest("tr");
        const record = recordRows.get(row);
        if (!record) return;
        if (!event.target.closest("[data-module-open-record]") &&
            event.target.closest("a, button, input, select, textarea, label, summary, [role='button'], [contenteditable], .dropdown-menu")) return;
        const selection = window.getSelection();
        if (selection && !selection.isCollapsed && selection.containsNode(row, true)) return;
        bootstrap.Modal.getOrCreateInstance(record.modal).show(record.open);
    });
    filterModal.addEventListener("show.bs.modal", () => {
        filtersApplied = false;
        if (filterFeedback) filterFeedback.hidden = true;
        loadFilters();
    });
    filterModal.addEventListener("shown.bs.modal", () => notifyLauncher("galactic-search-ready"));
    filterModal.addEventListener("hidden.bs.modal", () => {
        const pending = filterRequest;
        filterRequest = null;
        pending?.abort();
        filterBody.classList.remove("alert", "alert-danger");
        filterBody.removeAttribute("aria-busy");
        if (keepFilterOpen && !presentingResults && !filterFeedback.hidden && rows.getAttribute("aria-busy") === "true") {
            rowsRequest?.abort();
            status.textContent = rows.querySelector("[data-module-search-page]")?.dataset.moduleResultSummary ?? "";
        }
        if (!presentingResults && !resultsOpened) notifyLauncher("galactic-search-close");
    });
    workspace.querySelector("[data-module-search-create]")?.addEventListener("click", openCreate);
    workspace.querySelector("[data-module-search-browse]").addEventListener("click", () => loadRows(1, applied, false, Boolean(resultsModal)));
    status.tabIndex = -1;

    if (related) {
        loadRows(1);
        showFullscreenResults();
    } else if (resultsModal) filtersButton.click();
    else if (workspace.dataset.hasFilters === "true") {
        if (!window.IntersectionObserver) loadRows(1);
        else {
            const observer = new IntersectionObserver(entries => {
                if (!entries.some(entry => entry.isIntersecting)) return;
                observer.disconnect();
                if (!rowsRequest) loadRows(1);
            });
            observer.observe(results);
        }
    }
};

(() => {
    const workspace = document.querySelector("[data-module-search]");
    if (workspace) window.GalacticModuleSearch(workspace);
})();
