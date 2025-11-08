document.addEventListener('DOMContentLoaded', function() {
    // 1. Initialisation de l'effet de dactylographie (Typed.js)
    if (document.getElementById('typed-text')) {
        const typed = new Typed('#typed-text', {
            strings: [
                "Informatique Appliquée à la Gestion des Entreprises.",
                "Future Développeuse Full-Stack.",
                "Passionnée par l'Analyse de Données.",
                "Votre prochaine Cheffe de Projet IT."
            ],
            typeSpeed: 70,    // Vitesse de frappe (ms par caractère)
            backSpeed: 50,    // Vitesse de retour (effacement)
            loop: true,       // Répéter l'animation
            shuffle: false,   // Ne pas mélanger l'ordre des phrases
            cursorChar: '|',  // Caractère du curseur
        });
    }

    // 2. JavaScript pour l'effet de scroll sur la barre de navigation
    // Rend la navbar plus opaque ou lui donne une ombre après le scroll
    const nav = document.getElementById('mainNav');
    window.addEventListener('scroll', function() {
        if (window.scrollY > 50) {
            nav.classList.add('scrolled');
        } else {
            nav.classList.remove('scrolled');
        }
    });

    // Ajoutez un style pour 'scrolled' dans votre CSS :
    /*
    #mainNav.scrolled {
        background-color: var(--primary-bg-dark); 
        box-shadow: 0 6px 10px rgba(0, 0, 0, 0.3);
    }
    */
});
document.addEventListener('DOMContentLoaded', function() {
    // ... (Votre code Typed.js et Scroll Navbar précédents) ...

    // 3. Initialisation de AOS (Animate On Scroll)
    AOS.init({
        duration: 800,      // Durée de l'animation en ms
        once: true,         // Jouer l'animation une seule fois
        offset: 100,        // Déclenchement 100px avant d'atteindre l'élément
    });

    // 4. Animation des barres de progression lors du défilement
    const skillSection = document.getElementById('competences');
    const progressBars = document.querySelectorAll('.custom-progress-bar');
    
    // Observer pour détecter quand la section 'competences' entre dans le viewport
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                // Si la section est visible, animer les barres
                progressBars.forEach(bar => {
                    const percent = bar.getAttribute('aria-valuenow');
                    bar.style.width = percent + '%';
                });
                // Arrêter l'observation après l'animation
                observer.unobserve(skillSection);
            }
        });
    }, {
        threshold: 0.5 // Déclenchement lorsque 50% de la section est visible
    });

    if (skillSection) {
        observer.observe(skillSection);
    }
});