-- =====================================================
-- БАЗА ДАННЫХ: PhotoCenterDb
-- ОПИСАНИЕ: Информационная система сети фотоцентров
-- ВЕРСИЯ: 2.0
-- =====================================================

-- =====================================================
-- 1. СПРАВОЧНИКИ (ИЗМЕРЕНИЯ)
-- =====================================================

-- 1.1 Город (К4)
CREATE TABLE "City" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "CreatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 1.2 Улица (К6)
CREATE TABLE "Street" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "CreatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 1.3 Здание (К5)
CREATE TABLE "Building" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "CreatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 1.4 Город и улица (композитная связь) (К3)
CREATE TABLE "CityStreet" (
    "CityId" INTEGER NOT NULL,
    "StreetId" INTEGER NOT NULL,
    PRIMARY KEY ("CityId", "StreetId"),
    FOREIGN KEY ("CityId") REFERENCES "City"("Id") ON DELETE CASCADE,
    FOREIGN KEY ("StreetId") REFERENCES "Street"("Id") ON DELETE CASCADE
);

-- 1.5 Город, улица и здание (полный адрес) (К2)
CREATE TABLE "Address" (
    "CityId" INTEGER NOT NULL,
    "StreetId" INTEGER NOT NULL,
    "BuildingId" INTEGER NOT NULL,
    PRIMARY KEY ("CityId", "StreetId", "BuildingId"),
    FOREIGN KEY ("CityId", "StreetId") REFERENCES "CityStreet"("CityId", "StreetId") ON DELETE CASCADE,
    FOREIGN KEY ("BuildingId") REFERENCES "Building"("Id") ON DELETE CASCADE
);

-- =====================================================
-- 2. ТОЧКИ ПРОДАЖ
-- =====================================================

-- 2.1 Филиалы (К1)
CREATE TABLE "Branch" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "CityId" INTEGER NOT NULL,
    "StreetId" INTEGER NOT NULL,
    "BuildingId" INTEGER NOT NULL,
    "OpenDate" DATE NOT NULL,
    "Phone" VARCHAR(20),
    "Email" VARCHAR(100),
    "WorkingHours" VARCHAR(50),
    "Status" VARCHAR(20) DEFAULT 'Активна',
    "CreatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY ("CityId", "StreetId", "BuildingId") REFERENCES "Address"("CityId", "StreetId", "BuildingId")
);

-- 2.2 Магазины (К8)
CREATE TABLE "Store" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "BranchId" INTEGER NOT NULL,
    "CityId" INTEGER NOT NULL,
    "StreetId" INTEGER NOT NULL,
    "BuildingId" INTEGER NOT NULL,
    "OpenDate" DATE NOT NULL,
    "Phone" VARCHAR(20),
    "Email" VARCHAR(100),
    "WorkingHours" VARCHAR(50),
    "Status" VARCHAR(20) DEFAULT 'Активна',
    "CreatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY ("BranchId") REFERENCES "Branch"("Id") ON DELETE RESTRICT,
    FOREIGN KEY ("CityId", "StreetId", "BuildingId") REFERENCES "Address"("CityId", "StreetId", "BuildingId")
);

-- 2.3 Киоски (К7)
CREATE TABLE "Kiosk" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "ParentBranchId" INTEGER NOT NULL,
    "CityId" INTEGER NOT NULL,
    "StreetId" INTEGER NOT NULL,
    "BuildingId" INTEGER NOT NULL,
    "OpenDate" DATE NOT NULL,
    "Phone" VARCHAR(20),
    "Email" VARCHAR(100),
    "WorkingHours" VARCHAR(50),
    "Status" VARCHAR(20) DEFAULT 'Активна',
    "CreatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY ("ParentBranchId") REFERENCES "Branch"("Id") ON DELETE RESTRICT,
    FOREIGN KEY ("CityId", "StreetId", "BuildingId") REFERENCES "Address"("CityId", "StreetId", "BuildingId")
);

-- =====================================================
-- 3. РОЛИ И ПОЛЬЗОВАТЕЛИ
-- =====================================================

