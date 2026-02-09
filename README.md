CREATE TABLE UsersPractice
(
    Id INT IDENTITY PRIMARY KEY,
    Email NVARCHAR(100),
    Password NVARCHAR(100)
);

CREATE TABLE ProductsPractice
(
    ProductId INT IDENTITY PRIMARY KEY,
    ProductName NVARCHAR(100),
    Price DECIMAL(10,2)
);
