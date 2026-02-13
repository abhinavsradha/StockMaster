STOCKMASTER (API + BLAZOR) - RUN INSTRUCTIONS
===========================================

This project contains:
- StockMaster.API (Backend Web API)
- StockMaster.Blazor (Frontend UI)

------------------------------------------------------------

REQUIREMENTS
------------
1. Visual Studio 2022
2. .NET 8 SDK
3. SQL Server / LocalDB
4. Git installed

------------------------------------------------------------

STEPS TO RUN THE PROJECT
------------------------

STEP 1: Clone the repository
Open terminal / Git Bash and run:

git clone https://github.com/abhinavsradhha/StockMaster.git

------------------------------------------------------------

STEP 2: Open solution in Visual Studio
Open this file in Visual Studio:

StockMaster.sln

------------------------------------------------------------

STEP 3: Add both projects (If not already added)
In Visual Studio:
1. Right click on Solution
2. Click Add -> Existing Project
3. Add these project files:
   - StockMaster.API/StockMaster.API.csproj
   - StockMaster.Blazor/StockMaster.Blazor.csproj

------------------------------------------------------------

STEP 4: Set Multiple Startup Projects
In Visual Studio:
1. Right click Solution
2. Click Properties
3. Select Startup Project
4. Choose Multiple startup projects
5. Set both projects as "Start":
   - StockMaster.API -> Start
   - StockMaster.Blazor -> Start
6. Click Apply and OK

------------------------------------------------------------

STEP 5: Run the project
Press F5 or click Start button in Visual Studio.

------------------------------------------------------------

OUTPUT
------
1. API Swagger will open in browser
2. Blazor UI will open in browser

------------------------------------------------------------
