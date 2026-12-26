# Phase 1 Architecture

## Mục tiêu

Xây dựng hai microservice độc lập:

- Order Service quản lý vòng đời đơn hàng.
- Inventory Service quản lý product và tồn kho.

Mỗi service sở hữu PostgreSQL riêng. Trong Phase 1 không có communication trực tiếp giữa hai service.

```mermaid
flowchart LR
    Client[Client / Swagger / Postman] --> OrderApi[Order Service API]
    Client --> InventoryApi[Inventory Service API]
    OrderApi --> OrderDb[(Order PostgreSQL)]
    InventoryApi --> InventoryDb[(Inventory PostgreSQL)]
```

## Clean Architecture

Mỗi service chia thành:

- `Api`: HTTP endpoint, dependency registration, middleware.
- `Application`: use case và orchestration.
- `Domain`: entity, value object, business rule.
- `Infrastructure`: EF Core, PostgreSQL, repository implementation.

Dependency direction: `Api -> Application -> Domain` và `Infrastructure -> Application/Domain`. API không truy cập Database trực tiếp.

## Database-per-Service

- Order Service chỉ kết nối `orderdb`.
- Inventory Service chỉ kết nối `inventorydb`.
- Không có project nào tham chiếu database hoặc entity của service khác.

Lợi ích: service có thể deploy, migration, scale và phát triển độc lập. Chi phí: không có transaction ACROSS database và cần xử lý eventual consistency ở các phase sau.

## Phạm vi chưa triển khai

RabbitMQ, Redis, JWT, API Gateway, worker, payment và notification không nằm trong solution runtime của Phase 1.
