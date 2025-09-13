-- Drop the database if it exists and then create a new one
-- DROP DATABASE IF EXISTS `financial_control`;
CREATE DATABASE financial_control;
USE financial_control;

-- Table to store income
CREATE TABLE income (
    id INT AUTO_INCREMENT PRIMARY KEY,
    type VARCHAR(50) NOT NULL, -- Salário, Empréstimo, Renda Extra
    description VARCHAR(255) NOT NULL,
    amount DECIMAL(10, 2) NOT NULL,
    date DATE NOT NULL
);

-- Table to store expenses (bills)
CREATE TABLE expenses (
    id INT AUTO_INCREMENT PRIMARY KEY,
    description VARCHAR(255) NOT NULL,
    amount DECIMAL(10, 2) NOT NULL,
    due_date DATE NOT NULL,
    is_paid BOOLEAN DEFAULT FALSE
);

-- Table to log email sending status
CREATE TABLE email_logs (
    id INT AUTO_INCREMENT PRIMARY KEY,
    recipient VARCHAR(255) NOT NULL,
    subject VARCHAR(255) NOT NULL,
    status VARCHAR(50) NOT NULL, -- Succeeded, Failed
    log_date DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);