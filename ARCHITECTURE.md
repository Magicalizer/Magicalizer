# Architecture

How Magicalizer is built: its packages, what it does when the app starts, and how it processes a request. The code
style and organization are described in `CONVENTIONS.md`.

## Packages

The library is split by the layers of an app, so each project of the app depends only on the abstractions of its
layer, and only the web application references `Magicalizer` itself:

| Package | Contents | Used by |
|---|---|---|
| `Magicalizer` | Controllers, services, and the rest of the implementation | Web application |
| `Magicalizer.Api.Dto.Abstractions` | `IDto`, `[Magicalized]`, and the authorization attributes | DTOs |
| `Magicalizer.Domain.Models.Abstractions` | `IModel` | Models |
| `Magicalizer.Domain.Services.Abstractions` | `IService`, `IQueryPrefilter`, and the exceptions of the services | Services and their consumers |
| `Magicalizer.Data.Entities.Abstractions` | `IEntity` | Entities |
| `Magicalizer.Filters.Abstractions` | `IFilter` and the filters of the values and collections | Filters |
| `Magicalizer.Validators.Abstractions` | `RuleSetName` | Validators |
| `Magicalizer.Templates` | Template of a new app (`dotnet new magicalizer`) | New apps |

The folders of `Magicalizer` follow the same layers: `Api` (the controllers, conventions, filters, and model binding),
`Domain` (the services, sortings, and inclusions of the models), `Data` (the queries of the entities), and the shared
`Extensions`, `Mapping`, `PropertyPaths`, and `Diagnostics`.

## Layers

An app has three classes for each object, and each one can change without the others:

- the entity (`IEntity`) follows the database (foreign keys, columns, navigation properties);
- the model (`IModel<TEntity, TFilter>`) follows the business logic, the services and the code of the app work with it;
- the DTO (`IDto<TModel>`) is the contract of the API, it can hide or rename what the model has.

The filter (`IFilter`) of an entity follows its properties, so the property paths (e.g. "category.name") are the same
in the filter, the model, and the entity. The objects are converted by the constructors and methods the app writes
(`new Model(entity)`, `model.ToEntity()`, `new Dto(model)`, `dto.ToModel()`), there is no mapping library.
`ConstructorMapper` compiles the calls of the constructors once for each pair of the types.

## Startup

`AddMagicalizer` registers everything, and `UseMagicalizer` maps the controllers:

1. Each model that implements `IModel<TEntity, TFilter>` gets a scoped service, `IService<..., TModel, TFilter>`: the
   default `Service<...>`, closed over the types of the model, or the class of the app that implements this interface
   (it's also registered by its own interfaces derived from `IService`). The number of the key properties of the
   entity (one to three, by its `IEntity` interface) selects the generic types.
2. All the FluentValidation validators of the loaded assemblies are registered.
3. `MagicalizedControllerFeatureProvider` adds a controller for each DTO marked with `[Magicalized]`: the default
   `MagicalizedController<...>`, closed over the types of the DTO, its model and filter, and the key, or the class of
   the app derived from it.
4. The conventions set up these controllers (and the custom ones derived from them) by the attributes of the DTO: the
   route, the HTTP methods, the authorization (converted to the standard `[Authorize]`, so the standard middleware
   checks it), the API description, and the maximum limit (`MagicalizerOptions.MaxLimit`).
5. `MagicalizerStartupLogger` logs the events collected during the configuration (e.g. a model without a service and
   why) and the resulting controllers with their routes, HTTP methods, and authorization.

There is no code generation: the generic classes are closed over the types of the app when it starts.

## Requests

A request goes through the standard pipeline of ASP.NET Core with the filters and binders of Magicalizer:

1. `QueryStringValidationFilterAttribute` rejects the query parameters the action doesn't support (except
   `MagicalizerOptions.IgnoredQueryParameters`), as the response would have the objects the client didn't ask for.
2. The binders bind the filter (`EnumerableFilterBinder` for the conditions of the collections), the sortings, the
   inclusions, and the limit, and check the property paths against the model (and the inclusions against
   `MagicalizerOptions.MaxInclusionDepth`).
3. `FluentValidationFilterAttribute` validates the DTO with its validator and the rule sets of the action (`Default` and
   `Create` or `Edit`). The built-in DataAnnotations validation of the DTOs is disabled
   (`DtoValidationMetadataProvider`). These filters run before `[ApiController]` rejects the request, so all the errors
   of the request come in one `400 Bad Request`.
4. The controller converts the DTO to the model and calls the service.
5. The service (`ServiceBase`) builds one query of EF Core: the query prefilters (`IQueryPrefilter`), the filter
   (translated to expressions, so the database filters), the sortings, the paging, and the inclusions. The reading
   queries don't track the entities. It validates the model with its validator (with the same rule sets) before saving
   it. The total count of a list is a separate query, unless `MagicalizerOptions.CountTotalByDefault` or the
   `Prefer: count=none` header skips it.
6. `ModelExceptionFilterAttribute` converts the exceptions of the services to the responses: `ValidationException` to
   `400 Bad Request`, `ModelNotFoundException` to `404 Not Found`, `ModelAlreadyExistsException` and
   `ModelInUseException` to `409 Conflict`.

The actions by the key, updates, and deletions find the object through the query prefilters too, so an object the
prefilters hide is `404 Not Found` for all of them.

## API description

`MagicalizedApiDescriptionProvider` describes the query parameters as they are passed, so OpenAPI shows them correctly:
in lower case, the conditions of the collections as the parameters of the element filter (e.g.
"photos.any.filename.contains", without cycles), the sortings and inclusions as strings of comma-separated property
paths, and the `Prefer` header of the lists.
