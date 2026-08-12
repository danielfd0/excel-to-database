# Excel to SQLite Converter (WinForms + Python.NET)

A simple Windows Forms application that converts Excel files (`.xls`, `.xlsx`, `.xlsm`, etc.) into SQLite database files (`.db`).

The application uses **C# (WinForms)** for the user interface and **Python** (pandas + sqlite3) for the actual conversion via **Python.NET**.

---

## Features

- Select an Excel file (all common Excel formats supported)
- Choose the location and name for the new `.db` file
- Automatically creates one SQLite table per Excel sheet
- Adds an `id` column (AUTOINCREMENT) as primary key
- Shows progress while converting
- Error handling with clear messages

---

## Requirements

### Software
- Windows 10 / 11
- .NET Framework 4.7.2 or higher (or .NET 6/8 if you upgraded)
- Python 3.13 must be installed & added to the system PATH
- Visual Studio 2019 / 2022 (for development)

### Python Packages
```bash
pip install pandas openpyxl xlrd