-- 3.1 Роли сотрудников (К22)
CREATE TABLE "EmployeeRole" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(50) NOT NULL UNIQUE,
    "Description" VARCHAR(200)
);

-- 3.2 Роли клиентов (К14)
CREATE TABLE "ClientRole" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(50) NOT NULL UNIQUE,
    "Description" VARCHAR(200),
    "DefaultDiscount" DECIMAL(5,2) DEFAULT 0
);

-- 3.3 Сотрудники (К11)
CREATE TABLE "Employee" (
    "Id" SERIAL PRIMARY KEY,
    "LastName" VARCHAR(50) NOT NULL,
    "FirstName" VARCHAR(50) NOT NULL,
    "MiddleName" VARCHAR(50),
    "Login" VARCHAR(50) NOT NULL UNIQUE,
    "PasswordHash" VARCHAR(200) NOT NULL,
    "Phone" VARCHAR(20),
    "Email" VARCHAR(100),
    "RoleId" INTEGER NOT NULL,
    "HireDate" DATE NOT NULL,
    "Status" VARCHAR(20) DEFAULT 'Активен',
    "BranchId" INTEGER,
    "StoreId" INTEGER,
    "KioskId" INTEGER,
    "CreatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY ("RoleId") REFERENCES "EmployeeRole"("Id"),
    FOREIGN KEY ("BranchId") REFERENCES "Branch"("Id") ON DELETE SET NULL,
    FOREIGN KEY ("StoreId") REFERENCES "Store"("Id") ON DELETE SET NULL,
    FOREIGN KEY ("KioskId") REFERENCES "Kiosk"("Id") ON DELETE SET NULL,
    CONSTRAINT "Employee_OnePointOfSale" CHECK (
        (CASE WHEN "BranchId" IS NOT NULL THEN 1 ELSE 0 END +
         CASE WHEN "StoreId" IS NOT NULL THEN 1 ELSE 0 END +
         CASE WHEN "KioskId" IS NOT NULL THEN 1 ELSE 0 END) = 1
    )
);

-- 3.4 Клиенты (К13)
CREATE TABLE "Client" (
    "Id" SERIAL PRIMARY KEY,
    "LastName" VARCHAR(50) NOT NULL,
    "FirstName" VARCHAR(50) NOT NULL,
    "MiddleName" VARCHAR(50),
    "Phone" VARCHAR(20) NOT NULL,
    "Email" VARCHAR(100),
    "RoleId" INTEGER NOT NULL,
    "RegistrationDate" DATE NOT NULL,
    "DiscountCard" BOOLEAN DEFAULT FALSE,
    "PersonalDiscount" DECIMAL(5,2) DEFAULT 0,
    "CreatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY ("RoleId") REFERENCES "ClientRole"("Id")
);

-- 3.5 Пользователи системы (для авторизации) - ОТДЕЛЬНАЯ ТАБЛИЦА
CREATE TABLE "SystemUser" (
    "Id" SERIAL PRIMARY KEY,
    "Login" VARCHAR(50) NOT NULL UNIQUE,
    "PasswordHash" VARCHAR(200) NOT NULL,
    "Role" VARCHAR(20) NOT NULL CHECK ("Role" IN ('admin', 'employee', 'client')),
    "FullName" VARCHAR(150) NOT NULL,
    "Phone" VARCHAR(20),
    "Email" VARCHAR(100),
    "EmployeeId" INTEGER,
    "ClientId" INTEGER,
    "CreatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    "LastLoginAt" TIMESTAMP,
    "IsActive" BOOLEAN DEFAULT TRUE,
    FOREIGN KEY ("EmployeeId") REFERENCES "Employee"("Id") ON DELETE SET NULL,
    FOREIGN KEY ("ClientId") REFERENCES "Client"("Id") ON DELETE SET NULL,
    CONSTRAINT "SystemUser_OneEntity" CHECK (
        (CASE WHEN "EmployeeId" IS NOT NULL THEN 1 ELSE 0 END +
         CASE WHEN "ClientId" IS NOT NULL THEN 1 ELSE 0 END) = 1
    )
);

