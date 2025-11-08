/* Définition des Variables de Couleurs (Couleurs modernes et professionnelles) */
:root {
    --primary-bg-dark: #1F2937; /* Gris sombre/Bleu nuit pour le fond */
    --accent-color: #00BCD4; /* Cyan/Turquoise pour l'accentuation (Technologie) */
    --text-light: #F9FAFB;
    --text-muted: #D1D5DB;
    --btn-hover-dark: #00A3B5;
}

/* Styles Généraux */
body {
    font-family: 'Poppins', sans-serif;
    background-color: var(--primary-bg-dark); /* Arrière-plan sombre général */
    color: var(--text-light);
    scroll-behavior: smooth; /* Défilement fluide pour les ancres */
}

/* Navigation Bar */
#mainNav {
    background-color: rgba(31, 41, 55, 0.95); /* Arrière-plan légèrement transparent */
    backdrop-filter: blur(5px); /* Effet de flou moderne */
    box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}

.navbar-brand {
    color: var(--accent-color) !important;
    font-size: 1.5rem;
}

.nav-link {
    color: var(--text-muted) !important;
    transition: color 0.3s ease-in-out;
}

.nav-link:hover, .nav-link.active {
    color: var(--accent-color) !important;
}

/* Hero Section (Accueil) */
.hero-section {
    height: 100vh; /* Prend toute la hauteur de la fenêtre */
    background-color: var(--primary-bg-dark);
    /* Optionnel: Ajouter une image d'arrière-plan avec un overlay sombre */
    /* background: url('votre_image_fond.jpg') no-repeat center center/cover; */
}

.hero-title {
    font-size: 4.5rem; /* Grande taille pour l'impact */
    letter-spacing: 2px;
}

.hero-subtitle {
    color: var(--text-muted);
    font-weight: 300;
}

.text-accent-color {
    color: var(--accent-color) !important;
}

/* Boutons Personnalisés */
.custom-btn-primary {
    background-color: var(--accent-color);
    border-color: var(--accent-color);
    color: var(--primary-bg-dark); /* Texte sombre sur bouton clair */
    font-weight: 600;
    padding: 0.8rem 2rem;
    border-radius: 0.5rem;
    transition: all 0.3s ease-in-out;
}

.custom-btn-primary:hover {
    background-color: var(--btn-hover-dark);
    border-color: var(--btn-hover-dark);
    transform: translateY(-2px); /* Petite animation au survol */
    box-shadow: 0 5px 15px rgba(0, 188, 212, 0.4);
}

.custom-btn-secondary {
    font-weight: 600;
    padding: 0.8rem 2rem;
    border-radius: 0.5rem;
    transition: all 0.3s ease-in-out;
}

.custom-btn-secondary:hover {
    background-color: var(--text-light);
    color: var(--primary-bg-dark) !important;
}

/* Style de l'animation de dactylographie (Typed.js) */
#typed-text {
    font-weight: 700;
}

/* Media Queries pour le Responsive (Ajustement mobile) */
@media (max-width: 768px) {
    .hero-title {
        font-size: 3rem;
    }
    .hero-animation-text {
        font-size: 1.2rem;
    }
    .custom-btn-primary, .custom-btn-secondary {
        width: 100%;
        margin-bottom: 1rem !important;
    }
}
/* ... (Vos styles précédents) ... */

/* Styles de la section Compétences */
.bg-light-dark {
    background-color: #2D3748; /* Couleur de section légèrement différente pour la séparation visuelle */
    color: var(--text-light);
}

.section-title {
    color: var(--text-light);
    position: relative;
    padding-bottom: 0.5rem;
}

/* Styles des Barres de Progression */
.custom-progress {
    height: 12px;
    border-radius: 8px;
    background-color: rgba(255, 255, 255, 0.1); /* Fond gris clair du conteneur de la barre */
    overflow: hidden;
    /* Important pour l'animation en JS/CSS */
}

.custom-progress-bar {
    background-color: var(--accent-color); /* Couleur d'accentuation */
    height: 100%;
    /* L'animation initiale est gérée par JS pour un chargement dynamique */
    transition: width 1.5s ease-out; /* Animation douce pour le remplissage */
    width: 0% !important; /* Force la largeur initiale à 0 pour l'animation JS */
}

.skill-item h5 {
    font-weight: 600;
}

.skill-percent {
    color: var(--accent-color);
    font-weight: 700;
}