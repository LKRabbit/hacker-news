# Hacker News  

A full-stack project built with **ASP.NET Core 8 (API)** and **Angular 20 (UI)** that integrates with the Hacker News API. The solution includes an API backend, a modern Angular UI frontend, and automated tests with **xUnit**.  

---

## 🚀 Tech Stack  

- **Backend (API):** ASP.NET Core 8, C#  
- **Frontend (UI):** Angular 20, TypeScript  
- **Testing:** xUnit (for API)  
- **IDE Recommendation:** Visual Studio 2022 for API, VS Code or WebStorm for UI  

---

## 📂 Project Structure  

```
hacker-news/
│
├── HackerNewsApi/                  # ASP.NET Core 8 backend
│   ├── HackerNewsApi/              # API project
│   ├── HackerNewsApiTest/          # xUnit test project
│
├── HackerNews-Ui/                  # Angular 20 frontend
│   ├── src/                        # Angular app source code
│   └── angular.json
│
└── README.md
```

---

## ⚙️ Prerequisites  

Before starting, make sure you have installed:  

- [Visual Studio 2022](https://visualstudio.microsoft.com/) with **ASP.NET Core cross-platform development** workload  
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)  
- [Node.js (LTS)](https://nodejs.org/) (required for Angular)  
- [Angular CLI 20](https://angular.dev/)  

---

## ▶️ Running the Project  

### 1. Start the API  

1. Open the solution `HackerNews.sln` in **Visual Studio 2022**  
2. Set **HackerNews.Api** as the startup project  
3. Run the project (`F5` or Debug → Start Debugging)  
4. The API will start at:  

   ```
   https://localhost:7024
   ```

---

### 2. Start the UI  

1. Open a terminal in the `HackerNews-Ui` folder  
2. Install dependencies:  

   ```bash
   npm install
   ```
3. Start the Angular dev server:  

   ```bash
   ng serve
   ```
4. Navigate to:  

   ```
   http://localhost:4200
   ```

> Make sure the API is running (`https://localhost:7024`) before starting the UI.  

---

## 🧪 Running Tests 

### API Tests (xUnit) 

The API project includes unit tests written with **xUnit**. To run the tests:  

```bash
dotnet test
```

This will execute all test cases inside the `HackerNews.Tests` project.  

---

### UI Tests (Jasmine/Karma)  

The UI project includes unit tests written with **Jasmine/Karma**. To run the tests:  

```bash
ng test
```

This will launch the Angular testing environment and execute all test specs.  

## 📖 API & UI Interaction  

- The Angular frontend (`http://localhost:4200`) communicates with the .NET API (`https://localhost:7024`)  
- Ensure both are running concurrently for full functionality  

---

## 📌 Notes  

- You may need to configure **CORS** in the API if requests are blocked from the UI.  
- For production deployment, configure environment variables in Angular (`environment.ts`) to match your hosted API URL.  

---

## 📜 License  

This project is licensed under the MIT License.  
