# Lost-and-found-things-
Lost and found things project in c# .net 
+94
-9
Lines changed: 94 additions & 9 deletions


Original file line number	Diff line number	Diff line change
@@ -1,31 +1,37 @@
This is a college project for a site called Lost And Found. It is a website made in C# using entity framework. The purpose of the website is to have a place where people can report founding or losing things in order be reclaimed.
# Lost And Found
A college project for a website where people can report lost or found items so they can be reclaimed. Built with ASP.NET Core MVC and Entity Framework Core.
## Screenshots
![Captură de ecran 2025-05-20 040257](https://github.com/user-attachments/assets/674f3581-d7fb-48f5-9776-c5da737c89eb)
It is a relatively simple webiste. It is based on posts.
Any visitor can see the items on the website but can access the details of the post in order to contact the user (via email).
The site is based on posts. Any visitor can browse items, but you need an account to see post details and contact the poster via email.
![Captură de ecran 2025-05-20 040325](https://github.com/user-attachments/assets/31564089-8c7a-4d18-9eca-9a6191a15724)

![Captură de ecran 2025-05-20 040335](https://github.com/user-attachments/assets/e2a18b38-1e00-483d-a2f7-961d68297c2a)

![Captură de ecran 2025-05-20 040358](https://github.com/user-attachments/assets/a9b4e9f1-3c5e-4d65-a110-0f72aaadd03b)

If you want to contact anyone or are just looking for more details then you must create an account.
![Captură de ecran 2025-05-20 040412](https://github.com/user-attachments/assets/374a3bc7-10de-4f12-9529-64167ce14314)

Each user has a profile that is customizable.
Each user has a customizable profile.
![Captură de ecran 2025-05-20 040445](https://github.com/user-attachments/assets/348bad66-1661-4e6a-b18e-af2a5638a2a6)

![Captură de ecran 2025-05-20 040521](https://github.com/user-attachments/assets/3170f225-e9f4-4a88-83e1-9ceb1f1b5b44)

The post creation consists of a simple known procedure of post creation: a title, descirption and an item must be specified in order to have an eligible post.
To create a post you need a title, description, and at least one item.
![Captură de ecran 2025-05-20 040625](https://github.com/user-attachments/assets/9db5c44d-cea2-4b35-92e1-99ff1b8bd339)

People can also report posts, people and bugs which are reviewed by admins.
Users can report posts, other users, and bugs. Admins review these reports and can manage categories, roles, and bans.
![Captură de ecran 2025-05-20 040724](https://github.com/user-attachments/assets/8e67c685-a376-4eb7-9bf3-93eaaffd8454)

![Captură de ecran 2025-05-20 040733](https://github.com/user-attachments/assets/8a598621-b235-49d6-b600-cffa0b3a4ac5)

The admins can also add categories, roles... etc.
![Captură de ecran 2025-05-20 040742](https://github.com/user-attachments/assets/fa4dd040-74aa-4315-a591-56e024042675)

![Captură de ecran 2025-05-20 040756](https://github.com/user-attachments/assets/9f23365f-3e8f-4f40-bf01-9556cf011ed2)
@@ -35,3 +41,82 @@ The admins can also add categories, roles... etc.
![Captură de ecran 2025-05-20 040832](https://github.com/user-attachments/assets/57590abc-d2ee-4510-93de-ef1edd9ba19a)

![Captură de ecran 2025-05-20 040846](https://github.com/user-attachments/assets/bbfa756d-e47f-4106-bf6e-6767bad4c7e2)
## Tech Stack
- **Framework:** ASP.NET Core 9.0 (MVC)
- **ORM:** Entity Framework Core 9.0 with SQLite
- **Auth:** ASP.NET Core Identity with cookie-based authentication
- **Image uploads:** Cloudinary
- **Frontend:** Razor views, Bootstrap 5, Font Awesome, jQuery
## Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- A [Cloudinary](https://cloudinary.com/) account (free tier works fine)
## Getting Started
### 1. Clone the repo
```bash
git clone https://github.com/Theodor908/LostAndFound.git
cd LostAndFound
```
### 2. Set up your environment variables
The app reads its secrets from `appsettings.json`. You need to replace the `API_SECRET` placeholders with your actual values:
- **TokenKey** — any long random string (used for JWT signing)
- **CloudName**, **ApiKey**, **ApiSecret** — from your Cloudinary dashboard
You can either edit `appsettings.json` directly for local development, or use [.NET User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets) to keep them out of the repo:
```bash
dotnet user-secrets init
dotnet user-secrets set "TokenKey" "your-random-token-key-here"
dotnet user-secrets set "CloudinarySettings:CloudName" "your-cloud-name"
dotnet user-secrets set "CloudinarySettings:ApiKey" "your-api-key"
dotnet user-secrets set "CloudinarySettings:ApiSecret" "your-api-secret"
```
### 3. Restore dependencies
```bash
dotnet restore
```
### 4. Run the app
```bash
dotnet run
```
The app will automatically:
- Create the SQLite database and run migrations
- Seed sample users, posts, categories, and photos
Once it's running, open `https://localhost:7110` in your browser.
### Default accounts
| Role | Username | Password |
|------|----------|----------|
| Admin | `admin` | `Pa$$w0rd` |
| Member | *(seeded users from Users.json)* | `Pa$$w0rd` |
## Project Structure
```
Controllers/    → MVC controllers
Services/       → Business logic
Data/           → Repositories and EF Core context
Entities/       → Domain models
Models/         → DTOs
Views/          → Razor templates
Interfaces/     → Service and repository contracts
Helpers/        → Seed data, validators, AutoMapper profiles
Extensions/     → DI registration and Identity config
wwwroot/        → Static assets (CSS, JS, images)
