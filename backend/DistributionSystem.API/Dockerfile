
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files
COPY ["DistributionSystem.API/DistributionSystem.API.csproj", "DistributionSystem.API/"]
COPY ["DistributionSystem.Application/DistributionSystem.Application.csproj", "DistributionSystem.Application/"]
COPY ["DistributionSystem.Domain/DistributionSystem.Domain.csproj", "DistributionSystem.Domain/"]
COPY ["DistributionSystem.Infrastructure/DistributionSystem.Infrastructure.csproj", "DistributionSystem.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "DistributionSystem.API/DistributionSystem.API.csproj"

# Copy source code
COPY . .

# Publish API
WORKDIR /src/DistributionSystem.API
RUN dotnet publish "DistributionSystem.API.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "DistributionSystem.API.dll"]
