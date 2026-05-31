# 🖥️ Visual Programming with C#

This directory is dedicated to your **Visual Programming with C#** class projects, labs, and assignments. 

Visual programming in C# primarily involves building GUI (Graphical User Interface) applications and console tools. Here, you will store your Windows Forms, WPF, and basic C# console applications.

---

## 📂 Suggested Directory Structure

For each assignment or project, create a new subfolder in this directory. For example:
- `Lab01-Basics/` - Introduction to C# syntax and basic console programs.
- `Project01-Calculator/` - A simple Windows Forms/WPF calculator application.
- `Assignment01-CalculatorUI/` - Windows Forms application showcasing UI controls.

---

## 🛠️ Getting Started with GUI Apps

### 1. Windows Forms (WinForms)
*   **What it is:** The classic, event-driven framework for building Windows desktop apps.
*   **Key Concepts:** Toolbox controls (Buttons, TextBoxes, Labels), Event Handlers (e.g., `button1_Click`), Layout Containers, and Dialogs.

### 2. Windows Presentation Foundation (WPF)
*   **What it is:** A modern framework that uses **XAML** (eXtensible Application Markup Language) for designing user interfaces and C# for business logic.
*   **Key Concepts:** Data Binding, MVVM (Model-View-ViewModel) pattern, Styles and Templates, and Vector-based graphics.

---

## 🚀 How to Run/Build Your Projects

### Using Visual Studio:
1. Double-click the `.sln` (Solution) file to open the project in **Visual Studio**.
2. Press `F5` or click the **Start** button in the top menu bar to compile and run your application in debug mode.
3. Build for release via `Build > Build Solution` (`Ctrl+Shift+B`).

### Using .NET CLI:
If you prefer using the command line or VS Code:
```bash
# Navigate to the project directory containing the .csproj file
cd VisualProgramming/YourProjectName

# Run the project
dotnet run

# Build the project
dotnet build
```

---

## 📚 Useful Resources
- [Microsoft C# Documentation](https://docs.microsoft.com/en-us/dotnet/csharp/)
- [Windows Forms Documentation](https://docs.microsoft.com/en-us/dotnet/desktop/winforms/)
- [WPF Documentation](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/)
