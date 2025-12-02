To run and test my "Freelance Platform" system, the following steps are necessary:
===================================================================================
1. You need to set up project download mysql server, workbench and mysql connect for .net. 

2. After download mysql server and workbench installs mysqldump file to your mysql server local database

 - In my assignment "ID_Heinn_Htet_Zan_ADI" folder, I have included "freelance_platform" SQL file.

 - Please import this "freelance_platform" SQL file into the MySQL Workbench.

3.Add references "MySql.Data" extension to project file.
________________________________________________________________________________________

"How to import self-contained SQL file" into the MySQL Workbench

- Open the MySQL Workbench.
- In the "Server" tab, click on "Data Import".
- Select "Import from Self-Contained File" and locate "freelance_platform" SQL file.
- And then, click "New" of Default Target Schema: in order to create schema and type as "freelance_platform".
- Please go to "Import Progress" tab, and then click "Start Import".
- Then, please refresh SCEMAS under Navigator.

__________________________________________________________________________________________

****Important****

	After importing the "freelance_platform" SQL file, please change to your own MySQL database data source, port, username, and password ‌as necessary in the "DatabaseConnection.cs" class of my project.


private const string Server = "localhost";
private const string Database = "freelance_platform";
private const string Uid = "root";
private const string Password = "";
 


_________________________________________________________________________________________


=======================Run Project from Visual studio=========================

The followings are testing data for my system.


Client
+++++++

Username      -	Alice
Password      -	Password123	



Freelancer
+++++++

Username      -	Phoenix
Password      -	Password123
___________________________________________________________________________________