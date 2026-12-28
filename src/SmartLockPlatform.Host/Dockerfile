FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=80
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY ["SmartLockPlatform.Host/SmartLockPlatform.Host.csproj", "SmartLockPlatform.Host/"]
COPY ["SmartLockPlatform.Domain/SmartLockPlatform.Domain.csproj", "SmartLockPlatform.Domain/"]
COPY ["SmartLockPlatform.Application/SmartLockPlatform.Application.csproj", "SmartLockPlatform.Application/"]
COPY ["SmartLockPlatform.Infrastructure/SmartLockPlatform.Infrastructure.csproj", "SmartLockPlatform.Infrastructure/"]
RUN dotnet restore "SmartLockPlatform.Host/SmartLockPlatform.Host.csproj"
COPY . .
WORKDIR "/src/SmartLockPlatform.Host"
RUN dotnet publish "SmartLockPlatform.Host.csproj" -c Release --no-restore -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SmartLockPlatform.Host.dll"]
