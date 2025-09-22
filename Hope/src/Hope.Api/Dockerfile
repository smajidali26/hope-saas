# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files
COPY ["src/Hope.Api/Hope.Api.csproj", "src/Hope.Api/"]
COPY ["src/Hope.Application/Hope.Application.csproj", "src/Hope.Application/"]
COPY ["src/Hope.Infrastructure/Hope.Infrastructure.csproj", "src/Hope.Infrastructure/"]
COPY ["src/Hope.Core/Hope.Core.csproj", "src/Hope.Core/"]

# Restore dependencies
RUN dotnet restore "src/Hope.Api/Hope.Api.csproj"

# Copy source code
COPY . .

# Build application
WORKDIR "/src/src/Hope.Api"
RUN dotnet build "Hope.Api.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "Hope.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Create non-root user
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

# Copy published app
COPY --from=publish /app/publish .

# Create directories for logs and keys
RUN mkdir -p logs keys

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=5s --retries=3 \
  CMD curl -f http://localhost:8080/health/live || exit 1

# Expose ports
EXPOSE 8080 8081

# Set entry point
ENTRYPOINT ["dotnet", "Hope.Api.dll"]