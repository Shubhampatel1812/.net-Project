// Sidebar behaviour for the responsive dashboard layout.
(function () {
    "use strict";

    var toggle = document.getElementById("sidebarToggle");
    var overlay = document.getElementById("sidebarOverlay");

    if (!toggle) {
        return;
    }

    function setSidebar(open) {
        document.body.classList.toggle("sidebar-open", open);
        toggle.setAttribute("aria-expanded", open ? "true" : "false");
    }

    toggle.addEventListener("click", function () {
        setSidebar(!document.body.classList.contains("sidebar-open"));
    });

    if (overlay) {
        overlay.addEventListener("click", function () {
            setSidebar(false);
        });
    }

    document.addEventListener("keydown", function (event) {
        if (event.key === "Escape") {
            setSidebar(false);
        }
    });
})();
