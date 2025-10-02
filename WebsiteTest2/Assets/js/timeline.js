document.addEventListener('DOMContentLoaded', () => {

    const timelineItems = document.querySelectorAll('.timeline-item');

    function checkVisibility() {
        timelineItems.forEach(item => {
            const itemPosition = item.getBoundingClientRect().top;
            const screenPosition = window.innerHeight;

            if (itemPosition < screenPosition) {
                item.classList.add('fade-in');
            }
        });
    }

    window.addEventListener('scroll', checkVisibility);
    window.addEventListener('load', checkVisibility);
});