-- =====================================================
-- 4. КАТАЛОГИ ТОВАРОВ И УСЛУГ
-- =====================================================

-- 4.1 Тип товара (К21)
CREATE TABLE "ProductType" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "Description" VARCHAR(500)
);

-- 4.2 Товары (К20)
CREATE TABLE "Product" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "Description" VARCHAR(500),
    "Price" DECIMAL(10,2) NOT NULL CHECK ("Price" >= 0),
    "TypeId" INTEGER NOT NULL,
    "CreatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY ("TypeId") REFERENCES "ProductType"("Id")
);

-- 4.3 Вид услуги (К17)
CREATE TABLE "ServiceCategory" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "Description" VARCHAR(500)
);

-- 4.4 Тип услуги (К18)
CREATE TABLE "ServiceType" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "Description" VARCHAR(500)
);

-- 4.5 Услуги (К16)
CREATE TABLE "Service" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "Description" VARCHAR(500),
    "Price" DECIMAL(10,2) NOT NULL CHECK ("Price" >= 0),
    "CategoryId" INTEGER NOT NULL,
    "TypeId" INTEGER NOT NULL,
    "CreatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY ("CategoryId") REFERENCES "ServiceCategory"("Id"),
    FOREIGN KEY ("TypeId") REFERENCES "ServiceType"("Id")
);

-- =====================================================
-- 5. ЗАКАЗЫ И ОПЕРАЦИИ
-- =====================================================

-- 5.1 Заказы (К12)
CREATE TABLE "Order" (
    "Id" SERIAL PRIMARY KEY,
    "OrderNumber" VARCHAR(20) NOT NULL UNIQUE,
    "OrderDate" TIMESTAMP NOT NULL,
    "CompletionDate" TIMESTAMP,
    "Status" VARCHAR(20) NOT NULL DEFAULT 'Принят',
    "TotalAmount" DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK ("TotalAmount" >= 0),
    "IsUrgent" BOOLEAN DEFAULT FALSE,
    "UrgentSurcharge" DECIMAL(10,2) DEFAULT 0,
    "DiscountAmount" DECIMAL(10,2) DEFAULT 0,
    "ClientId" INTEGER NOT NULL,
    "EmployeeId" INTEGER,
    "BranchId" INTEGER,
    "StoreId" INTEGER,
    "KioskId" INTEGER,
    "CreatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY ("ClientId") REFERENCES "Client"("Id"),
    FOREIGN KEY ("EmployeeId") REFERENCES "Employee"("Id") ON DELETE SET NULL,
    FOREIGN KEY ("BranchId") REFERENCES "Branch"("Id") ON DELETE SET NULL,
    FOREIGN KEY ("StoreId") REFERENCES "Store"("Id") ON DELETE SET NULL,
    FOREIGN KEY ("KioskId") REFERENCES "Kiosk"("Id") ON DELETE SET NULL
);

-- 5.2 Услуги заказов (К15)
CREATE TABLE "OrderService" (
    "OrderId" INTEGER NOT NULL,
    "ServiceId" INTEGER NOT NULL,
    "Quantity" INTEGER NOT NULL DEFAULT 1 CHECK ("Quantity" > 0),
    "PriceAtOrder" DECIMAL(10,2) NOT NULL,
    "Subtotal" DECIMAL(10,2) NOT NULL,
    PRIMARY KEY ("OrderId", "ServiceId"),
    FOREIGN KEY ("OrderId") REFERENCES "Order"("Id") ON DELETE CASCADE,
    FOREIGN KEY ("ServiceId") REFERENCES "Service"("Id")
);

-- 5.3 Товары заказов (К19)
CREATE TABLE "OrderProduct" (
    "OrderId" INTEGER NOT NULL,
    "ProductId" INTEGER NOT NULL,
    "Quantity" INTEGER NOT NULL DEFAULT 1 CHECK ("Quantity" > 0),
    "PriceAtOrder" DECIMAL(10,2) NOT NULL,
    "Subtotal" DECIMAL(10,2) NOT NULL,
    PRIMARY KEY ("OrderId", "ProductId"),
    FOREIGN KEY ("OrderId") REFERENCES "Order"("Id") ON DELETE CASCADE,
    FOREIGN KEY ("ProductId") REFERENCES "Product"("Id")
);

