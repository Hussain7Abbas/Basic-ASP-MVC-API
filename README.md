# My First API

A .NET 9 Web API with Entity Framework Core and PostgreSQL.

## Features

- RESTful API with CRUD operations for Users
- Entity Framework Core with PostgreSQL
- Swagger/OpenAPI documentation
- Input validation using DTOs
- Health check endpoint

## Prerequisites

- .NET 9 SDK
- PostgreSQL database
- Docker (optional, for running PostgreSQL)

## Setup

1. **Database Setup**

   ```bash
   # Using Docker (recommended)
   docker-compose up -d

   # Or install PostgreSQL locally and update connection string in appsettings.json
   ```

2. **Install Dependencies**

   ```bash
   dotnet restore
   ```

3. **Run Migrations**

   ```bash
   dotnet ef database update
   ```

4. **Run the Application**
   ```bash
   dotnet run
   ```

## API Endpoints

### Home Controller

- `GET /home` - Welcome message and available endpoints
- `GET /home/health` - Health check
- `GET /home/info` - API information

### User Controller

- `GET /api/user` - Get all users
- `GET /api/user/{id}` - Get user by ID
- `POST /api/user` - Create new user
- `PUT /api/user/{id}` - Update user
- `DELETE /api/user/{id}` - Delete user

### User Model

```json
{
  "id": 1,
  "name": "John Doe",
  "age": 25,
  "isStudent": true
}
```

### Create User DTO

```json
{
  "name": "John Doe",
  "age": 25,
  "isStudent": true
}
```

### Update User DTO

```json
{
  "name": "John Doe",
  "age": 26,
  "isStudent": false
}
```

## Documentation

- Swagger UI: `http://localhost:5226/swagger`
- OpenAPI: `http://localhost:5226/openapi`

## Development

The application runs on:

- HTTP: `http://localhost:5226`
- HTTPS: `https://localhost:7041`

## Database

The application uses PostgreSQL with the following connection string:

```
Host=localhost;Port=5432;Database=MyFirstApi;Username=postgres;Password=postgres
```

## Testing

You can test the API using curl:

```bash
# Get all users
curl http://localhost:5226/api/user

# Create a user
curl -X POST http://localhost:5226/api/user \
  -H "Content-Type: application/json" \
  -d '{"name":"John Doe","age":25,"isStudent":true}'

# Get user by ID
curl http://localhost:5226/api/user/1

# Update user
curl -X PUT http://localhost:5226/api/user/1 \
  -H "Content-Type: application/json" \
  -d '{"name":"John Doe","age":26,"isStudent":false}'

# Delete user
curl -X DELETE http://localhost:5226/api/user/1
```
