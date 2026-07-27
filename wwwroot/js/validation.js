// APEXLEARN GLOBAL JS & THEME ENGINE SWITCHER

(function () {
    // 1. Initialize Theme from localStorage (Default: dark)
    const savedTheme = localStorage.getItem('apexlearn-theme') || 'dark';
    document.documentElement.setAttribute('data-theme', savedTheme);

    document.addEventListener('DOMContentLoaded', function () {
        updateThemeToggleUI(savedTheme);
    });
})();

// Toggle function called by Theme Switcher Button
function toggleTheme() {
    const currentTheme = document.documentElement.getAttribute('data-theme') || 'dark';
    const newTheme = currentTheme === 'dark' ? 'light' : 'dark';

    document.documentElement.setAttribute('data-theme', newTheme);
    localStorage.setItem('apexlearn-theme', newTheme);

    updateThemeToggleUI(newTheme);
}

// Update Icon and Text on Navbar Toggle Button
function updateThemeToggleUI(theme) {
    const btn = document.getElementById('themeToggleBtn');
    if (!btn) return;

    if (theme === 'light') {
        btn.innerHTML = '<i class="bi bi-sun-fill text-warning"></i> <span>Light Mode</span>';
    } else {
        btn.innerHTML = '<i class="bi bi-moon-stars-fill text-info"></i> <span>Dark Mode</span>';
    }
}
