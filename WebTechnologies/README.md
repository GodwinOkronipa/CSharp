# 🌐 Web Technologies

This directory is dedicated to your **Web Technologies** class projects, labs, and assignments.

Web development in C# and modern web technologies typically involves building backends with **ASP.NET Core** (Web APIs, MVC) and frontends using HTML, CSS, JavaScript, or modern frameworks.

---

## 📂 Suggested Directory Structure

For each project, create a new subfolder in this directory. For example:
- `Lab02-StaticWebpage/` - Simple HTML5 & CSS3 layout.
- `Project02-ECommerceAPI/` - ASP.NET Core Web API with Entity Framework Core.
- `Assignment02-RazorPagesApp/` - ASP.NET Core Razor Pages application.

---

## 🛠️ Key Technologies & Frameworks

### 1. ASP.NET Core MVC (Model-View-Controller)
*   **What it is:** A traditional web framework that separates concerns into Model, View, and Controller components.
*   **Key Concepts:** Routing, Controllers, Razor Views (`.cshtml`), ViewModels, and Layouts.

### 2. ASP.NET Core Web API
*   **What it is:** A framework for building RESTful HTTP services that can be consumed by browser frontends (like React, Vue, or vanilla JS) or mobile apps.
*   **Key Concepts:** Controllers, Attribute Routing, JSON Serialization, Dependency Injection, and Swagger/OpenAPI documentation.

### 3. Front-End (HTML/CSS/JS)
*   For frontend-only labs, you can build pure web pages with semantic HTML, beautiful CSS, and dynamic JavaScript.

---

## 🚀 How to Run/Build ASP.NET Core Projects

### Using Visual Studio:
1. Open the `.sln` file in Visual Studio.
2. Select your Web project as the startup project.
3. Press `F5` to build and run. A browser tab will automatically open to `localhost` with your web application running.

### Using .NET CLI:
```bash
# Navigate to the web project directory
cd WebTechnologies/YourWebProject

# Restore packages and run the dev server
dotnet watch run
```
*Note: `dotnet watch run` is incredibly powerful because it automatically recompiles and reloads the browser when you make changes to your C# or HTML/CSS files!*

---

## 📚 Useful Resources
- [ASP.NET Core Documentation](https://learn.microsoft.com/en-us/aspnet/core/)
- [MDN Web Docs (HTML, CSS, JS)](https://developer.mozilla.org/)
- [Entity Framework Core (Database access)](https://learn.microsoft.com/en-us/ef/core/)
