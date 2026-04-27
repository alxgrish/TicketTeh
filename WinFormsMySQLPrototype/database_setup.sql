-- SQL скрипт для создания базы данных и таблицы
-- Выполните этот скрипт в вашей MySQL базе данных

-- Создаем базу данных (если не существует)
CREATE DATABASE IF NOT EXISTS testdb;

-- Используем базу данных
USE testdb;

-- Создаем таблицу users
CREATE TABLE IF NOT EXISTS users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    created_at DATETIME NOT NULL
);

-- Пример добавления тестовых данных (опционально)
INSERT INTO users (name, created_at) VALUES 
    ('Иван Иванов', NOW()),
    ('Петр Петров', NOW()),
    ('Анна Сидорова', NOW());
