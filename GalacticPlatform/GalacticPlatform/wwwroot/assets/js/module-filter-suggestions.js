(() => {
    const initialize = (input, endpoint, listId) => {
        const wrapper = document.createElement("div");
        wrapper.className = "module-filter-combobox";
        input.before(wrapper);
        wrapper.append(input);

        const list = document.createElement("ul");
        list.id = listId;
        list.className = "module-filter-suggestions";
        list.setAttribute("role", "listbox");
        list.hidden = true;
        const status = document.createElement("span");
        status.className = "visually-hidden";
        status.setAttribute("role", "status");
        wrapper.append(list, status);

        input.setAttribute("role", "combobox");
        input.setAttribute("aria-autocomplete", "list");
        input.setAttribute("aria-controls", listId);
        input.setAttribute("aria-expanded", "false");
        input.setAttribute("autocomplete", "off");
        const label = input.labels?.[0] || wrapper.previousElementSibling;
        if (!input.labels?.length && label?.matches("label") && label.textContent.trim()) {
            input.setAttribute("aria-label", label.textContent.trim());
        }

        let timer;
        let request;
        let active = -1;

        function close() {
            clearTimeout(timer);
            request?.abort();
            active = -1;
            list.replaceChildren();
            list.hidden = true;
            status.textContent = "";
            input.removeAttribute("aria-activedescendant");
            input.setAttribute("aria-expanded", "false");
        }

        function choose(option) {
            input.value = option.textContent;
            close();
            input.dispatchEvent(new Event("change", { bubbles: true }));
        }

        input.addEventListener("input", event => {
            close();
            const term = input.value.trim();
            if (event.isComposing || term.length < 2 || term.length > 100) return;

            timer = setTimeout(async () => {
                const current = new AbortController();
                request = current;
                const url = new URL(endpoint, location.href);
                url.searchParams.set("column", input.name);
                url.searchParams.set("q", term);
                try {
                    const response = await fetch(url, { signal: current.signal });
                    if (!response.ok || response.redirected) throw new Error("Suggestions unavailable");
                    const matches = await response.json();
                    if (current.signal.aborted || document.activeElement !== input) return;
                    for (const [index, value] of matches.entries()) {
                        const option = document.createElement("li");
                        option.id = listId + "-" + index;
                        option.setAttribute("role", "option");
                        option.setAttribute("aria-selected", "false");
                        option.textContent = value;
                        list.append(option);
                    }
                    if (list.childElementCount) {
                        list.hidden = false;
                        input.setAttribute("aria-expanded", "true");
                    }
                    status.textContent = matches.length ? matches.length + " suggestions available." : "No matching values.";
                } catch {
                    if (!current.signal.aborted) status.textContent = "Suggestions unavailable. You can still type a filter.";
                }
            }, 220);
        });

        input.addEventListener("compositionend", () => input.dispatchEvent(new Event("input")));
        input.addEventListener("blur", close);
        input.addEventListener("keydown", event => {
            if (list.hidden || event.isComposing) return;
            if (event.key === "Escape") {
                event.stopPropagation();
                event.preventDefault();
                close();
            } else if (event.key === "Enter" && active >= 0) {
                event.preventDefault();
                choose(list.children[active]);
            } else if (event.key === "ArrowDown" || event.key === "ArrowUp") {
                event.preventDefault();
                list.children[active]?.setAttribute("aria-selected", "false");
                const length = list.childElementCount;
                const step = event.key === "ArrowDown" ? 1 : -1;
                active = active < 0 && step < 0 ? length - 1 : (active + step + length) % length;
                const option = list.children[active];
                option.setAttribute("aria-selected", "true");
                input.setAttribute("aria-activedescendant", option.id);
                option.scrollIntoView({ block: "nearest" });
            }
        });

        list.addEventListener("pointerdown", event => {
            if (event.pointerType === "mouse") event.preventDefault();
        });
        list.addEventListener("mousedown", event => event.preventDefault());
        list.addEventListener("click", event => {
            const option = event.target.closest('[role="option"]');
            if (option) choose(option);
        });
        input.closest(".modal")?.addEventListener("hide.bs.modal", close);
    };

    let nextId = 0;
    function initializeWithin(root) {
        for (const container of root.querySelectorAll("[data-filter-suggestions-url]")) {
            const columns = new Set(JSON.parse(container.dataset.filterTextColumns));
            for (const input of container.querySelectorAll("input[name]")) {
                if ((input.type === "text" || input.type === "search") && columns.has(input.name) &&
                    !input.readOnly && !input.disabled && !input.closest(".module-filter-combobox")) {
                    initialize(input, container.dataset.filterSuggestionsUrl, "module-filter-suggestions-" + ++nextId);
                }
            }
        }
    }
    initializeWithin(document);
    document.addEventListener("module-filter:loaded", event => initializeWithin(event.target));
})();
