# Local Docker Run - Phase 1

```powershell
docker compose -f docker/docker-compose.yml up --build
```

## Verify

- Order Swagger: http://localhost:8081/swagger
- Order health: http://localhost:8081/health/live
- Order PostgreSQL: localhost:5433
- Inventory Swagger: http://localhost:8082/swagger
- Inventory health: http://localhost:8082/health/live
- Inventory PostgreSQL: localhost:5434

Order and Inventory each use a separate PostgreSQL container and database volume. Neither service connects to the other's database.

## Stop

```powershell
docker compose -f docker/docker-compose.yml down
```

To remove all local database data:

```powershell
docker compose -f docker/docker-compose.yml down -v
```
