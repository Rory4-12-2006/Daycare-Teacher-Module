-- Creates the DaycareTeacherDB database with made-up sample data.
-- It never changes an existing database: if DaycareTeacherDB is already there, it stops.
-- To start again, delete DaycareTeacherDB first and then run this file.

SET NOCOUNT ON;
USE master;
GO

IF DB_ID('DaycareTeacherDB') IS NOT NULL
BEGIN
    PRINT 'DaycareTeacherDB already exists. Nothing was changed.';
    SET NOEXEC ON;
END
GO

CREATE DATABASE DaycareTeacherDB;
GO
USE DaycareTeacherDB;
GO

-- These are the 7 tables the teacher module uses. The full team project has 17.

CREATE TABLE MANAGER (
    MANAGER_ID INT PRIMARY KEY,
    F_NAME     VARCHAR(50)  NOT NULL,
    L_NAME     VARCHAR(50)  NOT NULL,
    USER_NAME  VARCHAR(50)  NOT NULL UNIQUE,
    PASSWORD   VARCHAR(255) NOT NULL,
    PHONE_NUM  VARCHAR(20)  NOT NULL,
    EMAIL      VARCHAR(50)  NOT NULL
);

CREATE TABLE TEACHER (
    TEACHER_ID     INT PRIMARY KEY,
    F_NAME         VARCHAR(50)  NOT NULL,
    L_NAME         VARCHAR(50)  NOT NULL,
    QUALIFICATIONS VARCHAR(255),
    HIRING_DATE    DATE,
    USER_NAME      VARCHAR(50)  NOT NULL UNIQUE,
    PASSWORD       VARCHAR(255) NOT NULL,   -- iterations.salt.hash, see PasswordHasher.cs
    PHONE_NUM      VARCHAR(20)  NOT NULL,
    EMAIL          VARCHAR(50)  NOT NULL,
    SCHEDULE       VARCHAR(255),
    MANAGER_ID     INT REFERENCES MANAGER(MANAGER_ID) ON DELETE SET NULL ON UPDATE CASCADE
);

CREATE TABLE CLASS (
    CLASS_ID    INT PRIMARY KEY,
    CLASS_TITLE VARCHAR(100),
    CAPACITY    INT,
    BUILDING    VARCHAR(50),
    FLOOR       INT,
    ROOM        VARCHAR(50),
    MANAGER_ID  INT REFERENCES MANAGER(MANAGER_ID) ON DELETE SET NULL ON UPDATE CASCADE
);

CREATE TABLE CHILD (
    CHILD_ID        INT PRIMARY KEY,
    F_NAME          VARCHAR(50) NOT NULL,
    L_NAME          VARCHAR(50) NOT NULL,
    DOB             DATE        NOT NULL,
    GENDER          CHAR(1)     NOT NULL,
    ENROLLMENT_DATE DATE        NOT NULL,
    ACCOUNT_STATUS  VARCHAR(20)
);

CREATE TABLE TEACHER_CLASS (
    TEACHER_ID INT REFERENCES TEACHER(TEACHER_ID),
    CLASS_ID   INT REFERENCES CLASS(CLASS_ID),
    PRIMARY KEY (TEACHER_ID, CLASS_ID)
);

CREATE TABLE CHILD_CLASS (
    CHILD_ID INT REFERENCES CHILD(CHILD_ID) ON DELETE CASCADE ON UPDATE CASCADE,
    CLASS_ID INT REFERENCES CLASS(CLASS_ID) ON DELETE CASCADE ON UPDATE CASCADE,
    PRIMARY KEY (CHILD_ID, CLASS_ID)
);

-- One record per child per day, shared by attendance and the daily report.
CREATE TABLE DAILY_RECORD (
    CHILD_ID                   INT REFERENCES CHILD(CHILD_ID) ON DELETE CASCADE ON UPDATE CASCADE,
    RECNUM                     INT,
    DATE_RECORDED              DATE NOT NULL,
    CHECK_IN_TIME              VARCHAR(20),
    CHECK_OUT_TIME             VARCHAR(20),
    NAP_START_TIME             VARCHAR(20),
    NAP_END_TIME               VARCHAR(20),
    FOOD_PROTEIN               VARCHAR(50),
    FOOD_CARBS                 VARCHAR(50),
    FOOD_FRUITS_AND_VEGETABLES VARCHAR(50),
    MOOD                       VARCHAR(50),
    ACTIVITY_NOTES             VARCHAR(255),
    PRIMARY KEY (CHILD_ID, RECNUM),
    UNIQUE (CHILD_ID, DATE_RECORDED)
);
GO

-- Sample data. All people, phone numbers and emails are made up.

-- The manager cannot log in here: this module has no admin screens.
INSERT INTO MANAGER VALUES
(1, 'Demo', 'Manager', 'demo.manager', 'not-used', '000-0001', 'manager@example.com');

INSERT INTO TEACHER VALUES
(1, 'Demo', 'Teacher One', 'BSc Early Childhood Education', '2023-09-01', 'teacher1',
 '600000.aXf8l8c6w6TGEny/EwxDpA==.tw5tWJhRYkNyLfr2uaUCuKcdqAcVci/YA85Za5E+jrk=', '000-0002', 'teacher1@example.com', 'Sun-Thu 8:00-15:00', 1),
(2, 'Demo', 'Teacher Two', 'BA Education', '2024-02-01', 'teacher2',
 '600000.I/EHlZarUcD6meZXK/F8gw==.E3VMy7tCS9/OMhnlzEEP3+xK7CLsLHBjGls9sGD9VtQ=', '000-0003', 'teacher2@example.com', 'Sun-Thu 9:00-16:00', 1);

INSERT INTO CLASS VALUES
(1, 'Butterflies', 15, 'A', 1, '101', 1),
(2, 'Little Stars', 12, 'A', 1, '102', 1),
(3, 'Sunflowers', 15, 'B', 2, '201', 1);

INSERT INTO CHILD VALUES
(1, 'Adam',  'Sample', '2021-03-14', 'M', '2024-09-01', 'Active'),
(2, 'Laila', 'Sample', '2021-07-02', 'F', '2024-09-01', 'Active'),
(3, 'Omar',  'Sample', '2020-11-20', 'M', '2024-09-01', 'Active'),
(4, 'Nour',  'Sample', '2021-01-09', 'F', '2024-10-01', 'Active'),
(5, 'Yara',  'Sample', '2020-12-25', 'F', '2024-10-01', 'Active'),
(6, 'Karim', 'Sample', '2021-05-30', 'M', '2025-01-15', 'Active');

INSERT INTO TEACHER_CLASS VALUES (1, 1), (1, 2), (2, 3);
INSERT INTO CHILD_CLASS VALUES (1, 1), (2, 1), (3, 2), (4, 2), (5, 3), (6, 3);

INSERT INTO DAILY_RECORD VALUES
(1, 1, '2025-12-01', '08:05', '14:30', '12:00', '13:00', 'Chicken', 'Rice',  'Carrots', 'Happy', 'Painted with watercolours'),
(2, 1, '2025-12-01', '08:20', '14:45', '12:10', '13:05', 'Eggs',    'Bread', 'Apple',   'Calm',  'Story time');
GO

PRINT 'DaycareTeacherDB is ready.';
GO
SET NOEXEC OFF;
GO
