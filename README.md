-- =============================================
-- Скрипт создания БД "Столовая"
-- Выполнить в SSMS целиком (F5)
-- =============================================

CREATE DATABASE CanteenDB;
GO

USE CanteenDB;
GO

-- ───────────────────────────────────────────
-- Типы блюд (Суп, Второе, Салат, Питьё)
-- ───────────────────────────────────────────
CREATE TABLE DishTypes (
    Id       INT PRIMARY KEY IDENTITY(1,1),
    TypeName NVARCHAR(50) NOT NULL          -- название типа
);
GO

-- ───────────────────────────────────────────
-- Блюда
-- ───────────────────────────────────────────
CREATE TABLE Dishes (
    Id         INT PRIMARY KEY IDENTITY(1,1),
    Name       NVARCHAR(100) NOT NULL,
    Price      DECIMAL(10,2) NOT NULL,
    DishTypeId INT NOT NULL FOREIGN KEY REFERENCES DishTypes(Id),
    IsAvailable BIT NOT NULL DEFAULT 1       -- доступность блюда
);
GO

-- ───────────────────────────────────────────
-- Готовые комбо-наборы
-- ───────────────────────────────────────────
CREATE TABLE Combos (
    Id    INT PRIMARY KEY IDENTITY(1,1),
    Name  NVARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Description NVARCHAR(300) NULL
);
GO

-- Состав комбо (многие ко многим: Combos <-> Dishes)
CREATE TABLE ComboDishes (
    ComboId INT NOT NULL FOREIGN KEY REFERENCES Combos(Id),
    DishId  INT NOT NULL FOREIGN KEY REFERENCES Dishes(Id),
    PRIMARY KEY (ComboId, DishId)
);
GO

-- ───────────────────────────────────────────
-- Места в столовой
-- ───────────────────────────────────────────
CREATE TABLE Seats (
    Id         INT PRIMARY KEY IDENTITY(1,1),
    SeatNumber NVARCHAR(20) NOT NULL,        -- например "Стол 3, место 2"
    IsOccupied BIT NOT NULL DEFAULT 0
);
GO

-- ───────────────────────────────────────────
-- Способы оплаты
-- ───────────────────────────────────────────
CREATE TABLE PaymentMethods (
    Id         INT PRIMARY KEY IDENTITY(1,1),
    MethodName NVARCHAR(50) NOT NULL         -- "Наличные", "Карта", "QR"
);
GO

-- ───────────────────────────────────────────
-- Заказы (подносы)
-- ───────────────────────────────────────────
CREATE TABLE Orders (
    Id              INT PRIMARY KEY IDENTITY(1,1),
    SeatId          INT NOT NULL FOREIGN KEY REFERENCES Seats(Id),
    PaymentMethodId INT NOT NULL FOREIGN KEY REFERENCES PaymentMethods(Id),
    TotalAmount     DECIMAL(10,2) NOT NULL,
    CashGiven       DECIMAL(10,2) NULL,      -- сумма наличных (если оплата наличкой)
    Change          DECIMAL(10,2) NULL,      -- сдача
    OrderDate       DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- Блюда в заказе
CREATE TABLE OrderDishes (
    OrderId INT NOT NULL FOREIGN KEY REFERENCES Orders(Id),
    DishId  INT NOT NULL FOREIGN KEY REFERENCES Dishes(Id),
    PRIMARY KEY (OrderId, DishId)
);
GO

-- Комбо в заказе (если выбрали готовый набор)
CREATE TABLE OrderCombos (
    OrderId INT NOT NULL FOREIGN KEY REFERENCES Orders(Id),
    ComboId INT NOT NULL FOREIGN KEY REFERENCES Combos(Id),
    PRIMARY KEY (OrderId, ComboId)
);
GO

-- =============================================
-- Тестовые данные
-- =============================================

INSERT INTO DishTypes (TypeName) VALUES
    (N'Суп'), (N'Второе'), (N'Салат'), (N'Питьё');
GO

INSERT INTO Dishes (Name, Price, DishTypeId) VALUES
    -- Супы (TypeId=1)
    (N'Борщ',            65.00, 1),
    (N'Куриный бульон',  55.00, 1),
    (N'Гороховый суп',   60.00, 1),
    -- Вторые (TypeId=2)
    (N'Котлета с пюре',  120.00, 2),
    (N'Гречка с курицей',115.00, 2),
    (N'Рыба с рисом',    130.00, 2),
    -- Салаты (TypeId=3)
    (N'Оливье',          75.00, 3),
    (N'Овощной',         55.00, 3),
    (N'Цезарь',          85.00, 3),
    -- Питьё (TypeId=4)
    (N'Компот',          30.00, 4),
    (N'Чай',             25.00, 4),
    (N'Сок',             45.00, 4);
GO

INSERT INTO Combos (Name, Price, Description) VALUES
    (N'Комплексный №1', 220.00, N'Борщ + Котлета с пюре + Компот'),
    (N'Комплексный №2', 230.00, N'Куриный бульон + Гречка с курицей + Чай'),
    (N'Диетический',    210.00, N'Гороховый суп + Рыба с рисом + Овощной + Сок');
GO

-- Состав комбо №1 (Id=1): Борщ(1), Котлета(4), Компот(10)
INSERT INTO ComboDishes (ComboId, DishId) VALUES (1,1),(1,4),(1,10);
-- Состав комбо №2 (Id=2): Куриный бульон(2), Гречка(5), Чай(11)
INSERT INTO ComboDishes (ComboId, DishId) VALUES (2,2),(2,5),(2,11);
-- Состав комбо №3 (Id=3): Гороховый(3), Рыба(6), Овощной(8), Сок(12)
INSERT INTO ComboDishes (ComboId, DishId) VALUES (3,3),(3,6),(3,8),(3,12);
GO

INSERT INTO Seats (SeatNumber, IsOccupied) VALUES
    (N'Стол 1, место 1', 0),
    (N'Стол 1, место 2', 0),
    (N'Стол 1, место 3', 1),
    (N'Стол 2, место 1', 0),
    (N'Стол 2, место 2', 1),
    (N'Стол 3, место 1', 0),
    (N'Стол 3, место 2', 0),
    (N'Стол 3, место 3', 0);
GO

INSERT INTO PaymentMethods (MethodName) VALUES
    (N'Наличные'), (N'Карта'), (N'QR-код');
GO
