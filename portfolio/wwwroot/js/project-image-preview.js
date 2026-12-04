
document.addEventListener("DOMContentLoaded", function () {
    var imageUrlsInput = document.getElementById("imageUrls");
    var imagePreview = document.getElementById("imagePreview");

    // LIVE IMAGE PREVIEW
    if (imageUrlsInput && imagePreview) {
        function updateImagePreviews() {
            imagePreview.innerHTML = "";

            var urls = imageUrlsInput.value.split(/\r?\n/);

            urls.forEach(function (url) {
                url = url.trim();

                if (!url || !/^https?:\/\/\S+$/i.test(url)) {
                    return;
                }

                var card = document.createElement("div");
                card.className = "admin-image-card";

                var preview = document.createElement("div");
                preview.className = "admin-image-preview";

                var img = document.createElement("img");
                img.src = url;
                img.alt = "Project image preview";
                img.loading = "lazy";

                img.onerror = function () {
                    card.remove();
                };

                preview.appendChild(img);
                card.appendChild(preview);
                imagePreview.appendChild(card);
            });
        }

        imageUrlsInput.addEventListener("input", updateImagePreviews);
        updateImagePreviews();
    }

    // REMOVE EXISTING PROJECT IMAGE
    var removeCheckboxes = document.querySelectorAll(
        ".edit-image-remove-checkbox"
    );

    removeCheckboxes.forEach(function (checkbox) {
        checkbox.addEventListener("change", function () {
            var imageCard = checkbox.closest(".admin-image-card");

            if (!imageCard) {
                return;
            }

            imageCard.style.display = checkbox.checked ? "none" : "";
        });
    });
});
