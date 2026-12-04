
document.addEventListener("DOMContentLoaded", function () {
    const carousel = document.getElementById("projectCoverflow");

    if (!carousel) return;

    const cards = Array.from(
        carousel.querySelectorAll(".coverflow-card")
    );

    const previousButton = document.getElementById("coverflowPrev");
    const nextButton = document.getElementById("coverflowNext");
    const indicatorsContainer = document.getElementById("coverflowIndicators");

    if (cards.length === 0) return;

    let activeIndex = 0;
    let autoSlide;

    const positions = ["far-left", "left", "center", "right", "far-right"];

    // CREATE INDICATORS
    cards.forEach(function (_, index) {
        const indicator = document.createElement("button");

        indicator.type = "button";
        indicator.className = "coverflow-indicator";
        indicator.setAttribute("aria-label", "Show project " + (index + 1));

        indicator.addEventListener("click", function () {
            activeIndex = index;
            updateCarousel();
            restartAutoSlide();
        });

        indicatorsContainer.appendChild(indicator);
    });

    const indicators = Array.from(
        indicatorsContainer.querySelectorAll(".coverflow-indicator")
    );

    // UPDATE CARD POSITIONS
    function updateCarousel() {
        cards.forEach(function (card, index) {
            let difference = index - activeIndex;

            // Wrap cards around the carousel
            if (difference > cards.length / 2) {
                difference -= cards.length;
            } else if (difference < -cards.length / 2) {
                difference += cards.length;
            }

            card.classList.remove(
                "far-left",
                "left",
                "center",
                "right",
                "far-right",
                "hidden"
            );

            if (difference < -2 || difference > 2) {
                card.classList.add("hidden");
            } else {
                card.classList.add(positions[difference + 2]);
            }

            card.setAttribute(
                "aria-hidden",
                difference === 0 ? "false" : "true"
            );

            if (difference === 0) {
                card.setAttribute("aria-current", "true");
            } else {
                card.removeAttribute("aria-current");
            }
        });

        // UPDATE INDICATORS
        indicators.forEach(function (indicator, index) {
            indicator.classList.toggle(
                "active",
                index === activeIndex
            );
        });
    }

    // NEXT PROJECT
    function nextSlide() {
        activeIndex = (activeIndex + 1) % cards.length;
        updateCarousel();
    }

    // PREVIOUS PROJECT
    function previousSlide() {
        activeIndex = (activeIndex - 1 + cards.length) % cards.length;
        updateCarousel();
    }

    // RESET AUTO SLIDE
    function restartAutoSlide() {
        clearInterval(autoSlide);
        autoSlide = setInterval(nextSlide, 4000);
    }

    nextButton.addEventListener("click", function () {
        nextSlide();
        restartAutoSlide();
    });

    previousButton.addEventListener("click", function () {
        previousSlide();
        restartAutoSlide();
    });

    // PAUSE WHEN HOVERING
    carousel.addEventListener("mouseenter", function () {
        clearInterval(autoSlide);
    });

    carousel.addEventListener("mouseleave", function () {
        restartAutoSlide();
    });

    // INITIALIZE
    updateCarousel();
    restartAutoSlide();
});
