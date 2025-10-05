# Docker Setup for Avro.Diagrams

This directory contains Docker configurations for running the Avro.Diagrams application in different environments.

## Files Overview

- `docker-compose.yml` - Base configuration with PostgreSQL and Redis
- `docker-compose.dev.yml` - Development environment with additional services
- `docker-compose.prod.yml` - Production environment configuration
- `docker-compose.override.yml` - Development overrides for port mapping
- `docker/postgres/init.sql` - PostgreSQL database initialization script
- `docker/backend/Dockerfile.dev` - Development Dockerfile for .NET backend
- `docker/frontend/Dockerfile.dev` - Development Dockerfile for Next.js frontend

## Quick Start

### Development Environment

1. Start the base services (PostgreSQL + Redis):
   ```bash
   docker-compose up -d
   ```

2. Start development services (includes pgAdmin and Redis Commander):
   ```bash
   docker-compose --profile dev up -d
   ```

3. Start backend in development:
   ```bash
   docker-compose --profile backend up -d
   ```

4. Start frontend in development:
   ```bash
   docker-compose --profile frontend up -d
   ```

### Production Environment

1. Copy `.env.example` to `.env` and configure your environment variables
2. Build and start production services:
   ```bash
   docker-compose -f docker-compose.prod.yml up -d
   ```

## Services

### Database (PostgreSQL 16)
- **Port**: 5432 (5433 in dev with override)
- **Database**: avro_diagrams
- **Username**: avro_user
- **Extensions**: uuid-ossp, pgcrypto

### Cache (Redis 7)
- **Port**: 6379 (6380 in dev with override)
- **Persistence**: AOF enabled

### Development Tools
- **pgAdmin**: http://localhost:5050 (admin@avro.diagrams / admin123)
- **Redis Commander**: http://localhost:8081

## Environment Variables

See `.env.example` for required environment variables.

## Volumes

- `postgres_data` - PostgreSQL data persistence
- `redis_data` - Redis data persistence
- `pgadmin_data` - pgAdmin configuration

## Networks

- `avro-diagrams` - Application network for service communication

## Troubleshooting

### Reset Database
```bash
docker-compose down -v
docker-compose up -d postgres
```

### View Logs
```bash
docker-compose logs -f [service_name]
```

### Access Database Directly
```bash
docker-compose exec postgres psql -U avro_user -d avro_diagrams
```
