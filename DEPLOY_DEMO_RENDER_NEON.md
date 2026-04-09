# Guía de despliegue: HEI Demo en Render + Neon PostgreSQL

## Credenciales demo por defecto

| Campo    | Valor            |
|----------|------------------|
| Email    | admin@hei.local  |
| Password | Admin123!        |

Estas credenciales se crean automáticamente al arrancar la app por primera vez (seeder).

---

## Paso 1 — Crear base de datos en Neon

1. Ir a [neon.tech](https://neon.tech) y crear cuenta gratuita.
2. Crear un nuevo proyecto (ej. `hei-demo`).
3. En la consola de Neon, copiar el **connection string** en formato:
   ```
   postgresql://user:password@ep-xxxx.us-east-2.aws.neon.tech/dbname?sslmode=require
   ```
4. Guardar ese string — lo usarás en Render.

> **Nota:** Neon usa SSL por defecto. El string para Npgsql debe incluir `?sslmode=require` o en formato largo: `Host=...;Ssl Mode=Require;Trust Server Certificate=true`.

---

## Paso 2 — Subir el repositorio a GitHub

```bash
git init
git add .
git commit -m "HEI Demo - PostgreSQL + Render ready"
git remote add origin https://github.com/TU_USUARIO/hei-demo.git
git push -u origin main
```

---

## Paso 3 — Crear servicio en Render

1. Ir a [render.com](https://render.com) y crear cuenta gratuita.
2. **New → Web Service**.
3. Conectar con GitHub y seleccionar el repositorio `hei-demo`.
4. Configuración del servicio:
   - **Runtime**: Docker
   - **Dockerfile path**: `./Dockerfile`
   - **Plan**: Free

---

## Paso 4 — Variables de entorno en Render

En el panel de Render → Environment, agregar estas variables:

| Variable                            | Valor                                         |
|-------------------------------------|-----------------------------------------------|
| `ConnectionStrings__DefaultConnection` | (pegar el connection string de Neon)       |
| `Jwt__Key`                          | (cadena aleatoria de al menos 32 caracteres)  |
| `Jwt__Issuer`                       | `HEI`                                         |
| `Jwt__Audience`                     | `HEI`                                         |
| `FileStorage__BasePath`             | `/tmp/uploads`                                |
| `ASPNETCORE_ENVIRONMENT`            | `Production`                                  |

> El `PORT` es inyectado automáticamente por Render. El Dockerfile ya lo usa con `${PORT:-8080}`.

---

## Paso 5 — Desplegar

1. Hacer clic en **Deploy**.
2. Render construye la imagen Docker y la despliega.
3. Al arrancar por primera vez, la app aplica las migraciones de PostgreSQL automáticamente y crea el usuario admin.
4. Acceder a la URL pública que Render asigna (ej. `https://hei-demo.onrender.com`).

---

## Paso 6 — Primer login

- Abrir la URL pública.
- Iniciar sesión con `admin@hei.local` / `Admin123!`.

---

## Observaciones importantes

### Filesystem efímero en Render (plan gratuito)
- El disco de Render en plan gratuito **no es persistente**.
- Los archivos subidos a `/tmp/uploads` se pierden en cada redeploy o reinicio.
- Para la demo esto es aceptable. Si se necesita persistencia real, configurar un **Render Disk** (plan pagado) o migrar a Azure Blob Storage / S3.

### Connection string de Neon
- Neon requiere SSL. Si el string directo (`postgresql://...`) no conecta, usar formato largo de Npgsql:
  ```
  Host=ep-xxxx.us-east-2.aws.neon.tech;Database=dbname;Username=user;Password=password;Ssl Mode=Require;Trust Server Certificate=true
  ```

### Plan gratuito de Render
- El servicio se **duerme** tras 15 minutos de inactividad.
- El primer request tras despertar tarda ~30 segundos (cold start).
- Para la demo esto es normal.

### Migraciones
- La app ejecuta `MigrateAsync()` al arrancar. No hace falta ejecutar migraciones manualmente.

---

## Validación local con Docker Compose

Para probar el stack completo en local antes de desplegar:

```bash
docker compose -f docker-compose.demo.yml up --build
```

Abrir http://localhost:8080 y verificar que la app arranca y el login funciona.
