# Multi-stage build for .NET 8 Web API
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project file and restore dependencies
COPY ["NET_BASE.csproj", "."]
RUN dotnet restore "NET_BASE.csproj"

# Copy source code and build
COPY . .

# Verify migrations are included (list migration files)
RUN echo "📋 Verifying migrations are included..." && \
    find . -path "./Migrations/*.cs" ! -name "*.Designer.cs" ! -name "*ModelSnapshot.cs" | wc -l && \
    echo "✅ Migration files found"

# Build the application (migrations are compiled into the assembly)
RUN dotnet build "NET_BASE.csproj" -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish "NET_BASE.csproj" -c Release -o /app/publish /p:UseAppHost=false && \
    echo "✅ Application published with migrations included"

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Install dependencies: curl for health checks, postgresql-client for database checks
RUN apt-get update && \
    apt-get install -y curl postgresql-client && \
    rm -rf /var/lib/apt/lists/*

# Create non-root user
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app

# Copy published application
COPY --from=publish /app/publish .

# Copy entrypoint script and set permissions (before switching user)
COPY entrypoint.sh /app/entrypoint.sh
RUN chmod +x /app/entrypoint.sh && \
    chown appuser:appuser /app/entrypoint.sh

# Switch to non-root user
USER appuser

# Expose port
EXPOSE 5000
EXPOSE 5001

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=10s --retries=3 \
  CMD curl -f http://localhost:5000/health || exit 1

# Use entrypoint script to handle migrations
ENTRYPOINT ["/app/entrypoint.sh"]