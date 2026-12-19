FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Payments/Payments.Domain/Payments.Domain.csproj src/Payments/Payments.Domain/
COPY src/Payments/Payments.Application/Payments.Application.csproj src/Payments/Payments.Application/
COPY src/Payments/Payments.Infrastructure/Payments.Infrastructure.csproj src/Payments/Payments.Infrastructure/
COPY src/Payments/Payments.Api/Payments.Api.csproj src/Payments/Payments.Api/
RUN dotnet restore src/Payments/Payments.Api/Payments.Api.csproj

COPY src/Payments/ src/Payments/
RUN dotnet publish src/Payments/Payments.Api/Payments.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

COPY --from=build /app .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Payments.Api.dll"]
