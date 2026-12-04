
document.addEventListener("DOMContentLoaded", function () {

    /** @type {HTMLInputElement | null} */
    const searchInput = document.getElementById("projectSearch");

    /** @type {HTMLSelectElement | null} */
    const categoryFilter = document.getElementById("categoryFilter");

    const rows = document.querySelectorAll(".admin-project-row");
    const countLabel = document.getElementById("projectCount");
    const noResults = document.getElementById("noProjectResults");

    if (!searchInput || !categoryFilter) {
        return;
    }

    function filterProjects() {
        const searchValue = searchInput.value.toLowerCase().trim();
        const selectedCategory = categoryFilter.value.toLowerCase();

        let visibleCount = 0;

        rows.forEach(function (row) {

            const title = (row.getAttribute("data-title") || "").toLowerCase();
            const course = (row.getAttribute("data-course") || "").toLowerCase();
            const category = (row.getAttribute("data-category") || "").toLowerCase();

            const matchesSearch =
                title.includes(searchValue) ||
                course.includes(searchValue);

            const matchesCategory =
                selectedCategory === "" ||
                category === selectedCategory;

            const isVisible = matchesSearch && matchesCategory;

            row.style.display = isVisible ? "" : "none";

            if (isVisible) {
                visibleCount++;
            }
        });

        if (countLabel) {
            countLabel.textContent = visibleCount + " project(s)";
        }

        if (noResults) {
            noResults.hidden = visibleCount !== 0;
        }
    }

    searchInput.addEventListener("input", filterProjects);
    categoryFilter.addEventListener("change", filterProjects);
});
