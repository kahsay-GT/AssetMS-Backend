-- =====================================================================
-- AssetMS Database Setup Script for PostgreSQL
-- =====================================================================
-- This script creates the database and user for the AssetMS application.
-- Run this as the postgres superuser before starting the application.
--
-- Usage:
--   psql -U postgres -f database-setup.sql
--
-- Or from psql prompt:
--   \i database-setup.sql
-- =====================================================================

-- Create database
CREATE DATABASE assetms
    WITH 
    OWNER = postgres
    ENCODING = 'UTF8'
    LC_COLLATE = 'en_US.UTF-8'
    LC_CTYPE = 'en_US.UTF-8'
    TABLESPACE = pg_default
    CONNECTION LIMIT = -1;

COMMENT ON DATABASE assetms IS 'Asset Management System database';

-- Optional: Create a dedicated application user (recommended for production)
-- Uncomment and modify credentials as needed:
--
-- CREATE USER assetms_app WITH PASSWORD 'your_secure_password_here';
-- GRANT ALL PRIVILEGES ON DATABASE assetms TO assetms_app;

-- =====================================================================
-- After running this script:
-- 1. Update connection string in appsettings.Development.json
-- 2. Run EF Core migrations: dotnet ef database update
-- 3. Start the API with --seed to populate sample data
-- =====================================================================
