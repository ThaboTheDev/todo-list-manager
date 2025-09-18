# 📝 To-Do List Manager

A simple console-based **To-Do List Manager** in C# that allows you to add, view, mark complete, delete tasks, and save/load them from a JSON file.

---

## 🎯 Goal

Build a basic console app to practice **collections**, **file I/O**, and **basic CRUD** logic in C#.  

---

## 📚 Features

- Add tasks  
- View tasks  
- Mark tasks complete  
- Delete tasks  
- Save/load tasks from JSON file  
- Extensible design for categories, priorities, and due dates  

---

## 🗂️ Project Structure

```c#

TodoApp/
 ├─ Program.cs         // Entry point
 ├─ TaskItem.cs        // Model representing a single task
 ├─ TaskManager.cs     // Business logic (add/delete/update/list)
 ├─ tasks.json         // JSON file for persistence
 └─ README.md
```

---

## ⚙️ How It Works

1. Loads existing tasks from `tasks.json` at startup.  
2. Shows a main menu with options to add/view/mark/delete tasks.  
3. Adds a new task with description (and optional due date/priority).  
4. Lists all tasks with index, status (done/pending), and description.  
5. Marks tasks complete or deletes them based on user input.  
6. Saves tasks to `tasks.json` after each change.  
7. Exits gracefully saving all changes.  

---

## 📝 Tasks JSON Structure Example

```json
[
  {
    "Description": "Buy groceries",
    "IsComplete": false,
    "DueDate": "2025-09-15",
    "Priority": "High"
  },
  {
    "Description": "Finish C# project",
    "IsComplete": true,
    "DueDate": null,
    "Priority": "Low"
  }
]
```

---

## 🎯 Learning Goals

- Practice C# collections and classes

- Work with file I/O and JSON serialization

- Understand CRUD operations in a console app

- Learn to structure small projects with multiple files

---

## 🛠️ Possible Improvements

- Add categories/tags

- Implement search and filtering

- Sort by due date or priority

- Add notifications for overdue tasks

- Export tasks to CSV
# todo-list-manager
