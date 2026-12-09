(() => {
    const form = document.querySelector("[data-launch-search]");
    const catalogue = document.querySelector("[data-launch-catalogue]");
    const status = document.querySelector("[data-launch-announcement]");
    const profile = document.querySelector("[data-launch-profile]");
    if (!form || !catalogue) return;

    let pending;

    async function updateCatalogue(url, pushHistory) {
        pending?.abort();
        const request = new AbortController();
        pending = request;
        catalogue.querySelector("[data-launch-error]")?.remove();
        catalogue.setAttribute("aria-busy", "true");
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
        url.searchParams.set("componentId", form.elements.componentId.value);
        if (search) url.searchParams.set("q", search);
        updateCatalogue(url, true);
    });

    catalogue.addEventListener("click", event => {
        if (event.button !== 0 || event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;
        const link = event.target.closest("[data-launch-filter]");
        if (!link) return;
        event.preventDefault();
        updateCatalogue(new URL(link.href), true);
    });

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
