$(function () {
  $(window).scroll(function () {
    if ($(document).scrollTop() > 70) {
      $(".menu").addClass("affix");
    } else {
      $(".menu").removeClass("affix");
    }
  });

  $('[data-toggle="tooltip"]').tooltip();

  $(".animate-toggler").click(function () {
    $(this).toggleClass("active");
  });

  // carousel
  $("#banner .carousel").carousel({
    interval: 4500,
    pause: "false",
  });

  $("#banner .carousel").swipe({
    swipe: function (
      event,
      direction,
      distance,
      duration,
      fingerCount,
      fingerData
    ) {
      if (direction == "left") $(this).carousel("next");
      if (direction == "right") $(this).carousel("prev");
    },
    allowPageScroll: "vertical",
  });

  // owlcarousel
  var owl = $(".owl-carousel");
  owl.owlCarousel({
    loop: true,
    nav: true,
    margin: 10,
    items: 1,
    autoplay: true,
    autoplayTimeout: 3000,
    autoplayHoverPause: true,
    smartSpeed: 100, // slow and smooth transition
    // responsive: {
    //   1200: { items: 4 },
    //   991: { items: 3 },
    //   500: { items: 2 },
    //   300: { items: 1 },
    // },
  });
  // Smooth and customizable mousewheel navigation for owl-carousel
  owl.on("wheel", ".owl-stage", function (e) {
    e.preventDefault();
    const delta = e.originalEvent.deltaY;
    const scrollThreshold = 28; // Lower for more sensitivity
    const transitionSpeed = 1000; // ms, adjust for smoothness

    if (delta > scrollThreshold) {
      owl.trigger("next.owl.carousel", [transitionSpeed]);
    } else if (delta < -scrollThreshold) {
      owl.trigger("prev.owl.carousel", [transitionSpeed]);
    }
  });

  // review carousel
  $("#review .carousel").carousel({
    interval: 6000,
    touch: true,
  });

  // faq arrow down up animation (not still static)

  $(".btn-accordion").click(function () {
    let arrow = ".arrow" + $(this).data("id");
    $(arrow).toggleClass("down");

    if (arrow != ".arrow1") {
      $(".arrow1").removeClass("down");
    }
    if (arrow != ".arrow2") {
      $(".arrow2").removeClass("down");
    }
    if (arrow != ".arrow3") {
      $(".arrow3").removeClass("down");
    }
    if (arrow != ".arrow4") {
      $(".arrow4").removeClass("down");
    }
  });

  // filter price
  $("#slider-range").slider({
    range: true,
    min: 0,
    max: 15000,
    values: [1000, 10000],
    slide: function (event, ui) {
      $("#amount").val("Rs." + ui.values[0] + " - Rs." + ui.values[1]);
    },
  });
  $("#amount").val(
    "Rs." +
      $("#slider-range").slider("values", 0) +
      " - Rs." +
      $("#slider-range").slider("values", 1)
  );

  // load more button
  $(".btn-load").click(function () {
    $(this).hide();
    $("#div-loaded").slideDown("slow");
  });

  // aos
  AOS.init({
    easing: "ease-out-back",
    once: true,
  });
});

// Cart functionality
let cart = [];

// Initialize Bootstrap toast
const toastElement = document.getElementById("cartToast");
const toast = new bootstrap.Toast(toastElement);

// Add to cart functionality
document.querySelectorAll(".  btn-addtocart d-none").forEach((button) => {
  button.addEventListener("click", function (e) {
    e.preventDefault();

    const id = this.getAttribute("data-id");
    const name = this.getAttribute("data-name");
    const price = this.getAttribute("data-price");

    // Add to cart
    cart.push({ id, name, price });

    // Update toast message
    document.getElementById(
      "toastMessage"
    ).textContent = `${name} added to cart!`;

    // Show toast
    toast.show();

    // Optional: Store in localStorage
    localStorage.setItem("cart", JSON.stringify(cart));

    console.log("Cart:", cart);
  });
});

