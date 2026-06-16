-- =====================================================
-- ЗАПОЛНЕНИЕ БАЗЫ ДАННЫХ НАЧАЛЬНЫМИ ДАННЫМИ
-- =====================================================

-- 1. Города
INSERT INTO "City" ("Id", "Name") VALUES
(1, 'Москва'),
(2, 'Санкт-Петербург');

-- 2. Улицы
INSERT INTO "Street" ("Id", "Name") VALUES
(1, 'ул. Ленина'),
(2, 'ТЦ Европа, 2 этаж'),
(3, 'ул. Победы');

-- 3. Здания
INSERT INTO "Building" ("Id", "Name") VALUES
(1, '12'),
(2, 'ТЦ Европа'),
(3, '55');

-- 4. Связи город-улица
INSERT INTO "CityStreet" ("CityId", "StreetId") VALUES
(1, 1), (1, 2), (1, 3);

-- 5. Адреса
INSERT INTO "Address" ("CityId", "StreetId", "BuildingId") VALUES
(1, 1, 1), (1, 2, 2), (1, 3, 3);

-- 6. Филиалы
INSERT INTO "Branch" ("Id", "Name", "CityId", "StreetId", "BuildingId", "OpenDate", "Phone", "Email", "WorkingHours", "Status") VALUES
(1, 'Фотоцентр Центральный', 1, 1, 1, '2020-01-15', '+7 (495) 123-45-67', 'central@photocenter.ru', '09:00 - 21:00', 'Активна');

-- 7. Магазины
INSERT INTO "Store" ("Id", "Name", "BranchId", "CityId", "StreetId", "BuildingId", "OpenDate", "Phone", "Email", "WorkingHours", "Status") VALUES
(1, 'ФотоМаркет Север', 1, 1, 3, 3, '2019-07-20', '+7 (495) 987-65-43', 'north@photocenter.ru', '09:00 - 20:00', 'Архив');

-- 8. Киоски
INSERT INTO "Kiosk" ("Id", "Name", "ParentBranchId", "CityId", "StreetId", "BuildingId", "OpenDate", "Phone", "Email", "WorkingHours", "Status") VALUES
(1, 'ФотоКиоск ТЦ Европа', 1, 1, 2, 2, '2021-03-10', '+7 (495) 765-43-21', 'europa@photocenter.ru', '10:00 - 22:00', 'Активна');

-- 9. Роли сотрудников
INSERT INTO "EmployeeRole" ("Id", "Name", "Description") VALUES
(1, 'Администратор', 'Полный доступ ко всем функциям системы'),
(2, 'Управляющий', 'Управление точкой и сотрудниками'),
(3, 'Сотрудник точки', 'Работа с заказами и клиентами');

-- 10. Сотрудники
INSERT INTO "Employee" ("Id", "LastName", "FirstName", "MiddleName", "Login", "PasswordHash", "Phone", "Email", "RoleId", "HireDate", "Status", "BranchId") VALUES
(1, 'Иванов', 'Иван', 'Иванович', 'ivanov', 'YWRtaW4xMjM=', '+7 (999) 111-22-33', 'ivanov@photocenter.ru', 1, '2024-01-15', 'Активен', 1),
(2, 'Петров', 'Алексей', 'Сергеевич', 'petrov', 'ZW1wbG95ZWUxMjM=', '+7 (999) 222-33-44', 'petrov@photocenter.ru', 3, '2024-03-20', 'Активен', 1),
(3, 'Сидорова', 'Анна', 'Владимировна', 'sidorova', 'YWRtaW4xMjM=', '+7 (999) 333-44-55', 'sidorova@photocenter.ru', 2, '2023-11-10', 'Заблокирован', 1);

-- 11. Роли клиентов
INSERT INTO "ClientRole" ("Id", "Name", "Description", "DefaultDiscount") VALUES
(1, 'Любитель', 'Обычный клиент', 0),
(2, 'Профессионал', 'Профессиональный фотограф', 10);

