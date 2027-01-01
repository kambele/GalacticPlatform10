(() => {
    const form = document.querySelector("[data-launch-search]");
    const catalogue = document.querySelector("[data-launch-catalogue]");
    const status = document.querySelector("[data-launch-announcement]");
    const profile = document.querySelector("[data-launch-profile]");
    const dialog = document.querySelector("[data-launch-search-dialog]");
    if (!form || !catalogue || !dialog) return;
    const feedback = dialog.querySelector("[data-launch-search-feedback]");
    const message = dialog.querySelector("[data-launch-search-message]");
    const fallback = dialog.querySelector("[data-launch-search-fallback]");

    let pending;
    let countRequest;
    let countObserver;
    let frame;
    let opener;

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

    async function updateCatalogue(url, pushHistory) {
        pending?.abort();
        const request = new AbortController();
        pending = request;
        catalogue.querySelector("[data-launch-error]")?.remove();
        catalogue.setAttribute("aria-busy", "true");
        status.textContent = url.searchParams.has("q") ? "Searching records across all modules…" : "Loading modules…";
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
            if (!results) throw new Error("The catalogue response was incomplete.");

            catalogue.replaceChildren(results);
            loadCounts();
            form.elements.componentId.value = results.dataset.selectedArea;
            form.elements.q.value = results.dataset.search;
            if (pushHistory && url.href !== window.location.href) history.pushState(null, "", url);
            status.textContent = results.dataset.resultLabel + " found.";
            if (pushHistory) results.querySelector("#catalogue-heading").focus();
        } catch {
            if (request.signal.aborted) return;
            const feedback = document.createElement("p");
            feedback.className = "alert alert-danger";
            feedback.dataset.launchError = "";
            feedback.setAttribute("role", "alert");
            feedback.textContent = "The catalogue could not be loaded. Try again.";
            catalogue.prepend(feedback);
        } finally {
            if (pending === request) catalogue.removeAttribute("aria-busy");
        }
    }

    form.addEventListener("submit", event => {
        event.preventDefault();
        const url = new URL(form.action);
        const search = form.elements.q.value.trim();
        if (search) url.searchParams.set("q", search);
        else url.searchParams.set("componentId", form.elements.componentId.value);
        updateCatalogue(url, true);
    });

    catalogue.addEventListener("click", event => {
        if (event.button !== 0 || event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;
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
    document.addEventListener("click", event => {
        if (profile?.open && !profile.contains(event.target)) profile.open = false;
    });
    profile?.addEventListener("keydown", event => {
        if (event.key !== "Escape" || !profile.open) return;
        profile.open = false;
        profile.querySelector("summary").focus();
    });
})();
