# SkillAI Backend API

A modular **.NET 10** backend platform that helps students discover their ideal tech track, assess their skills, follow AI-generated learning roadmaps and projects, and climb a gamified leaderboard.

---

## فكرة المشروع (Project Idea)

**SkillAI** هي منصة ذكية بتساعد أي طالب أو متعلم عايز يدخل مجال البرمجة والتقنية ومش عارف يبدأ منين، أو عارف المجال بس مش عارف مستواه الحقيقي ولا إيه الخطوة الجاية.

الرحلة جوه المنصة بتمشي بشكل بسيط وممتع:
1. **تحديد التراك المناسب (Favorite Track Test):** لو الطالب لسه محتار بين الـ Tracks (زي Backend, Frontend, AI...)، بيدخل اختبار بسيط كل إجابة فيه ليها أوزان بتحسب أكتر تراك مناسب ليه وترتّبهم له كنسب مئوية.
2. **اختيار الـ Career وتقييم المستوى (Career Assessment):** بعد ما يختار الـ Career بتاعه، بياخد اختبار عشوائي من بنك الأسئلة (Question Bank) المرتبط بمهارات الـ Career ده. النظام بيحسب درجته (`MyScore` من `TotalScore`) ويحدد مستواه الحقيقي (من `Beginner` لحد `GrandMaster`).
3. **خارطة طريق ومشاريع بالذكاء الاصطناعي (AI Roadmap & Projects):** بناءً على وقته اليومي ومستواه ومهاراته الحالية ومهارات الـ Career، المنصة بتتواصل مع خدمة AI خارجية ترجّع له **Roadmap Task** ومشروع عملي (**Project**).
4. **تسليم المشاريع وتقييم الكود:** لما الطالب يخلّص المشروع، بيبعت رابط الـ Repo، وخدمة الـ AI بتقيّم جودة الكود (`CodeQuality`) وتحدد المهارات اللي الطالب أتقنها فعلياً عشان تتعلّم `Completed`.
5. **نظام النقاط والمنافسة (Gamification & Standing):** أي إنجاز بيكسب الطالب نقاط (`XP`) — زي الدخول اليومي، كسر أعلى Streak، نتيجة التقييم، جودة المشروع، إكمال مهارة حسب صعوبتها، والوصول لمستوى جديد. كل قواعد النقاط دي قابلة للتعديل من لوحة تحكم الأدمن (`PointSettings`). وفي النهاية يقدر الطالب يشوف ترتيبه في الـ **Standing (Leaderboard)** على مستوى الكل أو حسب الـ Track أو الـ Career أو المستوى.

---

## Solution Architecture

| Project | Responsibility |
| :--- | :--- |
| **`SkillAI.Api`** | Host, DI registration, `GlobalExceptionMiddleware`, `appsettings.json`, Scalar/OpenAPI |
| **`SkillAI.Presentation`** | API Controllers, authorization, FluentValidation checks, rate limiting (`LoginPolicy` on `UserController`) |
| **`SkillAI.Services`** | Business logic, specifications, Mapperly mappers, `AiDeveloperService` (typed `HttpClient`), OTP/Email/File services |
| **`SkillAI.ServicesAbstraction`** | Service interfaces and custom exceptions |
| **`SkillAI.Persistence`** | `ApplicationDbContext`, EF Core configurations, migrations, repositories, `UnitOfWork`, JSON seed data |
| **`SkillAI.Core`** | Domain entities and repository/specification abstractions |
| **`SkillAI.Shared`** | DTOs, Enums, FluentValidation validators, configuration setting classes |
| **`SkillAI.Test`** | Test project |

