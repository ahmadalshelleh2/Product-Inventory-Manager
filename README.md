# Product Inventory Manager

## Overview
Product Inventory Manager is a C# console application for managing products in a small store or warehouse.
It allows users to add, view, search, update, and delete products. The application saves product data locally in a JSON file.

## Features
- Add products with a unique ID, name, price, and quantity.
- View all products.
- Search for a product by ID.
- Update a product's name, price, and quantity.
- Delete a product after confirmation.
- Validate user input and display helpful messages.
- Save and load products using a local JSON file.
## Requirements
- .NET 10 SDK

## How to Run
Clone the repository:
```bash
git clone https://github.com/ahmadalshelleh2/Product-Inventory-Manager.git
```
Open the project folder and run the application:
```bash
cd Product-Inventory-Manager
dotnet run
```

## Data Storage
Products are saved in a local `products.json` file in the application's output directory, such as `bin/Debug/net10.0` when running in Debug mode.
The data file is not included in the repository. Removing the output directory also removes the data file stored there.