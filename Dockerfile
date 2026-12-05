# syntax=docker/dockerfile:1

# Build with the SDK pinned in global.json (10.0.4xx); it compiles the net8.0 projects.
# The runtime stage below stays on ASP.NET Core 8, the framework the app targets.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first to leverage layer caching
COPY global.json Directory.Build.props ./
COPY src/Identity.Api/Identity.Api.csproj src/Identity.Api/
COPY src/Identity.Application/Identity.Application.csproj src/Identity.Application/
COPY src/Identity.Domain/Identity.Domain.csproj src/Identity.Domain/
COPY src/Identity.Infrastructure/Identity.Infrastructure.csproj src/Identity.Infrastructure/
RUN dotnet restore src/Identity.Api/Identity.Api.csproj

COPY src/ src/
RUN dotnet publish src/Identity.Api/Identity.Api.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
USER app
ENTRYPOINT ["dotnet", "Identity.Api.dll"]
