CREATE DATABASE IF NOT EXISTS vacancy_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE vacancy_db;

SET NAMES utf8mb4;
SET CHARACTER SET utf8mb4;

CREATE TABLE IF NOT EXISTS Vacancies (
    Id BIGINT AUTO_INCREMENT PRIMARY KEY,
    Position VARCHAR(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
    CompanyName VARCHAR(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
    Salary DECIMAL(10,2),
    Requirements TEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
    EmployerId BIGINT NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Тестовые данные
INSERT INTO Vacancies (Position, CompanyName, Salary, Requirements, EmployerId) VALUES
('Программист C#', 'ООО Ромашка', 80000.00, 'Опыт 2 года, знание ASP.NET', 1),
('Менеджер по продажам', 'ООО Ромашка', 50000.00, 'Опыт в продажах', 1),
('Системный администратор', 'АО Техносервис', 70000.00, 'Linux, Windows Server', 2);

