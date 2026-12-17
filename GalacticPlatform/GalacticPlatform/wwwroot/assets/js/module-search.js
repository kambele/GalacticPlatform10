(() => {
    const workspace = document.querySelector("[data-module-search]");
    if (!workspace) return;

    const rows = workspace.querySelector("[data-module-search-rows]");
    const results = workspace.querySelector("[data-module-results]");
    const toolbar = workspace.querySelector("[data-module-search-toolbar]");
    const status = workspace.querySelector("[data-module-search-status]");
    const errorBox = workspace.querySelector("[data-module-search-error]");
    const start = workspace.querySelector("[data-module-search-start]");
    const filterModal = workspace.querySelector("[data-module-search-filter]");
    const filterBody = workspace.querySelector("[data-module-search-filter-body]");
    const createSlot = workspace.querySelector("[data-module-search-create-slot]");
    let rowsRequest;
    let filterRequest;
    let filtersLoaded = false;
    let applied = new URLSearchParams();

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

    async function loadRows(page, options = applied, focus = false) {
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
        try {
            const response = await request(url, { signal: controller.signal });
            const html = await response.text();
            if (controller.signal.aborted) return;
            const template = document.createElement("template");
            template.innerHTML = html;
            if (!template.content.querySelector("[data-module-search-page]")) throw new Error("Incomplete results.");

            const view = rows.querySelector(".galactic-dynamic-view")?.dataset.view;
            // The existing record renderer includes scripts for table/grid and its row modals.
            window.jQuery(rows).html(html);
            if (view === "grid") rows.querySelector("[data-galactic-view-mode='grid']")?.click();
            toolbar.hidden = false;
            applied = options;
            status.textContent = rows.querySelector("[data-module-search-page]").dataset.moduleResultSummary;
            if (focus) status.focus();
        } catch {
            if (controller.signal.aborted) return;
            status.textContent = "";
            showError(errorBox, "The records could not be loaded.", () => loadRows(page, options, focus));
        } finally {
            if (rowsRequest === controller) rows.removeAttribute("aria-busy");
        }
    }

    function initializeFields(container, modal) {
        const select2 = window.jQuery.fn.select2;
        if (select2) window.jQuery(container).find("select.select2").not(".select2-hidden-accessible").select2({ dropdownParent: window.jQuery(modal) });
        if (window.flatpickr) {
            for (const input of container.querySelectorAll("input.date, input.datetime")) {
                if (input._flatpickr) continue;
                const withTime = input.classList.contains("datetime");
                window.flatpickr(input, { enableTime: withTime, dateFormat: withTime ? "Y-m-d H:i" : "Y-m-d", time_24hr: true });
            }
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
            if (clear) {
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
            const response = await request(form.action, { method: "POST", body: new FormData(form) });
            const data = await response.json();
            if (data.status !== "success") throw new Error("Filters could not be applied.");
            bootstrap.Modal.getInstance(filterModal)?.hide();
            const clear = form.querySelector("a[id^='filter-clear-']");
            if (clear) clear.style.display = "";
            toolbar.elements.q.value = "";
            toolbar.elements.field.value = "";
            loadRows(1, new URLSearchParams(new FormData(toolbar)));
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
        loadRows(1, new URLSearchParams(new FormData(toolbar)));
    });
    toolbar.addEventListener("change", event => {
        if (event.target.matches("select")) loadRows(1, new URLSearchParams(new FormData(toolbar)));
    });
    rows.addEventListener("click", event => {
        const button = event.target.closest("[data-module-result-page]");
        if (button && !button.disabled) loadRows(Number(button.dataset.moduleResultPage), applied, true);
    });
    filterModal.addEventListener("show.bs.modal", loadFilters);
    filterModal.addEventListener("hidden.bs.modal", () => {
        const pending = filterRequest;
        filterRequest = null;
        pending?.abort();
        filterBody.classList.remove("alert", "alert-danger");
        filterBody.removeAttribute("aria-busy");
    });
    workspace.querySelector("[data-module-search-create]")?.addEventListener("click", openCreate);
    workspace.querySelector("[data-module-search-browse]").addEventListener("click", () => loadRows(1));
    status.tabIndex = -1;

    if (workspace.dataset.hasFilters === "true") {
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
})();
