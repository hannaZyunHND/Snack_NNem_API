#!/bin/sh
set -e

echo "🚀 Starting .NET API Entrypoint Script..."

# Parse connection string from environment variable
# Format: Host=postgres;Port=5432;Database=iq_dotnet_api;Username=postgres;Password=xxx
CONN_STR="${ConnectionStrings__DefaultConnection}"

# Extract values from connection string
DB_HOST=$(echo "$CONN_STR" | grep -oP 'Host=\K[^;]+' || echo "postgres")
DB_PORT=$(echo "$CONN_STR" | grep -oP 'Port=\K[^;]+' || echo "5432")
DB_NAME=$(echo "$CONN_STR" | grep -oP 'Database=\K[^;]+' || echo "iq_dotnet_api")
DB_USER=$(echo "$CONN_STR" | grep -oP 'Username=\K[^;]+' || echo "postgres")
DB_PASSWORD=$(echo "$CONN_STR" | grep -oP 'Password=\K[^;]+' || echo "${POSTGRES_PASSWORD}")

echo "📋 Database Configuration:"
echo "   - Host: ${DB_HOST}"
echo "   - Port: ${DB_PORT}"
echo "   - Database: ${DB_NAME}"
echo "   - User: ${DB_USER}"
echo "   - ASPNETCORE_ENVIRONMENT: ${ASPNETCORE_ENVIRONMENT:-Production}"

# Wait for PostgreSQL to be ready
echo "⏳ Waiting for PostgreSQL to be ready..."
RETRIES=30
until PGPASSWORD="${DB_PASSWORD}" psql -h "${DB_HOST}" -p "${DB_PORT}" -U "${DB_USER}" -d "postgres" -c '\q' 2>/dev/null || [ $RETRIES -eq 0 ]; do
    echo "⏳ PostgreSQL is unavailable - sleeping... ($RETRIES retries left)"
    RETRIES=$((RETRIES-1))
    sleep 2
done

if [ $RETRIES -eq 0 ]; then
    echo "❌ Failed to connect to PostgreSQL after 60 seconds"
    exit 1
fi

echo "✅ PostgreSQL is ready!"

# Verify migrations are available in the assembly
# echo "📋 Checking available migrations in assembly..."
# if dotnet NET_BASE.dll --help 2>&1 | grep -q "migration" || true; then
#     echo "✅ Application assembly contains migrations"
# else
#     echo "ℹ️  Migrations are embedded in the application assembly"
# fi

# Note: Database migrations are handled automatically by Program.cs
# The application will run Database.Migrate() on startup (lines 192-205)
# This will apply ALL pending migrations that haven't been applied yet
echo "🔄 Database migrations will be applied automatically by the application on startup"
echo "   - All pending migrations will be applied in order"
echo "   - Migrations are embedded in the application assembly"
echo "   - Check logs for migration progress"

echo "🎯 Starting application..."
exec dotnet NET_BASE.dll

