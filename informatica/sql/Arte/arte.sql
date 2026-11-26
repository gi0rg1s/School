-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Creato il: Nov 22, 2026 alle 19:34
-- Versione del server: 10.11.16-MariaDB
-- Versione PHP: 8.3.36

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `arte`
--
CREATE DATABASE IF NOT EXISTS `arte` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `arte`;

-- --------------------------------------------------------

--
-- Struttura della tabella `artisti`
--

CREATE TABLE `artisti` (
  `CodiceArtista` char(4) NOT NULL,
  `Nome` varchar(100) DEFAULT NULL,
  `Alias` varchar(100) DEFAULT NULL,
  `AnnoNascita` int(11) DEFAULT NULL,
  `AnnoMorte` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dump dei dati per la tabella `artisti`
--

INSERT INTO `artisti` (`CodiceArtista`, `Nome`, `Alias`, `AnnoNascita`, `AnnoMorte`) VALUES
('A100', 'Alessandro di Mariano Filipepi', 'Botticelli', 1445, 1510),
('A110', 'Leonardo da Vinci', 'Leonardo', 1452, 1519),
('A120', 'Vincent Van Gogh', 'Van Gogh', 1853, 1890),
('A130', 'Giorgio da Castelfranco', 'Giorgione', 1478, 1510),
('A140', 'Jan Vermeer', 'Vermeer', 1632, 1675),
('A150', 'Edvard Munch', 'Munch', 1863, 1944),
('A160', 'Antonio Allegri', 'Correggio', 1489, 1534),
('A170', 'Tiziano Vecellio', 'Vecellio', 1490, 1576),
('A180', 'Andrea Mantegna', 'Mantegna', 1431, 1506),
('A190', 'Raffaello Sanzio', 'Raffaello', 1483, 1520),
('A200', 'Francesco Hayez', 'Hayez', 1791, 1882),
('A210', 'Diego Rodriguez de Silva', 'Velasquez', 1599, 1660),
('A220', 'Pieter Bruegel', 'Bruegel', 1525, 1569),
('A230', 'Francisco Goya Y Lucientes', 'Goya', 1746, 1828),
('A240', 'Pierre August Renoir', 'Renoir', 1841, 1919),
('A250', 'Paul Gauguin', 'Gauguin', 1848, 1903),
('A260', 'John Constable', 'Constable', 1776, 1837),
('A270', 'Joseph Mallord William Turner', 'Turner', 1775, 1851),
('A280', 'Elisabeth Louise Vigee-Le-Brun', 'Elisabeth Le-Brun', 1755, 1842),
('A290', 'Francesco Casorati', 'Casorati', 1934, 2013),
('A300', 'Carlo Carra', 'Carra', 1881, 1966),
('A310', 'Pablo Picasso', 'Picasso', 1881, 1973),
('A320', 'Giuseppe Pellizza da Volpedo', 'Giuseppe Pellizza', 1868, 1907),
('A330', 'Andy Warhol', 'Warhol', 1928, 1987),
('A340', 'Lucio Fontana', 'Lucio Fontana', 1899, 1968);

-- --------------------------------------------------------

--
-- Struttura della tabella `musei`
--

CREATE TABLE `musei` (
  `CodiceMuseo` char(3) NOT NULL,
  `Nome` varchar(100) DEFAULT NULL,
  `Citta` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dump dei dati per la tabella `musei`
--

INSERT INTO `musei` (`CodiceMuseo`, `Nome`, `Citta`) VALUES
('M01', 'Louvre', 'Parigi'),
('M02', 'British Museum', 'Londra'),
('M03', 'Museo Van Gogh', 'Amsterdam'),
('M04', 'Accademia', 'Venezia'),
('M05', 'Uffizi', 'Firenze'),
('M06', 'Museo de L Aja', 'Aja'),
('M07', 'Munch-Museum', 'Oslo'),
('M08', 'Museum of Modern Art', 'New York'),
('M09', 'National Gallery', 'Londra'),
('M10', 'Czartoryski Museum', 'Cracovia'),
('M11', 'Pinacoteca Palatina', 'Parma'),
('M12', 'Pinacoteca di Brera', 'Milano'),
('M13', 'Pinacoteca Estense', 'Modena'),
('M14', 'Galleria Doria Pamphilj', 'Roma'),
('M15', 'Museo del Prado', 'Madrid'),
('M16', 'Museum of Art', 'Portland'),
('M17', 'Museum d Orsay', 'Parigi'),
('M18', 'Rijksmuseum', 'Amsterdam'),
('M19', 'Museo Regina Sofia', 'Madrid'),
('M20', 'Museo Nazionale della Cina', 'Pechino'),
('M99', 'Collezione Privata', NULL);

-- --------------------------------------------------------

--
-- Struttura della tabella `quadri`
--

CREATE TABLE `quadri` (
  `TitoloQuadro` varchar(100) NOT NULL,
  `CodiceArtista` char(4) DEFAULT NULL,
  `AnnoEsecuzione` int(11) DEFAULT NULL,
  `Tecnica` varchar(100) DEFAULT NULL,
  `Altezza` int(11) DEFAULT NULL,
  `Larghezza` int(11) DEFAULT NULL,
  `CodiceMuseo` char(3) DEFAULT NULL,
  `Note` varchar(100) DEFAULT NULL,
  `Url` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dump dei dati per la tabella `quadri`
--

INSERT INTO `quadri` (`TitoloQuadro`, `CodiceArtista`, `AnnoEsecuzione`, `Tecnica`, `Altezza`, `Larghezza`, `CodiceMuseo`, `Note`, `Url`) VALUES
('Allegoria della Primavera', 'A100', 1478, 'Olio su tela', 314, 203, 'M05', 'Bello', 'https://upload.wikimedia.org/wikipedia/commons/thumb/3/3c/Botticelli-primavera.jpg/1280px-Botticelli-primavera.jpg'),
('Autoritratto', 'A280', 1700, 'Olio su tela', 22, 68, 'M05', 'Bello', 'https://upload.wikimedia.org/wikipedia/commons/c/c5/Self-portrait_in_a_Straw_Hat_by_Elisabeth-Louise_Vig%C3%A9e-Lebrun_-_1782.jpg'),
('Barche a vela ad Argenteuil', 'A240', 1873, 'Olio su tavola', 50, 65, 'M16', 'Dipinto insieme a Manet', 'https://upload.wikimedia.org/wikipedia/commons/e/e8/Gustave_Caillebotte_-_Sailing_Boats_at_Argenteuil_-_Google_Art_Project.jpg'),
('Calais', 'A260', 1803, 'Olio su tela', 172, 240, 'M09', 'Bello', 'https://upload.wikimedia.org/wikipedia/commons/thumb/e/e2/Joseph_Mallord_William_Turner_024.jpg/1200px-Joseph_Mallord_William_Turner_024.jpg'),
('Campo di grano con corvi', 'A120', 1890, 'Olio su tela', 51, 100, 'M03', 'Tra i piu belli al mondo', 'https://upload.wikimedia.org/wikipedia/commons/b/ba/Vincent_van_Gogh_-_Wheatfield_with_crows_-_Google_Art_Project.jpg'),
('Concetto spaziale', 'A340', 1957, 'Spennellate', 100, 80, 'M99', 'Bello', 'https://artslife.com/wp-content/uploads/2018/12/Lucio-Fontana-Concetto-spaziale.-Attese.jpg'),
('Fiumana', 'A320', 1868, 'Olio su tela', 255, 438, 'M12', 'Tra i piu belli', 'https://upload.wikimedia.org/wikipedia/commons/thumb/f/f3/La_fiumana_%28Volpedo%29.jpg/800px-La_fiumana_%28Volpedo%29.jpg'),
('Guernica', 'A310', 1937, 'Olio su tela', 350, 800, 'M19', 'Bello', 'https://upload.wikimedia.org/wikipedia/commons/6/6f/Mural_del_Gernika.jpg'),
('Il bacio', 'A200', 1849, 'Olio su tavola', 51, 100, 'M12', 'Stupendo', 'https://upload.wikimedia.org/wikipedia/commons/thumb/c/c6/El_Beso_%28Pinacoteca_de_Brera%2C_Mil%C3%A1n%2C_1859%29.jpg/800px-El_Beso_%28Pinacoteca_de_Brera%2C_Mil%C3%A1n%2C_1859%29.jpg'),
('Il Grido', 'A150', 1893, 'Olio su tela', 84, 66, 'M07', 'Bellissimo', 'https://upload.wikimedia.org/wikipedia/commons/thumb/c/c5/Edvard_Munch%2C_1893%2C_The_Scream%2C_oil%2C_tempera_and_pastel_on_cardboard%2C_91_x_73_cm%2C_National_Gallery_of_Norway.jpg/260px-Edvard_Munch%2C_1893%2C_The_Scream%2C_oil%2C_tempera_and_pastel_on_cardboard%2C_91_x_73_cm%2C_National_Gallery_of_Norway.jpg'),
('IL Paradiso Terrestre', 'A220', 1612, 'Olio su tavola', 130, 60, 'M14', 'Bello', 'https://upload.wikimedia.org/wikipedia/commons/thumb/a/a1/Jan_Brueghel_%28I%29_-_Earth_%28The_Earthly_Paradise%29_-_WGA3552.jpg/1024px-Jan_Brueghel_%28I%29_-_Earth_%28The_Earthly_Paradise%29_-_WGA3552.jpg'),
('La cattedrale di Salisbury', 'A260', 1831, 'Olio su tela', 152, 190, 'M09', 'Bello', 'https://upload.wikimedia.org/wikipedia/commons/thumb/f/f5/John_Constable_017.jpg/1280px-John_Constable_017.jpg'),
('La Flora', 'A170', 1477, 'Olio su tela', 32, 50, 'M05', 'Molto bello', 'https://upload.wikimedia.org/wikipedia/commons/thumb/2/24/Flora%2C_por_Tiziano.jpg/800px-Flora%2C_por_Tiziano.jpg'),
('La Gioconda', 'A110', 1503, 'Olio su tela', 77, 53, 'M01', 'Stupendo', 'https://upload.wikimedia.org/wikipedia/commons/thumb/e/ec/Mona_Lisa%2C_by_Leonardo_da_Vinci%2C_from_C2RMF_retouched.jpg/800px-Mona_Lisa%2C_by_Leonardo_da_Vinci%2C_from_C2RMF_retouched.jpg'),
('La lettera', 'A140', 1657, 'Olio su tavola', 52, 63, 'M06', 'Bello', 'https://upload.wikimedia.org/wikipedia/commons/thumb/7/7d/A_Lady_Writing_by_Johannes_Vermeer%2C_1665-6.png/800px-A_Lady_Writing_by_Johannes_Vermeer%2C_1665-6.png'),
('La massaia', 'A140', 1658, 'Olio su tela', 54, 65, 'M06', 'Bello', 'https://upload.wikimedia.org/wikipedia/commons/thumb/2/20/Johannes_Vermeer_-_Het_melkmeisje_-_Google_Art_Project.jpg/1200px-Johannes_Vermeer_-_Het_melkmeisje_-_Google_Art_Project.jpg'),
('La merlettaia', 'A140', 1656, 'Pennellate sciolte', 51, 68, 'M06', 'Bello', 'https://upload.wikimedia.org/wikipedia/commons/thumb/0/03/Johannes_Vermeer_-_The_lacemaker_%28c.1669-1671%29.jpg/800px-Johannes_Vermeer_-_The_lacemaker_%28c.1669-1671%29.jpg'),
('La padrona di casa', 'A140', 1672, 'Pennellate sicure', 52, 72, 'M06', 'Bellissimo', 'https://upload.wikimedia.org/wikipedia/commons/thumb/6/61/Vermeer_Lady_Maidservant_Holding_Letter.jpg/800px-Vermeer_Lady_Maidservant_Holding_Letter.jpg'),
('La Tempesta', 'A130', 1477, 'Olio su tela', 51, 100, 'M04', 'Fantastico', 'https://upload.wikimedia.org/wikipedia/commons/f/fa/Giorgione%2C_The_tempest.jpg'),
('La Vergine delle rocce', 'A110', 1483, 'Spennellate', 75, 98, 'M01', 'Bellissimo', 'https://upload.wikimedia.org/wikipedia/commons/thumb/e/e4/Leonardo_Da_Vinci_-_Vergine_delle_Rocce_%28Louvre%29.jpg/800px-Leonardo_Da_Vinci_-_Vergine_delle_Rocce_%28Louvre%29.jpg'),
('Le fucilazioni del tre maggio', 'A230', 1814, 'Olio su tavola', 120, 120, 'M15', 'Tra i piu belli', 'https://upload.wikimedia.org/wikipedia/commons/thumb/4/48/El_Tres_de_Mayo%2C_by_Francisco_de_Goya%2C_from_Prado_in_Google_Earth.jpg/1280px-El_Tres_de_Mayo%2C_by_Francisco_de_Goya%2C_from_Prado_in_Google_Earth.jpg'),
('Marylin dorata', 'A330', 1955, 'Olio su tela', 32, 32, 'M08', 'Stupendo', 'https://www.deodato.com/media/catalog/product/cache/dbfce58298688faafef1a32dc7a13560/4/0/40_2.jpg'),
('Nascita di Venere', 'A100', 1485, 'Olio su tela', 279, 175, 'M05', 'Bello', 'https://upload.wikimedia.org/wikipedia/commons/thumb/6/61/El_nacimiento_de_Venus%2C_por_Sandro_Botticelli.jpg/1280px-El_nacimiento_de_Venus%2C_por_Sandro_Botticelli.jpg'),
('Natura morta con mandolino', 'A250', 1885, 'Olio su tavola', 61, 51, 'M17', 'Bello', 'https://www.meisterdrucke.it/kunstwerke/1260px/Paul_Gauguin_-_Still_Life_with_Mandolin_1885_-_%28MeisterDrucke-796666%29.jpg'),
('Notte stellata', 'A120', 1889, 'Olio su tela', 72, 92, 'M08', 'Stupendo', 'https://upload.wikimedia.org/wikipedia/commons/thumb/e/ea/Van_Gogh_-_Starry_Night_-_Google_Art_Project.jpg/1024px-Van_Gogh_-_Starry_Night_-_Google_Art_Project.jpg'),
('Paesaggio con la neve', 'A300', 1939, 'Olio su tavola', 62, 75, 'M99', 'Bello', 'https://fototeca.fondazioneragghianti.it/foto/recupero%20pregresso/00013055.jpg'),
('Pioggia fumo e nebbia', 'A260', 1844, 'Olio su tela', 91, 122, 'M09', 'Bello', 'https://upload.wikimedia.org/wikipedia/commons/thumb/9/96/Turner_-_Rain%2C_Steam_and_Speed_-_National_Gallery_file.jpg/1024px-Turner_-_Rain%2C_Steam_and_Speed_-_National_Gallery_file.jpg'),
('Polittico di San Luca', 'A180', 1430, 'Olio su tela', 72, 92, 'M12', 'Tra i piu belli', 'https://upload.wikimedia.org/wikipedia/commons/thumb/5/5d/St._Lucas_altarpiece.jpg/1024px-St._Lucas_altarpiece.jpg'),
('Ragazza con orecchino di perla', 'A140', 1655, 'Olio su tela', 45, 39, 'M06', 'Bello', 'https://upload.wikimedia.org/wikipedia/commons/thumb/0/0f/1665_Girl_with_a_Pearl_Earring.jpg/800px-1665_Girl_with_a_Pearl_Earring.jpg'),
('Ritratto del Duca', 'A210', 1620, 'Olio su tavola', 71, 50, 'M13', 'Bello', 'https://upload.wikimedia.org/wikipedia/commons/thumb/d/d6/Vel%C3%A1zquez_-_Conde_Duque_de_Olivares_%28Museo_del_Prado%2C_1634-35%29.jpg/800px-Vel%C3%A1zquez_-_Conde_Duque_de_Olivares_%28Museo_del_Prado%2C_1634-35%29.jpg'),
('Ritratto di Cecilia Gallerani', 'A110', 1488, 'Olio su tavola', 55, 40, 'M10', 'Dama con l ermellino', 'https://upload.wikimedia.org/wikipedia/commons/thumb/e/ed/Dama_z_gronostajem.jpg/800px-Dama_z_gronostajem.jpg'),
('Sposalizio della Vergine', 'A190', 1483, 'Olio su tavola', 170, 118, 'M12', 'Bello', 'https://upload.wikimedia.org/wikipedia/commons/thumb/0/06/Raffaello_-_Spozalizio_-_Web_Gallery_of_Art.jpg/800px-Raffaello_-_Spozalizio_-_Web_Gallery_of_Art.jpg'),
('Uova su un tavolo', 'A290', 1490, 'Olio su tela', 20, 30, 'M05', 'Bello', 'https://www.magnanirocca.it/wp-content/uploads/2023/04/Felice-Casorati-Le-uova-sul-cassettone-1920-tempera-grassa-su-tavola.jpg'),
('Venere allo specchio', 'A210', 1622, 'Olio su tavola', 90, 120, 'M09', 'Bello', 'https://upload.wikimedia.org/wikipedia/commons/thumb/6/64/Titian_-_Venus_with_a_Mirror_-_Google_Art_Project.jpg/800px-Titian_-_Venus_with_a_Mirror_-_Google_Art_Project.jpg'),
('Venere di San Girolamo', 'A160', 1527, 'Pennellate sicure', 279, 175, 'M11', 'Bello', 'https://upload.wikimedia.org/wikipedia/commons/thumb/0/02/Parmigianino_-_The_Madonna_and_Child_with_Saints_%28Detail%2C_Sleeping_St_Jerome%29.jpg/800px-Parmigianino_-_The_Madonna_and_Child_with_Saints_%28Detail%2C_Sleeping_St_Jerome%29.jpg');

--
-- Indici per le tabelle scaricate
--

--
-- Indici per le tabelle `artisti`
--
ALTER TABLE `artisti`
  ADD PRIMARY KEY (`CodiceArtista`);

--
-- Indici per le tabelle `musei`
--
ALTER TABLE `musei`
  ADD PRIMARY KEY (`CodiceMuseo`);

--
-- Indici per le tabelle `quadri`
--
ALTER TABLE `quadri`
  ADD PRIMARY KEY (`TitoloQuadro`),
  ADD KEY `CodiceArtista` (`CodiceArtista`),
  ADD KEY `CodiceMuseo` (`CodiceMuseo`);

--
-- Limiti per le tabelle scaricate
--

--
-- Limiti per la tabella `quadri`
--
ALTER TABLE `quadri`
  ADD CONSTRAINT `quadri_ibfk_1` FOREIGN KEY (`CodiceArtista`) REFERENCES `artisti` (`CodiceArtista`),
  ADD CONSTRAINT `quadri_ibfk_2` FOREIGN KEY (`CodiceMuseo`) REFERENCES `musei` (`CodiceMuseo`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
