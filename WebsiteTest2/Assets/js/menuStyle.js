
document.addEventListener('DOMContentLoaded', () => {
    // 1. Obtiene la URL completa de la página actual
    const currentUrl = window.location.href;

    // 2. Selecciona todos los enlaces en el menú de navegación
    const navLinks = document.querySelectorAll('nav a');

    // 3. Itera sobre cada enlace
    navLinks.forEach(link => {
        // 4. Compara la URL del enlace con la URL de la página actual
        if (link.href === currentUrl) {
            // Si las URLs coinciden, añade la clase 'active'
            link.classList.add('active');
        }
    });
});

