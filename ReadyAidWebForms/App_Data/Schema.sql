IF OBJECT_ID('dbo.Users','U') IS NULL
CREATE TABLE dbo.Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    Role NVARCHAR(20) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
IF OBJECT_ID('dbo.Topics','U') IS NULL
CREATE TABLE dbo.Topics (
    TopicId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(300) NULL
);
IF OBJECT_ID('dbo.Lessons','U') IS NULL
CREATE TABLE dbo.Lessons (
    LessonId INT IDENTITY(1,1) PRIMARY KEY,
    TopicId INT NOT NULL,
    Title NVARCHAR(MAX) NOT NULL,
    Summary NVARCHAR(MAX) NULL,
    Content NVARCHAR(MAX) NOT NULL,
    ImagePath NVARCHAR(MAX) NULL,
    VideoUrl NVARCHAR(MAX) NULL,
    IsPublic BIT NOT NULL,
    HasCprTimer BIT NOT NULL,
    DateAdded DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Lessons_Topics_TopicId FOREIGN KEY(TopicId) REFERENCES dbo.Topics(TopicId)
);
IF OBJECT_ID('dbo.Quizzes','U') IS NULL
CREATE TABLE dbo.Quizzes (
    QuizId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(150) NOT NULL,
    Description NVARCHAR(500) NULL,
    LessonId INT NULL,
    IsPublished BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Quizzes_Lessons_LessonId FOREIGN KEY(LessonId) REFERENCES dbo.Lessons(LessonId)
);
IF OBJECT_ID('dbo.QuizQuestions','U') IS NULL
CREATE TABLE dbo.QuizQuestions (
    QuestionId INT IDENTITY(1,1) PRIMARY KEY,
    QuizId INT NOT NULL,
    QuestionText NVARCHAR(500) NOT NULL,
    CONSTRAINT FK_QuizQuestions_Quizzes_QuizId FOREIGN KEY(QuizId) REFERENCES dbo.Quizzes(QuizId)
);
IF OBJECT_ID('dbo.QuizOptions','U') IS NULL
CREATE TABLE dbo.QuizOptions (
    OptionId INT IDENTITY(1,1) PRIMARY KEY,
    QuestionId INT NOT NULL,
    OptionText NVARCHAR(300) NOT NULL,
    IsCorrect BIT NOT NULL,
    CONSTRAINT FK_QuizOptions_QuizQuestions_QuestionId FOREIGN KEY(QuestionId) REFERENCES dbo.QuizQuestions(QuestionId)
);
IF OBJECT_ID('dbo.QuizAttempts','U') IS NULL
CREATE TABLE dbo.QuizAttempts (
    AttemptId INT IDENTITY(1,1) PRIMARY KEY,
    QuizId INT NOT NULL,
    UserId INT NOT NULL,
    Score INT NOT NULL,
    TotalQuestions INT NOT NULL,
    AttemptedAt DATETIME2 NOT NULL,
    CONSTRAINT FK_QuizAttempts_Quizzes_QuizId FOREIGN KEY(QuizId) REFERENCES dbo.Quizzes(QuizId),
    CONSTRAINT FK_QuizAttempts_Users_UserId FOREIGN KEY(UserId) REFERENCES dbo.Users(UserId)
);
IF OBJECT_ID('dbo.QuizAnswers','U') IS NULL
CREATE TABLE dbo.QuizAnswers (
    AnswerId INT IDENTITY(1,1) PRIMARY KEY,
    AttemptId INT NOT NULL,
    QuestionId INT NOT NULL,
    SelectedOptionId INT NOT NULL,
    IsCorrect BIT NOT NULL,
    CONSTRAINT FK_QuizAnswers_QuizAttempts_AttemptId FOREIGN KEY(AttemptId) REFERENCES dbo.QuizAttempts(AttemptId),
    CONSTRAINT FK_QuizAnswers_QuizQuestions_QuestionId FOREIGN KEY(QuestionId) REFERENCES dbo.QuizQuestions(QuestionId),
    CONSTRAINT FK_QuizAnswers_QuizOptions_SelectedOptionId FOREIGN KEY(SelectedOptionId) REFERENCES dbo.QuizOptions(OptionId)
);
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name='IX_Users_Email' AND object_id=OBJECT_ID('dbo.Users')) CREATE UNIQUE INDEX IX_Users_Email ON dbo.Users(Email);
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name='IX_Topics_Name' AND object_id=OBJECT_ID('dbo.Topics')) CREATE UNIQUE INDEX IX_Topics_Name ON dbo.Topics(Name);
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name='IX_QuizAnswers_AttemptId_QuestionId' AND object_id=OBJECT_ID('dbo.QuizAnswers')) CREATE UNIQUE INDEX IX_QuizAnswers_AttemptId_QuestionId ON dbo.QuizAnswers(AttemptId,QuestionId);
