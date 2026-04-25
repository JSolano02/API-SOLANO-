# MiPrimerAPI

Proyecto hecho en ASP.NET Core Web API, organizado de forma sencilla para un taller universitario.

## Lo que incluye
- API propia de productos
- Conexión a SQL Server LocalDB
- Estructura simple con Controllers, DTOs, Models, Repositories, Services y Data
- Consumo de API externa (ReqRes)
- Swagger para probar los endpoints

## Endpoints principales
### Productos
- GET /api/product
- GET /api/product/{id}
- POST /api/product
- PUT /api/product/{id}
- DELETE /api/product/{id}

### API externa
- GET /api/external/users

## Antes de ejecutar
1. Abre la solución o el proyecto en Visual Studio.
2. Espera que restaure los paquetes NuGet.
3. Revisa el archivo `appsettings.json`.
4. Si vas a probar la API externa, cambia esto:

```json
"ApiKey": "PON_AQUI_TU_API_KEY"
```

por tu API key real de ReqRes.

## Cómo ejecutarlo
- Presiona `F5` o `Ctrl + F5`
- Se abrirá Swagger
- Desde Swagger puedes probar todos los endpoints

## Nota sobre la base de datos
El proyecto usa LocalDB:

```json
Server=(localdb)\\mssqllocaldb;Database=MiApiDbCharlie;Trusted_Connection=True;
```

Además, al iniciar el proyecto se crea la base de datos automáticamente con `EnsureCreated()` y se agregan 3 productos de ejemplo.

## Si el profesor te pide migraciones
Puedes abrir la consola del administrador de paquetes y ejecutar:

```powershell
Add-Migration InitialCreate
Update-Database
```

## Ejemplo para POST /api/product
```json
{
  "name": "Laptop",
  "price": 25000
}
```
