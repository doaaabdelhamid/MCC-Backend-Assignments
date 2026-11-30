create database LibraryDB;
go

use LibraryDB;
go

create table Category (
    CategoryId int identity(1,1) primary key,
    CategoryName nvarchar(100) not null
);

create table Book (
    BookId int identity(1,1) primary key,
    Title nvarchar(200) not null,
    ISBN nvarchar(20)  not null,
    Price decimal(10,2) not null,
    CategoryId int not null,
    constraint FK_Book_Category foreign key (CategoryId)
        references Category(CategoryId)
);

create table Member (
    MemberId int identity(1,1) primary key,
    FullName nvarchar(150) not null,
    Email nvarchar(150) not null,
    Phone nvarchar(20)  null
);

create table Borrowing (
    BorrowingId int identity(1,1) primary key,
    BorrowDate  date not null,
    ReturnDate  date null,
    BookId int not null,
    MemberId int not null,
    constraint FK_Borrowing_Book   foreign key (BookId)   references Book(BookId),
    constraint FK_Borrowing_Member foreign key (MemberId) references Member(MemberId)
);
go


insert into Category (CategoryName) values
('Programming'),
('Science');

insert into Book (Title, ISBN, Price, CategoryId) values
('C# in Depth',             '978-1617294532', 45.50, 1),
('Clean Code',              '978-0132350884', 40.00, 1),
('A Brief History of Time', '978-0553380163', 25.75, 2),
('Cosmos',                  '978-0345539434', 30.00, 2);

insert into Member (FullName, Email, Phone) values
('Ahmed Ali',    'ahmed@example.com',  '01011111111'),
('Sara Mohamed', 'sara@example.com',   '01022222222'),
('Omar Hassan',  'omar@example.com',   '01033333333'),
('Mona Khaled',  'mona@example.com',   '01044444444'),
('Youssef Adel', 'youssef@example.com','01055555555');

insert into Borrowing (BorrowDate, ReturnDate, BookId, MemberId) values
('2026-11-01', '2026-11-15', 1, 1),
('2026-11-05', NULL,         3, 2),
('2026-11-10', '2026-11-20', 2, 3);
go