/* Removed duplicate toast and add-to-cart code block to fix syntax error */
    // Provided product data
        const productsData = [
            { id: 1, name: "Sourdough", price: 1200, image: "images/products/1.jpg", tags: ["bread", "baked goods", "staple product"], featured: false, },
            { id: 2, name: "Croissant", price: 1500, image: "images/products/2.jpg", tags: ["bread", "baked goods", "pastry"], featured: true, },
            { id: 3, name: "Choco Cheesecake", price: 7500, image: "images/products/3.jpg", tags: ["cakes", "dessert"], featured: true, },
            { id: 4, name: "Ciabatta", price: 1400, image: "images/products/4.jpg", tags: ["bread", "staple product"], featured: false, },
            { id: 5, name: "Black Forest", price: 8000, image: "images/products/5.jpg", tags: ["cakes", "dessert"], featured: true, },
            { id: 6, name: "Maple Oat Muffin", price: 1000, image: "images/products/6.jpg", tags: ["muffin", "baked goods"], featured: true, },
            { id: 7, name: "Cheese Pocket", price: 1600, image: "images/products/7.jpg", tags: ["others", "snack"], featured: false, },
            { id: 8, name: "Baguette", price: 900, image: "images/products/8.jpg", tags: ["bread", "staple product"], featured: false, },
            { id: 9, name: "Blueberry Muffin", price: 1100, image: "images/products/9.jpg", tags: ["muffin", "baked goods"], featured: true, },
            { id: 10, name: "Chocolate Chip Muffin", price: 1150, image: "images/products/10.jpg", tags: ["muffin", "baked goods"], featured: false, },
            { id: 11, name: "Whole Wheat Bread", price: 1300, image: "images/products/11.jpg", tags: ["bread", "staple product"], featured: true, },
        ];

        // Map product data to search result format
        const allSearchResults = productsData.map(product => {
            const categories = ['all'];
            if (product.tags.includes('bread') || product.tags.includes('staple product')) {
                categories.push('breads');
            }
            if (product.tags.includes('cakes') || product.tags.includes('dessert')) {
                categories.push('cakes');
            }
            if (product.tags.includes('muffin') || product.tags.includes('pastry') || product.tags.includes('snack') || product.tags.includes('others')) {
                categories.push('snacks');
            }
            // No 'drinks' in the provided product list, so not mapping
            
            return {
                id: product.id,
                title: product.name,
                image: product.image,
                categories: [...new Set(categories)] // Use Set to ensure unique categories
            };
        });

        const sidebarSearchInput = document.querySelector(".sidebar-search-input");
        const clearSearchBtn = document.querySelector(".clear-search-btn");
        const searchIconOverlay = document.querySelector(".search-icon-overlay");
        const searchResultsList = document.querySelector(".search-results-list");
        const resultsCountSpan = document.getElementById("results-count");

        // Function to render search results based on a filtered array
        function renderResults(results) {
            searchResultsList.innerHTML = ''; // Clear previous results
            if (results.length === 0) {
                searchResultsList.innerHTML = '<p class="no-results-message">No results found.</p>';
                resultsCountSpan.textContent = '0';
                return;
            }

            results.forEach(item => {
                const resultItem = document.createElement('div');
                resultItem.classList.add('search-result-item');
                // You can add an actual link here if you have specific product pages
                resultItem.innerHTML = `
                    <img src="${item.image}" alt="${item.title}" class="result-img">
                    <span class="result-title">${item.title}</span>
                `;
                searchResultsList.appendChild(resultItem);
            });
            resultsCountSpan.textContent = results.length;
        }

        // Function to filter search results based on input and active tab
        function filterAndRender() {
            const searchTerm = sidebarSearchInput.value.toLowerCase().trim();
            const activeFilter = document.querySelector('.sidebar .filter-btn.active').dataset.filter;

            const filtered = allSearchResults.filter(item => {
                const matchesSearch = item.title.toLowerCase().includes(searchTerm);
                const matchesCategory = activeFilter === 'all' || item.categories.includes(activeFilter);
                return matchesSearch && matchesCategory;
            });

            renderResults(filtered);
        }

        // Search input functionality
        if (sidebarSearchInput && clearSearchBtn && searchIconOverlay) {
          sidebarSearchInput.addEventListener("input", function() {
            if (this.value.length > 0) {
              clearSearchBtn.style.display = "block";
              searchIconOverlay.style.display = "none"; // Hide search icon when text is present
            } else {
              clearSearchBtn.style.display = "none";
              searchIconOverlay.style.display = "block"; // Show search icon when text is empty
            }
            filterAndRender(); // Call filter function on input
          });

          clearSearchBtn.addEventListener("click", function() {
            sidebarSearchInput.value = "";
            this.style.display = "none";
            searchIconOverlay.style.display = "block";
            sidebarSearchInput.focus(); // Keep focus after clearing
            filterAndRender(); // Call filter function after clearing
          });

          // Initial check in case there's pre-filled text on load
          if (sidebarSearchInput.value.length > 0) {
            clearSearchBtn.style.display = "block";
            searchIconOverlay.style.display = "none";
          } else {
            clearSearchBtn.style.display = "none";
            searchIconOverlay.style.display = "block";
          }
        }

        // Filter tabs functionality
        $('.sidebar .filter-btn').on('click', function() {
            $('.sidebar .filter-btn').removeClass('active');
            $(this).addClass('active');
            filterAndRender(); // Call filter function on tab click
        });

        // Initial render of all results when sidebar loads
        renderResults(allSearchResults);

        // --- Sidebar Open/Close Logic (kept existing) ---
        const searchButton = document.getElementById("search-Button");
        const sidebar = document.querySelector(".sidebar");
        const closeSidebarBtn = document.getElementById("close-sidebar");
        
        searchButton.addEventListener("click", () => {
          sidebar.classList.add("open");
        });
        
        closeSidebarBtn.addEventListener("click", () => {
          sidebar.classList.remove("open");
        });
        
        document.addEventListener("click", (e) => {
          // Check if the click is outside the sidebar AND outside the search button
          // Added a check for if the sidebar is actually open to prevent unnecessary calls
          if (sidebar.classList.contains("open") && !sidebar.contains(e.target) && !searchButton.contains(e.target)) {
            sidebar.classList.remove("open");
          }
        });



