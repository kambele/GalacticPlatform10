(() => {
    const workspace = document.querySelector("[data-workflow-builder]");
    if (!workspace) return;

    const filter = workspace.querySelector("[data-workflow-filter]");
    if (filter) {
        const input = filter.querySelector("input");
        const steps = Array.from(workspace.querySelectorAll("[data-workflow-step]"));
        const count = workspace.querySelector("[data-workflow-count]");
        const empty = workspace.querySelector("[data-workflow-no-matches]");
        const total = count.textContent;
        filter.hidden = false;
        input.addEventListener("input", () => {
            const query = input.value.trim().toLowerCase();
            let visible = 0;
            for (const step of steps) {
                step.hidden = !step.dataset.workflowStep.toLowerCase().includes(query);
                if (!step.hidden) visible++;
            }
            count.textContent = query ? `${visible} of ${steps.length}` : total;
            empty.hidden = visible > 0;
        });

        const selected = workspace.querySelector("[aria-current='step']");
        if (selected) {
            const list = selected.closest("ol");
            const bounds = list.getBoundingClientRect();
            const bottom = selected.getBoundingClientRect().bottom;
            if (bottom > bounds.bottom) list.scrollTop += bottom - bounds.bottom + 8;
        }
    }

    const editor = workspace.querySelector("[data-workflow-editor] form");
    let unsaved = false;
    if (editor) {
        const markEdited = () => { unsaved = true; };
        if (window.jQuery) window.jQuery(editor).on("input change", markEdited);
        else {
            editor.addEventListener("input", markEdited);
            editor.addEventListener("change", markEdited);
        }
    }
    workspace.addEventListener("click", event => {
        const link = event.target.closest("[data-workflow-nav]");
        if (link && !event.ctrlKey && !event.metaKey && !event.shiftKey && !event.altKey) {
            if (link.hasAttribute("aria-current") || (unsaved && !window.confirm("Leave without saving your changes?")))
                event.preventDefault();
        }

        const remove = event.target.closest("[data-workflow-delete]");
        if (remove) window.deleteAjax(remove.dataset.moduleId, remove.dataset.workflowId, remove.dataset.returnUrl);
    });
})();
