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
