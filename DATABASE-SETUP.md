# Database Setup Guide

This guide provides instructions for setting up the AssetMS PostgreSQL database.

## Prerequisites

- PostgreSQL 15+ installed and running
- Access to `psql` command-line tool or pgAdmin

---

## Option 1: Import Complete Database (Recommended)

This imports the complete database with schema, migrations history, and sample data.

### Step 1: Create the database

```bash
psql -U postgres -c "CREATE DATABASE assetms;"
```

### Step 2: Import the database

```bash
psql -U postgres -d assetms -f database-export.sql
```

### Step 3: Verify

```bash
psql -U postgres -d assetms -c "\dt"
```

You should see tables: `users`, `roles`, `assets`, `organization_units`, `permissions`, etc.

### Step 4: Test a query

```bash
psql -U postgres -d assetms -c "SELECT COUNT(*) FROM users;"
```

Expected output: `3` (admin, manager, viewer)

---

## Option 2: Let EF Core Migrations Create the Schema

If you prefer to use Entity Framework Core migrations:

### Step 1: Create empty database

```bash
psql -U postgres -c "CREATE DATABASE assetms;"
```

### Step 2: Update connection string

Edit `src/AssetMS.API/appsettings.Development.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=assetms;Username=postgres;Password=YOUR_PASSWORD"
}
```

### Step 3: Run migrations

```bash
cd AssetMS-Backend
dotnet ef database update \
  --project src/AssetMS.Infrastructure \
  --startup-project src/AssetMS.API
```

### Step 4: Seed sample data

```bash
cd src/AssetMS.API
dotnet run -- --seed
```

---

## Connection Details

Default connection string:
```
Host=localhost;Database=assetms;Username=postgres;Password=password
```

**Change the password** in `appsettings.Development.json` if your PostgreSQL uses a different password.

---

## Sample User Accounts

After importing or seeding, you can log in with:

| Role | Email | Password |
|------|-------|----------|
| Administrator | admin@raras.com | Admin@1234 |
| Manager | manager@raras.com | Manager@1234 |
| Viewer | viewer@raras.com | Viewer@1234 |

---

## Troubleshooting

### "database already exists"
Drop and recreate:
```bash
psql -U postgres -c "DROP DATABASE IF EXISTS assetms;"
psql -U postgres -c "CREATE DATABASE assetms;"
```

### "password authentication failed"
Update the password in your connection string or set `PGPASSWORD`:
```bash
export PGPASSWORD=your_postgres_password
```

### "relation already exists"
The export includes `DROP TABLE IF EXISTS` statements. If you still see errors, drop the database and reimport:
```bash
psql -U postgres -c "DROP DATABASE assetms;"
psql -U postgres -c "CREATE DATABASE assetms;"
psql -U postgres -d assetms -f database-export.sql
```

---

## What's Included in the Export

- **Schema**: All tables with indexes, constraints, and foreign keys
- **Sample Data**:
  - 3 users (admin, manager, viewer)
  - 3 roles with permissions
  - 31 permissions across 8 categories
  - Organization hierarchy (3 levels, 8 units)
  - 5 asset categories
  - 7 sample assets with history records
  - 5 sample asset documents (metadata)
  - Audit log entries

**Note:** The actual document files are in the `sample-data/uploads/` folder. Copy them to `src/AssetMS.API/uploads/` after importing the database:

```bash
cp -r sample-data/uploads/ src/AssetMS.API/uploads/
```

---

## Next Steps

After the database is set up:

1. Start the backend API:
   ```bash
   cd src/AssetMS.API
   dotnet run
   ```

2. The API will be available at: `http://localhost:5000`

3. Swagger documentation: `http://localhost:5000/swagger`
