# Order Processing Platform

Project học backend production architecture theo từng phase.

## Trạng thái hiện tại

- Phase 1: scaffold Clean Architecture cho hai microservice
- Mục tiêu: chạy được Order và Inventory API với PostgreSQL riêng
- Chưa triển khai: RabbitMQ, Worker, Redis, JWT, API Gateway, Payment, Notification

## Cấu trúc

- `src/OrderService`: Order API, Application, Domain, Infrastructure
- `src/InventoryService`: Inventory API, Application, Domain, Infrastructure
- `tests`: Unit và Integration test cho từng service
- `docker`: Docker Compose và container configuration
- `docs`: architecture và development plan
- `.github/workflows`: CI/CD sau khi Phase 1 local ổn định

## Chạy build

```powershell
dotnet build .\OrderProcessingPlatform.sln
```
