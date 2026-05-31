# 🎯 C# & Web Technologies Class Projects

Welcome to your central repository for academic coursework in **Visual Programming with C#** and **Web Technologies**! This repository is organized to help you easily manage, track, and showcase all your laboratory sessions, homework, and class projects.

---

## 📂 Repository Structure

The repository is divided into two primary sections corresponding to your courses:

| Folder | Course focus | Key Technologies |
| :--- | :--- | :--- |
| **[🖥️ Visual Programming](file:///C:/Users/gokro/Documents/GitHub/CSharp/VisualProgramming/README.md)** | Desktop and GUI applications | C#, Windows Forms, WPF, XAML, .NET Core Console |
| **[🌐 Web Technologies](file:///C:/Users/gokro/Documents/GitHub/CSharp/WebTechnologies/README.md)** | Modern web applications and APIs | ASP.NET Core, MVC, Web APIs, HTML5, CSS3, JavaScript |

---

## 🛠️ Environment Prerequisites

To successfully build and run projects in this repository, ensure you have the following installed on your machine:

1. **[Visual Studio 2022 (Community Edition)](https://visualstudio.microsoft.com/vs/)**
   * Make sure to check the following workloads during installation:
     * `.NET desktop development` (for WinForms & WPF)
     * `ASP.NET and web development` (for Web Technologies)
2. **[.NET 8.0 SDK or later](https://dotnet.microsoft.com/download)**
   * Provides the CLI tools for compiling, building, and running C# programs.
3. **[Git](https://git-scm.com/)**
   * For version control and pushing your code to GitHub.

---

## 🚀 Common Commands Cheatsheet

Here are the essential commands you'll use throughout your courses when using the terminal:

```powershell
# Create a new Console Application
dotnet new console -o VisualProgramming/Lab01-Basics

# Create a new Windows Forms Application
dotnet new winforms -o VisualProgramming/Project01-Calculator

# Create a new ASP.NET Core Web API
dotnet new webapi -o WebTechnologies/Project02-ECommerceAPI

# Restore dependencies
dotnet restore

# Run the project in the current directory
dotnet run

# Run with hot-reloading (ideal for web projects)
dotnet watch
```

---

## 📝 Best Practices for Class Projects

* **Use Clean Commit Messages:** Commit after completing a logical chunk of work (e.g., `git commit -m "feat: complete UI design for Lab 1"`).
* **Don't Commit Build Artifacts:** A comprehensive `.gitignore` is already set up to ignore compiled `bin/`, `obj/`, and IDE-specific folder settings (`.vs/`).
* **Document Each Project:** Create a short `README.md` inside each project subfolder explaining the assignment requirements and how you solved them.

---

*Happy Coding! 🚀 Keep building amazing things!*
