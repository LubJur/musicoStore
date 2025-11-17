# MusicoStore
A music instruments and accessories store.

## Running the app


### Use docker (preffered)
1. Use the following command to start docker containers for api and mvc
    ```shell
    docker compose up
    ```
2. Use a browser to connect to the frontend
   ```
    http://localhost:8081
   ```
   Or send requests to API on `localhost:8080` with header `'Authorization: Bearer YourHardcodedToken'`.
   
   
### Build locally
1. Use the following command to build and run the app for API:
    ```shell
    dotnet run --project WebAPI/WebAPI.csproj
    ```
    Or for frontend:
    ```shell
    dotnet run --project WebMVC/WebMVC.csproj
    ```
2. Use a browser to connect to the URL in the output of the command. For example:
   ```
    http://localhost:5069
   ```
   
### Hardcoded bearer token: "Bearer YourHardcodedToken"

### XML results
To return XML from API instead of JSON, use `accept: application/xml` header.
Example request:
```shell
curl -X 'GET' \
  'http://localhost:8080/api/Product/1' \
  -H 'accept: application/xml' \
  -H 'Authorization: Bearer YourHardcodedToken'
```

## Technical overview

### Used technologies and libraries
- net 8.0
- AspNetCore 6.6.2
- EntityFrameworkCore 9.0.9

### App components
- WebAPI - API endpoints controllers and middleware
- WebMVC - frontend
- Infrastructure - repository, product audit, DI
- Domain - model entities, enums
- DataAccessLayer - database, seeding, image storage 
- Application - DTOs, services, mappers

### Use case diagram
![Use case diagram](README_images/use_case_diagram.png "Use case diagram")

### Entity relationship diagram
![Entity relationship diagram](README_images/entity_relationship_diagram.png "Entity relationship diagram")
