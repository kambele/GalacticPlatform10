(() => {
    for (const input of document.querySelectorAll(".auth-card input[type='password']")) {
        if (!input.id || input.closest(".form-floating")) continue;
        const row = document.createElement("div");
        row.className = "auth-password";
        input.before(row);
        row.append(input);

        const label = input.labels?.[0]?.textContent.trim() || "password";
        const button = document.createElement("button");
        button.type = "button";
        button.className = "btn btn-outline-secondary";
        button.setAttribute("aria-controls", input.id);
        button.textContent = "Show";
        button.setAttribute("aria-label", "Show " + label.toLowerCase());
        row.append(button);
        button.addEventListener("click", () => {
            const show = input.type === "password";
            input.type = show ? "text" : "password";
            button.textContent = show ? "Hide" : "Show";
            button.setAttribute("aria-label", button.textContent + " " + label.toLowerCase());
        });
    }
})();
