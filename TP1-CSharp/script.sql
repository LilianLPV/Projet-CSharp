CREATE DATABASE IF NOT EXISTS gestion_bibliotheque;
USE gestion_bibliotheque;

CREATE TABLE IF NOT EXISTS livres (
    id_livre INT AUTO_INCREMENT PRIMARY KEY,
    titre VARCHAR(255) NOT NULL,
    auteur VARCHAR(255) NOT NULL,
    isbn VARCHAR(20) UNIQUE NOT NULL,
    annee_publication INT,
    genre VARCHAR(100),
    rayon VARCHAR(50),
    etagere VARCHAR(50),
    disponibilite BOOLEAN DEFAULT TRUE, 
    chemin_couverture VARCHAR(500) 
    );

CREATE TABLE IF NOT EXISTS emprunteurs (
    id_emprunteur INT AUTO_INCREMENT PRIMARY KEY,
    nom VARCHAR(100) NOT NULL,
    prenom VARCHAR(100) NOT NULL,
    telephone VARCHAR(20),
    email VARCHAR(150) UNIQUE
    );

CREATE TABLE IF NOT EXISTS emprunts (
    id_emprunt INT AUTO_INCREMENT PRIMARY KEY,
    id_livre INT NOT NULL,
    id_emprunteur INT NOT NULL,
    date_emprunt DATE NOT NULL,
    date_retour_prevue DATE NOT NULL,
    date_retour_reelle DATE DEFAULT NULL, 
    FOREIGN KEY (id_livre) REFERENCES livres(id_livre) ON DELETE CASCADE,
    FOREIGN KEY (id_emprunteur) REFERENCES emprunteurs(id_emprunteur) ON DELETE CASCADE
    );