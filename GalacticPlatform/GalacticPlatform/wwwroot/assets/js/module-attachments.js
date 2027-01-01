(() => {
    const loads = new WeakMap();
    const previews = new WeakMap();
    const maxBytes = 25 * 1024 * 1024;

    function feedback(panel, message, error = false) {
        const status = panel.querySelector("[data-attachment-feedback]");
        status.className = error ? "alert alert-danger" : "alert alert-info";
        status.textContent = message;
        status.hidden = false;
    }

    function closePreview(panel, restoreFocus = false) {
        const current = previews.get(panel);
        current?.request?.abort();
        previews.delete(panel);
        panel.querySelector("[data-attachment-media]").replaceChildren();
        panel.querySelector("[data-attachment-viewer]").hidden = true;
        if (restoreFocus) current?.button.focus({ preventScroll: true });
    }

    function selectCategory(panel, category) {
        panel.dataset.attachmentsCategory = category;
        closePreview(panel);
        for (const button of panel.querySelectorAll("[data-attachment-category]")) {
            const selected = button.dataset.attachmentCategory === category;
            button.setAttribute("aria-pressed", String(selected));
            button.classList.toggle("btn-primary", selected);
            button.classList.toggle("btn-light", !selected);
        }
        let count = 0;
        for (const item of panel.querySelectorAll("[data-attachment-item]")) {
            item.hidden = category !== "ALL" && item.dataset.attachmentItem !== category;
            if (!item.hidden) count++;
        }
        panel.querySelector("[data-attachments-result-count]").textContent = count.toLocaleString() + (count === 1 ? " file" : " files");
        panel.querySelector("[data-attachment-empty]").hidden = count > 0;
    }

    async function loadPanel(url, target, success) {
        loads.get(target)?.abort();
        const controller = new AbortController();
        loads.set(target, controller);
        target.setAttribute("aria-busy", "true");
        if (!success) {
            target.querySelectorAll("[data-module-attachments]").forEach(panel => closePreview(panel));
            target.textContent = "Loading attachments…";
        }
        try {
            const response = await fetch(url, { signal: controller.signal, cache: "no-store" });
            if (response.redirected) {
                if (!controller.signal.aborted) location.assign(response.url);
                return;
            }
            if (!response.ok) throw new Error("Attachments unavailable");
            const template = document.createElement("template");
            template.innerHTML = await response.text();
            const panel = template.content.querySelector("[data-module-attachments]");
            if (!panel) throw new Error("Incomplete attachments");
            if (controller.signal.aborted || !target.isConnected) return;
            target.replaceChildren(panel);
            selectCategory(panel, panel.dataset.attachmentsCategory);
            if (success) feedback(panel, success);
        } catch {
            if (controller.signal.aborted) return;
            const previous = target.querySelector("[data-module-attachments]");
            const message = success ? success + " Reload the tab to refresh the list." : "Attachments could not be loaded.";
            if (previous) feedback(previous, message, true);
            else {
                const alert = document.createElement("div");
                alert.className = "alert alert-danger";
                alert.setAttribute("role", "alert");
                const retry = document.createElement("button");
                retry.type = "button";
                retry.className = "btn btn-sm btn-light";
                retry.textContent = "Try again";
                retry.addEventListener("click", () => loadPanel(url, target));
                alert.append(message + " ", retry);
                target.replaceChildren(alert);
            }
        } finally {
            if (loads.get(target) === controller) {
                loads.delete(target);
                target.removeAttribute("aria-busy");
            }
        }
    }

    function refresh(panel, category, message) {
        if (!panel.isConnected) return;
        const url = new URL(panel.dataset.attachmentsUrl, location.href);
        url.searchParams.set("param", category);
        return loadPanel(url, panel.parentElement, message);
    }

    async function failure(response, fallback) {
        if (response.status === 413) return "Choose a file that is 25 MB or smaller.";
        try {
            return (await response.json()).message || fallback;
        } catch {
            return fallback;
        }
    }

    async function showPreview(panel, button) {
        closePreview(panel);
        const viewer = panel.querySelector("[data-attachment-viewer]");
        const title = viewer.querySelector("[data-attachment-viewer-title]");
        const status = viewer.querySelector("[data-attachment-preview-status]");
        const media = viewer.querySelector("[data-attachment-media]");
        const { attachmentPreview: kind, fileTitle, fileUrl, downloadUrl } = button.dataset;
        const current = { button };
        previews.set(panel, current);
        title.textContent = fileTitle;
        status.textContent = "";
        viewer.querySelector("[data-attachment-viewer-download]").href = downloadUrl;
        viewer.hidden = false;
        title.focus();

        if (kind === "Download") {
            status.textContent = "Download this file to open it in a compatible app.";
            return;
        }
        if (kind === "Text") {
            current.request = new AbortController();
            try {
                const response = await fetch(fileUrl, {
                    headers: { Range: "bytes=0-65535" },
                    signal: current.request.signal
                });
                if (!response.ok || response.redirected) throw new Error("Preview unavailable");
                const content = await response.text();
                if (current.request.signal.aborted) return;
                const text = document.createElement("pre");
                text.textContent = content;
                media.append(text);
                const total = Number(response.headers.get("Content-Range")?.split("/")[1]);
                if (total > 65536) status.textContent = "Showing the first 64 KB. Download the file to read it in full.";
            } catch {
                if (!current.request.signal.aborted) status.textContent = "Preview unavailable. You can download this file.";
            }
            return;
        }
        const preview = document.createElement({ Image: "img", Pdf: "iframe", Audio: "audio", Video: "video" }[kind]);
        preview.addEventListener("error", () => {
            status.textContent = "Preview unavailable. You can download this file.";
        });
        if (kind === "Image") preview.alt = fileTitle;
        if (kind === "Pdf") preview.title = fileTitle;
        if (kind === "Audio" || kind === "Video") {
            preview.controls = true;
            preview.preload = "metadata";
            preview.setAttribute("aria-label", fileTitle);
            if (kind === "Video") preview.playsInline = true;
        }
        preview.src = fileUrl;
        media.append(preview);
    }

    document.addEventListener("submit", async event => {
        const form = event.target.closest("[data-attachment-upload]");
        if (!form) return;
        event.preventDefault();
        const panel = form.closest("[data-module-attachments]");
        const file = form.elements.upload.files[0];
        const button = form.querySelector('[type="submit"]');
        if (button.disabled) return;
        if (!file || file.size === 0 || file.size > maxBytes) {
            feedback(panel, "Choose a non-empty file that is 25 MB or smaller.", true);
            return;
        }

        const fields = new FormData(form);
        button.disabled = true;
        form.setAttribute("aria-busy", "true");
        feedback(panel, "Uploading attachment…");
        try {
            const response = await fetch(form.action, { method: "POST", body: fields });
            if (response.redirected) {
                location.assign(response.url);
                return;
            }
            if (!response.ok) throw new Error(await failure(response, "The attachment could not be uploaded."));
            const { category } = await response.json();
            await refresh(panel, category, "Attachment uploaded.");
        } catch (error) {
            feedback(panel, error.message || "The attachment could not be uploaded.", true);
        } finally {
            button.disabled = false;
            form.removeAttribute("aria-busy");
        }
    });

    document.addEventListener("click", async event => {
        if (!(event.target instanceof Element)) return;
        const button = event.target.closest("[data-attachment-category], [data-attachment-close], [data-attachment-preview], [data-attachment-remove]");
        const panel = button?.closest("[data-module-attachments]");
        if (!panel) return;
        if (button.dataset.attachmentCategory) selectCategory(panel, button.dataset.attachmentCategory);
        else if (button.hasAttribute("data-attachment-close")) closePreview(panel, true);
        else if (button.dataset.attachmentPreview) showPreview(panel, button);
        else if (window.confirm('Remove "' + button.dataset.fileTitle + '" from this record?')) {
            const token = panel.querySelector('input[name="__RequestVerificationToken"]');
            button.disabled = true;
            try {
                const response = await fetch(button.dataset.attachmentRemove, {
                    method: "POST", body: new URLSearchParams({ __RequestVerificationToken: token.value })
                });
                if (response.redirected) {
                    location.assign(response.url);
                    return;
                }
                if (!response.ok) throw new Error(await failure(response, "The attachment could not be removed."));
                closePreview(panel);
                await refresh(panel, panel.dataset.attachmentsCategory, "Attachment removed.");
            } catch (error) {
                feedback(panel, error.message || "The attachment could not be removed.", true);
            } finally {
                button.disabled = false;
            }
        }
    });

    for (const name of ["dragover", "dragleave", "drop"]) {
        document.addEventListener(name, event => {
            const drop = event.target instanceof Element && event.target.closest("[data-attachment-drop]");
            if (!drop) return;
            if (name === "dragleave" && drop.contains(event.relatedTarget)) return;
            event.preventDefault();
            drop.classList.toggle("is-dragging", name === "dragover");
            if (name !== "drop") return;
            const files = event.dataTransfer.files;
            const panel = drop.closest("[data-module-attachments]");
            if (files.length !== 1) {
                feedback(panel, "Drop one file at a time.", true);
                return;
            }
            drop.querySelector('input[type="file"]').files = files;
            panel.querySelector("[data-attachment-feedback]").hidden = true;
        });
    }

    document.addEventListener("hide.bs.tab", event => {
        const pane = event.target.hash && document.getElementById(event.target.hash.slice(1));
        pane?.querySelectorAll("[data-module-attachments]").forEach(panel => closePreview(panel));
    });
    document.addEventListener("hidden.bs.modal", event => {
        event.target.querySelectorAll("[data-module-attachments]").forEach(panel => closePreview(panel));
    });

    window.GalacticModuleFiles = {
        load(path, container) {
            if (typeof path !== "string" || !path.toLowerCase().includes("load-module-files")) return false;
            const url = new URL(path, location.href);
            if (url.origin !== location.origin || url.searchParams.get("actionName")?.toLowerCase() !== "load-module-files") return false;
            const target = document.getElementById(container);
            if (!target) return false;
            loadPanel(url, target);
            return true;
        }
    };
})();
