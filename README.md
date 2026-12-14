# Student Performance Tracker (C# WinForms)

A Windows desktop app for teachers to manage courses and track student grades and attendance. Built with C# and Windows Forms on .NET 8.

## Features

- **Register and log in.** Accounts are saved to a local file.
- **Courses.** Add up to 4 courses, remove them, and rename them through a settings dialog.
- **Students.** Add up to 15 students per course, and edit each student's name, ID, grade and attendance.
- **Statistics.** Calculate the class average grade.
- **Save and report.** Save students to a file and open a report that marks each student Pass or Fail.

## What it shows

- Multiple forms and navigation between them
- Controls created at runtime (buttons and labels added from code)
- Event handling, including `FormClosed` events to return to the previous screen
- Reading and writing files with `File`, `FileStream` and `StreamWriter`

## Tech

C# · .NET 8 · Windows Forms

## Run

Open `UniProject.sln` in Visual Studio 2022 and press **F5**, or run:

```bash
dotnet run --project UniProject.csproj
```

Register a username and password first, then log in.

> This is a university project. Passwords are stored as plain text in a local file and should not be used for real accounts.
