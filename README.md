# Daycare Management: Teacher Module

A Windows desktop app for daycare teachers, written in C# (Windows Forms) with a SQL Server database.

This was a university database team project (Fall 2025). The full system also has Admin, Nurse and Parent parts. This repository has only the teacher part, so those three buttons show a message.

![Attendance screen](screenshots/attendance.png)

## What a teacher can do

- Log in, log out and change their password
- See only the children in their own classes
- Check children in and out for a chosen day
- Write a daily report for each child: meals, nap, mood and notes

![Daily report screen](screenshots/daily-report.png)

## Database

The module uses 7 tables. The full team project has 17.

| Table | What it stores |
|---|---|
| `TEACHER`, `MANAGER` | Staff details |
| `CLASS`, `CHILD` | Classes and children |
| `TEACHER_CLASS`, `CHILD_CLASS` | Who teaches and who attends each class (many-to-many) |
| `DAILY_RECORD` | One record per child per day: attendance, meals, nap, mood and notes |

- Every query uses parameters, so typed text cannot change the SQL (no SQL injection).
- Passwords are saved as salted PBKDF2 hashes, not as plain text.
- Attendance and the daily report share one record per day, and each updates only its own columns.

## How to run it

You need Windows and Visual Studio 2022 with the **.NET desktop development** workload, which includes SQL Server LocalDB.

1. Create the database. In a terminal in this folder:

   ```
   sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i database\setup.sql
   ```

   Or open `database/setup.sql` in SQL Server Management Studio and run it.
2. Open `DayCareCenter.sln` and press **F5**.
3. Choose **Teacher** and log in with `teacher1` or `teacher2`. The password for both is `DemoPass2025`.

All the sample people are made up. To use another SQL Server, change the connection string in `App.config`.

## Code

| File | Job |
|---|---|
| `Form*.cs` | The screens |
| `Controller.cs` | The queries behind each screen |
| `DBManager.cs` | Opens the connection and runs the commands |
| `PasswordHasher.cs` | Hashes and checks passwords |
| `Navigation.cs` | Moves between the screens |

## Team

I am Maryem Hany, and I worked on the teacher module. The database was designed with my team. My teammates' names and parts will be added here.
