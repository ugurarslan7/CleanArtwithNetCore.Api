# Clean Architecture Web API

A product and category API on .NET 10. The business rules sit in the centre and do not depend on the database or the message bus.

```mermaid
flowchart LR
    Api[Apı<br/>controllers, filters] --> Application
    Api --> Persistence[Persistence<br/>EF Core, SQL Server]
    Api --> Bus[Bus<br/>MassTransit, RabbitMQ]
    Persistence --> Application[Application<br/>services, contracts]
    Bus --> Application
    Application --> Domain[Domain<br/>entities, events]
```

Every arrow is a project reference. `Application` defines interfaces such as `IProductRepository` and `IServiceBus`, and the outer projects implement them.

## Where to look

- **An event after each new product.** [`ProductService`](Application/Features/Products/ProductService.cs) saves the product and publishes `ProductAddedEvent`. It only sees `IServiceBus`; MassTransit stays in the [`Bus`](Bus) project.
- **Audit dates in one place.** An EF Core [interceptor](Persistence/Interceptors/AuditDbContextInterceptor.cs) fills in the created and updated dates on save.
- **One response shape.** Services return [`ServiceResult`](Application/ServiceResult.cs), and a global exception handler turns unexpected errors into the same format.

## Run it

You need the .NET 10 SDK, SQL Server and RabbitMQ.

1. Start RabbitMQ:

   ```
   docker run -d -p 5672:5672 -p 15672:15672 rabbitmq:management
   ```

2. The settings expect SQL Server and RabbitMQ on `localhost`. If yours run elsewhere, change `ConnectionStrings:SqlServer` and `ServiceBusOption:Url` in `Apı/appsettings.Development.json`.

3. Create the database and start the API:

   ```
   dotnet tool install --global dotnet-ef
   dotnet ef database update --project Persistence --startup-project Apı
   dotnet run --project Apı --launch-profile https
   ```

Swagger opens at https://localhost:7209/swagger. The `Apı` folder is spelled with a Turkish dotless ı.

## Authentication

Reading is open to everyone. Creating, updating and deleting products and categories (`POST`, `PUT`, `PATCH`, `DELETE`) needs a JWT bearer token, otherwise the API answers `401`.

### Get a token for local testing

.NET ships a tool that creates development tokens and keeps the signing key in your user secrets, outside the repository:

```
dotnet user-jwts create --project Apı
```

It prints a token. In Swagger, press **Authorize** and paste the token without the word `Bearer`. With curl or `Apı/Apı.http`, send it as `Authorization: Bearer <token>`. `dotnet user-jwts list --project Apı` shows the tokens you have made.

The issuer and audiences for these tokens are in `Apı/appsettings.Development.json`. They are not secret; the key is only in your user secrets.

### Configure a real server

Outside Development the API refuses to start until the `Authentication:Schemes:Bearer` section is set. Point it at your identity provider:

```
Authentication__Schemes__Bearer__Authority=https://your-identity-provider
Authentication__Schemes__Bearer__ValidAudiences__0=your-api-audience
```

Set these as environment variables or in a secret store, never in `appsettings.json`.
