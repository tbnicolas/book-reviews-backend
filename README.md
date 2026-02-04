# Setup (.NET 5) — Environment Variables & Local Run

This project is built with **.NET 5**.

For security reasons, the **`.env` file is NOT versioned** (it is included in `.gitignore`) because it contains sensitive values such as connection strings and JWT keys.

## 1) Create the `.env` file

Create a file named **`.env`** at the **root of the repository** (at the same level as this `README.md`) and add the following variables:

```env
ConnectionStrings__DefaultConnection=
Jwt__Key=
Jwt__Issuer=
Jwt__Audience=
Cors__AllowedOrigin=
ASPNETCORE_ENVIRONMENT=
```

### 2) Important note about `Cors__AllowedOrigin`

`Cors__AllowedOrigin` **must point exactly to the domain/origin where the Angular application is running**.

Common examples:

- Angular running locally (default): http://localhost:4200  
- Angular running on a different port: http://localhost:5173  

> ⚠️ **Note:**  
> If this value does not exactly match the origin from which Angular is running, the browser will block HTTP requests due to **CORS** policies.


## 3) Install dependencies and run

### Backend (.NET 5)

From the backend folder (where the `.csproj` file is located), run:

```bash
dotnet restore
dotnet run
```