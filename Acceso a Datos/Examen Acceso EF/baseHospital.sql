-- --------------------------------------------------------
-- Host:                         127.0.0.1
-- Versión del servidor:         11.5.2-MariaDB - mariadb.org binary distribution
-- SO del servidor:              Win64
-- HeidiSQL Versión:             12.8.0.6908
-- --------------------------------------------------------

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET NAMES utf8 */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;


-- Volcando estructura de base de datos para hospital
CREATE DATABASE IF NOT EXISTS `hospital` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_uca1400_ai_ci */;
USE `hospital`;

-- Volcando estructura para tabla hospital.citas
CREATE TABLE IF NOT EXISTS `citas` (
  `id_citas` int(11) NOT NULL AUTO_INCREMENT,
  `id_paciente` int(11) NOT NULL,
  `id_doctor` int(11) NOT NULL,
  `fecha_hora` datetime NOT NULL,
  `descripcion` text DEFAULT NULL,
  PRIMARY KEY (`id_citas`),
  KEY `id_paciente` (`id_paciente`),
  KEY `id_doctor` (`id_doctor`),
  CONSTRAINT `citas_ibfk_1` FOREIGN KEY (`id_paciente`) REFERENCES `pacientes` (`id_paciente`) ON DELETE CASCADE,
  CONSTRAINT `citas_ibfk_2` FOREIGN KEY (`id_doctor`) REFERENCES `doctores` (`id_doctor`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla hospital.citas: ~10 rows (aproximadamente)
INSERT INTO `citas` (`id_citas`, `id_paciente`, `id_doctor`, `fecha_hora`, `descripcion`) VALUES
	(1, 1, 1, '2024-01-01 09:00:00', 'Consulta de chequeo general'),
	(2, 2, 2, '2024-01-02 10:30:00', 'Consulta pediátrica'),
	(3, 3, 3, '2024-01-03 11:45:00', 'Chequeo neurológico'),
	(4, 4, 4, '2024-01-04 08:15:00', 'Consulta por dolor estomacal'),
	(5, 5, 5, '2024-01-05 14:00:00', 'Consulta dermatológica'),
	(6, 6, 6, '2024-01-06 15:30:00', 'Chequeo oncológico'),
	(7, 7, 7, '2024-01-07 16:45:00', 'Revisión traumatológica'),
	(8, 8, 8, '2024-01-08 09:00:00', 'Consulta ginecológica'),
	(9, 9, 9, '2024-01-09 10:15:00', 'Revisión oftalmológica'),
	(10, 10, 10, '2024-01-10 11:30:00', 'Consulta endocrinológica');

-- Volcando estructura para tabla hospital.doctores
CREATE TABLE IF NOT EXISTS `doctores` (
  `id_doctor` int(11) NOT NULL AUTO_INCREMENT,
  `nombre` varchar(100) NOT NULL,
  `apellido` varchar(100) NOT NULL,
  `especialidad` varchar(100) DEFAULT NULL,
  `telefono` varchar(15) DEFAULT NULL,
  PRIMARY KEY (`id_doctor`)
) ENGINE=InnoDB AUTO_INCREMENT=16 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla hospital.doctores: ~15 rows (aproximadamente)
INSERT INTO `doctores` (`id_doctor`, `nombre`, `apellido`, `especialidad`, `telefono`) VALUES
	(1, 'Carlos', 'Gómez', 'Cardiología', '5552223331'),
	(2, 'Lucía', 'Martínez', 'Pediatría', '5554445551'),
	(3, 'Miguel', 'Álvarez', 'Neurología', '5556667771'),
	(4, 'Sofía', 'Ramírez', 'Gastroenterología', '5558889991'),
	(5, 'Pablo', 'Castillo', 'Dermatología', '5551112221'),
	(6, 'Clara', 'Lozano', 'Oncología', '5553334441'),
	(7, 'Diego', 'Cruz', 'Traumatología', '5555556661'),
	(8, 'Valeria', 'Muñoz', 'Ginecología', '5557778881'),
	(9, 'Fernando', 'Romero', 'Oftalmología', '5559991111'),
	(10, 'Marta', 'Salinas', 'Endocrinología', '5552224441'),
	(11, 'Alberto', 'Navarro', 'Nefrología', '5553335551'),
	(12, 'Carmen', 'Espinoza', 'Hematología', '5556668881'),
	(13, 'Javier', 'Vega', 'Psiquiatría', '5554446661'),
	(14, 'Diana', 'Paredes', 'Urología', '5557779991'),
	(15, 'Ricardo', 'Silva', 'Reumatología', '5551113331');

-- Volcando estructura para tabla hospital.habitaciones
CREATE TABLE IF NOT EXISTS `habitaciones` (
  `id_habitacion` int(11) NOT NULL AUTO_INCREMENT,
  `piso` int(11) NOT NULL,
  `capacidad` int(11) NOT NULL,
  PRIMARY KEY (`id_habitacion`)
) ENGINE=InnoDB AUTO_INCREMENT=16 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla hospital.habitaciones: ~15 rows (aproximadamente)
INSERT INTO `habitaciones` (`id_habitacion`, `piso`, `capacidad`) VALUES
	(1, 1, 2),
	(2, 1, 1),
	(3, 1, 2),
	(4, 1, 1),
	(5, 2, 3),
	(6, 2, 1),
	(7, 2, 2),
	(8, 2, 2),
	(9, 3, 1),
	(10, 3, 3),
	(11, 3, 2),
	(12, 3, 1),
	(13, 4, 1),
	(14, 4, 2),
	(15, 4, 2);

-- Volcando estructura para tabla hospital.medicamentos
CREATE TABLE IF NOT EXISTS `medicamentos` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `nombre` varchar(100) NOT NULL,
  `descripcion` text DEFAULT NULL,
  `precio` float DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `nombre` (`nombre`)
) ENGINE=InnoDB AUTO_INCREMENT=16 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla hospital.medicamentos: ~15 rows (aproximadamente)
INSERT INTO `medicamentos` (`id`, `nombre`, `descripcion`, `precio`) VALUES
	(1, 'Paracetamol', 'Analgésico y antipirético', 5.5),
	(2, 'Ibuprofeno', 'Analgésico y antiinflamatorio', 7.3),
	(3, 'Amoxicilina', 'Antibiótico', 10),
	(4, 'Omeprazol', 'Protector gástrico', 8.2),
	(5, 'Cetirizina', 'Antihistamínico', 6.5),
	(6, 'Metformina', 'Control de glucosa', 12),
	(7, 'Loratadina', 'Antialérgico', 4.8),
	(8, 'Diclofenaco', 'Antiinflamatorio', 9.5),
	(9, 'Furosemida', 'Diurético', 5),
	(10, 'Losartán', 'Antihipertensivo', 15),
	(11, 'Acetaminofén', 'Antipirético', 6.3),
	(12, 'Ciprofloxacina', 'Antibiótico', 14.5),
	(13, 'Salbutamol', 'Broncodilatador', 7.8),
	(14, 'Aspirina', 'Antitrombótico', 3.5),
	(15, 'Atorvastatina', 'Control de colesterol', 13.2);

-- Volcando estructura para tabla hospital.pacientes
CREATE TABLE IF NOT EXISTS `pacientes` (
  `id_paciente` int(11) NOT NULL AUTO_INCREMENT,
  `nombre` varchar(100) NOT NULL,
  `apellido` varchar(100) NOT NULL,
  `fecha_nacimiento` date NOT NULL,
  `telefono` varchar(15) DEFAULT NULL,
  `email` varchar(100) DEFAULT NULL,
  PRIMARY KEY (`id_paciente`),
  UNIQUE KEY `email` (`email`)
) ENGINE=InnoDB AUTO_INCREMENT=17 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla hospital.pacientes: ~15 rows (aproximadamente)
INSERT INTO `pacientes` (`id_paciente`, `nombre`, `apellido`, `fecha_nacimiento`, `telefono`, `email`) VALUES
	(1, 'Juan', 'Pérez', '1990-01-01', '5551234561', 'juan.perez1@example.com'),
	(2, 'Ana', 'López', '1985-05-15', '5559876541', 'ana.lopez1@example.com'),
	(3, 'Carlos', 'Sánchez', '1992-03-12', '5556549871', 'carlos.sanchez1@example.com'),
	(4, 'María', 'García', '1987-06-24', '5553214561', 'maria.garcia1@example.com'),
	(5, 'Luis', 'Hernández', '1995-09-30', '5557891231', 'luis.hernandez1@example.com'),
	(6, 'Elena', 'Díaz', '1993-11-20', '5554567891', 'elena.diaz1@example.com'),
	(7, 'Jorge', 'Martínez', '1980-04-10', '5559873211', 'jorge.martinez1@example.com'),
	(8, 'Rosa', 'Jiménez', '1997-08-08', '5556541231', 'rosa.jimenez1@example.com'),
	(9, 'David', 'Ruiz', '1990-10-11', '5553217891', 'david.ruiz1@example.com'),
	(10, 'Laura', 'Ortiz', '1988-02-02', '5551237891', 'laura.ortiz1@example.com'),
	(11, 'Pedro', 'Vargas', '1983-12-01', '5559874561', 'pedro.vargas1@example.com'),
	(12, 'Claudia', 'Méndez', '1994-07-07', '5557896541', 'claudia.mendez1@example.com'),
	(13, 'Andrés', 'Castro', '1991-05-21', '5554563211', 'andres.castro1@example.com'),
	(14, 'Gabriela', 'Torres', '1996-01-15', '5553216541', 'gabriela.torres1@example.com'),
	(15, 'Sofía', 'Morales', '1999-09-09', '5551236541', 'sofia.morales1@example.com');

-- Volcando estructura para tabla hospital.pacientes_habitaciones
CREATE TABLE IF NOT EXISTS `pacientes_habitaciones` (
  `id_paciente_habitación` int(11) NOT NULL AUTO_INCREMENT,
  `id_paciente` int(11) NOT NULL,
  `id_habitacion` int(11) NOT NULL,
  `fecha_ingreso` date NOT NULL,
  `fecha_salida` date DEFAULT NULL,
  PRIMARY KEY (`id_paciente_habitación`),
  KEY `pacientes_habitaciones_ibfk_1` (`id_paciente`),
  KEY `pacientes_habitaciones_ibfk_2` (`id_habitacion`),
  CONSTRAINT `pacientes_habitaciones_ibfk_1` FOREIGN KEY (`id_paciente`) REFERENCES `pacientes` (`id_paciente`) ON DELETE CASCADE ON UPDATE NO ACTION,
  CONSTRAINT `pacientes_habitaciones_ibfk_2` FOREIGN KEY (`id_habitacion`) REFERENCES `habitaciones` (`id_habitacion`) ON DELETE CASCADE ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=32 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla hospital.pacientes_habitaciones: ~10 rows (aproximadamente)
INSERT INTO `pacientes_habitaciones` (`id_paciente_habitación`, `id_paciente`, `id_habitacion`, `fecha_ingreso`, `fecha_salida`) VALUES
	(21, 1, 1, '2024-01-01', '2024-01-05'),
	(22, 2, 2, '2024-01-02', '2024-01-06'),
	(23, 3, 3, '2024-01-03', '2024-01-07'),
	(24, 4, 3, '2024-01-04', '2024-01-08'),
	(25, 5, 4, '2024-01-05', '2024-01-09'),
	(26, 6, 4, '2024-01-06', '2024-01-10'),
	(27, 7, 4, '2024-01-07', '2024-01-11'),
	(28, 8, 5, '2024-01-08', '2024-01-12'),
	(29, 9, 5, '2024-01-09', '2024-01-13'),
	(30, 10, 6, '2024-01-10', '2024-01-14');

/*!40103 SET TIME_ZONE=IFNULL(@OLD_TIME_ZONE, 'system') */;
/*!40101 SET SQL_MODE=IFNULL(@OLD_SQL_MODE, '') */;
/*!40014 SET FOREIGN_KEY_CHECKS=IFNULL(@OLD_FOREIGN_KEY_CHECKS, 1) */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40111 SET SQL_NOTES=IFNULL(@OLD_SQL_NOTES, 1) */;
