-- Araç Servis Otomasyonu Veritabanı Şeması ve Başlangıç Verileri

CREATE DATABASE IF NOT EXISTS `arac_servis_db` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE `arac_servis_db`;

-- 1. Tablo: Müşteriler
CREATE TABLE IF NOT EXISTS `musteriler` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `Ad` VARCHAR(50) NOT NULL,
    `Soyad` VARCHAR(50) NOT NULL,
    `Telefon` VARCHAR(20) NOT NULL,
    `Email` VARCHAR(100) NULL,
    `Adres` TEXT NULL,
    `KayitTarihi` DATETIME DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 2. Tablo: Araçlar
CREATE TABLE IF NOT EXISTS `araclar` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `MusteriId` INT NOT NULL,
    `Plaka` VARCHAR(20) NOT NULL UNIQUE,
    `Marka` VARCHAR(50) NOT NULL,
    `Model` VARCHAR(50) NOT NULL,
    `Yil` INT NOT NULL,
    `YakitTuru` VARCHAR(30) NOT NULL,
    `Kilometre` INT NOT NULL DEFAULT 0,
    `SasiNo` VARCHAR(50) NULL,
    `KayitTarihi` DATETIME DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT `fk_arac_musteri` FOREIGN KEY (`MusteriId`) REFERENCES `musteriler` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 3. Tablo: Servis Kayıtları
CREATE TABLE IF NOT EXISTS `servis_kayitlari` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `AracId` INT NOT NULL,
    `GirisTarihi` DATETIME NOT NULL,
    `CikisTarihi` DATETIME NULL,
    `Durum` VARCHAR(30) NOT NULL DEFAULT 'Kabul Edildi',
    `Sikayet` TEXT NOT NULL,
    `YapilanIslemler` TEXT NULL,
    `IscilikUcreti` DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    `MalzemeUcreti` DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    `ToplamTutar` DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    CONSTRAINT `fk_servis_arac` FOREIGN KEY (`AracId`) REFERENCES `araclar` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Örnek Başlangıç Verileri
INSERT INTO `musteriler` (`Id`, `Ad`, `Soyad`, `Telefon`, `Email`, `Adres`) VALUES
(1, 'Ahmet', 'Yılmaz', '05321112233', 'ahmet.yilmaz@email.com', 'Kadıköy, İstanbul'),
(2, 'Mehmet', 'Kaya', '05432223344', 'mehmet.kaya@email.com', 'Çankaya, Ankara'),
(3, 'Ayşe', 'Demir', '05553334455', 'ayse.demir@email.com', 'Bornova, İzmir')
ON DUPLICATE KEY UPDATE `Id`=`Id`;

INSERT INTO `araclar` (`Id`, `MusteriId`, `Plaka`, `Marka`, `Model`, `Yil`, `YakitTuru`, `Kilometre`, `SasiNo`) VALUES
(1, 1, '34 ABC 123', 'Toyota', 'Corolla', 2020, 'Benzin', 45000, 'NMTBZ32E90R123456'),
(2, 1, '34 XYZ 789', 'Volkswagen', 'Golf', 2018, 'Dizel', 85000, 'WVWZZZAUZJP098765'),
(3, 2, '06 ANK 06', 'Ford', 'Focus', 2021, 'Benzin', 32000, 'WF0AXXGCPAP112233'),
(4, 3, '35 IZM 35', 'Renault', 'Clio', 2019, 'LPG', 67000, 'VF1RJA00561234567')
ON DUPLICATE KEY UPDATE `Id`=`Id`;

INSERT INTO `servis_kayitlari` (`Id`, `AracId`, `GirisTarihi`, `CikisTarihi`, `Durum`, `Sikayet`, `YapilanIslemler`, `IscilikUcreti`, `MalzemeUcreti`, `ToplamTutar`) VALUES
(1, 1, '2026-11-20 09:30:00', '2026-11-20 16:45:00', 'Tamamlandi', '10.000 km periyodik bakım', 'Motor yağı, yağ filtresi, hava filtresi ve polen filtresi değiştirildi.', 1500.00, 2800.00, 4300.00),
(2, 2, '2026-11-22 10:15:00', NULL, 'Islemde', 'Frenlerden ses geliyor, balata kontrolü', 'Ön ve arka fren balataları söküldü, disk tornaya gönderildi.', 2000.00, 3500.00, 5500.00),
(3, 3, '2026-11-23 14:00:00', NULL, 'Kabul Edildi', 'Klima soğutmuyor, gaz kaçağı şüphesi', 'Klima gazı basıncı kontrol edildi, kaçak testi yapılacak.', 800.00, 1200.00, 2000.00)
ON DUPLICATE KEY UPDATE `Id`=`Id`;
