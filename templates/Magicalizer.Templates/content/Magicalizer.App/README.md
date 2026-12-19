# MagicalizerApp

A REST API web application on [Magicalizer](https://magicalizer.net/): the categories and the products with filtering,
sorting, paging, inclusion of the related objects, validation, and the OpenAPI description.

## Running

```
cd MagicalizerApp
dotnet run
```

On the first start the app creates the SQLite database (`MagicalizerApp.db`) and the sample categories and products
(see `DataSeeder`). The API is described at `/openapi/v1.json`.

```
GET /v1/products?include=category
GET /v1/products?category.name.equals=Pizza&sort=-price
GET /v1/categories?products.any.price.from=100
POST /v1/categories
```

## Structure

Each object of the API is described by the classes of its layers, so each layer depends only on the previous one:

| Folder | Contents |
|---|---|
| `Entities` | The entities and the database context (Entity Framework Core). |
| `Filters` | The filters of the entities, by which the API filters the lists (e.g. `name.contains`). |
| `Models` | The models of the services and their validators (checked before the models are saved). |
| `Dto` | The DTOs of the API (each one marked with `[Magicalized]` gets the standard REST API) and their validators. |

A new object (e.g. the orders) gets the classes of the same kinds, and its REST API is created by Magicalizer. See the
[documentation](https://github.com/Magicalizer/Magicalizer#readme) for the rest: the HTTP methods and the
authorization, the custom services and controllers, and the query prefilters.

## Before publishing

- Use the migrations of Entity Framework Core instead of `EnsureCreatedAsync` in `Program.cs`, and remove the seeder.
- Use another database if needed: replace `UseSqlite` in `Program.cs` (and the package in `MagicalizerApp.csproj`), e.g.
  with `UseNpgsql` of `Npgsql.EntityFrameworkCore.PostgreSQL` or `UseSqlServer` of `Microsoft.EntityFrameworkCore.SqlServer`.
