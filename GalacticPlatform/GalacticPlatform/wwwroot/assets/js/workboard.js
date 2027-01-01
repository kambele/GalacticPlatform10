(() => {
    const board = document.querySelector("[data-workboard-id]");
    if (!board) return;

    const tasks = board.querySelector("#workflow-container") ?? document.createElement("div");
    const taskTab = tasks.id ? board.querySelector(`a[href="#${tasks.parentElement.id}"]`) : null;
    const feedback = board.querySelector("[data-workboard-feedback]");
    const sidebar = document.querySelector("#workboard-sidebar");
    const embedded = board.dataset.workboardEmbedded === "true" && window.parent !== window;
    const returnUrl = new URL(board.dataset.workboardReturnUrl, location.href);
    let selectionRequest;
    if (!tasks.id) {
        tasks.id = "workflow-container";
        board.querySelector(".workboard-workspace").prepend(tasks);
    }
    if (taskTab) taskTab.textContent = "Tasks";

    function notifyQueue(deleted = false) {
        if (embedded) window.parent.postMessage({ type: "galactic-workboard-updated", deleted }, location.origin);
    }

    function report(text, error = false) {
        const modal = document.querySelector(".modal.show .modal-body");
        let message = feedback;
        if (modal && error) {
            message = modal.querySelector("[data-workboard-form-feedback]") ?? document.createElement("p");
            message.dataset.workboardFormFeedback = "";
            message.setAttribute("role", "alert");
            modal.prepend(message);
        }
        message.className = "alert " + (error ? "alert-danger" : "alert-success");
        message.textContent = text;
        message.hidden = false;
    }

    function loadTasks() {
        const requested = new URL(location.href).searchParams.get("task");
        tasks.setAttribute("aria-busy", "true");
        const loading = document.createElement("p");
        loading.className = "text-muted mb-0";
        loading.setAttribute("role", "status");
        loading.textContent = "Loading workflow tasks…";
        tasks.replaceChildren(loading);
        getWorkflow(board.dataset.workboardId, returnUrl.pathname + returnUrl.search, requested)
            .done(() => {
                enhanceModalButtons(tasks);
                const selected = tasks.querySelector('[data-workboard-select-task][aria-current="step"]');
                const current = new URL(location.href);
                if (requested && current.searchParams.get("task") === requested && selected?.dataset.workboardSelectTask !== requested) {
                    current.searchParams.delete("task");
                    history.replaceState(history.state, "", current);
                }
                const list = selected?.closest(".workflow-step-list");
                if (list) {
                    const offset = selected.getBoundingClientRect().bottom - list.getBoundingClientRect().bottom;
                    if (offset > 0) list.scrollTop += offset + 8;
                }
            })
            .fail(() => {
                const message = document.createElement("p");
                message.className = "alert alert-warning";
                message.setAttribute("role", "status");
                message.textContent = "The workflow tasks could not be loaded.";
                const retry = document.createElement("button");
                retry.type = "button";
                retry.className = "btn btn-light btn-sm ms-2";
                retry.textContent = "Try again";
                retry.addEventListener("click", loadTasks, { once: true });
                message.append(retry);
                tasks.replaceChildren(message);
            })
            .always(() => tasks.removeAttribute("aria-busy"));
    }

    function selectTask(button) {
        selectionRequest?.abort();
        if (button.getAttribute("aria-current") === "step") return;

        const panel = tasks.querySelector("#workboard-task-detail");
        const feedback = tasks.querySelector("[data-workboard-task-error]");
        const status = tasks.querySelector("[data-workboard-task-status]");
        const id = button.dataset.workboardSelectTask;
        const label = button.querySelector("strong").textContent.trim();
        const next = new URL(returnUrl);
        next.searchParams.set("task", id);
        feedback.replaceChildren();
        panel.setAttribute("aria-busy", "true");
        status.className = "text-muted mb-2";
        status.textContent = "Loading " + label + "…";
        const request = getWorkflow(board.dataset.workboardId, next.pathname + next.search, id, panel);
        selectionRequest = request;
        request.done(() => {
            enhanceModalButtons(panel);
            tasks.querySelector('[data-workboard-select-task][aria-current="step"]')?.removeAttribute("aria-current");
            button.setAttribute("aria-current", "step");
            const current = new URL(location.href);
            current.searchParams.set("task", id);
            history.replaceState(history.state, "", current);
            status.className = "visually-hidden";
            status.textContent = label + " loaded.";
            if (matchMedia("(max-width: 767.98px)").matches) {
                panel.scrollIntoView({ block: "start" });
                panel.querySelector("[data-workboard-task-title]")?.focus({ preventScroll: true });
            }
        }).fail((_, reason) => {
            if (reason === "abort") {
                status.textContent = "";
                return;
            }
            status.textContent = "";
            const error = document.createElement("p");
            error.className = "alert alert-warning";
            error.setAttribute("role", "alert");
            error.textContent = "This task could not be loaded. ";
            const retry = document.createElement("button");
            retry.type = "button";
            retry.className = "btn btn-light btn-sm";
            retry.textContent = "Try again";
            retry.addEventListener("click", () => selectTask(button), { once: true });
            error.append(retry);
            feedback.replaceChildren(error);
        }).always(() => {
            if (selectionRequest !== request) return;
            selectionRequest = null;
            panel.removeAttribute("aria-busy");
            status.className = "visually-hidden";
        });
    }

    tasks.addEventListener("input", event => {
        if (!event.target.matches("[data-workboard-task-filter]")) return;
        const query = event.target.value.trim().toLocaleLowerCase();
        const items = [...tasks.querySelectorAll("[data-workboard-task-filter-text]")];
        let count = 0;
        for (const item of items) {
            item.hidden = !item.dataset.workboardTaskFilterText.toLocaleLowerCase().includes(query);
            if (!item.hidden) count++;
        }
        tasks.querySelector("[data-workboard-task-count]").textContent = query
            ? count + " of " + items.length + " tasks" : items.length + (items.length === 1 ? " task" : " tasks");
        tasks.querySelector("[data-workboard-task-no-matches]").hidden = count > 0;
    });

    function enhanceModalButtons(root) {
        for (const trigger of root.querySelectorAll('a[data-bs-toggle="modal"]:not([href])')) {
            trigger.href = "#";
            trigger.setAttribute("role", "button");
            const modal = document.getElementById(trigger.dataset.bsTarget?.slice(1));
            if (modal && !modal.hasAttribute("tabindex")) modal.tabIndex = -1;
            trigger.addEventListener("keydown", event => {
                if (event.key !== " ") return;
                event.preventDefault();
                trigger.click();
            });
        }
    }

    function closeMobileSidebar() {
        if (sidebar.classList.contains("sidebar-mobile-expanded")) sidebar.querySelector(".sidebar-mobile-end-toggle").click();
    }

    sidebar.querySelector("[data-workboard-show-tasks]").addEventListener("click", () => {
        closeMobileSidebar();
        taskTab?.click();
        (taskTab ?? tasks).scrollIntoView({ block: "nearest" });
        const selected = tasks.querySelector('[data-workboard-select-task][aria-current="step"]');
        (selected?.getClientRects().length ? selected : taskTab)?.focus({ preventScroll: true });
    });

    document.addEventListener("show.bs.modal", event => {
        const modal = event.target;
        const withinBoard = ".modal, #workboard-sidebar, [data-workboard-id]";
        if (modal.parentElement?.closest(withinBoard) || event.relatedTarget?.closest(withinBoard)) {
            if (modal.parentElement !== document.body) {
                const position = document.createComment("Workboard modal");
                modal.before(position);
                document.body.append(modal);
                modal.addEventListener("hidden.bs.modal", function restore(event) {
                    if (event.target !== modal) return;
                    modal.removeEventListener("hidden.bs.modal", restore);
                    if (position.isConnected) position.replaceWith(modal);
                    else {
                        window.bootstrap.Modal.getInstance(modal)?.dispose();
                        modal.remove();
                    }
                });
            }
            closeMobileSidebar();
        }
    }, true);

    const recordTab = [...board.querySelectorAll('a[data-bs-toggle="tab"][href^="#vertical-left-tab-"]')]
        .find(link => link.hash.slice(1) === board.dataset.workboardTab);
    recordTab?.click();
    board.addEventListener("shown.bs.tab", event => {
        const tab = event.target.hash?.slice(1);
        if (!tab?.startsWith("vertical-left-tab-")) return;
        const current = new URL(location.href);
        if (event.target === taskTab) current.searchParams.delete("tab");
        else current.searchParams.set("tab", tab);
        history.replaceState(history.state, "", current);
    });

    function keepWorkspaceTab(value) {
        if (!value) return value;
        const destination = new URL(value, location.href);
        if (destination.origin !== returnUrl.origin || destination.pathname !== returnUrl.pathname) return value;
        const current = new URL(location.href).searchParams;
        for (const name of ["tab", "task"]) {
            if (current.has(name)) destination.searchParams.set(name, current.get(name));
        }
        return destination.pathname + destination.search;
    }

    document.addEventListener("submit", event => {
        const field = event.target.elements?.namedItem("return_url");
        if (field?.value) field.value = keepWorkspaceTab(field.value);
    }, true);

    function toggleTask(button) {
        const card = button.closest(".workboard-task");
        const expanded = card.classList.toggle("card-fullscreen");
        button.setAttribute("aria-pressed", String(expanded));
        button.setAttribute("aria-label", expanded ? "Exit task fullscreen" : "Expand task");
        board.closest(".content-inner")?.classList.toggle("overflow-hidden", expanded);
    }

    tasks.addEventListener("click", event => {
        const selection = event.target.closest("[data-workboard-select-task]");
        if (selection) {
            selectTask(selection);
            return;
        }
        const button = event.target.closest("[data-workboard-expand]");
        if (button) toggleTask(button);
    });
    document.addEventListener("keydown", event => {
        if (event.key !== "Escape" || event.defaultPrevented || document.querySelector(".modal.show, .swal2-container")) return;
        const button = tasks.querySelector('[data-workboard-expand][aria-pressed="true"]');
        if (!button) return;
        event.preventDefault();
        toggleTask(button);
        button.focus();
    });

    $.ajaxPrefilter((options, originalOptions, request) => {
        const url = new URL(options.url, location.href);
        if (url.origin === location.origin && options.type.toUpperCase() === "POST" && /\/PostAjax(?:\/Post)?\/?$/i.test(url.pathname)) {
            request.setRequestHeader("X-Galactic-Workboard", "1");
            if (options.data instanceof FormData && options.data.has("return_url"))
                options.data.set("return_url", keepWorkspaceTab(options.data.get("return_url")));
        }
    });
    $(document).on("ajaxSuccess", (_, request) => {
        if (request.getResponseHeader("X-Galactic-Workboard-Updated") !== "1") return;
        notifyQueue();
        report("Changes saved.");
    }).on("ajaxError", (_, request, options) => {
        const url = new URL(options.url, location.href);
        if (url.origin === location.origin && /\/PostAjax(?:\/Post)?\/?$/i.test(url.pathname)) {
            report("The change could not be saved. Check the form and try again.", true);
        }
    });

    const deletion = sidebar.querySelector("[data-workboard-delete]");
    deletion?.addEventListener("submit", async event => {
        event.preventDefault();
        const button = deletion.querySelector("button");
        if (button.disabled) return;
        button.disabled = true;
        try {
            const confirmed = window.Swal
                ? (await window.Swal.fire({ title: "Delete work item?", icon: "warning", showCancelButton: true, confirmButtonText: "Delete" })).isConfirmed
                : window.confirm("Delete this work item?");
            if (!confirmed) return;
            const response = await fetch(deletion.action, { method: "POST", body: new FormData(deletion) });
            if (response.status !== 204) throw new Error("Deletion did not complete.");
            if (embedded) notifyQueue(true);
            else location.assign(board.querySelector(".workboard-back").href);
        } catch {
            report("The work item could not be deleted. Try again.", true);
        } finally {
            button.disabled = false;
        }
    });

    enhanceModalButtons(board);
    enhanceModalButtons(sidebar);
    loadTasks();
})();
