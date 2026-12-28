FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=80
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY ["SmartLockPlatform.Mqtt/SmartLockPlatform.Mqtt.csproj", "SmartLockPlatform.Mqtt/"]
RUN dotnet restore "SmartLockPlatform.Mqtt/SmartLockPlatform.Mqtt.csproj"
COPY . .
WORKDIR "/src/SmartLockPlatform.Mqtt"
RUN dotnet publish "SmartLockPlatform.Mqtt.csproj" -c Release --no-restore -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SmartLockPlatform.Mqtt.dll"]
