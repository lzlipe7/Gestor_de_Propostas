Instruções rápidas para migrations:

1) Certifique-se de que a connection string está configurada no WebApi/appsettings.json (DefaultConnection).
2) Do terminal na raiz:
   dotnet tool install --global dotnet-ef --version 7.*
3) Gerar migration:
   dotnet ef migrations add InitialCreate --project Infrastructure --startup-project WebApi --output-dir Migrations
4) Atualizar banco:
   dotnet ef database update --project Infrastructure --startup-project WebApi
