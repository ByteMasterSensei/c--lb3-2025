CREATE DATABASE IF NOT EXISTS employer_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE employer_db;

SET NAMES utf8mb4;
SET CHARACTER SET utf8mb4;

CREATE TABLE IF NOT EXISTS Employers (
    Id BIGINT AUTO_INCREMENT PRIMARY KEY,
    CompanyName VARCHAR(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
    ContactPerson VARCHAR(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
    Phone VARCHAR(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
    Email VARCHAR(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Тестовые данные
INSERT INTO Employers (CompanyName, ContactPerson, Phone, Email) VALUES
('ООО Ромашка', 'Иванов И.И.', '+79001234567', 'ivanov@romashka.ru'),
('АО Техносервис', 'Петрова А.С.', '+79007654321', 'petrova@tehno.ru');

