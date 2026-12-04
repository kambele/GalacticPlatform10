(() => {
    const form = document.getElementById("onboarding-form");
    const type = document.getElementById("ProfileType");
    const updateType = () => {
        for (const group of form.querySelectorAll("[data-profile-type]")) {
            const matches = group.dataset.profileType === type.value;
            group.hidden = !matches;
            group.disabled = !matches;
        }
    };

    const region = document.getElementById("Region");
    const updateRegion = () => {
        for (const select of form.querySelectorAll("#Constituency, #CityTown")) {
            for (const option of select.options) {
                const parent = option.dataset.region;
                option.disabled = Boolean(parent) && parent !== region.value;
                option.hidden = option.disabled;
                if (option.disabled && option.selected) select.value = "";
            }
        }
    };

    updateType();
    type.addEventListener("change", updateType);
    if (region) {
        updateRegion();
        region.addEventListener("change", updateRegion);
    }
    if (window.jQuery?.fn.select2) {
        window.jQuery(form.querySelectorAll("[data-onboarding-tags]")).select2({
            tags: true,
            width: "100%"
        });
    }
    const locate = document.getElementById("onboarding-location");
    if (locate && window.isSecureContext && navigator.geolocation) {
        locate.hidden = false;
        const status = document.getElementById("onboarding-location-status");
        locate.addEventListener("click", () => {
            locate.disabled = true;
            status.textContent = "Finding your location…";
            navigator.geolocation.getCurrentPosition(({ coords }) => {
                document.getElementById("Geolocation").value =
                    coords.latitude.toFixed(6) + ", " + coords.longitude.toFixed(6);
                locate.disabled = false;
                status.textContent = "Location added.";
            }, () => {
                locate.disabled = false;
                status.textContent = "Your location was unavailable. You can enter it manually.";
            }, { timeout: 10000 });
        });
    }
})();
