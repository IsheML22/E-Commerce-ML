-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Servidor: 127.0.0.1
-- Tiempo de generación: 14-10-2025 a las 23:29:43
-- Versión del servidor: 10.4.32-MariaDB
-- Versión de PHP: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Base de datos: `tienda_net`
--

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `productos`
--

CREATE TABLE `productos` (
  `Id` int(11) NOT NULL,
  `Nombre` varchar(100) NOT NULL,
  `Descripcion` varchar(500) NOT NULL,
  `Precio` decimal(10,2) DEFAULT NULL,
  `ImagenUrl` varchar(255) NOT NULL,
  `Categoria` varchar(50) NOT NULL,
  `Stock` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `productos`
--

INSERT INTO `productos` (`Id`, `Nombre`, `Descripcion`, `Precio`, `ImagenUrl`, `Categoria`, `Stock`) VALUES
(6, 'iphone 17 pro max', 'El iPhone 17 Pro Max es el modelo de gama más alta de Apple, destacando por su rendimiento gracias al chip A19 Pro, su mejorado sistema de cámara triple con zoom óptico de hasta 8x, y un diseño unibody de aluminio con sistema de refrigeración por cámara de vapor para un rendimiento constante. También incluye una pantalla Super Retina XDR de 6.9 pulgadas, mayor autonomía de batería, y la integración de Apple Intelligence', 7800000.00, '/images/0a981d1d-a2d4-4122-ad36-03a4a2cdf652.jpg', 'Smartphone', 12),
(7, 'iphone 16 pro max', 'Un nuevo procesador, mejoras en cámara, Apple Intelligence como principal baza -aunque, a día de hoy, sea un futurible- y la promesa un año más de ser el mejor iPhone Pro de la historia.\r\n\r\nEsto es todo lo que conviene que saber sobre los iPhone 16 Pro y iPhone 16 Pro Max. Dos teléfonos continuistas, pero con importantes novedades en lo relativo a funciones de cámara, rendimiento y... autonomía.', 6500000.00, '/images/c130703a-85f9-4c59-a471-d708709c16a1.jpg', 'Smartphone', 10),
(8, 'Apple Watch Ultra', 'es un smartwatch robusto y avanzado diseñado para deportes de resistencia, aventura y actividades al aire libre. Se caracteriza por su caja de titanio de 49 mm, pantalla más grande y brillante, y funciones como GPS de doble frecuencia, una brújula mejorada, un altímetro, sensores de salud avanzados y una mayor duración de la batería. Además, cuenta con un Botón de Acción personalizable para accesos rápidos y resistencia al agua y al polvo. ', 3890000.00, '/images/8a0b786d-25ce-42db-a269-8768b3856572.jpeg', 'SmartWatch', 8),
(9, 'Iphone 13 Pro - 256Gb', '.', 2500000.00, '/images/cfdeb12e-50f8-4d1d-8254-cb45c37eaed1.webp', 'Smartphone', 5);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `__efmigrationshistory`
--

CREATE TABLE `__efmigrationshistory` (
  `MigrationId` varchar(150) NOT NULL,
  `ProductVersion` varchar(32) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `__efmigrationshistory`
--

INSERT INTO `__efmigrationshistory` (`MigrationId`, `ProductVersion`) VALUES
('20251013152218_InitialCreate', '6.0.20'),
('20251013154239_SyncProductoModel', '9.0.0');

--
-- Índices para tablas volcadas
--

--
-- Indices de la tabla `productos`
--
ALTER TABLE `productos`
  ADD PRIMARY KEY (`Id`);

--
-- Indices de la tabla `__efmigrationshistory`
--
ALTER TABLE `__efmigrationshistory`
  ADD PRIMARY KEY (`MigrationId`);

--
-- AUTO_INCREMENT de las tablas volcadas
--

--
-- AUTO_INCREMENT de la tabla `productos`
--
ALTER TABLE `productos`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=10;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
