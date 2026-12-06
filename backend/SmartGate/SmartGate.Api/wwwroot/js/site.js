// Draws the plate rectangle over a photo.
// The bounding box is in pixels of the ORIGINAL photo, but the <img> is scaled to fit the page,
// so the box is positioned in percentages of the photo's natural size.
document.querySelectorAll("img[data-bbox]").forEach(img => {
    const bbox = img.dataset.bbox;
    const box = img.nextElementSibling;
    if (!bbox || !box) return;

    const [x1, y1, x2, y2] = bbox.split(",").map(Number);
    const place = () => {
        const w = img.naturalWidth, h = img.naturalHeight;
        if (!w || !h) return; // image failed to load
        box.style.left = (x1 / w * 100) + "%";
        box.style.top = (y1 / h * 100) + "%";
        box.style.width = ((x2 - x1) / w * 100) + "%";
        box.style.height = ((y2 - y1) / h * 100) + "%";
        box.hidden = false;
    };

    if (img.complete) place();
    else img.addEventListener("load", place);
});

// Upload area: click or drag & drop a photo, show a preview, enable the button.
document.querySelectorAll("[data-dropzone]").forEach(zone => {
    const form = zone.closest("form");
    const input = zone.querySelector("input[type=file]");
    const preview = zone.querySelector("[data-dz-preview]");
    const icon = zone.querySelector("[data-dz-icon]");
    const title = zone.querySelector("[data-dz-title]");
    const submit = form.querySelector("[data-dz-submit]");

    const show = () => {
        const file = input.files[0];
        submit.disabled = !file;
        if (!file) return;
        title.textContent = file.name;
        if (preview.src) URL.revokeObjectURL(preview.src);
        preview.src = URL.createObjectURL(file);
        preview.hidden = false;
        icon.hidden = true;
    };

    input.addEventListener("change", show);
    ["dragenter", "dragover"].forEach(type => zone.addEventListener(type, e => {
        e.preventDefault();
        zone.classList.add("dragging");
    }));
    ["dragleave", "drop"].forEach(type => zone.addEventListener(type, () => zone.classList.remove("dragging")));
    zone.addEventListener("drop", e => {
        e.preventDefault();
        if (!e.dataTransfer.files.length) return;
        input.files = e.dataTransfer.files;
        show();
    });
});

document.querySelectorAll("button[data-busy-text]").forEach(button => {
    button.form?.addEventListener("submit", () => {
        button.disabled = true;
        button.textContent = button.dataset.busyText;
    });
});
