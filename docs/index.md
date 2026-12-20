# Magicalizer documentation

Magicalizer creates a fully featured REST API ASP.NET Core web application from your DTO, model, and entity classes:
CRUD, filtering, sorting, paging, inclusion, validation, authorization, and OpenAPI. You write the classes, not the
plumbing.

## Quick start

With the .NET 11 SDK installed, create and run a sample API with SQLite and OpenAPI.

```console
dotnet new install Magicalizer.Templates
dotnet new magicalizer -o MyApi
cd MyApi/MyApi
dotnet run
```

On first run, the app creates the database and adds sample categories and products. Append
`/v1/products?category.name.equals=Pizza` to the URL printed in the console and open it in your browser.
You should see three pizzas. The OpenAPI document is at `/openapi/v1.json`.

## Next steps

- **Adding Magicalizer to an existing app?** Follow the [installation guide](guide/getting-started/installation.md).
- **Want to build from scratch?** Read [What is Magicalizer](guide/introduction/what-is-magicalizer.md), then build
  [your first API](guide/getting-started/your-first-api.md) step by step.
- **Calling a Magicalizer API?** The [HTTP API](guide/http-api/endpoints.md) section describes the endpoints, filtering,
  sorting, paging, inclusion, and errors.
- **Need something special?** See [Customization](guide/customization/custom-services.md) and the
  [recipes](guide/recipes/own-data.md).
- **Looking for a type or a method?** Browse the [API reference](api/Magicalizer.Extensions.yml).

## Links

- [magicalizer.net](https://magicalizer.net/), the website
- [GitHub](https://github.com/Magicalizer/Magicalizer), the source code and issues
- [NuGet](https://www.nuget.org/packages/Magicalizer), the packages
- [Magicalizer-Sample](https://github.com/Magicalizer/Magicalizer-Sample), a sample web application
