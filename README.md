# ReadyAid – First Aid Learning System

## Project overview
ReadyAid is an ASP.NET Web Forms application developed as a Computer Science academic group project at Asia Pacific University (APU), Malaysia. It includes first aid learning materials, interactive quizzes, and learning progress tracking.

## Technologies
- ASP.NET Web Forms / .NET Framework 4.8
- C#, HTML, CSS and JavaScript
- Microsoft SQL Server / LocalDB
- Visual Studio

## Features
- User registration and authentication
- First aid lessons and CPR timer
- Quiz and question administration
- Quiz attempts, automatic scoring and results
- Member learning progress
- Administrative management

## My contribution – Quizzes & Progress
Saad Hasan Chowdhury (Group 18, Web Applications module)

- Quiz, question and answer management
- Quiz attempt and score calculation functionality
- Result and progress tracking
- SQL Server integration, CRUD operations, functional testing and documentation

Other modules were developed as part of the group project.

## Run locally (Windows)
1. Install Visual Studio with the ASP.NET and web development workload, .NET Framework 4.8 targeting pack, IIS Express, and SQL Server Express LocalDB (MSSQLLocalDB instance).
2. Extract the repository if downloaded as a ZIP. Open `ReadyAidWebForms.sln` in Visual Studio.
3. The included `Web.config` uses Windows integrated authentication against a fresh local database named `ReadyAidPortfolioDB`. Update the connection string for your environment if necessary; do not commit real credentials.
4. Build the solution and start with IIS Express. On startup, the application creates the database (if missing) and runs the included schema and lesson/quiz seed scripts. The SQL identity must have the necessary database creation and initialization permissions.
5. Register a new member account to try the quizzes and progress features.

### Optional local administrator
Before starting Visual Studio and IIS Express, set the user environment variables `READYAID_ADMIN_EMAIL` and `READYAID_ADMIN_PASSWORD` using Windows Environment Variables. Choose a unique password of at least 12 characters. Restart Visual Studio and IIS Express so the new variables are inherited. The application creates an administrator only if no administrator exists and both values are supplied. Use the admin login page. These settings do not reset an existing administrator account. Do not publish or reuse credentials.

## Portfolio copy
This version excludes the original database export, build outputs and user-specific IDE settings. The schema and educational seed data are retained. Default administrator credentials were removed, and local initialization uses a separate database to avoid modifying the original coursework database. The original academic project is unchanged.

This is a local academic demonstration, not a production-ready service or a medically validated first aid resource. The portfolio copy has been statically reviewed; runtime testing in Visual Studio is still required.
