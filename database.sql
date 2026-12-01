-- ExpenseTrackSystem database
-- Run this in phpMyAdmin (XAMPP) or MySQL CLI

CREATE DATABASE IF NOT EXISTS expensetrack
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_general_ci;

USE expensetrack;

DROP TABLE IF EXISTS expenses;
DROP TABLE IF EXISTS categories;

CREATE TABLE categories (
    category_id   INT AUTO_INCREMENT PRIMARY KEY,
    category_name VARCHAR(80) NOT NULL UNIQUE
);

CREATE TABLE expenses (
    expense_id   INT AUTO_INCREMENT PRIMARY KEY,
    category_id  INT           NOT NULL,
    title        VARCHAR(120)  NOT NULL,
    amount       DECIMAL(12,2) NOT NULL,
    expense_date DATE          NOT NULL,
    notes        VARCHAR(255)  NOT NULL DEFAULT '',
    CONSTRAINT fk_expense_category FOREIGN KEY (category_id)
        REFERENCES categories (category_id) ON DELETE RESTRICT
);

INSERT INTO categories (category_name) VALUES
('Food'),
('Transport'),
('Bills'),
('Shopping'),
('Other');
