SET client_encoding TO 'UTF8';

INSERT INTO "City" ("Id", "Name", "CreatedAt") VALUES (1, 'Москва', NOW()) ON CONFLICT ("Id") DO NOTHING;
INSERT INTO "Street" ("Id", "Name", "CreatedAt") VALUES (1, 'ул. Ленина', NOW()) ON CONFLICT ("Id") DO NOTHING;
INSERT INTO "Building" ("Id", "Name", "CreatedAt") VALUES (1, '1', NOW()) ON CONFLICT ("Id") DO NOTHING;
INSERT INTO "CityStreet" ("CityId", "StreetId") VALUES (1, 1) ON CONFLICT DO NOTHING;
INSERT INTO "Address" ("CityId", "StreetId", "BuildingId") VALUES (1, 1, 1) ON CONFLICT DO NOTHING;

INSERT INTO "Branch" ("Id", "Name", "CityId", "StreetId", "BuildingId", "OpenDate", "Phone", "Email", "WorkingHours", "Status", "Type", "CreatedAt", "UpdatedAt")
VALUES (1, 'Фотоцентр Центральный', 1, 1, 1, '2020-01-15', '+7 (495) 123-45-67', 'central@photocenter.ru', '09:00 - 21:00', 'Активна', 'Филиал', NOW(), NOW())
ON CONFLICT ("Id") DO NOTHING;

INSERT INTO "Employee" ("Id", "LastName", "FirstName", "MiddleName", "Login", "PasswordHash", "Phone", "Email", "RoleId", "HireDate", "Status", "BranchId", "CreatedAt", "UpdatedAt") VALUES
(1, 'Иванов', 'Иван', 'Иванович', 'admin', 'YWRtaW4xMjM=', '+7 (999) 111-22-33', 'admin@photocenter.ru', 1, '2024-01-15', 'Активен', 1, NOW(), NOW()),
(2, 'Козлова', 'Елена', 'Ивановна', 'employee', 'ZW1wbG95ZWUxMjM=', '+7 (999) 555-66-77', 'employee@photocenter.ru', 3, '2025-02-15', 'Активен', 1, NOW(), NOW())
ON CONFLICT ("Id") DO NOTHING;

INSERT INTO "SystemUser" ("Id", "Login", "PasswordHash", "Role", "FullName", "Phone", "Email", "EmployeeId", "ClientId", "IsActive", "CreatedAt") VALUES
(6, 'admin', 'YWRtaW4xMjM=', 'admin', 'Иван Иванович Иванов', '+7 (999) 111-22-33', 'admin@photocenter.ru', 1, NULL, TRUE, NOW()),
(7, 'employee', 'ZW1wbG95ZWUxMjM=', 'employee', 'Елена Ивановна Козлова', '+7 (999) 555-66-77', 'employee@photocenter.ru', 2, NULL, TRUE, NOW())
ON CONFLICT ("Id") DO NOTHING;

SELECT setval('"City_Id_seq"', (SELECT MAX("Id") FROM "City"));
SELECT setval('"Street_Id_seq"', (SELECT MAX("Id") FROM "Street"));
SELECT setval('"Building_Id_seq"', (SELECT MAX("Id") FROM "Building"));
SELECT setval('"Branch_Id_seq"', (SELECT MAX("Id") FROM "Branch"));
SELECT setval('"Employee_Id_seq"', (SELECT MAX("Id") FROM "Employee"));
SELECT setval('"SystemUser_Id_seq"', (SELECT MAX("Id") FROM "SystemUser"));
