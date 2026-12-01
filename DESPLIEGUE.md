# Despliegue con Docker y CI/CD (ASP.NET Core + Angular + SQL Server)

## Servicios (docker compose)

| Servicio | URL local |
|---|---|
| Frontend (Angular + Nginx) | http://localhost:4200 |
| Backend (ASP.NET Core 3.1) | http://localhost:5000/api/customers |
| SQL Server 2019 | interno (red de Docker) |

Levantar manualmente:

```bash
docker compose up -d --build
docker compose ps
docker compose down        # detener
```

Las migraciones de Entity Framework se aplican automáticamente al iniciar el backend (reintenta mientras SQL Server arranca).
SQL Server necesita al menos 2 GB de RAM asignados a Docker.

## Imágenes publicadas (docker pull)

El pipeline publica las imágenes en GitHub Container Registry. Se pueden descargar desde cualquier PC con internet:

```bash
docker pull ghcr.io/pablocaballero78/aspnet-angular-crud-backend:latest
docker pull ghcr.io/pablocaballero78/aspnet-angular-crud-frontend:latest
```

Para levantar todo usando las imágenes publicadas (sin compilar nada):

```bash
docker compose pull
docker compose up -d --no-build
```

## Pipeline (GitHub Actions + runner local)

El workflow `.github/workflows/deploy.yml` se ejecuta **en cada push (commit) a cualquier rama** y también manualmente
(*Actions → Run workflow*). Corre en un runner **self-hosted** instalado en tu máquina, que construye las imágenes, las publica en
ghcr.io (`docker push`), las descarga (`docker pull`) y levanta los servicios localmente.

### Registrar el runner local (una vez por repositorio)

Requisitos: Docker Desktop encendido y `docker compose` disponible en la terminal.

1. En GitHub: **Settings → Actions → Runners → New self-hosted runner** y elige tu sistema operativo.
2. Copia y ejecuta los comandos que muestra GitHub (descargar, `config.cmd`/`config.sh` con el token que te da esa página).
   Usa una carpeta distinta por repositorio, por ejemplo `C:\actions-runners\ASP.NET-Core-Web-API-with-Angular-Basic-Crud`.
3. Inicia el runner con `run.cmd` (Windows) o `./run.sh` (Linux/macOS), o instálalo como servicio.
4. Haz un commit y revisa la pestaña **Actions**: el job `deploy` debe quedar en verde y los contenedores corriendo.

> En Windows, si el runner corre como servicio, la cuenta del servicio necesita acceso a Docker Desktop
> (agrégala al grupo `docker-users`) o ejecuta el runner con `run.cmd` desde tu usuario.
