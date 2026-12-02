# Product Management System - Lab 08

**Student:** Zoha Irfan (25-ST-058)
**Class:** BS Software Engineering (3rd Semester, B), PTUT Lahore
**Course:** Software Modeling Technologies (LAB)
**Submitted to:** Sir Umar Hayat

## About this project
This is my Lab 08 project for the SMT course. It is a product management system
built with **ASP.NET Core Razor Pages**. Unlike Lab 07, the SQL code is not
written inside the pages. All database work is placed in a separate
**repository class** (`ProductRepository`), and the pages only call its methods.
Product photos are uploaded with the help of a separate service class.

## Features
- List products with photo, title, brand, price, quantity and status
- Search products by title
- Add a product with a photo upload (validated by the image service)
- Edit a product (photo can be changed) and view its details
- Delete a product (its photo file is also deleted)

## How to run
1. Run `database.sql` in SQL Server / LocalDB to create the database and sample data.
2. Open the `ProductStore` project and run it with `dotnet run`.

## Database
- Database name: `ProductStoreDB`
- Table: `dbo.products`
- Connection string is saved in `appsettings.json` with the name `DefaultConnection`.
