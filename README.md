# ЛР №6. Финал сквозного проекта: Интернет-магазин (Blazor + REST API + EF Core + xUnit + Docker + CI/CD)

## Структура решения (`OnlineStoreSolution.sln`)
- `Lab5_OnlineStoreApi/` — REST API на ASP.NET Core 8 Minimal APIs + EF Core (SQLite) + JWT.
- `Lab6_OnlineStoreBlazor/` — веб-клиент на Blazor Web App (.NET 8, Interactive Server) с полным CRUD и JWT-авторизацией.
- `Lab6_OnlineStore.Tests/` — юнит-тесты (xUnit + Moq) и интеграционные тесты (`WebApplicationFactory<Program>`).
- `docker-compose.yml` — оркестрация контейнеров API + Blazor + том SQLite.
- `.github/workflows/ci.yml` — GitHub Actions пайплайн (restore, build, test, publish, docker build).

## 1. Локальный запуск (без Docker)
Терминал 1 (API):
```bash
cd Lab5_OnlineStoreApi
dotnet user-secrets set "Jwt:SecretKey" "SuperSecretKeyForOnlineStoreLab6_2026_Min32Chars!"
dotnet run
```
Терминал 2 (Blazor-клиент):
```bash
cd Lab6_OnlineStoreBlazor
dotnet run
```
- Swagger API: `http://localhost:5080/swagger`
- Blazor UI: `http://localhost:5090`

## 2. Запуск тестов (xUnit + Moq + WebApplicationFactory)
```bash
dotnet test OnlineStoreSolution.sln --verbosity normal
```

## 3. Запуск в Docker Compose
```bash
docker compose up --build
```
- Blazor UI: `http://localhost:5090`
- Swagger API: `http://localhost:5080/swagger`

## Тестовые учётные записи
- **Администратор:** `admin@store.by` / `Admin123!`
- **Клиент:** `client@store.by` / `Client123!`
