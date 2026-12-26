# Phase 1 Development Plan

## Milestone 1: Foundation

1. Scaffold hai API và Clean Architecture projects.
2. Thêm EF Core và PostgreSQL packages.
3. Thiết kế entity và migration riêng cho từng service.
4. Tạo API endpoints.
5. Thêm health checks, Swagger và global exception handling.
6. Thêm Dockerfile và Docker Compose.
7. Build và chạy local.
8. Viết unit test và integration test.
9. Verify API bằng Swagger/Postman.
10. Deploy hai service lên Azure Container Apps.
11. Chỉ sau đó mới bắt đầu Phase 2 với RabbitMQ.

## Order API

- `POST /api/orders`
- `GET /api/orders/{id}`
- `GET /api/orders`
- `PUT /api/orders/{id}/status`

## Inventory API

- `POST /api/inventory/reserve`
- `POST /api/inventory/release`
- `GET /api/inventory/{productId}`

## Entity giới thiệu ban đầu

### Order

- Id: Guid
- Status: Pending | Processing | Completed | Failed | Cancelled
- Items
- CreatedAt
- UpdatedAt

### Inventory

- ProductId
- AvailableQuantity
- ReservedQuantity
- UpdatedAt

## Test strategy

- Unit test: domain rule và application use case.
- Integration test: API và PostgreSQL thực tế.
- Smoke test: Docker Compose health check và Swagger truy cập được.
