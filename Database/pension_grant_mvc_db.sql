CREATE DATABASE IF NOT EXISTS pension_grant_mvc_db;
USE pension_grant_mvc_db;

CREATE TABLE Users (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(64) NOT NULL
);

CREATE TABLE PayPoints (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    District VARCHAR(50) NOT NULL
);

CREATE TABLE Beneficiaries (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    NationalId VARCHAR(20) NOT NULL UNIQUE,
    Phone VARCHAR(20) NULL,
    District VARCHAR(50) NOT NULL,
    Village VARCHAR(50) NOT NULL,
    GrantType VARCHAR(50) NOT NULL,
    MonthlyAmount DECIMAL(10,2) NOT NULL,
    Status VARCHAR(10) NOT NULL DEFAULT 'Active',
    PayPointId INT NOT NULL,
    FOREIGN KEY (PayPointId) REFERENCES PayPoints(Id)
);

CREATE TABLE Payments (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    BeneficiaryId INT NOT NULL,
    PaymentMonth VARCHAR(7) NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    Status VARCHAR(10) NOT NULL DEFAULT 'Pending',
    PaidDate DATETIME NULL,
    DelayReason VARCHAR(255) NULL,
    UNIQUE (BeneficiaryId, PaymentMonth),
    FOREIGN KEY (BeneficiaryId) REFERENCES Beneficiaries(Id)
);

INSERT INTO Users (Username, PasswordHash) VALUES ('admin', SHA2('admin123', 256));

INSERT INTO PayPoints (Name, District) VALUES
('Butha-Buthe Post Office', 'Butha-Buthe'),
('Leribe Post Office', 'Leribe'),
('Maseru Post Office', 'Maseru'),
('Chief Mokhele Office', 'Butha-Buthe');

INSERT INTO Beneficiaries (FullName, NationalId, Phone, District, Village, GrantType, MonthlyAmount, Status, PayPointId) VALUES
('Mpho Mokoena', '010150123456', '+26658123456', 'Butha-Buthe', 'Ha Sechele', 'Old Age Pension', 950.00, 'Active', 1),
('Lineo Ramakatane', '020245678901', '+26662345678', 'Butha-Buthe', 'Likileng', 'Old Age Pension', 950.00, 'Active', 4),
('Thabo Letsie', '030312345678', NULL, 'Leribe', 'Hlotse', 'Disability Grant', 800.00, 'Active', 2),
('Palesa Nthunya', '040498765432', '+26657654321', 'Maseru', 'Ha Thetsane', 'Child Grant', 360.00, 'Active', 3),
('Teboho Mofolo', '050511223344', '+26659998877', 'Leribe', 'Peka', 'Old Age Pension', 950.00, 'Inactive', 2);