---

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- **SQL Server** (LocalDB, Express, or full instance)
- A [Resend](https://resend.com/) account (for HTML OTP emails)
- *(Optional)* External AI Developer API service URL (required only for AI-powered endpoints)

### 1. Clone the Repository
```bash
git clone https://github.com/AmmanoeielIbrahim/SkillAI.git
cd SkillAI
```

### 2. Configure Secrets & Settings
Before running the app, configure your secrets using **User Secrets** (`UserSecretsId` is already configured in `SkillAI.Api.csproj`), environment variables, or `appsettings.Development.json`.

| Key Path | Required | Description |
| :--- | :---: | :--- |
| `ConnectionStrings:DefaultConnection` | Yes | SQL Server connection string (defaults to local `Skill_AI.DB`) |
| `JWT:Issuer` | Yes | Token issuer URL (e.g., `https://localhost:7042`) |
| `JWT:Audience` | Yes | Frontend origin/audience |
| `JWT:SecretKey` | Yes | Strong symmetric key (**32+ characters**) for HMAC-SHA256 signing |
| `JWT:ExpirationInMinutes` | Yes | Access token lifetime in minutes (must be `> 0`, e.g., `60`) |
| `Otp:Secret` | Yes | Secret key used for HMAC-SHA256 hashing of OTP codes (throws on startup if missing) |
| `Resend:ApiKey` | Yes | API key from Resend for sending HTML OTP emails |
| `Resend:From` | Yes | Verified sender email address in Resend |
| `Admin:Email` | Yes* | Seeded Admin account email (also used as OTP recipient in Development if set) |
| `Admin:Password` | Yes* | Strong password matching Identity rules (upper, lower, digit, symbol) |
| `Admin:PhoneNumber` | Optional | Admin phone number |
| `Admin:UserName` | Yes* | Admin username |
| `Admin:FirstName` | Yes* | Admin first name |
| `Admin:LastName` | Yes* | Admin last name |
| `Admin:birthDate` | Optional | Admin birth date |
| `AiDeveloper:BaseUrl` | Optional | Base URL of the external AI service (required for AI endpoints) |
| `AiDeveloper:GenerateRoadmapEndpoint` | Optional | Default: `api/roadmap/generate` |
| `AiDeveloper:EvaluateProjectEndpoint` | Optional | Default: `api/projects/evaluate` |
| `AiDeveloper:GenerateAssessmentQuestionsEndpoint` | Optional | Default: `api/questions/assessment/generate` |
| `AiDeveloper:GenerateTrackQuestionsEndpoint` | Optional | Default: `api/questions/track-recommendation/generate` |
| `AiDeveloper:TimeoutInSeconds` | Optional | HTTP client timeout in seconds (default: `60`) |

*\*If `Admin:Email` or `Admin:Password` is empty, automatic Admin seeding is skipped.*

#### Example using `dotnet user-secrets`
```bash
dotnet user-secrets --project SkillAI.Api set "JWT:SecretKey" "YOUR_STRONG_SECRET_KEY_AT_LEAST_32_CHARS"
dotnet user-secrets --project SkillAI.Api set "JWT:ExpirationInMinutes" "60"
dotnet user-secrets --project SkillAI.Api set "Otp:Secret" "YOUR_STRONG_OTP_HMAC_SECRET"
dotnet user-secrets --project SkillAI.Api set "Resend:ApiKey" "re_xxxxxxxxx"
dotnet user-secrets --project SkillAI.Api set "Resend:From" "noreply@yourdomain.com"
dotnet user-secrets --project SkillAI.Api set "Admin:Email" "admin@skillai.local"
dotnet user-secrets --project SkillAI.Api set "Admin:Password" "Admin@123!"
dotnet user-secrets --project SkillAI.Api set "Admin:UserName" "admin"
dotnet user-secrets --project SkillAI.Api set "Admin:FirstName" "SkillAI"
dotnet user-secrets --project SkillAI.Api set "Admin:LastName" "Admin"
dotnet user-secrets --project SkillAI.Api set "AiDeveloper:BaseUrl" "https://your-ai-service.example.com"
```

### 3. Restore, Apply Migrations & Run
```bash
dotnet restore
dotnet ef database update --project SkillAI.Persistence --startup-project SkillAI.Api
dotnet run --project SkillAI.Api
```

> On startup, `DataSeeding` applies pending migrations, seeds roles (`User`, `Admin`), the Admin account, `PointSettings`, and (in `Development`) sample tracks, careers, skills, questions, users, assessments, roadmap tasks, and projects from `SkillAI.Persistence/Data/SeedData/`.

### 4. API Documentation
In `Development`, interactive **Scalar** docs are enabled at:
- `https://localhost:7042/scalar/v1`
- OpenAPI JSON: `https://localhost:7042/openapi/v1.json`

---

## AI Developer API Integration

SkillAI delegates intelligent generation and evaluation tasks to an external AI service via `AiDeveloperService` (typed `HttpClient` registered in `Program.cs` using `AiDeveloperSettings`).

If `AiDeveloper:BaseUrl` is not configured, calling any AI-backed endpoint returns HTTP `400 Bad Request` with a clear configuration message.

```mermaid
flowchart LR
    Client["Client / Admin"] --> Backend["SkillAI Backend API"]
    Backend -->|"POST api/roadmap/generate"| AI["External AI Service"]
    Backend -->|"POST api/projects/evaluate"| AI
    Backend -->|"POST api/questions/assessment/generate"| AI
    Backend -->|"POST api/questions/track-recommendation/generate"| AI
    AI -->|"JSON Response"| Backend
    Backend --> DB[("SQL Server")]
```

### 1. Generate Roadmap Task & Project
- **Called by:** `POST /api/RoadmapTasks` (Student — blocked if the student already has an unfinished task)
- **External AI Endpoint:** `POST {BaseUrl}/api/roadmap/generate`
- **Request Body (`AiGenerateRoadmapRequest`):**
```json
{
  "dailyHours": 2.0,
  "userLevel": 3,
  "career": {
    "id": "guid",
    "name": "Backend Developer"
  },
  "careerSkills": [
    {
      "skillId": "guid",
      "skillName": "ASP.NET Core",
      "requiredLevel": 4
    }
  ],
  "userSkills": [
    {
      "skillId": "guid",
      "skillName": "C#",
      "status": 2
    }
  ]
}
```
- **Expected Response (`AiGenerateRoadmapResponse`):**
```json
{
  "roadmapTask": {
    "title": "Build RESTful APIs with ASP.NET Core",
    "totalWeeks": 3,
    "skillIds": ["guid"]
  },
  "project": {
    "title": "Task Manager API",
    "description": "Build a secure multi-user task manager REST API.",
    "requirements": "JWT auth, EF Core, CRUD endpoints, validation."
  }
}
```

### 2. Evaluate Submitted Project
- **Called by:** `POST /api/Projects/Submit` (Student — blocked if the project was already submitted)
- **External AI Endpoint:** `POST {BaseUrl}/api/projects/evaluate`
- **Request Body (`AiEvaluateProjectRequest`):**
```json
{
  "repoUrl": "https://github.com/user/repo",
  "userLevel": 3,
  "userDailyHours": 2.0,
  "roadmapTask": {
    "id": "guid",
    "title": "Build RESTful APIs with ASP.NET Core",
    "totalWeeks": 3,
    "skillIds": ["guid"]
  },
  "project": {
    "id": "guid",
    "title": "Task Manager API",
    "description": "Build a secure multi-user task manager REST API.",
    "requirements": "JWT auth, EF Core, CRUD endpoints, validation."
  }
}
```
- **Expected Response (`AiEvaluateProjectResponse`):**
```json
{
  "codeQuality": 87.5,
  "aiComments": "Clean structure and solid error handling. Consider adding unit tests.",
  "skillIds": ["guid"]
}
```
> SkillAI saves `codeQuality` and `aiComments`, marks each valid skill in `skillIds` as `Completed` in `UserSkills`, and awards XP from `PointSettings` (`ProjectCodeQualityPerPercent` + skill difficulty bonus).

### 3. Generate Assessment Question Bank (Admin)
- **Called by:** `POST /api/QuestionCareerAssessment/Generate`
- **External AI Endpoint:** `POST {BaseUrl}/api/questions/assessment/generate`
- **Request Body (`AiGenerateAssessmentQuestionsRequest`):**
```json
{
  "questionsPerSkill": 3,
  "skills": [
    { "id": "guid", "name": "Entity Framework Core" },
    { "id": "guid", "name": "SQL Server" }
  ]
}
```
- **Expected Response (`AiGenerateAssessmentQuestionsResponse`):**
```json
{
  "questions": [
    {
      "content": "Which EF Core method disables change tracking for read-only queries?",
      "explanationAnswer": "AsNoTracking() skips snapshot tracking for better read performance.",
      "score": 20,
      "skillId": "guid",
      "answers": [
        { "content": "AsNoTracking()", "isCorrect": true },
        { "content": "Include()", "isCorrect": false }
      ]
    }
  ]
}
```

### 4. Generate Track Recommendation Questions (Admin)
- **Called by:** `POST /api/QuestionFavoriteTrack/Generate`
- **External AI Endpoint:** `POST {BaseUrl}/api/questions/track-recommendation/generate`
- **Request Body (`AiGenerateTrackQuestionsRequest`):**
```json
{
  "questionsCount": 5,
  "tracks": [
    {
      "id": "guid",
      "title": "Backend Development",
      "description": "APIs, databases, and server-side architecture."
    }
  ]
}
```
- **Expected Response (`AiGenerateTrackQuestionsResponse`):**
```json
{
  "questions": [
    {
      "content": "Which activity sounds most exciting to you?",
      "options": [
        {
          "content": "Designing databases and APIs",
          "weights": [
            { "trackId": "guid", "points": 5 }
          ]
        }
      ]
    }
  ]
}
```

---

## API Overview

- **Auth & User (`/api/User`):** `Register`, `Login`, `Logout`, `RefreshToken`, `VerfiedAccount`, `ResendOtp`, `ForgetPassword`, `ResetPassword`, `Profile`, `ProfileImage` (upload/delete)
- **Student & Standing (`/api/Student`):** `GET/PUT` profile, `PUT /career/{careerId}`, cached `GET /Standing` (filter by `TrackId`, `CareerId`, `Level`; sort by `XP` or `Level`)
- **Favorite Track Test (`/api/FavoriteTrack`):** `POST` create, `GET` test, `DELETE`, `POST /Submit`, `GET /Recomendtions_Tracks`
- **Career Assessment (`/api/CareerAssessment`):** `POST` create (10-day cooldown), `GET` all/by id, `POST /Submit` (calculates `MyScore`/`TotalScore`, level, and XP)
- **Roadmap Tasks (`/api/RoadmapTasks`):** `POST` create via AI, `GET` all/by id
- **Projects (`/api/Projects`):** `GET` all/by id, `POST /Submit` via AI
- **My Skills (`/api/MySkills`):** `GET /completed`, `GET /in-progress`, `POST /add`, `PUT /{skillId}/status`, `DELETE /remove/{skillId}`
- **Admin Endpoints:**
  - `/api/Tracks`, `/api/Careers`, `/api/Skills`, `/api/Resources`
  - `/api/PointSettings` (`GET` all/by id, `PUT /{id}`)
  - `/api/QuestionCareerAssessment` (CRUD + `POST /Generate`)
  - `/api/QuestionFavoriteTrack` (CRUD + `POST /Generate`)

---

## Database Schema (ERD)

Split into 4 focused diagrams for clarity. Every entity and column matches the current EF Core models in `SkillAI.Core/Models`.

### 1. Identity & Gamification
```mermaid
erDiagram
    User ||--o| Profile : "has"
    User ||--o| RefreshToken : "owns"
    Profile ||--o{ UserAchievement : "earns"
    Achievement ||--o{ UserAchievement : "awarded"

    User {
        guid Id PK
        string FirstName
        string LastName
        string UserName
        string Email
        string AvatarUrl
        date BirthDate
        datetime CreatedAt
    }

    Profile {
        guid UserId PK,FK
        guid CareerId FK
        int DailyMinutes
        int XP
        decimal ProgressPercentage
        string Level
        int StreakCount
        int MaxStreak
        date LastLogin
    }

    RefreshToken {
        guid Id PK
        guid UserId FK
        string TokenHash
        datetime ExpiresAt
    }

    Achievement {
        guid Id PK
        string Title
        string Description
    }

    UserAchievement {
        guid UserId PK,FK
        guid AchievementId PK,FK
        datetime EarnedAt
    }

    PointSetting {
        guid Id PK
        string Key
        string Name
        string Description
        decimal Points
        bool IsActive
        datetime UpdatedAt
    }
```

### 2. Catalog & Skill Assessments
```mermaid
erDiagram
    Track ||--o{ Career : "contains"
    Career ||--o{ CareerSkill : "requires"
    Skill ||--o{ CareerSkill : "required_in"
    Skill ||--o{ Resource : "has"
    Skill ||--o{ UserSkill : "tracked_as"
    Profile ||--o{ UserSkill : "tracks"

    Skill ||--o{ Question : "tested_by"
    Question ||--o{ Answer : "has"
    Profile ||--o{ Assessment : "takes"
    Assessment ||--o{ AssessmentAnswer : "contains"
    Question ||--o{ AssessmentAnswer : "asked_in"
    Answer ||--o{ AssessmentAnswer : "chosen_in"

    Track {
        guid Id PK
        string Title
        string Description
    }

    Career {
        guid Id PK
        guid TrackId FK
        string Name
    }

    Skill {
        guid Id PK
        string Name
        string Description
        int GainPoints
        string Difficulty
    }

    CareerSkill {
        guid CareerId PK,FK
        guid SkillId PK,FK
        string RequiredLevel
    }

    UserSkill {
        guid UserId PK,FK
        guid SkillId PK,FK
        string Status
    }

    Resource {
        guid Id PK
        guid SkillId FK
        string Title
        string Url
        string Difficulty
        string Type
        int DurationMinutes
        string Provider
    }

    Question {
        guid Id PK
        guid SkillId FK
        string Content
        string ExplanationAnswer
        int Score
        bool IsActive
        datetime CreatedAt
    }

    Answer {
        guid Id PK
        guid QuestionId FK
        string Content
        bool IsCorrect
    }

    Assessment {
        guid Id PK
        guid UserId FK
        datetime StartedAt
        datetime FinishedAt
        int TotalScore
        int MyScore
    }

    AssessmentAnswer {
        guid Id PK
        guid AssessmentId FK
        guid QuestionId FK
        guid AnswerId FK
    }
```

### 3. Favorite Track Recommendation
```mermaid
erDiagram
    Profile ||--o| AssessmentAttempt : "attempts"
    AssessmentAttempt ||--o{ CareerAssessmentAnswer : "contains"
    CareerQuestion ||--o{ QuestionOption : "has"
    CareerQuestion ||--o{ CareerAssessmentAnswer : "asked_in"
    QuestionOption ||--o{ CareerAssessmentAnswer : "selected_in"
    QuestionOption ||--o{ OptionTrackWeight : "scores"
    Track ||--o{ OptionTrackWeight : "weighted_for"
    AssessmentAttempt ||--o{ RecommendedTrack : "produces"
    Track ||--o{ RecommendedTrack : "recommended"

    AssessmentAttempt {
        guid Id PK
        guid UserId FK
        datetime StartedAt
        datetime FinishedAt
    }

    CareerQuestion {
        guid Id PK
        string Content
        bool IsActive
        datetime CreatedAt
    }

    QuestionOption {
        guid Id PK
        guid CareerQuestionId FK
        string Content
    }

    OptionTrackWeight {
        guid QuestionOptionId PK,FK
        guid TrackId PK,FK
        int Points
    }

    CareerAssessmentAnswer {
        guid Id PK
        guid AssessmentAttemptId FK
        guid CareerQuestionId FK
        guid QuestionOptionId FK
    }

    RecommendedTrack {
        guid AssessmentAttemptId PK,FK
        guid TrackId PK,FK
        int TotalPoints
        decimal MatchPercentage
    }
```

### 4. Roadmap Tasks & Projects
```mermaid
erDiagram
    Profile ||--o{ RoadmapTask : "assigned"
    RoadmapTask }o--o{ Skill : "covers"
    RoadmapTask ||--o| Project : "has"

    RoadmapTask {
        guid Id PK
        guid UserId FK
        string Title
        int TotalWeeks
        datetime StartedAt
        datetime FinishedAt
    }

    Project {
        guid Id PK
        guid TaskId FK
        string Title
        string Description
        string Requirements
        string SubmittedRepoUrl
        datetime SubmittedAt
        decimal CodeQuality
        string AiComments
    }
```

---

## Tools & Technologies

- **Framework:** ASP.NET Core (`.NET 10.0`)
- **Database & ORM:** SQL Server + Entity Framework Core `10.0.16`
- **Authentication & Authorization:** ASP.NET Core Identity + JWT Bearer (`Microsoft.AspNetCore.Authentication.JwtBearer`, `System.IdentityModel.Tokens.Jwt` `8.25.0`)
- **Validation:** FluentValidation `12.2.0`
- **Object Mapping:** Riok.Mapperly `5.0.0-next.15`
- **Email Service:** Resend `0.32.0` (HTML OTP templates)
- **API Documentation:** `Microsoft.AspNetCore.OpenApi` + Scalar (`Scalar.AspNetCore` `2.18.7`)
- **Caching & Performance:** `IMemoryCache` (OTP & Standing leaderboard caching), Response Compression, EF Core Split Queries
- **Patterns & Security:** Specification Pattern, Generic Repository & Unit of Work, Rate Limiting, HMAC-SHA256 OTP hashing, SHA-256 refresh token hashing
