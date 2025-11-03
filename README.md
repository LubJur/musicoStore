# MusicoStore
A music instruments and accessories store.

## Running the app
1. Use the following command to build and run the app:
    ```shell
    dotnet run --project WebAPI/WebAPI.csproj
    ```
2. Use a browser to connect to the URL in the output of the command. For example:
   ```
    http://localhost:5069
   ```

### Hardcoded bearer token: "Bearer YourHardcodedToken"

## Technical overview

### Used technologies and libraries
- net 8.0
- AspNetCore 6.6.2
- EntityFrameworkCore 9.0.9

### App components
- WebAPI - provides API
- Infrastructure - 
- Domain - model entities
- DataAccessLayer - connection to database and seeding 
- Application - 

### Use case diagram
![Use case diagram](README_images/use_case_diagram.png "Use case diagram")

### Entity relationship diagram
![Entity relationship diagram](README_images/entity_relationship_diagram.png "Entity relationship diagram")
