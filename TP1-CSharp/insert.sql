INSERT INTO livres (titre, auteur, isbn, annee_publication, genre, rayon, etagere, disponibilite, chemin_couverture) VALUES
('1984', 'George Orwell', '978-0451524935', 1949, 'Dystopie', 'A', '1', TRUE, 'images/1984.jpg'),
('Le Seigneur des Anneaux', 'J.R.R. Tolkien', '978-0261102385', 1954, 'Fantasy', 'B', '3', TRUE, 'images/lotr.jpg'),
('Fondation', 'Isaac Asimov', '978-0553293357', 1951, 'Science-Fiction', 'A', '2', TRUE, 'images/fondation.jpg'),
('Le Petit Prince', 'Antoine de Saint-Exupéry', '978-0156012195', 1943, 'Conte', 'C', '1', TRUE, 'images/petit_prince.jpg');

INSERT INTO emprunteurs (nom, prenom, telephone, email) VALUES
('Dupont', 'Jean', '0601020304', 'jean.dupont@email.com'),
 ('Martin', 'Sophie', '0605060708', 'sophie.martin@email.com');


UPDATE livres SET disponibilite = FALSE WHERE id_livre = 1;
INSERT INTO emprunts (id_livre, id_emprunteur, date_emprunt, date_retour_prevue) VALUES
    (1, 1, CURDATE(), DATE_ADD(CURDATE(), INTERVAL 14 DAY));
