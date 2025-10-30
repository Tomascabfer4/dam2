-- --------------------------------------------------------
-- Host:                         127.0.0.1
-- Versión del servidor:         11.5.2-MariaDB - mariadb.org binary distribution
-- SO del servidor:              Win64
-- HeidiSQL Versión:             12.6.0.6765
-- --------------------------------------------------------

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET NAMES utf8 */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;


-- Volcando estructura de base de datos para liga
CREATE DATABASE IF NOT EXISTS `liga` /*!40100 DEFAULT CHARACTER SET latin1 COLLATE latin1_swedish_ci */;
USE `liga`;

-- Volcando estructura para tabla liga.equipos
CREATE TABLE IF NOT EXISTS `equipos` (
  `id_equipo` int(11) NOT NULL AUTO_INCREMENT,
  `nombre` varchar(100) NOT NULL,
  `ciudad` varchar(100) DEFAULT NULL,
  `pais` varchar(100) DEFAULT NULL,
  `escudo` varchar(100) DEFAULT NULL,
  PRIMARY KEY (`id_equipo`),
  UNIQUE KEY `unique_nombre` (`nombre`)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=latin1 COLLATE=latin1_swedish_ci;

-- Volcando datos para la tabla liga.equipos: ~8 rows (aproximadamente)
INSERT INTO `equipos` (`id_equipo`, `nombre`, `ciudad`, `pais`, `escudo`) VALUES
	(1, 'FC Barcelona', 'Barcelona', 'España', 'barcelona_escudo.png'),
	(2, 'Real Madrid', 'Madrid', 'España', 'real_madrid_escudo.png'),
	(3, 'Atlético de Madrid', 'Madrid', 'España', 'atletico_escudo.png'),
	(4, 'Sevilla FC', 'Sevilla', 'España', 'sevilla_escudo.png'),
	(5, 'Valencia CF', 'Valencia', 'España', 'valencia_escudo.png'),
	(6, 'Real Betis', 'Sevilla', 'España', 'betis_escudo.png'),
	(7, 'Villarreal CF', 'Villarreal', 'España', 'villarreal_escudo.png'),
	(8, 'Athletic Club', 'Bilbao', 'España', 'athletic_escudo.png');

-- Volcando estructura para tabla liga.jugadores
CREATE TABLE IF NOT EXISTS `jugadores` (
  `id_jugador` int(11) NOT NULL AUTO_INCREMENT,
  `nombre_jugador` varchar(100) NOT NULL,
  `posicion` varchar(100) DEFAULT NULL,
  `pais_jugador` varchar(100) DEFAULT NULL,
  `imagen` varchar(100) DEFAULT NULL,
  `id_equipo` int(11) DEFAULT NULL,
  PRIMARY KEY (`id_jugador`),
  KEY `id_equipo` (`id_equipo`),
  CONSTRAINT `jugadores_ibfk_1` FOREIGN KEY (`id_equipo`) REFERENCES `equipos` (`id_equipo`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=17 DEFAULT CHARSET=latin1 COLLATE=latin1_swedish_ci;

-- Volcando datos para la tabla liga.jugadores: ~16 rows (aproximadamente)
INSERT INTO `jugadores` (`id_jugador`, `nombre_jugador`, `posicion`, `pais_jugador`, `imagen`, `id_equipo`) VALUES
	(1, 'Robert Lewandowski', 'Delantero', 'Polonia', 'lewandowski.png', 1),
	(2, 'Pedri González', 'Centrocampista', 'España', 'pedri.png', 1),
	(3, 'Karim Benzema', 'Delantero', 'Francia', 'benzema.png', 2),
	(4, 'Luka Modric', 'Centrocampista', 'Croacia', 'modric.png', 2),
	(5, 'João Félix', 'Delantero', 'Portugal', 'joao_felix.png', 3),
	(6, 'Jan Oblak', 'Portero', 'Eslovenia', 'oblak.png', 3),
	(7, 'Youssef En-Nesyri', 'Delantero', 'Marruecos', 'en_nesyri.png', 4),
	(8, 'Jesús Navas', 'Defensa', 'España', 'navas.png', 4),
	(9, 'Edinson Cavani', 'Delantero', 'Uruguay', 'cavani.png', 5),
	(10, 'Hugo Guillamón', 'Defensa', 'España', 'guillamon.png', 5),
	(11, 'Nabil Fekir', 'Centrocampista', 'Francia', 'fekir.png', 6),
	(12, 'Borja Iglesias', 'Delantero', 'España', 'borja_iglesias.png', 6),
	(13, 'Gerard Moreno', 'Delantero', 'España', 'moreno.png', 7),
	(14, 'Dani Parejo', 'Centrocampista', 'España', 'parejo.png', 7),
	(15, 'Iñaki Williams', 'Delantero', 'Ghana', 'williams.png', 8),
	(16, 'Unai Simón', 'Portero', 'España', 'simon.png', 8);

/*!40103 SET TIME_ZONE=IFNULL(@OLD_TIME_ZONE, 'system') */;
/*!40101 SET SQL_MODE=IFNULL(@OLD_SQL_MODE, '') */;
/*!40014 SET FOREIGN_KEY_CHECKS=IFNULL(@OLD_FOREIGN_KEY_CHECKS, 1) */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40111 SET SQL_NOTES=IFNULL(@OLD_SQL_NOTES, 1) */;
