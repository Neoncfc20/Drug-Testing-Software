using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;

namespace Testing
{
    internal class DatabaseConstants
    {
        internal static string connectionString = "";
        internal static string createContacts = "Create Table Contacts (FName varchar(30) NOT NULL," +
            "LName varchar(30) NOT NULL, Phone varchar(20), Email varchar(50), Company int NOT NULL, " +
            "PRIMARY KEY (FName,LName), FOREIGN KEY (Company) REFERENCES Customers (ID))";
        internal static string createCustomers = "Create Table Customers (ID int NOT NULL PRIMARY KEY IDENTITY(1,1), " +
            "Name varchar(100) NOT NULL, Address varchar(255), City varchar(30), State varchar(2), Country varchar(30), " +
            "Zip int, Code int)";
        internal static string createEmployees = "_Employees (PrimaryID varchar(30) NOT NULL Primary Key, FName varchar(20) NOT NULL," +
            "LName varchar(20) NOT NULL, SSN varchar(15), License varchar(20), EmployeeID varchar(20), DOB date, " +
            "Homebase int, Shift varchar(20), DOT bit, Code varchar(30), Active Bit NOT NULL, InactiveDate Date, " +
            "FOREIGN KEY(Homebase) REFERENCES Homebases(ID))";
        internal static string createHomebases = "Create Table Homebases (ID int NOT NULL PRIMARY KEY IDENTITY(1,1), " +
            "Name varchar(100) NOT NULL, Company int NOT NULL, Address varchar(255), City varchar(30), State varchar(2), " +
            "Country varchar(30), FOREIGN KEY (Company) REFERENCES Customers (ID))";
        internal static string createPresets = "Create Table Presets (ID int NOT NULL PRIMARY KEY IDENTITY(1,1), " +
            "Name varchar(100) NOT NULL, Percentage int, Total int, AlcoholPercent int, Company int NOT NULL, " +
            "FOREIGN KEY (Company) REFERENCES Customers (ID))";
        internal static string createHP = "Create Table HomebasePresets (Preset int NOT NULL, Homebase int NOT NULL, " +
            "PRIMARY KEY (Preset,Homebase), FOREIGN KEY (Preset) REFERENCES Presets (ID), " +
            "FOREIGN KEY (Homebase) REFERENCES Homebases (ID))";
        internal static string createUsers = "Create Table Users (Email varchar(50) PRIMARY KEY NOT NULL," +
            " Password varchar(64) NOT NULL, Admin Bit NOT NULL, Active Bit NOT NULL)";
        internal static string createRecords = "Create Table PullRecords (ID int NOT NULL PRIMARY KEY IDENTITY(1,1), Company int NOT NULL, " +
            "PullTimestamp timestamp NOT NULL, FOREIGN KEY (Company) REFERENCES Customers (ID))";
        internal static string createPH = "Create Table PulledHomebases (Homebase int NOT NULL, PullID int NOT NULL, " +
            "PRIMARY KEY (Homebase, PullID), FOREIGN KEY (Homebase) REFERENCES Homebases (ID), FOREIGN KEY (PullID) REFERENCES PullRecords (ID))";
        internal static string createPulled = "Create Table EmployeesPulled (EmployeeID varchar(30) NOT NULL, PullID int NOT NULL, " +
            "Position int NOT NULL, PRIMARY KEY (EmployeeID,PullID), FOREIGN KEY (PullID) REFERENCES PullRecords (ID))";
        internal static List<string> contactColumns = new List<string> { "First Name", "Last Name", "Phone Number",
        "Email", "Company"};
        internal static List<string> customerColumns = new List<string> { "Name", "Address", "City", "State", "Country",
        "Zip", "Code"};
        internal static List<string> homebaseColumns = new List<string> { "Name", "Company", "Address", "City", "State",
        "Country"};
        internal static List<string> employeeColumns = new List<string> { "PrimaryID", "First Name", "Last Name", "SSN",
        "Drivers License", "Employee ID", "DOB", "Homebase", "Shift", "Active", "Inactive Date"};
        internal static List<string> userColumns = new List<string> { "Username", "Password", "Email", "Admin" };
        internal static Dictionary<string, List<string>> primaryColumns = new Dictionary<string, List<string>> { 
            { "Contacts", new List<string>(){"FName, LName, Company" } }, {"Customers", new List<string>(){"Name" } },
            {"Employees", new List<string>(){"PrimaryID" } }, {"Homebases", new List<string>(){"Name, Company" } }, 
            {"Presets", new List<string>(){"Name, Company" } }, {"Users", new List<string>(){"Email" } } };
        internal static Dictionary<string, string> foreignKeyQueries = new Dictionary<string, string> {
            { "Contacts,Company", "SELECT ID FROM Customers WHERE Name = "}, { "Homebases,Company", "SELECT ID FROM Customers WHERE Name = "},
            { "Presets,Company", "SELECT ID FROM Customers WHERE Name = "}, { "Employees,Company", "SELECT ID FROM Customers WHERE Name = " },
            { "Employees,Homebase", "SELECT ID FROM Homebases WHERE Name = " }};
        internal static List<string> customerDependentTables = new List<string> { "Contacts", "Employees", "Homebases", "Presets" };
        internal static List<string> importTables = new List<string> { "Contacts", "Customers", "Employees", "Homebases", "Presets", "Users" };
    }
}
