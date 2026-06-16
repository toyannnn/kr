-- 01_create_database.sql
-- Создание базы данных и пользователя (выполнять отдельно от имени суперпользователя)

-- Создание базы данных
CREATE DATABASE PhotoCenterDb;

-- Создание пользователя
CREATE USER photo_user WITH PASSWORD '1234509876a';

-- Назначение прав
GRANT ALL PRIVILEGES ON DATABASE PhotoCenterDb TO photo_user;

-- Подключение к новой базе данных
\c PhotoCenterDb;

-- Назначение прав на схему
GRANT ALL ON SCHEMA public TO photo_user;