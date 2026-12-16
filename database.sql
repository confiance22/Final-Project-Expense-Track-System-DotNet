CREATE DATABASE IF NOT EXISTS expensetracksystem;
USE expensetracksystem;

CREATE TABLE IF NOT EXISTS users (
    user_id INT AUTO_INCREMENT PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    password_salt VARCHAR(100) NOT NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS categories (
    category_id INT AUTO_INCREMENT PRIMARY KEY,
    category_name VARCHAR(80) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS expenses (
    expense_id INT AUTO_INCREMENT PRIMARY KEY,
    category_id INT NOT NULL,
    title VARCHAR(120) NOT NULL,
    amount DECIMAL(12,2) NOT NULL,
    expense_date DATE NOT NULL,
    notes VARCHAR(255) NOT NULL DEFAULT '',
    FOREIGN KEY (category_id) REFERENCES categories(category_id)
);

INSERT IGNORE INTO categories (category_name) VALUES ('Food');
INSERT IGNORE INTO categories (category_name) VALUES ('Transport');
INSERT IGNORE INTO categories (category_name) VALUES ('Bills');
INSERT IGNORE INTO categories (category_name) VALUES ('Shopping');
INSERT IGNORE INTO categories (category_name) VALUES ('Other');
