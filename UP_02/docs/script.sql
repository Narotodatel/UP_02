USE BicycleDrivingDB;
GO

CREATE TABLE Roles (
    RoleID INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    RoleID INT NOT NULL FOREIGN KEY REFERENCES Roles(RoleID),
    FullName NVARCHAR(150) NOT NULL,
    Login NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL
);
в
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Manufacturers (
    ManufacturerID INT IDENTITY(1,1) PRIMARY KEY,
    ManufacturerName NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Suppliers (
    SupplierID INT IDENTITY(1,1) PRIMARY KEY,
    SupplierName NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Units (
    UnitID INT IDENTITY(1,1) PRIMARY KEY,
    UnitName NVARCHAR(20) NOT NULL UNIQUE
);

CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    Article NVARCHAR(20) NOT NULL UNIQUE,
    ProductName NVARCHAR(255) NOT NULL,
    UnitID INT NOT NULL FOREIGN KEY REFERENCES Units(UnitID),
    Price DECIMAL(10, 2) NOT NULL CHECK (Price >= 0),
    SupplierID INT NOT NULL FOREIGN KEY REFERENCES Suppliers(SupplierID),
    ManufacturerID INT NOT NULL FOREIGN KEY REFERENCES Manufacturers(ManufacturerID),
    CategoryID INT NOT NULL FOREIGN KEY REFERENCES Categories(CategoryID),
    Discount INT NOT NULL DEFAULT 0 CHECK (Discount >= 0 AND Discount <= 100),
    StockQuantity INT NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
    Description NVARCHAR(MAX) NULL,
    Photo NVARCHAR(255) NULL
);

CREATE TABLE PickupPoints (
    PickupPointID INT IDENTITY(1,1) PRIMARY KEY,
    Address NVARCHAR(255) NOT NULL
);

CREATE TABLE OrderStatuses (
    StatusID INT IDENTITY(1,1) PRIMARY KEY,
    StatusName NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    OrderNumber INT NOT NULL UNIQUE,
    OrderDate DATE NOT NULL,
    DeliveryDate DATE NOT NULL,
    PickupPointID INT NOT NULL FOREIGN KEY REFERENCES PickupPoints(PickupPointID),
    UserID INT NOT NULL FOREIGN KEY REFERENCES Users(UserID),
    PickupCode INT NOT NULL,
    StatusID INT NOT NULL FOREIGN KEY REFERENCES OrderStatuses(StatusID)
);

CREATE TABLE OrderItems (
    OrderItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL FOREIGN KEY REFERENCES Orders(OrderID) ON DELETE CASCADE,
    ProductID INT NOT NULL FOREIGN KEY REFERENCES Products(ProductID),
    Quantity INT NOT NULL CHECK (Quantity > 0)
);
GO

INSERT INTO Roles (RoleName) VALUES 
(N'Администратор'),
(N'Менеджер'),
(N'Авторизированный клиент');

INSERT INTO Users (RoleID, FullName, Login, Password) VALUES
(1, N'Никифорова Весения Николаевна', '94d5ous@gmail.com', 'uzWC67'),
(1, N'Сазонов Руслан Германович', 'uth4iz@mail.com', '2L6KZG'),
(1, N'Одинцов Серафим Артёмович', '5d4zbu@tutanota.com', 'rwVDh9'),
(2, N'Ситдикова Елена Анатольевна', 'ptec8ym@yahoo.com', 'LdNyos'),
(2, N'Ворсин Петр Евгеньевич', '1qz4kw@mail.com', 'gynQMT'),
(2, N'Старикова Елена Павловна', '4np6se@mail.com', 'AtnDjr'),
(3, N'Никифорова Анна Семеновна', 'yzls62@outlook.com', 'JlFRCZ'),
(3, N'Стелина Евгения Петровна', '1diph5e@tutanota.com', '8ntwUp'),
(3, N'Михайлюк Анна Вячеславовна', 'tjde7c@yahoo.com', 'YOyhfR'),
(3, N'Степанов Михаил Артёмович', 'wpmrc3do@tutanota.com', 'RSbvHv');

INSERT INTO Units (UnitName) VALUES (N'шт.');

INSERT INTO Suppliers (SupplierName) VALUES 
(N'ВелоСтрана'),
(N'ЯндексМаркет'),
(N'Скилс'),
(N'ПерспективаГрупп'),
(N'kari');

INSERT INTO Manufacturers (ManufacturerName) VALUES 
(N'Slash'),
(N'Shimano'),
(N'Skill bike'),
(N'NEXT'),
(N'Aero'),
(N'Fizard'),
(N'kari');

INSERT INTO Categories (CategoryName) VALUES 
(N'Велосипед взрослый горный'),
(N'Велосипед городской подростковый'),
(N'Велосипед городской взрослый'),
(N'Велосипед детский горный'),
(N'Велосипед детский городской');

INSERT INTO Products (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES
(N'А112Т4', N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 17" Черный (162-172 см)', 1, 19775.00, 1, 1, 1, 30, 15, N'Горный велосипед Slash Stream 27.5 (2025) – легкий и надежный компаньон для поездок по пересеченной местности. Мощные шатуны интенсивно передают усилия мышц на вал каретки.', N'1.jpg'),
(N'G843H5', N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 19" Синий (172-182 см)', 1, 19791.00, 1, 1, 1, 30, 9, N'В комплектацию включены дисковые механические тормоза RPT DSC-310. Особый упор разработчики рамы данной модели сделали на увеличение прочности мест наибольшей нагрузки.', N'2.jpg'),
(N'D325D4', N'Велосипед городской подростковый серый', 1, 9919.00, 2, 2, 2, 5, 12, N'Городской подростковый велосипед - идеальный выбор для активного образа жизни! Откройте для себя комфорт и свободу передвижения с нашим стильным городским велосипедом.', N'3.jpg'),
(N'S432T5', N'Велосипед Skill Bike 3051, городской, 21 скорость, сталь, 29" колеса, черно-красный', 1, 16442.00, 3, 3, 3, 15, 15, N'SKILL BIKE модель 3051 - горный велосипед на спицах, обеспечивающий уверенную и комфортную езду как по городским улицам, так и по горной местности.', N'4.jpg'),
(N'F325D4', N'Велосипед Skillbike 3052, горный, складной, рама 17 дюймов, колеса 26 дюймов, 21 скорость', 1, 17985.00, 3, 3, 1, 18, 50, N'SKILL BIKE модель 3052 - велосипед складной, предназначен для тех, кто ценит комфорт, стиль и максимальную мобильность. Горный велосипед легко помещается в багажник и идеально подходит для активных поездок в городской суете.', N'5.jpg'),
(N'G432G6', N'Велосипед Skill Bike 3053, горный, двухподвесный, рама 17 дюймов, колеса 26 дюймов, 21 скорость', 1, 17621.00, 3, 3, 1, 20, 0, N'SKILL BIKE модель 3053 - горный велосипед на литых дисках, имеет амортизаторы как на переднем, так и на заднем колесе.', N'6.jpg'),
(N'H542F5', N'Велосипед MILANO M300, горный, для взрослых, 26", 7 скоростей', 1, 13509.00, 4, 4, 1, 4, 5, N'Горный велосипед MILANO M300 с диаметром колес 26 дюйма подойдет для подростков и взрослых, без усилий позволит преодолевать любые непроходимые каменистые поверхности и зоны бездорожья.', N'7.jpg'),
(N'C346F5', N'Горный велосипед скоростной, колёса 24", рама - 14", черно-красный', 1, 15212.00, 4, 5, 4, 5, 4, N'Горный велосипед – это надежный и стильный выбор для любителей активного отдыха. Удобное седло из искусственной кожи и наличие подножки добавляют удобства во время поездок.', N'8.jpg'),
(N'F256G6', N'26" Велосипед Fizard, 15" алюминий, дисковые тормоза, 21 скорость, серый', 1, 15126.00, 4, 6, 4, 25, 3, N'Горный велосипед Fizard — надёжный универсальный маунтинбайк для города и бездорожья.', N'9.jpg'),
(N'J532V5', N'Велосипед двухколесный детский 14 дюймов, со светящимися колесами, черный', 1, 6417.00, 5, 7, 5, 8, 6, N'Велосипед двухколесный детский 14 дюймов от Kari - это надежный и безопасный транспорт для вашего ребенка.', N'10.jpg');

INSERT INTO PickupPoints (Address) VALUES
(N'420151, г. Лесной, ул. Вишневая, 32'),
(N'125061, г. Лесной, ул. Подгорная, 8'),
(N'630370, г. Лесной, ул. Шоссейная, 24'),
(N'400562, г. Лесной, ул. Зеленая, 32'),
(N'614510, г. Лесной, ул. Маяковского, 47'),
(N'410542, г. Лесной, ул. Светлая, 46'),
(N'620839, г. Лесной, ул. Цветочная, 8'),
(N'443890, г. Лесной, ул. Коммунистическая, 1'),
(N'603379, г. Лесной, ул. Спортивная, 46'),
(N'603721, г. Лесной, ул. Гоголя, 41'),
(N'410172, г. Лесной, ул. Северная, 13'),
(N'614611, г. Лесной, ул. Молодежная, 50'),
(N'454311, г.Лесной, ул. Новая, 19'),
(N'660007, г.Лесной, ул. Октябрьская, 19'),
(N'603036, г. Лесной, ул. Садовая, 4'),
(N'394060, г.Лесной, ул. Фрунзе, 43'),
(N'410661, г. Лесной, ул. Школьная, 50'),
(N'625590, г. Лесной, ул. Коммунистическая, 20'),
(N'625683, г. Лесной, ул. 8 Марта'),
(N'450983, г.Лесной, ул. Комсомольская, 26'),
(N'394782, г. Лесной, ул. Чехова, 3'),
(N'603002, г. Лесной, ул. Дзержинского, 28'),
(N'450558, г. Лесной, ул. Набережная, 30'),
(N'344288, г. Лесной, ул. Чехова, 1'),
(N'614164, г.Лесной, ул. Степная, 30'),
(N'394242, г. Лесной, ул. Коммунистическая, 43'),
(N'660540, г. Лесной, ул. Солнечная, 25'),
(N'125837, г. Лесной, ул. Шоссейная, 40'),
(N'125703, г. Лесной, ул. Партизанская, 49'),
(N'625283, г. Лесной, ул. Победы, 46'),
(N'614753, г. Лесной, ул. Полевая, 35'),
(N'426030, г. Лесной, ул. Маяковского, 44'),
(N'450375, г. Лесной ул. Клубная, 44'),
(N'625560, г. Лесной, ул. Некрасова, 12'),
(N'630201, г. Лесной, ул. Комсомольская, 17'),
(N'190949, г. Лесной, ул. Мичурина, 26');

INSERT INTO OrderStatuses (StatusName) VALUES 
(N'Новый'),
(N'Завершен');

INSERT INTO Orders (OrderNumber, OrderDate, DeliveryDate, PickupPointID, UserID, PickupCode, StatusID) VALUES
(1, '2023-02-27', '2023-04-20', 1, 10, 901, 1),
(2, '2022-09-28', '2023-04-21', 11, 1, 902, 1),
(3, '2023-03-21', '2023-04-22', 2, 2, 903, 1),
(4, '2023-02-20', '2023-04-23', 11, 3, 904, 2),
(5, '2023-03-17', '2023-04-24', 2, 10, 905, 2),
(6, '2023-03-01', '2023-04-25', 15, 1, 906, 2),
(7, '2023-02-28', '2023-04-26', 3, 2, 907, 2),
(8, '2023-03-31', '2023-04-27', 19, 3, 908, 1),
(9, '2023-04-02', '2023-04-28', 5, 10, 909, 1),
(10, '2023-04-03', '2023-04-29', 19, 10, 910, 1);

INSERT INTO OrderItems (OrderID, ProductID, Quantity) VALUES
(1, 1, 2), (1, 2, 2),
(2, 2, 1), (2, 1, 1),
(3, 3, 10), (3, 4, 10),
(4, 5, 5), (4, 3, 4),
(5, 6, 20), (5, 7, 20),
(6, 1, 2), (6, 2, 2),
(7, 8, 3), (7, 9, 3),
(8, 5, 1), (8, 6, 1),
Use code with caution.
(9, 10, 5), (9, 9, 1),
(10, 9, 5), (10, 10, 5);
GO