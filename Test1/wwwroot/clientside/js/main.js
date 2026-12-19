$(document).ready(function () {
  AOS.init({
    duration: 200,
    once: true,
  });
  $('a[href^="#"]').on("click", function (event) {
    var target = $(this.getAttribute("href"));
    if (target.length) {
      event.preventDefault();
      $("html, body")
        .stop()
        .animate(
          {
            scrollTop: target.offset().top - 10,
          },
          200
        );
    }
  });
  // Smooth scroll to next .product-section on scroll down, previous on scroll up
  let lastScrollTop = 0;
  let isScrolling = false;
  $(window).on("wheel", function (e) {
    if (isScrolling) return;
    const delta = e.originalEvent.deltaY;
    const sections = $(".product-section");
    const scrollPos = $(window).scrollTop();
    let target;
    // Find current section in view
    let currentSection = null;
    sections.each(function () {
      const offset = $(this).offset().top;
      if (scrollPos + 10 >= offset) {
        currentSection = $(this);
      }
    });
    if (!currentSection) return;
    if (delta > 0) {
      // Scroll down
      target = currentSection.next(".product-section");
    } else {
      // Scroll up
      target = currentSection.prev(".product-section");
    }
    if (target && target.length) {
      isScrolling = true;
      $("html, body")
        .stop()
        .animate({ scrollTop: target.offset().top }, 600, function () {
          isScrolling = false;
        });
      e.preventDefault();
    }
  });
  // Enable swipe for Bootstrap carousel (always move only one item per swipe)
  // $("#morningCarousel").swipe({
  //   swipe: function (event, direction) {
  //     if (direction === "left") {
  //       $(this).carousel("next");
  //     }
  //     if (direction === "right") {
  //       $(this).carousel("prev");
  //     }
  //   },
  //   fingers: 1, // Only one finger
  //   threshold: 1000, // require a longer swipe for smoother feel
  //   allowPageScroll: "vertical",
  //   excludedElements: "label, button, input, select, textarea, .noSwipe",
  // });
  // Reduce carousel scroll speed
  // $.fn.carousel.Constructor.TRANSITION_DURATION = 300; // 1.2 seconds
  // Initialize Owl Carousel for the items section
  var owl = $(".owl-carousel");
  owl.owlCarousel({
    loop: true,
    margin: 10,
    nav: true,
    responsive: {
      0: {
        items: 1,
      },
      600: {
        items: 1,
      },
      1000: {
        items: 0,
      },
    },
  });
  // Store all items initially
  var allItems = $(".owl-carousel .item").clone();
  // Function to initialize or update the carousel with items of a specific category
  function updateCarousel(category) {
    // Filter items by category
    var filteredItems = allItems.filter(function () {
      return $(this).data("category") === category;
    });
    // Clear the carousel
    $(".owl-carousel").html("");
    // Add filtered items to the carousel
    filteredItems.each(function () {
      $(".owl-carousel").append($(this).clone());
    });
    // Initialize or reinitialize the carousel
    owl.trigger("destroy.owl.carousel");
    owl = $(".owl-carousel").owlCarousel({
      loop: true,
      margin: 20,
      nav: true,
      responsive: {
        0: {
          items: 1,
        },
        600: {
          items: 2,
        },
        1000: {
          items: 3,
        },
        2000: {
          items: 4,
        },
        2800: {
          items: 5,
        },
        3200: {
          items: 6,
        },
      },
    });
  }
  // Click event for category items
  $(".category-panel ul li").click(function () {
    $(".category-panel ul li").removeClass("active");
    $(this).addClass("active");
    var category = $(this).data("category");
    updateCarousel(category);
  });
  // Initialize with the first category (breads)
  updateCarousel("breads");
  // Add to cart button functionality
  $(".btn-add-to-cart").click(function () {
    alert("Item added to cart!");
    // Here you would typically add the item to a shopping cart in localStorage or send to a server
  });

  // Custom JS for dropdowns (Desktop: Hover, Mobile: Click)
  // Only apply hover logic for desktop viewports (width > 991px, Bootstrap's 'lg' breakpoint)
  if ($(window).width() > 991) {
    $(".navbar .dropdown")
      .on("mouseenter", function () {
        $(this)
          .find(".dropdown-menu")
          .first()
          .stop(true, true)
          .delay(100)
          .slideDown(200);
      })
      .on("mouseleave", function () {
        $(this)
          .find(".dropdown-menu")
          .first()
          .stop(true, true)
          .delay(100)
          .slideUp(200);
      });
  }

  // Close dropdowns when main dropdown is hidden (e.g., clicked outside or another nav item clicked)
  $(document).on("hide.bs.dropdown", ".navbar .dropdown", function () {
    // No nested dropdowns to worry about hiding here, but good practice
    $(this).find(".dropdown-menu").removeClass("show").css("display", "");
  });

  // --- NEW JAVASCRIPT FOR SIDEBAR SEARCH UI ---

  // Provided product data
  const productsData = [
    {
      id: 1,
      name: "Sourdough",
      price: 1200,
      image: "images/products/1.jpg",
      tags: ["bread", "baked goods", "staple product"],
      featured: false,
    },
    {
      id: 2,
      name: "Croissant",
      price: 1500,
      image: "images/products/2.jpg",
      tags: ["bread", "baked goods", "pastry"],
      featured: true,
    },
    {
      id: 3,
      name: "Choco Cheesecake",
      price: 7500,
      image: "images/products/3.jpg",
      tags: ["cakes", "dessert"],
      featured: true,
    },
    {
      id: 4,
      name: "Ciabatta",
      price: 1400,
      image: "images/products/4.jpg",
      tags: ["bread", "staple product"],
      featured: false,
    },
    {
      id: 5,
      name: "Black Forest",
      price: 8000,
      image: "images/products/5.jpg",
      tags: ["cakes", "dessert"],
      featured: true,
    },
    {
      id: 6,
      name: "Maple Oat Muffin",
      price: 1000,
      image: "images/products/6.jpg",
      tags: ["muffin", "baked goods"],
      featured: true,
    },
    {
      id: 7,
      name: "Cheese Pocket",
      price: 1600,
      image: "images/products/7.jpg",
      tags: ["others", "snack"],
      featured: false,
    },
    {
      id: 8,
      name: "Baguette",
      price: 900,
      image: "images/products/8.jpg",
      tags: ["bread", "staple product"],
      featured: false,
    },
    {
      id: 9,
      name: "Blueberry Muffin",
      price: 1100,
      image: "images/products/9.jpg",
      tags: ["muffin", "baked goods"],
      featured: true,
    },
    {
      id: 10,
      name: "Chocolate Chip Muffin",
      price: 1150,
      image: "images/products/10.jpg",
      tags: ["muffin", "baked goods"],
      featured: false,
    },
    {
      id: 11,
      name: "Whole Wheat Bread",
      price: 1300,
      image: "images/products/11.jpg",
      tags: ["bread", "staple product"],
      featured: true,
    },
  ];

  // Map product data to search result format
  const allSearchResults = productsData.map((product) => {
    const categories = ["all"];
    if (
      product.tags.includes("bread") ||
      product.tags.includes("staple product")
    ) {
      categories.push("breads");
    }
    if (product.tags.includes("cakes") || product.tags.includes("dessert")) {
      categories.push("cakes");
    }
    if (
      product.tags.includes("muffin") ||
      product.tags.includes("pastry") ||
      product.tags.includes("snack") ||
      product.tags.includes("others")
    ) {
      categories.push("snacks");
    }
    // No 'drinks' in the provided product list, so not mapping

    return {
      id: product.id,
      title: product.name,
      image: product.image,
      categories: [...new Set(categories)], // Use Set to ensure unique categories
    };
  });

  const sidebarSearchInput = document.querySelector(".sidebar-search-input");
  const clearSearchBtn = document.querySelector(".clear-search-btn");
  const searchIconOverlay = document.querySelector(".search-icon-overlay");
  const searchResultsList = document.querySelector(".search-results-list");
  const resultsCountSpan = document.getElementById("results-count");

  // Function to render search results based on a filtered array
  function renderResults(results) {
    searchResultsList.innerHTML = ""; // Clear previous results
    if (results.length === 0) {
      searchResultsList.innerHTML =
        '<p class="no-results-message">No results found.</p>';
      resultsCountSpan.textContent = "0";
      return;
    }

    results.forEach((item) => {
      const resultItem = document.createElement("div");
      resultItem.classList.add("search-result-item");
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
    const activeFilter = document.querySelector(".sidebar .filter-btn.active")
      .dataset.filter;

    const filtered = allSearchResults.filter((item) => {
      const matchesSearch = item.title.toLowerCase().includes(searchTerm);
      const matchesCategory =
        activeFilter === "all" || item.categories.includes(activeFilter);
      return matchesSearch && matchesCategory;
    });

    renderResults(filtered);
  }

  // Search input functionality
  if (sidebarSearchInput && clearSearchBtn && searchIconOverlay) {
    sidebarSearchInput.addEventListener("input", function () {
      if (this.value.length > 0) {
        clearSearchBtn.style.display = "block";
        searchIconOverlay.style.display = "none"; // Hide search icon when text is present
      } else {
        clearSearchBtn.style.display = "none";
        searchIconOverlay.style.display = "block"; // Show search icon when text is empty
      }
      filterAndRender(); // Call filter function on input
    });

    clearSearchBtn.addEventListener("click", function () {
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
  $(".sidebar .filter-btn").on("click", function () {
    $(".sidebar .filter-btn").removeClass("active");
    $(this).addClass("active");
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
    if (
      sidebar.classList.contains("open") &&
      !sidebar.contains(e.target) &&
      !searchButton.contains(e.target)
    ) {
      sidebar.classList.remove("open");
    }
  });
});
