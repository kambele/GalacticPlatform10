(() => {
    const form = document.querySelector("[data-launch-search]");
    const catalogue = document.querySelector("[data-launch-catalogue]");
    const hero = document.querySelector("[data-launch-hero]");
    const status = document.querySelector("[data-launch-announcement]");
    const profile = document.querySelector("[data-launch-profile]");
    const dialog = document.querySelector("[data-launch-search-dialog]");
    if (!form || !catalogue || !dialog) return;
    const searchInput = form.elements.q;
    const suggestions = form.querySelector("[data-launch-suggestions]");
    const suggestionList = form.querySelector("[data-suggestion-list]");
    const suggestionMessage = form.querySelector("[data-suggestion-message]");
    const suggestionStatus = form.querySelector("[data-suggestion-status]");
    const feedback = dialog.querySelector("[data-launch-search-feedback]");
    const message = dialog.querySelector("[data-launch-search-message]");
    const fallback = dialog.querySelector("[data-launch-search-fallback]");
    const workboard = document.querySelector("[data-launch-workboard]");
    const workboardTitle = workboard.querySelector("[data-launch-workboard-title]");
    const workboardFull = workboard.querySelector("[data-launch-workboard-full]");
    const workboardContent = workboard.querySelector("[data-launch-workboard-content]");
    const workboardMessage = workboard.querySelector("[data-launch-workboard-message]");

    let workboardOpener;
    let pending;
    let countRequest;
    let countObserver;
    let frame;
    let opener;
    let suggestionTimer;
    let suggestionRequest;
    let activeSuggestion = -1;

    function closeSuggestions() {
        clearTimeout(suggestionTimer);
        suggestionTimer = undefined;
        suggestionRequest?.abort();
        suggestionRequest = undefined;
        activeSuggestion = -1;
        suggestions.hidden = true;
        suggestionList.replaceChildren();
        suggestionList.removeAttribute("aria-busy");
        searchInput.setAttribute("aria-expanded", "false");
        searchInput.removeAttribute("aria-activedescendant");
        suggestionStatus.textContent = "";
    }

    function showSuggestionMessage(text) {
        suggestionMessage.textContent = text;
        suggestionMessage.hidden = !text;
    }

    function createSuggestion(record, query, index) {
        const link = document.createElement("a");
        link.className = "launch-suggestion";
        link.id = "launch-search-option-" + index;
        link.href = record.detailsUrl;
        link.dataset.launchPreview = record.previewUrl;
        link.dataset.recordTitle = record.label;
        link.tabIndex = -1;
        link.setAttribute("role", "option");
        link.setAttribute("aria-selected", "false");

        const title = document.createElement("strong");
        title.textContent = record.label;
        const module = document.createElement("span");
        module.className = "launch-suggestion-module";
        module.textContent = record.module;
        link.append(title, module);
        if (record.match) {
            const excerpt = document.createElement("span");
            excerpt.className = "launch-suggestion-match";
            excerpt.append(record.match.field + " · ");
            const text = record.match.text;
            const position = text.toLowerCase().indexOf(query.toLowerCase());
            if (position < 0) excerpt.append(text);
            else {
                const highlight = document.createElement("mark");
                highlight.textContent = text.slice(position, position + query.length);
                excerpt.append(text.slice(0, position), highlight, text.slice(position + query.length));
            }
            link.append(excerpt);
        }
        return link;
    }

    async function loadSuggestions(query) {
        const request = new AbortController();
        suggestionRequest = request;
        const url = new URL(form.dataset.suggestionsUrl, location.href);
        url.searchParams.set("q", query);
        suggestions.hidden = false;
        searchInput.setAttribute("aria-expanded", "true");
        suggestionList.setAttribute("aria-busy", "true");
        showSuggestionMessage("Searching records…");
        suggestionStatus.textContent = suggestionMessage.textContent;

        try {
            const response = await fetch(url, { signal: request.signal });
            if (!response.ok || response.redirected) throw new Error();
            const { matches, hasNext, incomplete } = await response.json();
            if (request.signal.aborted) return;
            suggestionList.replaceChildren(...matches.map((record, index) => createSuggestion(record, query, index)));
            const notice = incomplete ? "Some modules are unavailable. Try Search for the full results."
                : !matches.length ? "No matching records."
                : hasNext ? "Select Search for all results." : "";
            showSuggestionMessage(notice);
            suggestionStatus.textContent = matches.length
                ? `${matches.length} record suggestion${matches.length === 1 ? "" : "s"}. ${notice}`
                : notice;
        } catch {
            if (request.signal.aborted) return;
            showSuggestionMessage("Suggestions unavailable. Try Search.");
            suggestionStatus.textContent = suggestionMessage.textContent;
        } finally {
            if (suggestionRequest === request) {
                suggestionRequest = undefined;
                suggestionList.removeAttribute("aria-busy");
            }
        }
    }

    function queueSuggestions() {
        closeSuggestions();
        const query = searchInput.value.trim();
        if (query.length < 2) return;
        suggestionTimer = setTimeout(() => {
            suggestionTimer = undefined;
            loadSuggestions(query);
        }, 300);
    }

    searchInput.addEventListener("input", event => {
        if (!event.isComposing) queueSuggestions();
    });
    searchInput.addEventListener("compositionstart", closeSuggestions);
    searchInput.addEventListener("compositionend", queueSuggestions);
    searchInput.addEventListener("keydown", event => {
        if (event.isComposing) return;
        if (event.key === "Escape" && (!suggestions.hidden || suggestionTimer)) {
            event.preventDefault();
            closeSuggestions();
        } else if (event.key === "Tab") {
            closeSuggestions();
        } else if (event.key === "Enter" && activeSuggestion !== -1) {
            event.preventDefault();
            suggestionList.children[activeSuggestion].click();
        } else if (event.key === "ArrowDown" || event.key === "ArrowUp") {
            const options = suggestionList.children;
            if (!options.length) {
                if (suggestions.hidden && !suggestionTimer && searchInput.value.trim().length >= 2) {
                    event.preventDefault();
                    queueSuggestions();
                }
                return;
            }
            event.preventDefault();
            options[activeSuggestion]?.setAttribute("aria-selected", "false");
            const previous = activeSuggestion < 0 && event.key === "ArrowUp" ? 0 : activeSuggestion;
            const step = event.key === "ArrowDown" ? 1 : -1;
            activeSuggestion = (previous + step + options.length) % options.length;
            const selected = options[activeSuggestion];
            selected.setAttribute("aria-selected", "true");
            searchInput.setAttribute("aria-activedescendant", selected.id);
            selected.scrollIntoView({ block: "nearest" });
        }
    });

    form.addEventListener("focusout", event => {
        if (!form.contains(event.relatedTarget)) closeSuggestions();
    });
    suggestionList.addEventListener("mousedown", event => {
        if (event.button === 0 && event.target.closest("[data-launch-preview]")) event.preventDefault();
    });
    suggestionList.addEventListener("click", event => {
        const link = event.target.closest("[data-launch-preview]");
        if (!link || event.button !== 0 || event.metaKey || event.ctrlKey || event.shiftKey || event.altKey ||
            typeof dialog.showModal !== "function") return;
        event.preventDefault();
        closeSuggestions();
        openPreview(link);
    });

    function loadCounts() {
        countRequest?.abort();
        countObserver?.disconnect();
        const request = new AbortController();
        countRequest = request;
        const queue = [];
        let running = 0;

        function fetchNext() {
            while (!request.signal.aborted && running < 4 && queue.length) {
                const badge = queue.shift().querySelector("[data-launch-count]");
                running++;
                fetch(badge.dataset.launchCount, { signal: request.signal })
                    .then(response => response.ok && !response.redirected ? response.json() : null)
                    .then(data => {
                        if (request.signal.aborted || !Number.isSafeInteger(data?.count)) return;
                        badge.textContent = data.count.toLocaleString() + (data.count === 1 ? " record" : " records");
                        badge.hidden = false;
                    })
                    .catch(() => {})
                    .finally(() => {
                        running--;
                        fetchNext();
                    });
            }
        }

        const cards = catalogue.querySelectorAll("[data-launch-module]");
        if (!window.IntersectionObserver) {
            queue.push(...cards);
            fetchNext();
            return;
        }
        countObserver = new IntersectionObserver((entries, observer) => {
            for (const entry of entries) {
                if (!entry.isIntersecting) continue;
                observer.unobserve(entry.target);
                queue.push(entry.target);
            }
            fetchNext();
        }, { rootMargin: "160px" });
        cards.forEach(card => countObserver.observe(card));
    }

    function openPreview(link) {
        if (dialog.open || frame) return;
        opener = link;
        const record = link.dataset.launchPreview;
        const url = new URL(record || link.href, location.href);
        if (!record) url.searchParams.set("embedded", "true");
        const title = record ? link.dataset.recordTitle
            : "Search " + link.querySelector(".launch-module-name").firstChild.textContent.trim();
        dialog.setAttribute("aria-label", title);
        fallback.href = link.href;
        fallback.textContent = record ? "Open details" : "Open module search";
        fallback.hidden = true;
        feedback.hidden = false;
        message.textContent = record ? "Opening record…" : "Opening search filters…";

        const searchFrame = document.createElement("iframe");
        searchFrame.title = title;
        searchFrame.hidden = true;
        frame = searchFrame;

        function showError() {
            if (!dialog.open || frame !== searchFrame) return;
            searchFrame.hidden = true;
            feedback.hidden = false;
            fallback.hidden = false;
            message.textContent = record ? "The record preview could not be opened." : "The search filters could not be opened.";
        }

        searchFrame.addEventListener("load", () => {
            if (!dialog.open || frame !== searchFrame) return;
            try {
                const loaded = new URL(searchFrame.contentWindow.location.href);
                if (loaded.protocol === "about:") return;
                const content = searchFrame.contentDocument;
                if (record) {
                    const modal = content.querySelector("[data-launch-record-preview]");
                    const bootstrap = searchFrame.contentWindow.bootstrap;
                    if (modal && bootstrap?.Modal) {
                        content.documentElement.setAttribute("data-module-search-embedded", "");
                        content.body.append(modal);
                        modal.addEventListener("hidden.bs.modal", event => {
                            if (event.target === modal && frame === searchFrame && dialog.open) dialog.close();
                        });
                        feedback.hidden = true;
                        searchFrame.hidden = false;
                        searchFrame.contentWindow.focus();
                        bootstrap.Modal.getOrCreateInstance(modal).show();
                        return;
                    }
                } else {
                    const workspace = content.querySelector('[data-module-search-embedded="true"]');
                    if (workspace && content.documentElement.hasAttribute("data-module-search-embedded")) return;
                }
                if (loaded.origin === location.origin && loaded.pathname !== url.pathname) {
                    location.assign(loaded.href);
                    return;
                }
                showError();
            } catch {
                showError();
            }
        });
        searchFrame.src = url.href;
        dialog.append(searchFrame);
        dialog.showModal();
    }

    function openWorkboard(link) {
        if (workboard.open || workboardContent.querySelector("iframe")) return;
        workboardOpener = link;
        const url = new URL(link.href);
        url.searchParams.set("embedded", "true");
        workboardFull.href = link.href;
        workboardTitle.textContent = "Workboard · " + link.textContent.trim();
        workboardMessage.textContent = "Opening Workboard…";
        workboardMessage.hidden = false;

        const boardFrame = document.createElement("iframe");
        boardFrame.title = workboardTitle.textContent;
        boardFrame.hidden = true;
        boardFrame.addEventListener("load", () => {
            if (!workboard.open || !boardFrame.isConnected) return;
            const page = boardFrame.contentDocument;
            if (page?.URL === "about:blank") return;
            const embeddedBoard = page?.querySelector('[data-workboard-embedded="true"]');
            if (boardFrame.hidden && !embeddedBoard) {
                workboardMessage.textContent = "The Workboard could not be opened here. Use Open full Workboard to continue.";
                return;
            }
            if (!boardFrame.hidden && embeddedBoard && !boardFrame.hasAttribute("data-workboard-updated")) refreshWorkQueue();
            if (embeddedBoard) boardFrame.removeAttribute("data-workboard-updated");
            workboardMessage.hidden = true;
            boardFrame.hidden = false;
            page?.addEventListener("keydown", event => {
                if (event.key !== "Escape" || event.defaultPrevented ||
                    page.querySelector(".modal.show, .offcanvas.show, .dropdown-menu.show, .select2-container--open, .flatpickr-calendar.open, .swal2-container")) return;
                event.preventDefault();
                workboard.close();
            });
        });

        boardFrame.src = url.href;
        workboardContent.append(boardFrame);
        workboard.showModal();
    }

    workboard.querySelector("[data-launch-workboard-close]").addEventListener("click", () => workboard.close());
    function restoreWorkItem(link) {
        if (!link) return;
        const visible = link.isConnected ? link : [...catalogue.querySelectorAll(".work-queue-reference")]
            .find(candidate => candidate.href === link.href);
        (visible ?? catalogue.querySelector("#catalogue-heading"))?.focus({ preventScroll: true });
    }

    workboard.addEventListener("close", () => {
        workboardContent.querySelector("iframe")?.remove();
        restoreWorkItem(workboardOpener);
        workboardOpener = null;
    });

    function refreshWorkQueue() {
        const queueUrl = new URL(location.href);
        if (queueUrl.searchParams.has("workItems")) updateCatalogue(queueUrl, false);
    }

    window.addEventListener("message", event => {
        const boardFrame = workboardContent.querySelector("iframe");
        if (!boardFrame || event.origin !== location.origin || event.source !== boardFrame.contentWindow ||
            event.data?.type !== "galactic-workboard-updated") return;
        boardFrame.setAttribute("data-workboard-updated", "");
        if (event.data.deleted === true && workboard.open) workboard.close();
        refreshWorkQueue();
    });

    async function updateCatalogue(url, pushHistory) {
        closeSuggestions();
        const submittedInput = searchInput.value;
        pending?.abort();
        const request = new AbortController();
        pending = request;
        catalogue.querySelector("[data-launch-error]")?.remove();
        catalogue.setAttribute("aria-busy", "true");
        status.textContent = url.searchParams.has("workItems") ? "Loading work items…"
            : url.searchParams.has("q") ? "Searching records across all modules…" : "Loading modules…";
        try {
            const response = await fetch(url, {
                headers: { "X-Landing-Workspace": "catalogue" },
                signal: request.signal
            });
            if (response.redirected) {
                if (!request.signal.aborted) window.location.assign(response.url);
                return;
            }
            if (!response.ok) throw new Error("The catalogue could not be loaded.");
            const template = document.createElement("template");
            template.innerHTML = await response.text();
            if (request.signal.aborted) return;
            const results = template.content.querySelector("[data-launch-results]");
            const sidebar = template.content.querySelector(".launch-sidebar");
            if (!results || !sidebar) throw new Error("The catalogue response was incomplete.");

            const previousSidebar = catalogue.querySelector(".launch-sidebar");
            const sidebarOffset = previousSidebar.scrollTop;
            const focusedWorkItem = document.activeElement?.closest(".work-queue-reference");
            previousSidebar.replaceWith(sidebar);
            sidebar.scrollTop = sidebarOffset;
            catalogue.querySelector("[data-launch-results]").replaceWith(results);
            if (focusedWorkItem && !workboard.open && !pushHistory) restoreWorkItem(focusedWorkItem);
            hero.hidden = results.dataset.workQueue === "true";
            loadCounts();
            form.elements.componentId.value = results.dataset.selectedArea;
            const stillSubmitted = searchInput.value === submittedInput;
            if (stillSubmitted) searchInput.value = results.dataset.search;
            if (pushHistory && url.href !== window.location.href) history.pushState(null, "", url);
            status.textContent = hero.hidden ? results.dataset.resultLabel : results.dataset.resultLabel + " found.";
            if (pushHistory && stillSubmitted) results.querySelector("#catalogue-heading").focus();
        } catch {
            if (request.signal.aborted) return;
            const feedback = document.createElement("p");
            feedback.className = "alert alert-danger";
            feedback.dataset.launchError = "";
            feedback.setAttribute("role", "alert");
            feedback.textContent = "The catalogue could not be loaded. Try again.";
            catalogue.querySelector("[data-launch-results]").prepend(feedback);
        } finally {
            if (pending === request) catalogue.removeAttribute("aria-busy");
        }
    }

    form.addEventListener("submit", event => {
        event.preventDefault();
        const url = new URL(form.action);
        const search = searchInput.value.trim();
        if (search) url.searchParams.set("q", search);
        else url.searchParams.set("componentId", form.elements.componentId.value);
        updateCatalogue(url, true);
    });

    catalogue.addEventListener("submit", event => {
        const queueForm = event.target;
        if (!queueForm.matches("[data-launch-work-form]")) return;
        event.preventDefault();
        const url = new URL(queueForm.action);
        for (const [key, value] of new FormData(queueForm)) {
            if (value) url.searchParams.set(key, value);
        }
        updateCatalogue(url, true);
    });

    catalogue.addEventListener("click", event => {
        if (event.button !== 0 || event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;
        const workRow = event.target.closest('[data-launch-workboard-row="true"]');
        if (workRow && typeof workboard.showModal === "function") {
            const link = workRow.querySelector(".work-queue-reference");
            const control = event.target.closest("a, button, input, select, textarea, [contenteditable]");
            if (control ? control !== link : window.getSelection()?.type === "Range") return;
            event.preventDefault();
            openWorkboard(link);
            return;
        }
        const previewLink = event.target.closest("[data-launch-module], [data-launch-preview]");
        if (previewLink && typeof dialog.showModal === "function") {
            event.preventDefault();
            openPreview(previewLink);
            return;
        }
        const link = event.target.closest("[data-launch-filter]");
        if (!link) return;
        event.preventDefault();
        updateCatalogue(new URL(link.href), true);
    });

    window.addEventListener("message", event => {
        if (!dialog.open || event.origin !== location.origin || event.source !== frame?.contentWindow) return;
        if (event.data === "galactic-search-ready") {
            feedback.hidden = true;
            frame.hidden = false;
            frame.contentWindow.focus();
            frame.contentDocument.querySelector(".modal.show")?.focus();
        } else if (event.data === "galactic-search-close") dialog.close();
    });
    dialog.querySelector("[data-launch-search-close]").addEventListener("click", () => dialog.close());
    dialog.addEventListener("close", () => {
        frame?.remove();
        frame = null;
        (opener?.isConnected ? opener : form.elements.q).focus({ preventScroll: true });
    });
    loadCounts();

    window.addEventListener("popstate", () => updateCatalogue(new URL(window.location.href), false));
    document.addEventListener("pointerdown", event => {
        if (!form.contains(event.target)) closeSuggestions();
    });
    document.addEventListener("click", event => {
        if (profile?.open && !profile.contains(event.target)) profile.open = false;
    });
    profile?.addEventListener("keydown", event => {
        if (event.key !== "Escape" || !profile.open) return;
        profile.open = false;
        profile.querySelector("summary").focus();
    });
})();
