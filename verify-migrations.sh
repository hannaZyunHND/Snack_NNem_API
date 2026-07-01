#!/bin/sh
# Script to verify migrations are included in the build
# This can be run during CI/CD or before building Docker image

echo "🔍 Verifying EF Core Migrations..."

# Check if we're in the project directory
if [ ! -f "NET_BASE.csproj" ]; then
    echo "❌ Error: NET_BASE.csproj not found. Please run this script from BE/NET_BASE directory."
    exit 1
fi

# Count migration files (excluding Designer and Snapshot files)
MIGRATION_COUNT=$(find Migrations -name "*.cs" ! -name "*.Designer.cs" ! -name "*ModelSnapshot.cs" 2>/dev/null | wc -l | tr -d ' ')

if [ "$MIGRATION_COUNT" -eq 0 ]; then
    echo "⚠️  Warning: No migration files found in Migrations/ directory"
    exit 1
fi

echo "✅ Found $MIGRATION_COUNT migration file(s)"

# List all migrations
echo "📋 Migration files:"
find Migrations -name "*.cs" ! -name "*.Designer.cs" ! -name "*ModelSnapshot.cs" | sort | while read file; do
    echo "   - $(basename "$file")"
done

# Try to build and verify migrations are compiled
echo ""
echo "🔨 Building project to verify migrations are compiled..."
if dotnet build --no-restore -c Release > /dev/null 2>&1; then
    echo "✅ Build successful - migrations are compiled into assembly"
else
    echo "❌ Build failed - check for errors"
    exit 1
fi

echo ""
echo "✅ Migration verification complete!"

