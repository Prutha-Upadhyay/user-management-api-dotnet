# User Management API - Assignment Submission

This project is a simple ASP.NET Core Web API for managing users. It includes CRUD operations, input validation, and middleware as required in the assignment.

## Features Completed

- CRUD endpoints for users:
  - `GET /api/users`
  - `GET /api/users/{id}`
  - `POST /api/users`
  - `PUT /api/users/{id}`
  - `DELETE /api/users/{id}`
- Validation for:
  - Required first name and last name
  - Valid email format
  - Age range from 18 to 120
  - Duplicate email prevention
- Middleware included:
  - Request logging middleware
  - API key authentication middleware

## API Key

Add this header when testing the API:

`X-API-KEY: student-api-key-123`

## Sample Request Body

```json
{
  "firstName": "Priya",
  "lastName": "Mehta",
  "email": "priya.mehta@example.com",
  "age": 22
}
```

## Copilot Usage Note

GitHub Copilot was used during development to help debug issues, improve validation logic, and refine middleware behavior. This satisfies the assignment requirement about using Copilot for debugging.

## GitHub Submission

After creating a public GitHub repository, upload these files and submit the repository URL for review.
