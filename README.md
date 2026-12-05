# Solucionario Sistemoso

Proyecto ASP.NET Core MVC en .NET 9 con modelos, controladores y vistas básicos.

El acceso a PostgreSQL se realiza con SQL directo mediante Dapper y Npgsql en `Services/MaterialService.cs`. No se utiliza Entity Framework ni se incluyen migraciones.

## Ejecutar localmente

Requisito: SDK de .NET 9.

```powershell
dotnet restore
dotnet run
```

Para abrir el inicio se necesita una conexión válida en `MaterialService` y las tablas `material` y `etiqueta`. `appsettings.example.json` contiene una configuración básica de logging y hosts que se puede copiar a `appsettings.json`.

## Estructura

- `Models/`: materiales, usuarios, etiquetas y tipos de contenido, con sus propiedades y relaciones.
- `Services/MaterialService.cs`: consultas SQL de materiales y etiquetas; el inicio recibe ambas listas en un objeto anónimo.
- `Controllers/` y `Views/`: controladores y vistas MVC. El CRUD de materiales está pendiente de implementación.
- `wwwroot/css/base.css`: variables y componentes del branding sobre Bootstrap.
- `docs/documentacion.html`: referencia de modelos, diseño de datos, pantallas, branding y contenido Markdown. La persistencia descrita es una referencia pendiente de implementar.

La documentación se abre directamente en el navegador e incluye un editor de Markdown de demostración. Sus diagramas y vista previa requieren Internet. La demostración no guarda datos y las bibliotecas de contenido aún no están integradas en la aplicación MVC.

## Comprobar compilación

```powershell
dotnet build
```
