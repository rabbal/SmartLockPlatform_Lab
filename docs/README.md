# SmartLockPlatfrom with an MVP mindset

## Running on .NET 11

Use the .NET 11 SDK and run these commands from the repository root.

```sh
dotnet build src/SmartLockPlatform.sln -c Release
dotnet test src/SmartLockPlatform.sln -c Release --no-build
```

Integration tests use a PostgreSQL 17 container by default. To run without Docker, set
`SMARTLOCK_TEST_POSTGRES` to an Npgsql connection string for a disposable PostgreSQL
server. The test role needs permission to connect to the `postgres` database and create
databases. Each fixture creates and drops its own database. Tests generate their own
signing key and substitute a fake MQTT client.

### API and MQTT services

Set `ConnectionStrings__Npgsql` to a local lab database. The API applies migrations
at startup and seeds a demo administrator. Keep this environment isolated.
Provide a random `Authentication__SigningKey` of at least 32 UTF-8 bytes.
Use the same secret across instances and restarts to keep tokens valid. Supply your
AutoMapper license key through `AutoMapper__LicenseKey`. Keep secrets out of Git.

For a temporary development key and an HTTP-only run in a local shell, use

```sh
export Authentication__SigningKey="$(openssl rand -base64 32)"
dotnet run --project src/SmartLockPlatform.Host --launch-profile http
```

Open [Swagger](http://localhost:5062/swagger) in development. To exercise the MQTT
bridge, start a lab broker with WebSockets on `ws://localhost:8083/mqtt` and run
`dotnet run --project src/SmartLockPlatform.Mqtt --launch-profile http` in another
terminal. The API calls the bridge on port 5298.

Build either container using `src` as the build context.

```sh
docker build -f src/SmartLockPlatform.Host/Dockerfile -t smartlock-host src
docker build -f src/SmartLockPlatform.Mqtt/Dockerfile -t smartlock-mqtt src
```

## Architecture

### C4 Model

![Context Diagram](./smart_lock_platform.c4model.context.PNG)
![Container Diagram](./smart_lock_platform.c4model.container.v1.PNG)
![Container Diagram](./smart_lock_platform.c4model.container.porposal.PNG)

### Domain Model
![Class Diagram](./domain_model.PNG)


### Communication with Smart Locks

We are using MQTT as a standard and lightweight pub/sub messaging protocol for Internt of Things. After investigating of the shelf brokers, we decided to pick Emqx as a scalable and reliable solution. For first version there is SmartLockPlatform.Mqtt application that its instances are responsible to be as a clients of broker to publish unlock message and receiving status messages from locks. 

### Authentication & Authorization

Nowadays it's crucial to have a standard implementation of OAuth2 and OpendID Connect as IDP to protected our API and allow access them by other systems on behalf of our customers. By the way, in first version we have in house JWT auth mechanism. In terms of authorization, we are using resource-based authorization mechanism in ASP.NET Core though implementing custom AuthorizationPolicyProvider and related requirements.

### Exception Handling

We are using global exception handling to deal with unhandled exception and log them via built in logging system with serilog provider. Actually we adopted Problem Details standard approach to provide error responses for clients.

### Validation

Validations are performed in different contexts. For input validation we are using built in annotations in .NET on top of our incomming requests` DTOs. Regarding business validation, we are checking some of them inside command handlers which they are great places for performing validations related to our use-cases such as preventing adding locks with duplicate uuid. Our domain model also follows always valid strategy and forces to modify state of objects with valid data.

### Testing

We are using xUnit and FluentAssertion for unit and integration testing as test framework and assertion tool. In addition, ASP.NET Core supports integration tests using unit test frameworks and test web host and in-memory test server which we are using this infrastructure.



