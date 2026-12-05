
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["SubscriptionApiService/SubscriptionApiService.csproj", "SubscriptionApiService/"]

RUN dotnet restore "SubscriptionApiService/SubscriptionApiService.csproj"

COPY . .

WORKDIR /src/SubscriptionApiService

RUN dotnet publish "SubscriptionApiService.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SubscriptionApiService.dll"]
