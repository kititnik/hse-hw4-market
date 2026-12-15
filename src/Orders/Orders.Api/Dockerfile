FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Orders/Orders.Domain/Orders.Domain.csproj src/Orders/Orders.Domain/
COPY src/Orders/Orders.Application/Orders.Application.csproj src/Orders/Orders.Application/
COPY src/Orders/Orders.Infrastructure/Orders.Infrastructure.csproj src/Orders/Orders.Infrastructure/
COPY src/Orders/Orders.Api/Orders.Api.csproj src/Orders/Orders.Api/
RUN dotnet restore src/Orders/Orders.Api/Orders.Api.csproj

COPY src/Orders/ src/Orders/
RUN dotnet publish src/Orders/Orders.Api/Orders.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

COPY --from=build /app .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Orders.Api.dll"]
