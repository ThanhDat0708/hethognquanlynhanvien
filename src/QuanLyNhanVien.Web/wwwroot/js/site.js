const menu = document.querySelector("[data-menu]");
const sidebar = document.querySelector("#workspace-sidebar");

if (menu && sidebar) {
    const compact = window.matchMedia("(max-width: 56rem)");

    function setMenu(open) {
        sidebar.classList.toggle("is-open", open);
        menu.setAttribute("aria-expanded", String(open));
    }

    menu.hidden = false;
    sidebar.classList.add("has-menu");
    menu.addEventListener("click", () => {
        const opening = menu.getAttribute("aria-expanded") === "false";
        setMenu(opening);
        if (opening) sidebar.querySelector("nav a")?.focus();
    });
    document.addEventListener("keydown", (event) => {
        if (event.key === "Escape" && menu.getAttribute("aria-expanded") === "true") {
            setMenu(false);
            menu.focus();
        }
    });
    compact.addEventListener("change", () => {
        if (compact.matches && sidebar.contains(document.activeElement)) menu.focus();
        setMenu(false);
    });
}

for (const opener of document.querySelectorAll("[data-dialog-open]")) {
    const dialog = document.getElementById(opener.dataset.dialogOpen);
    if (!dialog?.showModal) continue;
    opener.setAttribute("aria-haspopup", "dialog");
    opener.addEventListener("click", (event) => {
        if (event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
        event.preventDefault();
        dialog.returnValue = "";
        dialog.showModal();
    });
    dialog.addEventListener("close", () => {
        opener.focus();
        if (dialog.returnValue === "confirm") window.location.assign(opener.href);
    });
    const controls = dialog.querySelectorAll("button");
    const first = controls[0];
    const last = controls[controls.length - 1];
    dialog.addEventListener("keydown", (event) => {
        if (event.key !== "Tab") return;
        const boundary = event.shiftKey ? first : last;
        if (document.activeElement !== boundary) return;
        event.preventDefault();
        (event.shiftKey ? last : first).focus();
    });
}

for (const button of document.querySelectorAll("[data-dismiss-toast]")) {
    button.hidden = false;
    button.addEventListener("click", () => {
        button.closest("[data-toast]").hidden = true;
        document.querySelector("#query, .account-form input:not([type='hidden'])")?.focus();
    });
}

const form = document.querySelector("[data-loading-form]");
const feedback = document.querySelector("[data-loading-feedback]");
if (form && feedback) {
    form.addEventListener("submit", () => { feedback.hidden = false; });
    window.addEventListener("pageshow", () => { feedback.hidden = true; });
}
