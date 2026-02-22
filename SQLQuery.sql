--CREATE DATABASE DormFaultDB;
--GO

--USE DormFaultDB;
--GO

--CREATE TABLE blocks (
--    block_id INT IDENTITY(1,1) PRIMARY KEY,
--    block_name NVARCHAR(20) NOT NULL
--);

--CREATE TABLE floors (
--    floor_id INT IDENTITY(1,1) PRIMARY KEY,
--    block_id INT NOT NULL,
--    floor_number INT NOT NULL,
--    FOREIGN KEY (block_id) REFERENCES blocks(block_id)
--);

--CREATE TABLE rooms (
--    room_id INT IDENTITY(1,1) PRIMARY KEY,
--    floor_id INT NOT NULL,
--    room_number INT NOT NULL,
--    capacity INT DEFAULT 2,
--    FOREIGN KEY (floor_id) REFERENCES floors(floor_id)
--);

--CREATE TABLE users (
--    user_id INT IDENTITY(1,1) PRIMARY KEY,
--    username NVARCHAR(50) UNIQUE NOT NULL,
--    password NVARCHAR(100) NOT NULL, -- açýk þifre (senin isteðin)
--    role NVARCHAR(20) NOT NULL,      -- student / cleaner
--    is_active BIT DEFAULT 1
--);

--CREATE TABLE students (
--    student_id INT IDENTITY(1,1) PRIMARY KEY,
--    user_id INT UNIQUE NOT NULL,
--    first_name NVARCHAR(50),
--    last_name NVARCHAR(50),
--    room_id INT NOT NULL,
--    FOREIGN KEY (user_id) REFERENCES users(user_id),
--    FOREIGN KEY (room_id) REFERENCES rooms(room_id)
--);

--CREATE TABLE cleaners (
--    cleaner_id INT IDENTITY(1,1) PRIMARY KEY,
--    user_id INT UNIQUE NOT NULL,
--    first_name NVARCHAR(50),
--    last_name NVARCHAR(50),
--    phone NVARCHAR(20),
--    assigned_block_id INT,
--    FOREIGN KEY (user_id) REFERENCES users(user_id),
--    FOREIGN KEY (assigned_block_id) REFERENCES blocks(block_id)
--);

--CREATE TABLE fault_categories (
--    category_id INT IDENTITY(1,1) PRIMARY KEY,
--    category_name NVARCHAR(50) NOT NULL
--);

--CREATE TABLE faults (
--    fault_id INT IDENTITY(1,1) PRIMARY KEY,
--    student_id INT NOT NULL,
--    category_id INT NOT NULL,
--    description NVARCHAR(500),
--    status NVARCHAR(20) DEFAULT 'beklemede',
--    created_at DATETIME DEFAULT GETDATE(),
--    resolved_at DATETIME NULL,
--    FOREIGN KEY (student_id) REFERENCES students(student_id),
--    FOREIGN KEY (category_id) REFERENCES fault_categories(category_id)
--);

--INSERT INTO blocks (block_name) VALUES
--('A Blok'),
--('B Blok');

--INSERT INTO floors (block_id, floor_number) VALUES
---- A Blok
--(1,1),(1,2),(1,3),
---- B Blok
--(2,1),(2,2),(2,3);

--INSERT INTO rooms (floor_id, room_number) VALUES
---- A Blok Kat 1 (floor_id = 1)
--(1,101),(1,102),(1,103),(1,104),(1,105),
--(1,106),(1,107),(1,108),(1,109),(1,110),

---- A Blok Kat 2 (floor_id = 2)
--(2,201),(2,202),(2,203),(2,204),(2,205),
--(2,206),(2,207),(2,208),(2,209),(2,210),

---- A Blok Kat 3 (floor_id = 3)
--(3,301),(3,302),(3,303),(3,304),(3,305),
--(3,306),(3,307),(3,308),(3,309),(3,310),

---- B Blok Kat 1 (floor_id = 4)
--(4,101),(4,102),(4,103),(4,104),(4,105),
--(4,106),(4,107),(4,108),(4,109),(4,110),

---- B Blok Kat 2 (floor_id = 5)
--(5,201),(5,202),(5,203),(5,204),(5,205),
--(5,206),(5,207),(5,208),(5,209),(5,210),

---- B Blok Kat 3 (floor_id = 6)
--(6,301),(6,302),(6,303),(6,304),(6,305),
--(6,306),(6,307),(6,308),(6,309),(6,310);

--INSERT INTO fault_categories (category_name) VALUES
--('Elektrik'),
--('Su / Tesisat'),
--('Ýnternet'),
--('Temizlik'),
--('Diðer');

--INSERT INTO users (username, password, role) VALUES
---- temizlikçiler
--('ayse.demir','1234','cleaner'),
--('fatma.kaya','1234','cleaner'),

---- öðrenciler
--('mehmet.kaya','1234','student'),
--('ali.yilmaz','1234','student'),
--('zeynep.sahin','1234','student'),
--('elif.demir','1234','student');

--INSERT INTO cleaners (user_id, first_name, last_name, phone, assigned_block_id) VALUES
--(1,'Ayþe','Demir','05551234567',1), -- A blok
--(2,'Fatma','Kaya','05557654321',2); -- B blok

--INSERT INTO students (user_id, first_name, last_name, room_id) VALUES
--(3,'Mehmet','Kaya',1),
--(4,'Ali','Yýlmaz',2),
--(5,'Zeynep','Þahin',3),
--(6,'Elif','Demir',4);

