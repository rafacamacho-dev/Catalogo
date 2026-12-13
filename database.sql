-- ============================================================
-- Catálogo de videojuegos - Base de datos MySQL
-- Práctica 3: tabla Usuarios (login)
-- Práctica 4: tabla Juegos (catálogo y carrito)
-- Ejecutar como root:  mysql -u root -p < database.sql
-- ============================================================

DROP DATABASE IF EXISTS catalogo_db;
CREATE DATABASE catalogo_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE catalogo_db;

-- ------------------------------------------------------------
-- Usuarios (Práctica 3)
-- ------------------------------------------------------------
CREATE TABLE Usuarios (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    nombre_usuario  VARCHAR(50)  NOT NULL UNIQUE,
    password        VARCHAR(100) NOT NULL
);

INSERT INTO Usuarios (nombre_usuario, password) VALUES
    ('admin',    '1234'),
    ('jugador1', 'pass2024'),
    ('profesor', 'dam123');

-- ------------------------------------------------------------
-- Juegos (Práctica 4)
-- caratula: nombre del fichero dentro de la carpeta Caratulas de la aplicación
--           (si es NULL o no existe, la TarjetaJuego muestra un icono por defecto)
-- ------------------------------------------------------------
CREATE TABLE Juegos (
    id          INT AUTO_INCREMENT PRIMARY KEY,
    titulo      VARCHAR(100)  NOT NULL,
    plataforma  VARCHAR(40)   NOT NULL,
    precio      DECIMAL(6,2)  NOT NULL CHECK (precio >= 0),
    caratula    VARCHAR(255)  NULL
);

INSERT INTO Juegos (titulo, plataforma, precio, caratula) VALUES
    ('Hollow Knight',         'PC',              14.99, 'hollow_knight.png'),
    ('Zelda: Tears of the Kingdom', 'Nintendo Switch', 69.99, 'zelda_totk.png'),
    ('Elden Ring',            'PS5',             59.99, 'elden_ring.png'),
    ('Minecraft',             'PC',              29.99, 'minecraft.png'),
    ('Forza Horizon 5',       'Xbox Series X',   49.99, 'forza_horizon_5.png'),
    ('Stardew Valley',        'Nintendo Switch', 13.99, 'stardew_valley.png');

-- ------------------------------------------------------------
-- Usuario de MySQL propio de la aplicación (mínimos privilegios)
-- ------------------------------------------------------------
CREATE USER IF NOT EXISTS 'catalogo_app'@'localhost' IDENTIFIED BY 'Catalogo2026!';
GRANT SELECT, INSERT ON catalogo_db.Usuarios TO 'catalogo_app'@'localhost';
GRANT SELECT ON catalogo_db.Juegos TO 'catalogo_app'@'localhost';
FLUSH PRIVILEGES;

SELECT * FROM Usuarios;
SELECT * FROM Juegos;
