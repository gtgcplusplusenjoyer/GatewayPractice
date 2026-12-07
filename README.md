# Microservices Demo 

Это простая реализация микросервисов с API Gateway на Ocelot. Два сервиса - `AgeService` (порт 5001) и `NameService` (порт 5002) - скрыты за шлюзом `Gateway` (порт 5000), который подписывает запросы заголовком `ApiGateway: Signed`, а сервисы пускают только подписанные запросы.

## Запуск

Запустите 3 проекта в трех терминалах, в указанном ниже порядке:

```bash
cd AgeService  && dotnet run --launch-profile http
cd NameService && dotnet run --launch-profile http
cd Gateway     && dotnet run --launch-profile http
```

## Тестовые запросы

```bash
# Через шлюз — работает
curl "http://localhost:5000/api/age?age=30"     # "User age - 30"
curl "http://localhost:5000/api/name?name=Ivan" # "Ivan"

# Напрямую в сервис — 403 Forbidden
curl -i "http://localhost:5001/api/age?age=30"