\# Update DB:

* Update DefaultConnection in file \\Vaccine.API\\appsettings.json
* Then, run this command:

dotnet ef database update --project "Vaccine.Infrastructure" --startup-project "Vaccine.API"

