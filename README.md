# 🧑‍🎓 Student Management System

A simple **ASP.NET Core backend** + **Angular frontend** application for managing students.

---

## 📌 Features

- View all students in a table  
- Add, update, or delete students  
- View student details (without exposing SSN)   
- API base URL configurable via `config.json`   

---

## 🛠️ Prerequisites

- [Visual Studio 2022+](https://visualstudio.microsoft.com/) (for backend)  
- [Node.js & npm](https://nodejs.org/) (for frontend)  
- [Angular CLI](https://angular.io/cli) (optional, for `ng serve`)  

---

## 🚀 Backend Setup

1. Clone the repository:  
   ```bash
   git clone <repo-url>
   cd <repo-folder>

2. Open the solution in Visual Studio.
3. Update CORS allowed origins in appsettings.json to match your frontend URL.
4. Run the backend server.
Default URL: https://localhost:7214/api


## 🚀 Frontend Setup

1. Navigate to the frontend folder (if separate) or root project: 
   ```bash
   cd <frontend-folder>

2. Update config.json with your backend API URL:
  ```json
    {
      "apiBaseUrl": "https://localhost:7214/api"
    }
  ```

3. Install dependencies:
  ```bash
    npm install
  ```
4. Run the frontend

   Using angular CLI
     ``` bash
     ng serve
     ```
     Open in browser: http://localhost:4200

   using lite-server
      ```bash
      npm install -g lite-server
      lite-server
      ```
      Open in browser: http://localhost:3000


