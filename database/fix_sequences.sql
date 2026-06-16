SELECT setval('"Product_Id_seq"', (SELECT COALESCE(MAX("Id"),1) FROM "Product"));
SELECT setval('"Service_Id_seq"', (SELECT COALESCE(MAX("Id"),1) FROM "Service"));
SELECT setval('"ProductType_Id_seq"', (SELECT COALESCE(MAX("Id"),1) FROM "ProductType"));
SELECT setval('"ServiceCategory_Id_seq"', (SELECT COALESCE(MAX("Id"),1) FROM "ServiceCategory"));
SELECT setval('"ServiceType_Id_seq"', (SELECT COALESCE(MAX("Id"),1) FROM "ServiceType"));