-- 12. Клиенты
INSERT INTO "Client" ("Id", "LastName", "FirstName", "MiddleName", "Phone", "Email", "RoleId", "RegistrationDate", "DiscountCard", "PersonalDiscount") VALUES
(1, 'Петров', 'Иван', 'Сергеевич', '+7 (999) 123-45-67', 'ivan@mail.ru', 2, '2025-01-15', FALSE, 5),
(2, 'Сидорова', 'Мария', 'Алексеевна', '+7 (999) 234-56-78', 'maria@mail.ru', 1, '2025-02-20', FALSE, 0);

-- 13. Пользователи системы (отдельная таблица для авторизации)
-- Пароли: admin123 / employee123 / ivan123 / maria123
-- Хэши (Base64 от UTF8): YWRtaW4xMjM= / ZW1wbG95ZWUxMjM= / aXZhbjEyMw== / bWFyaWExMjM=
INSERT INTO "SystemUser" ("Id", "Login", "PasswordHash", "Role", "FullName", "Phone", "Email", "EmployeeId", "ClientId", "IsActive") VALUES
(1, 'admin', 'YWRtaW4xMjM=', 'admin', 'Главный администратор', '+7 (999) 111-22-33', 'admin@photocenter.ru', 1, NULL, TRUE),
(2, 'employee', 'ZW1wbG95ZWUxMjM=', 'employee', 'Сотрудник фотоцентра', '+7 (999) 222-33-44', 'employee@photocenter.ru', 2, NULL, TRUE),
(3, 'ivan', 'aXZhbjEyMw==', 'client', 'Иван Петров', '+7 (999) 123-45-67', 'ivan@mail.ru', NULL, 1, TRUE),
(4, 'maria', 'bWFyaWExMjM=', 'client', 'Мария Сидорова', '+7 (999) 234-56-78', 'maria@mail.ru', NULL, 2, TRUE);

-- 14. Типы товаров
INSERT INTO "ProductType" ("Id", "Name", "Description") VALUES
(1, 'Фотопленки', 'Пленки для фотоаппаратов'),
(2, 'Фотоаппараты', 'Цифровые и пленочные фотоаппараты'),
(3, 'Альбомы', 'Фотоальбомы'),
(4, 'Фотобумага', 'Бумага для печати фотографий'),
(5, 'Прокат', 'Прокат оборудования'),
(6, 'Аксессуары', 'Дополнительные аксессуары');

-- 15. Товары
INSERT INTO "Product" ("Id", "Name", "Description", "Price", "TypeId") VALUES
(1, 'Фотопленка Kodak Gold', 'Профессиональная цветная негативная пленка', 1200, 1),
(2, 'Фотоаппарат Canon EOS', 'Зеркальный фотоаппарат с объективом 18-55mm', 95000, 2),
(3, 'Фотоальбом Premium', 'Кожаный фотоальбом на 100 фотографий', 1800, 3),
(4, 'Фотобумага A4', 'Глянцевая фотобумага, 20 листов', 900, 4),
(5, 'Прокат фотоаппарата', 'Аренда фотоаппарата на 24 часа', 3500, 5),
(6, 'Объектив Canon RF', 'Широкоугольный объектив', 45000, 6),
(7, 'Штатив Manfrotto', 'Профессиональный штатив', 12000, 6);

-- 16. Виды услуг
INSERT INTO "ServiceCategory" ("Id", "Name", "Description") VALUES
(1, 'Фотопечать', 'Услуги по печати фотографий'),
(2, 'Документы', 'Фото на документы'),
(3, 'Обработка', 'Обработка и реставрация'),
(4, 'Фотосессии', 'Проведение фотосессий');

-- 17. Типы услуг
INSERT INTO "ServiceType" ("Id", "Name", "Description") VALUES
(1, 'Стандартный', 'Стандартное качество'),
(2, 'Премиум', 'Повышенное качество');

