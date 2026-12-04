function prepareProfileSetupControls() {
    $(".auth-modular-form .select2").each(function () {
        if (!$(this).data("select2")) {
            $(this).select2({ dropdownParent: $(this).parent(), width: "100%" });
        }
    });
}

function postFormAjax(form, url, container) {
    const status = document.getElementById("profile-setup-status");
    const icon = document.getElementById(form.id + "-button-icon");
    status.hidden = true;
    icon?.classList.remove("icon-paperplane");
    icon?.classList.add("icon-spinner4", "spinner");

    $.ajax(form.action, {
        type: form.method,
        data: new FormData(form),
        cache: false,
        contentType: false,
        processData: false,
        headers: {
            RequestVerificationToken: document.querySelector("#profile-setup-token input").value
        }
    }).done((response) => {
        if (typeof response === "string" && response.startsWith("/") &&
            !response.startsWith("//") && !response.includes("\\")) {
            window.location.assign(response);
            return;
        }
        const target = document.getElementById(container);
        if (target && typeof response === "string") {
            $(target).html(response);
            prepareProfileSetupControls();
        }
        status.textContent = "Review the form and try again.";
        status.hidden = false;
    }).fail(() => {
        status.textContent = "The profile could not be saved. Try again.";
        status.hidden = false;
    }).always(() => {
        icon?.classList.remove("icon-spinner4", "spinner");
        icon?.classList.add("icon-paperplane");
    });
}

$(prepareProfileSetupControls);
