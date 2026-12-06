# Sistema de inventario

Proyecto en desarrollo.

## Configuracion de la API

La API requiere una clave de firma JWT configurada fuera del repositorio. La aplicacion
falla al iniciar si falta `Jwt:Key`.

En desarrollo, configura el valor localmente con User Secrets:

```powershell
cd VentasSiul.API
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "<clave aleatoria segura>"
```

Tambien se puede proporcionar mediante la variable de entorno `Jwt__Key`. No guardes
claves reales en `appsettings*.json` ni en el repositorio.

## Base de datos local

La API usa SQLite y guarda el archivo en `VentasSiul.API/App_Data/ventas-siul.db`.
El archivo se crea al aplicar las migraciones; no se incluye en Git.

Desde la carpeta del proyecto API, restaura la herramienta local de EF Core y aplica
las migraciones SQLite:

```powershell
cd VentasSiul.API
dotnet tool restore
dotnet ef database update --context SqliteApplicationDbContext
dotnet run
```

La primera vez, configura tambien `Jwt:Key` con User Secrets siguiendo los pasos
anteriores. Las migraciones originales de SQL Server se conservan; SQLite tiene su
propio contexto y conjunto de migraciones.

## Crear el administrador inicial

Deten la API si esta en ejecucion. Ejecuta este comando una sola vez desde la raiz
del repositorio; crea el administrador solo si la tabla de usuarios esta vacia:

```powershell
dotnet run --project VentasSiul.API -- --create-admin
```

Ingresa el nombre de usuario, nombre completo y, opcionalmente, correo. La contraseña
se solicita sin mostrarla y debe tener al menos 12 caracteres; luego se pide confirmarla.
El proceso aplica las migraciones SQLite antes de crear la cuenta. Si ya hay cualquier
usuario, termina sin modificar cuentas. Al terminar, inicia la API normalmente con
`dotnet run --project VentasSiul.API`; ese modo requiere la clave JWT configurada.
