
document.addEventListener("DOMContentLoaded", function () {
    const modal = document.getElementById("projectPreviewModal");
    const backdrop = document.getElementById("projectPreviewBackdrop");
    const closeButton = document.getElementById("closeProjectPreview");

    const frame = document.getElementById("projectPreviewFrame");
    const externalLink = document.getElementById("projectPreviewExternal");
    const fallback = document.getElementById("projectPreviewFallback");
    const fallbackLink = document.getElementById("projectPreviewFallbackLink");

    const previewButtons = document.querySelectorAll(".project-preview-trigger");

    if (!modal || !frame || !closeButton) {
        return;
    }

    function getPreviewUrl(url) {
        let parsedUrl;

        try {
            parsedUrl = new URL(url);
        } catch {
            return null;
        }

        if (parsedUrl.protocol !== "http:" &&
            parsedUrl.protocol !== "https:") {
            return null;
        }

        const host = parsedUrl.hostname.toLowerCase();

        // YouTube videos
        if (host === "youtube.com" ||
            host === "www.youtube.com" ||
            host === "m.youtube.com" ||
            host === "youtu.be" ||
            host === "www.youtube-nocookie.com") {

            let videoId = "";

            if (host === "youtu.be") {
                videoId = parsedUrl.pathname.split("/").filter(Boolean)[0] || "";
            } else {
                videoId = parsedUrl.searchParams.get("v") || "";

                if (!videoId) {
                    const parts = parsedUrl.pathname.split("/").filter(Boolean);

                    if (parts.length >= 2 &&
                        ["embed", "shorts", "live"].includes(parts[0])) {
                        videoId = parts[1];
                    }
                }
            }

            if (/^[a-zA-Z0-9_-]{11}$/.test(videoId)) {
                return {
                    type: "youtube",
                    url: "https://www.youtube-nocookie.com/embed/" + videoId
                };
            }

            return {
                type: "other",
                url: parsedUrl.href
            };
        }

        // PDF documents
        if (parsedUrl.pathname.toLowerCase().endsWith(".pdf")) {
            return {
                type: "pdf",
                url: parsedUrl.href
            };
        }

        // Regular websites
        return {
            type: "website",
            url: parsedUrl.href
        };
    }

    function showFallback(url) {
        frame.src = "about:blank";
        frame.hidden = true;

        fallbackLink.href = url;
        fallback.hidden = false;
    }

    function openPreview(url) {
        const preview = getPreviewUrl(url);

        if (!preview) {
            alert("This project URL is invalid.");
            return;
        }

        externalLink.href = preview.url;
        fallbackLink.href = preview.url;

        fallback.hidden = true;
        frame.hidden = false;

        if (preview.type === "other") {
            showFallback(preview.url);
        } else {
            frame.src = preview.url;
        }

        modal.classList.add("active");
        modal.setAttribute("aria-hidden", "false");
        document.body.style.overflow = "hidden";
        closeButton.focus();
    }

    function closePreview() {
        modal.classList.remove("active");
        modal.setAttribute("aria-hidden", "true");

        frame.src = "about:blank";
        frame.hidden = false;
        fallback.hidden = true;

        document.body.style.overflow = "";
    }

    // Preview buttons
    previewButtons.forEach(function (button) {
        button.addEventListener("click", function () {
            openPreview(button.dataset.projectUrl);
        });
    });

    // Open project externally when preview is blocked
    externalLink.addEventListener("click", function (event) {
        event.stopPropagation();
    });

    fallbackLink.addEventListener("click", function (event) {
        event.stopPropagation();
    });

    // Close modal
    closeButton.addEventListener("click", closePreview);
    backdrop.addEventListener("click", closePreview);

    document.addEventListener("keydown", function (event) {
        if (event.key === "Escape" && modal.classList.contains("active")) {
            closePreview();
        }
    });
});
