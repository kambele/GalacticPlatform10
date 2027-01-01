window.GalacticRecordPrint = {
    mount(container) {
        const link = container?.querySelector("[data-record-print]");
        const modal = container?.closest(".modal");
        const content = modal?.querySelector(":scope > .modal-dialog > .modal-content");
        const primary = content?.querySelector(":scope > .modal-body > .tab-content > .tab-pane");
        if (!link || !primary?.contains(container)) return;

        const footer = content.querySelector(":scope > .modal-footer");
        const close = footer?.querySelector('button[data-bs-dismiss="modal"]');
        if (!close) return;
        let actions = footer.querySelector("[data-record-footer-actions]");
        if (!actions) {
            actions = document.createElement("div");
            actions.className = "d-flex flex-wrap gap-2";
            actions.dataset.recordFooterActions = "";
            close.before(actions);
            actions.append(close);
        }
        actions.querySelector("[data-record-print]")?.remove();
        link.hidden = false;
        actions.append(link);
    }
};
