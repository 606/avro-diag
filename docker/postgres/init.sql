-- Avro.Diagrams Database Initialization
-- This script runs when the PostgreSQL container starts for the first time

-- Create the main database (already created via environment variables)
-- But let's ensure proper extensions are available

-- Enable required PostgreSQL extensions
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
CREATE EXTENSION IF NOT EXISTS "pgcrypto";

-- Create a schema for the application
CREATE SCHEMA IF NOT EXISTS avro_diagrams;

-- Set search path for the application user
ALTER USER avro_user SET search_path TO avro_diagrams, public;

-- Grant permissions on the schema
GRANT ALL ON SCHEMA avro_diagrams TO avro_user;
GRANT ALL ON ALL TABLES IN SCHEMA avro_diagrams TO avro_user;
GRANT ALL ON ALL SEQUENCES IN SCHEMA avro_diagrams TO avro_user;

-- Create a function to update the updated_at timestamp
CREATE OR REPLACE FUNCTION avro_diagrams.update_updated_at_column()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = CURRENT_TIMESTAMP;
    RETURN NEW;
END;
$$ language 'plpgsql';

-- Create indexes for better performance (will be created when tables are created)
-- These will be added in the migration scripts