-- =====================================================
-- 6. СВЯЗИ "МНОГИЕ-КО-МНОГИМ"
-- =====================================================

-- 6.1 Магазины и сотрудники (К9)
CREATE TABLE "StoreEmployee" (
    "StoreId" INTEGER NOT NULL,
    "EmployeeId" INTEGER NOT NULL,
    "AssignedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY ("StoreId", "EmployeeId"),
    FOREIGN KEY ("StoreId") REFERENCES "Store"("Id") ON DELETE CASCADE,
    FOREIGN KEY ("EmployeeId") REFERENCES "Employee"("Id") ON DELETE CASCADE
);

-- 6.2 Киоски и сотрудники (К10)
CREATE TABLE "KioskEmployee" (
    "KioskId" INTEGER NOT NULL,
    "EmployeeId" INTEGER NOT NULL,
    "AssignedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY ("KioskId", "EmployeeId"),
    FOREIGN KEY ("KioskId") REFERENCES "Kiosk"("Id") ON DELETE CASCADE,
    FOREIGN KEY ("EmployeeId") REFERENCES "Employee"("Id") ON DELETE CASCADE
);

-- =====================================================
-- 7. ИНДЕКСЫ ДЛЯ ОПТИМИЗАЦИИ ЗАПРОСОВ
-- =====================================================

CREATE INDEX "IX_Order_ClientId" ON "Order"("ClientId");
CREATE INDEX "IX_Order_Status" ON "Order"("Status");
CREATE INDEX "IX_Order_OrderDate" ON "Order"("OrderDate");
CREATE INDEX "IX_Order_EmployeeId" ON "Order"("EmployeeId");

CREATE INDEX "IX_Employee_Login" ON "Employee"("Login");
CREATE INDEX "IX_Employee_RoleId" ON "Employee"("RoleId");
CREATE INDEX "IX_Employee_Status" ON "Employee"("Status");

CREATE INDEX "IX_Client_Phone" ON "Client"("Phone");
CREATE INDEX "IX_Client_RoleId" ON "Client"("RoleId");

CREATE INDEX "IX_SystemUser_Login" ON "SystemUser"("Login");
CREATE INDEX "IX_SystemUser_Role" ON "SystemUser"("Role");

CREATE INDEX "IX_Product_TypeId" ON "Product"("TypeId");
CREATE INDEX "IX_Service_CategoryId" ON "Service"("CategoryId");
CREATE INDEX "IX_Service_TypeId" ON "Service"("TypeId");

-- =====================================================
-- 8. ФУНКЦИИ ДЛЯ АВТООБНОВЛЕНИЯ
-- =====================================================

-- Функция обновления UpdatedAt
CREATE OR REPLACE FUNCTION update_updated_at_column()
RETURNS TRIGGER AS $$
BEGIN
    NEW."UpdatedAt" = CURRENT_TIMESTAMP;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

-- Триггеры для автообновления UpdatedAt
CREATE TRIGGER update_branch_updated_at BEFORE UPDATE ON "Branch" FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();
CREATE TRIGGER update_store_updated_at BEFORE UPDATE ON "Store" FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();
CREATE TRIGGER update_kiosk_updated_at BEFORE UPDATE ON "Kiosk" FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();
CREATE TRIGGER update_employee_updated_at BEFORE UPDATE ON "Employee" FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();
CREATE TRIGGER update_client_updated_at BEFORE UPDATE ON "Client" FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();
CREATE TRIGGER update_order_updated_at BEFORE UPDATE ON "Order" FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();
CREATE TRIGGER update_product_updated_at BEFORE UPDATE ON "Product" FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();
CREATE TRIGGER update_service_updated_at BEFORE UPDATE ON "Service" FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();