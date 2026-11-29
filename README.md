# Solucionario Sistemoso

Proyecto ASP.NET Core MVC en .NET 9 con Entity Framework Core y PostgreSQL.

## Ejecutar localmente

Requisitos: SDK de .NET 9 y acceso a una base PostgreSQL.

1. Copiar `appsettings.example.json` como `appsettings.json` y completar la cadena de conexion. Seleccionar el puerto y las opciones SSL segun el servidor. Los archivos de configuracion locales estan excluidos de Git para conservar las credenciales fuera del repositorio.
2. Restaurar paquetes y la herramienta local de EF:

   ```powershell
   dotnet restore
   dotnet tool restore
   ```

3. Para una base nueva, revisar y aplicar la migracion inicial:

   ```powershell
   dotnet ef database update
   ```

   Si la base ya tiene tablas, comprobar su compatibilidad y el historial de migraciones antes de aplicar cambios.

4. Iniciar la aplicacion:

   ```powershell
   dotnet run
   ```

Tambien se puede proporcionar la conexion mediante la variable de entorno `ConnectionStrings__DefaultConnection`. No publicar contrasenas en el codigo ni en los commits.

## Estructura

- `Models/`: materiales, usuarios, etiquetas y tipos de contenido.
- `Data/AppDbContext.cs`: mapeo y relaciones de PostgreSQL, incluido el contenido JSON.
- `Migrations/`: migracion inicial, snapshot y script SQL.
- `Controllers/` y `Views/`: controladores y vistas MVC. El CRUD de materiales esta pendiente de implementacion.
- `wwwroot/css/base.css`: variables y componentes del branding sobre Bootstrap.
- `docs/documentacion.html`: referencia de datos, pantallas, branding y contenido Markdown.

La documentacion se abre directamente en el navegador e incluye un editor de Markdown de demostracion. Sus diagramas y vista previa requieren Internet. La demostracion no guarda datos y las bibliotecas de contenido aun no estan integradas en la aplicacion MVC.

## Comprobar compilacion

```powershell
dotnet build
```
