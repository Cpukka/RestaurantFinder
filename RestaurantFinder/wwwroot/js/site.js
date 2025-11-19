// Enhanced JavaScript for Restaurant Finder
document.addEventListener('DOMContentLoaded', function () {
    // Auto-update open/closed status every minute
    setInterval(updateRestaurantStatus, 60000);

    // Initialize tooltips if Bootstrap is available
    if (typeof bootstrap !== 'undefined') {
        var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
        var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
            return new bootstrap.Tooltip(tooltipTriggerEl);
        });
    }

    // Add smooth scrolling for anchor links
    var anchorLinks = document.querySelectorAll('a[href^="#"]');
    anchorLinks.forEach(function (anchor) {
        anchor.addEventListener('click', function (e) {
            e.preventDefault();
            var target = document.querySelector(this.getAttribute('href'));
            if (target) {
                target.scrollIntoView({
                    behavior: 'smooth',
                    block: 'start'
                });
            }
        });
    });

    // Form validation enhancement - ONLY for restaurant search forms
    var searchForms = document.querySelectorAll('form[action*="Restaurant"], form[action*="Search"], form#searchForm, form.restaurant-search');

    // If no specific search forms found, don't apply any form handlers
    searchForms.forEach(function (searchForm) {
        if (searchForm) {
            searchForm.addEventListener('submit', function (e) {
                var name = document.getElementById('Name');
                var cuisine = document.getElementById('Cuisine');
                var city = document.getElementById('City');
                var minRating = document.getElementById('MinRating');
                var maxPrice = document.getElementById('MaxPrice');
                var isOpenNow = document.getElementById('IsOpenNow');

                var nameValue = name ? name.value : '';
                var cuisineValue = cuisine ? cuisine.value : '';
                var cityValue = city ? city.value : '';
                var minRatingValue = minRating ? minRating.value : '';
                var maxPriceValue = maxPrice ? maxPrice.value : '';
                var isOpenNowChecked = isOpenNow ? isOpenNow.checked : false;

                // If no filters are selected, show confirmation
                if (!nameValue && !cuisineValue && !cityValue && !minRatingValue && !maxPriceValue && !isOpenNowChecked) {
                    if (!confirm('No search criteria selected. This will show all restaurants. Continue?')) {
                        e.preventDefault();
                    }
                }
            });

            // Add loading animation for form submission
            searchForm.addEventListener('submit', function () {
                var submitBtn = this.querySelector('button[type="submit"]');
                if (submitBtn) {
                    submitBtn.innerHTML = '<i class="fas fa-spinner fa-spin me-2"></i>Searching...';
                    submitBtn.disabled = true;
                }
            });
        }
    });

    // Highlight current page in navigation
    highlightCurrentPage();
});

function updateRestaurantStatus() {
    console.log('Updating restaurant status...');
    // In a real application, this would make an API call
    // For now, we'll just reload the page to show updated status
    var currentTime = new Date().getTime();
    var lastUpdate = localStorage.getItem('lastStatusUpdate') || 0;

    // Only reload if it's been more than 5 minutes
    if (currentTime - lastUpdate > 300000) {
        localStorage.setItem('lastStatusUpdate', currentTime);
        location.reload();
    }
}

function highlightCurrentPage() {
    var currentPath = window.location.pathname + window.location.search;
    var navLinks = document.querySelectorAll('.navbar-nav .nav-link');

    navLinks.forEach(function (link) {
        var linkPath = link.getAttribute('href');
        if (linkPath && currentPath.includes(linkPath) && linkPath !== '/') {
            link.classList.add('active');
            link.innerHTML = '<i class="fas fa-arrow-right me-1"></i>' + link.textContent;
        }
    });
}

// Quick search functions
function quickSearch(cuisine) {
    var cuisineElement = document.getElementById('Cuisine');
    if (cuisineElement) {
        cuisineElement.value = cuisine;
        var form = document.querySelector('form[action*="Restaurant"], form[action*="Search"], form#searchForm');
        if (form) form.submit();
    }
}

function searchByCity(city) {
    var cityElement = document.getElementById('City');
    if (cityElement) {
        cityElement.value = city;
        var form = document.querySelector('form[action*="Restaurant"], form[action*="Search"], form#searchForm');
        if (form) form.submit();
    }
}

function searchOpenNow() {
    var openNowElement = document.getElementById('IsOpenNow');
    if (openNowElement) {
        openNowElement.checked = true;
        var form = document.querySelector('form[action*="Restaurant"], form[action*="Search"], form#searchForm');
        if (form) form.submit();
    }
}

function searchTopRated() {
    var minRatingElement = document.getElementById('MinRating');
    if (minRatingElement) {
        minRatingElement.value = '4.5';
        var form = document.querySelector('form[action*="Restaurant"], form[action*="Search"], form#searchForm');
        if (form) form.submit();
    }
}

// Show notification function
function showNotification(message, type) {
    // Create toast notification
    var toast = document.createElement('div');
    toast.className = 'alert alert-' + (type === 'success' ? 'success' : 'danger') + ' alert-dismissible fade show position-fixed';
    toast.style.top = '20px';
    toast.style.right = '20px';
    toast.style.zIndex = '9999';
    toast.innerHTML = message + '<button type="button" class="btn-close" data-bs-dismiss="alert"></button>';

    document.body.appendChild(toast);

    // Auto remove after 3 seconds
    setTimeout(function () {
        if (toast.parentNode) {
            toast.remove();
        }
    }, 3000);
}

// Utility function to check if element exists and is visible
function isElementVisible(element) {
    if (!element) return false;
    var style = window.getComputedStyle(element);
    return style.display !== 'none' && style.visibility !== 'hidden' && style.opacity !== '0';
}