-- 18. Услуги
INSERT INTO "Service" ("Id", "Name", "Description", "Price", "CategoryId", "TypeId") VALUES
(1, 'Проявка пленки', 'Проявка фотопленок любых форматов', 500, 1, 1),
(2, 'Печать фотографий', 'Печать фотографий на профессиональной бумаге (за 1 шт.)', 15, 1, 1),
(3, 'Проявка + печать', 'Полный цикл проявки и печати фотографий', 1200, 1, 2),
(4, 'Фото на документы', 'Фотографии на паспорт, визу и документы', 450, 2, 1),
(5, 'Реставрация фотографий', 'Восстановление старых и поврежденных фотографий', 2500, 3, 2),
(6, 'Художественное фото', 'Профессиональная художественная съемка', 7000, 4, 2),
(7, 'Услуги фотографа', 'Работа профессионального фотографа (1 час)', 5000, 4, 2);

-- 19. Заказы
INSERT INTO "Order" ("Id", "OrderNumber", "OrderDate", "Status", "TotalAmount", "IsUrgent", "ClientId", "EmployeeId", "BranchId") VALUES
(1, 'ЗАК-001', '2026-05-20 10:30:00', 'В работе', 1950, FALSE, 1, 2, 1),
(2, 'ЗАК-002', '2026-05-21 15:45:00', 'Готов к выдаче', 1200, TRUE, 2, 2, 1);

-- 20. Услуги заказов
INSERT INTO "OrderService" ("OrderId", "ServiceId", "Quantity", "PriceAtOrder", "Subtotal") VALUES
(1, 2, 10, 15, 150);

-- 21. Товары заказов
INSERT INTO "OrderProduct" ("OrderId", "ProductId", "Quantity", "PriceAtOrder", "Subtotal") VALUES
(1, 4, 2, 900, 1800),
(2, 1, 1, 1200, 1200);

-- 22. Связи магазинов и сотрудников
INSERT INTO "StoreEmployee" ("StoreId", "EmployeeId") VALUES
(1, 1), (1, 2), (1, 3);

-- 23. Связи киосков и сотрудников
INSERT INTO "KioskEmployee" ("KioskId", "EmployeeId") VALUES
(1, 1), (1, 2);

-- Сброс последовательностей
SELECT setval('"City_Id_seq"', (SELECT MAX("Id") FROM "City"));
SELECT setval('"Street_Id_seq"', (SELECT MAX("Id") FROM "Street"));
SELECT setval('"Building_Id_seq"', (SELECT MAX("Id") FROM "Building"));
SELECT setval('"Branch_Id_seq"', (SELECT MAX("Id") FROM "Branch"));
SELECT setval('"Store_Id_seq"', (SELECT MAX("Id") FROM "Store"));
SELECT setval('"Kiosk_Id_seq"', (SELECT MAX("Id") FROM "Kiosk"));
SELECT setval('"EmployeeRole_Id_seq"', (SELECT MAX("Id") FROM "EmployeeRole"));
SELECT setval('"Employee_Id_seq"', (SELECT MAX("Id") FROM "Employee"));
SELECT setval('"ClientRole_Id_seq"', (SELECT MAX("Id") FROM "ClientRole"));
SELECT setval('"Client_Id_seq"', (SELECT MAX("Id") FROM "Client"));
SELECT setval('"SystemUser_Id_seq"', (SELECT MAX("Id") FROM "SystemUser"));
SELECT setval('"ProductType_Id_seq"', (SELECT MAX("Id") FROM "ProductType"));
SELECT setval('"Product_Id_seq"', (SELECT MAX("Id") FROM "Product"));
SELECT setval('"ServiceCategory_Id_seq"', (SELECT MAX("Id") FROM "ServiceCategory"));
SELECT setval('"ServiceType_Id_seq"', (SELECT MAX("Id") FROM "ServiceType"));
SELECT setval('"Service_Id_seq"', (SELECT MAX("Id") FROM "Service"));
SELECT setval('"Order_Id_seq"', (SELECT MAX("Id") FROM "Order"));