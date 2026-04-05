# 🌍 Countries Manager — C#.NET Windows Forms

A fully functional desktop **Countries Management System** built as a practice project to apply **3-Tier Architecture**, **ADO.NET**, and **OOP** principles in a real Windows Forms application.

---

## ✨ Features

- 📋 ListView with all countries displayed cleanly
- 🔍 Real-time search by country name
- ➕ Add new countries
- ✏️ Edit existing countries
- 🗑️ Delete countries with confirmation dialog
- 📊 Detail panel showing selected country info
- 🎨 Clean modern UI design with styled headers

---

## 🏗️ Architecture

###  3-Tier Architecture
    ┌──────────────────────────────────────────────────┐
    │            PRESENTATION LAYER                    │
    │         Windows Forms (Form1, AddCountry)        │
    │     Handles UI, user input and navigation        │
    └─────────────────────┬────────────────────────────┘
                          │
                          ▼
    ┌──────────────────────────────────────────────────┐
    │           BUSINESS LOGIC LAYER                   │
    │               clsCountries                       │
    │    Manages rules, modes (Add/Update), Save()     │
    └─────────────────────┬────────────────────────────┘
                          │
                          ▼
    ┌──────────────────────────────────────────────────┐
    │            DATA ACCESS LAYER                     │
    │          clsCountriesDataLayer                   │
    │   Connects to SQL Server via ADO.NET, runs SQL   │
    └─────────────────────┬────────────────────────────┘
                          │
                          ▼
    ┌──────────────────────────────────────────────────┐
    │              SQL SERVER DATABASE                 │
    │                  Countries                       │
    └──────────────────────────────────────────────────┘

    ---

## 🛠️ Tech Stack

| Technology | Usage |
|---|---|
| C#.NET | Main programming language |
| Windows Forms | Desktop UI |
| ADO.NET | Database connectivity |
| SQL Server | Database |
| 3-Tier Architecture | Project structure |
| OOP | Code design |

---

## 🗄️ Database Table

**Countries**
| Column | Type |
|---|---|
| CountryID | INT (PK, Identity) |
| CountryName | NVARCHAR(100) |
| Code | NVARCHAR(5) |
| PhoneCode | NVARCHAR(10) |

---

## 🚀 How to Run

1. Clone the repository
2. Open `CountriesMiniProject.sln` in Visual Studio
3. Create the database in SQL Server and run the table script above
4. Update the connection string in `clsDbSettings.cs`
5. Build and run the project

---

## 📚 What I Learned

- How to structure a project using 3-Tier Architecture
- Connecting C# to SQL Server using ADO.NET
- Working with `SqlConnection`, `SqlCommand`, `SqlDataReader`
- Using `DataTable` and `ListView`
- Building a real Windows Forms UI from scratch
- Implementing real-time search using `DataView` and `RowFilter`
- Handling NULL values from the database correctly

---

## 👨‍💻 Author

**Anas Aburshaid**
[GitHub](https://github.com/AnasAburshaid) • [LinkedIn](https://www.linkedin.com/in/anas-aburshaid-950192367/)

---

> ⭐ If you found this project useful, feel free to star it!
