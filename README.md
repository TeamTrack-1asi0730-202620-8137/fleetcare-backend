# FleetCare Backend

API REST para la gestión de flotas vehiculares. Está desarrollada con **ASP.NET Core y .NET 10** y organizada por contextos de negocio.

## Despliegue y base de datos

- El backend se despliega en **Render**. El repositorio incluye un `Dockerfile` que configura la API en el puerto `8080` dentro del contenedor.
- La base de datos **MySQL** está alojada en **Railway**. La API accede a ella mediante **Entity Framework Core** y aplica las migraciones pendientes al iniciar.

## Contextos funcionales

| Contexto | Responsabilidad |
|---|---|
| Fleet Management | Administración de flotas y vehículos. |
| Inspection Management | Inspecciones, listas de verificación, resultados y evidencias. |
| Incident Management | Registro, seguimiento y resolución de incidencias. |
| Maintenance Management | Planes de mantenimiento, trabajos realizados y repuestos. |
| Vehicle Operations | Registros de kilometraje y combustible, con indicadores de consumo y costos. |

**IAM** gestiona el acceso de los usuarios. **Administration** mantiene los conductores y los catálogos de talleres, tipos de vehículo y tipos de incidencia.

## Autenticación y Scalar

Los endpoints de la API requieren por defecto un **Bearer token JWT**. Para obtenerlo, inicia sesión con `POST /api/v1/authentication/sign-in` y usa el campo `token` de la respuesta en las solicitudes protegidas.

```http
Authorization: Bearer <token>
```

**Scalar** permite consultar la documentación **OpenAPI** y probar los endpoints con el token. En el código del repositorio, Scalar y OpenAPI se habilitan en el entorno `Development`.

## Ejecución local

Con el SDK de .NET 10, configura `ConnectionStrings__DefaultConnection` con una cadena de conexión MySQL y `TokenSettings__Secret` con un secreto de al menos 32 caracteres. Después, ejecuta desde la raíz del backend.

```bash
dotnet run --launch-profile https
```

Scalar queda disponible en [https://localhost:7003/scalar/v1](https://localhost:7003/scalar/v1).
