# Configuring EFCore:

1. Install Required packages (3) 
2. appsettings.Development.json
    "ConnectionStrings": {
      "DefaultString": "Server = (localdb)\\MSSQLLocalDB; Database = ProjectManagement; Trusted_Connection = true; TrustServerCertificate = true;"
    }

3. Data Folder
4. DbContext Class
5. AppDbContext class registered in Program.cs