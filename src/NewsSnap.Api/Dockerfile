# Stage 1: Build and publish the API
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy shared build configuration
COPY Directory.Build.props global.json ./

# Copy project files for dependency restoration
COPY src/NewsSnap.Domain/NewsSnap.Domain.csproj src/NewsSnap.Domain/
COPY src/NewsSnap.Application/NewsSnap.Application.csproj src/NewsSnap.Application/
COPY src/NewsSnap.ML/NewsSnap.ML.csproj src/NewsSnap.ML/
COPY src/NewsSnap.Infrastructure/NewsSnap.Infrastructure.csproj src/NewsSnap.Infrastructure/
COPY src/NewsSnap.Api/NewsSnap.Api.csproj src/NewsSnap.Api/

# Restore dependencies
RUN dotnet restore src/NewsSnap.Api/NewsSnap.Api.csproj

# Copy source code and publish
COPY src/ src/

RUN dotnet publish src/NewsSnap.Api/NewsSnap.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Stage 2: Run the API
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

# Install wget for Docker Compose health checks
RUN apt-get update \
    && apt-get install -y --no-install-recommends wget \
    && rm -rf /var/lib/apt/lists/*

# Copy published application
COPY --from=build /app/publish .

# Configure HTTP port
ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

# Run as a non-root user
USER $APP_UID

# Start the API
ENTRYPOINT ["dotnet", "NewsSnap.Api.dll"]