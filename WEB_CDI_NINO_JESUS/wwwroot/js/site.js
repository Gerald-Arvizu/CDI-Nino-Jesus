// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

(() => {
    const body = document.body;
    const toggle = document.getElementById("internalSidebarToggle");
    const scrim = document.getElementById("cdiMobileScrim");
    const sidebar = document.getElementById("cdiInternalSidebar");
    if (!toggle || !sidebar) return;

    const mobileQuery = window.matchMedia("(max-width: 991.98px), (pointer: coarse)");
    const preferenceKey = "cdi-sidebar-compact";
    let compact = false;
    try { compact = localStorage.getItem(preferenceKey) === "true"; } catch { /* El menú sigue disponible si el almacenamiento está bloqueado. */ }

    const sync = () => {
        const mobile = mobileQuery.matches;
        body.classList.toggle("sidebar-is-compact", !mobile && compact);
        const mobileOpen = mobile && body.classList.contains("mobile-sidebar-open");
        toggle.setAttribute("aria-expanded", String(mobile ? mobileOpen : !compact));
        toggle.setAttribute("aria-label", mobile ? (mobileOpen ? "Cerrar menú" : "Abrir menú") : (compact ? "Expandir menú" : "Contraer menú"));
        if (!mobile) body.classList.remove("mobile-sidebar-open");
    };

    toggle.addEventListener("click", () => {
        if (mobileQuery.matches) body.classList.toggle("mobile-sidebar-open");
        else {
            compact = !compact;
            try { localStorage.setItem(preferenceKey, String(compact)); } catch { /* La preferencia solo es una comodidad. */ }
        }
        sync();
    });
    scrim?.addEventListener("click", () => { body.classList.remove("mobile-sidebar-open"); sync(); });
    sidebar.addEventListener("click", event => {
        if (mobileQuery.matches && event.target.closest("a")) body.classList.remove("mobile-sidebar-open");
    });
    mobileQuery.addEventListener("change", sync);
    sync();
})();
