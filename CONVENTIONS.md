# Conventions

The code style and organization of Magicalizer. The rules that tools can check are in `.editorconfig` (the IDE and
`dotnet format` apply them), this file describes them briefly and adds the ones `.editorconfig` can't express. How
Magicalizer is built is described in `ARCHITECTURE.md`.

The build checks what it can (`EnforceCodeStyleInBuild`, `GenerateDocumentationFile`), the Release build treats the
warnings as errors.

## Files

- UTF-8 with BOM, CRLF, two spaces for indentation, a final newline, no trailing whitespace.
- Each `.cs` file of the libraries and tests (except the generated ones, e.g. `*.Designer.cs`) starts with the
  [SPDX](https://spdx.dev/) license header followed by an empty line:

  ```csharp
  // SPDX-FileCopyrightText: Dmitry Sikorsky <dmitry@sikorsky.pro>
  // SPDX-License-Identifier: Apache-2.0
  ```

- The repository follows the [REUSE](https://reuse.software/) specification: the license text is in
  `LICENSES/Apache-2.0.txt` (and in `LICENSE.txt`, the only place GitHub looks for it), the files without their own
  header (the template, the project files, the Markdown files, and the images) are covered by `REUSE.toml`, and
  `reuse lint` checks it all.
- The headers and `REUSE.toml` have no copyright years, the years are only in `NOTICE.txt` and in `Copyright` of
  `src/Directory.Build.props`, and at the start of a year the end of the range is updated in both.

## Projects

- The libraries are in `src` (`Magicalizer` and `Magicalizer.*.Abstractions`), their common settings are in
  `src/Directory.Build.props`.
- One type per file, the file is named after the type, the namespace matches the folder. A private nested type stays
  in its class. A generic type shares the file with the non-generic one of the same name. The types that differ only
  in the number of key properties share the name and differ in the file suffix (`1K`, `2K`, `3K`).
- The tests are in `tests`, the projects are described in its `README.md`. The tests are named after the scenario
  (`Method_Condition_Result`), so the async ones have no `Async` suffix.
- The samples are in their own repositories. They follow the same style, except that their parameterless constructors
  and database contexts have no XML documentation.
- The template of a new app (`dotnet new magicalizer`) is in `templates/Magicalizer.Templates`
  (`content/Magicalizer.App`, “MagicalizerApp” is replaced with the name of the app).
- The template follows the style of the samples, except that it has no license headers. The name of the template app
  isn't used in the names of the types, as it's replaced. The template references the packages of the same version as
  the libraries (it's checked before its package is created), so it's built against the published packages, not in
  the solution.
- The package versions are set in `src/Directory.Packages.props` (central package management), the projects reference
  the packages without versions. The tests add theirs in `tests/Directory.Packages.props` (it imports the one of the
  libraries), and the template sets the versions in its project, as it's outside both.

## Formatting

### Braces

The braces of the declarations (types, members) and the statements are on a new line, the ones inside the expressions
(lambdas, anonymous types, initializers, collection expressions) are on the same line:

```csharp
public Domain.Models.Product ToModel()
{
  return new Domain.Models.Product {
    Id = this.Id,
    Name = this.Name,
    Price = this.Price
  };
}

this.RuleFor(p => p.Category).NotNull().DependentRules(() => {
  this.RuleFor(p => p.Category!.Id).GreaterThan(0);
});
```

A single statement has no braces, even a multiline one. The braces are used for several statements, or if the single
statement is a control statement itself:

```csharp
if (validator != null)
  this.RuleSet(RuleSetName.Create, () => {
    // ...
  });

if (type == typeof(bool))
{
  if (bool.TryParse(value, out bool result))
    property.SetValue(filter, result);
}
```

### Statements on one line

A statement is on its own line, below `if`, `else`, or a loop. There are two exceptions, for the short ones:

- `if` with a bare jump statement (`return;`, `break;`, `continue;`) if it fits in 120 characters:
  `if (value == null) return;`.
- `else` with a single statement: `else query = query.Where(predicate);`.

The blocks in braces are never written on one line, even the empty ones (e.g. `catch`). The only exception is an empty
constructor: `public Product() { }`.

### Empty lines

A statement without braces below `if`, `else`, or a loop is followed by an empty line (unless it's the end of the
block).

`else`, `else if`, `catch`, and `finally` are preceded by an empty line. A comment about the branch goes between the
empty line and the keyword:

```csharp
if (filter.Equals == true)
  yield return Expression.Equal(value, Expression.Constant(true));

// The unset flags are false too.
else if (filter.Equals == false)
  yield return Expression.NotEqual(value, Expression.Constant(true));
```

### Expressions

- The initializers have no empty parentheses: `new Product { ... }`, not `new Product() { ... }`.
- The spread elements have a space: `[.. paths, path]`.

## Order

The members of a type: constants, static fields, fields, properties, constructors, methods, nested types. Properties
and methods go by their accessibility: public, protected, internal, private. Within the same accessibility level the
instance methods go first, then the static ones, and they aren't mixed. Overloads of a method with the same
accessibility go together. The methods of each of these groups are ordered top-to-bottom by call hierarchy: methods
used externally or at the entry points go first, followed directly by the methods they call (depth-first). A private
method goes right after the method (or the group of overloads) that uses it first, and the methods it uses follow it
in the same way, so the code reads naturally from top to bottom.

The properties of an entity are in the same order in all its representations: the entity, model, DTO, filter (its
properties, constructor parameters, and assignments), mappings between them, validators, and database configuration.
The key goes first, then the owner (e.g. `CategoryId`), the kind (a property that defines the other ones, e.g.
`IsFolder`), the names entered by a person (e.g. `Name`), the identifiers derived from them (e.g. `Code` or `Slug`),
other properties, the position, and navigation properties. A foreign key of the entity is replaced by the reference at
the same place in the model and DTO (e.g. `CategoryId` becomes `Category`).

The database configuration of an entity is ordered by kind: the key, properties, relationships, indexes, data, table.
A validator has the rules in the order of the properties, then the `Create` rule set, then the `Edit` one.

The HTTP methods are in the order of the actions: GET, POST, PUT, PATCH, DELETE.

## Naming

- The members are always accessed with `this.`, so nothing has the `_` prefix.
- Non-public fields are in camel case (`binderFactory`), constants, static readonly fields, and public fields are in
  Pascal case (`MaxLength`).
- Interfaces start with `I`, type parameters with `T`.
- The async methods end with `Async`.
- An object of the current layer is named after what it is, an object of another layer has the name of its layer as
  a suffix: `Entity` (`Data.Entities`), `Model` (`Domain.Models`), or `Dto` (`Api.Dto`). So a model created from an
  entity takes `productEntity`, a DTO created from a model takes `productModel`, a controller works with `product`
  (the DTO) and `productModel`, and a service works with `product` (the model) and `productEntity`. The generic code,
  which doesn't know the type, names them after the layers (`dto`, `model`, `entity`).
- A reference to an entity of the same type is named `Parent` (`ParentId` for its key), because a name after the type
  (e.g. `CategoryId` in `Category`) can't be told from the key of the entity itself.
- The lambda parameters are the first letters of what they are, without the layer: `p => p.Name`,
  `etb => etb.ToTable("Products")` (an `EntityTypeBuilder`).

## Code

- The types are explicit, `var` is used only for the anonymous ones.
- The technical strings (e.g. property names, codes, keys, paths, routes, and URLs) are processed without the culture:
  `ToLowerInvariant()`, `StringComparison.Ordinal`, or `OrdinalIgnoreCase`. The EF queries are the exception: they use
  the overloads without the comparison, which are translated to SQL (the database collation compares then).
- Nullability: the required properties of the entities are non-nullable (`public string Name { get; set; } = null!;`),
  the navigation properties are nullable (`null` means not loaded). The DTOs and models are nullable, except their keys.
- The null checks are `== null` and `!= null`, not `is null` and `is not null`, because `is null` can't be used in
  expression trees (e.g. EF queries), so it couldn't be the only rule.
- The `using` directives are outside the namespace, sorted with `System` first, without empty lines between them.
  The namespace is file-scoped.
- The types are imported with `using`. A type is qualified (by the shortest part of the namespace that's enough) or
  aliased only to resolve a clash, e.g. `Domain.Models.Product` in a DTO or
  `using HttpMethod = Magicalizer.Api.Dto.Abstractions.HttpMethod;` (the aliases go last).
- The classes have regular constructors, the primary ones are used only by the records.
- A type is public unless it can't be used in a reasonable scenario of an app. The public classes aren't sealed (they
  are the extension points), the internal and private ones are sealed.
- The times are in UTC (`DateTime.UtcNow`), the documentation says it (e.g. `Creation time (UTC).`).
- An asynchronous method that reads or writes the database, storage, or network takes
  `CancellationToken cancellationToken = default` as the last parameter (interfaces and abstract methods too) and
  passes it on. Its documentation is `Token to cancel the request.` in the controller actions and endpoint handlers,
  `Token to cancel the operation.` elsewhere.

## Comments

- Each comment starts with a capital letter and ends with a period. It applies to `//`, `///` (including `<param>`
  and `<returns>`), and `/* */`.
- The XML documentation of a type, a property, a parameter, a return value, or an enum member is a noun phrase without
  the leading article (e.g. `Filter to apply.`, `Token to cancel the operation.`), unless it's a full sentence
  (e.g. `The model is validated by the validator first.`). The summary of a method starts with a verb (e.g.
  `Converts the model to the DTO.`), the one of a constructor is `Creates a ...` (e.g. `Creates a builder.`).
- An implemented or overridden member has `/// <inheritdoc/>`, and what it adds is described in `<remarks>`. Its
  parameters are named as in the base member, otherwise they don't inherit the documentation.
- Public and protected members have XML documentation comments, even in internal types (`/// <inheritdoc/>` for the
  implemented and overridden ones). Public types have them too. Internal and private types and members (even in public
  types) have `//` comments where they need an explanation. A positional record has the XML ones anyway, as they
  describe its properties.
- The XML documentation tags are on their own lines: `/// <summary>`, the text, `/// </summary>`, even for a short
  text. `<param>`, `<returns>`, and `<exception>` are on one line each if they fit, otherwise their tags are on their
  own lines too.
- The comments are wrapped at 120 characters (including the indentation), a new sentence may start on a new line.
  A single word isn't moved to a new line: the last word of a sentence stays on its line even beyond 120 characters.
- An article is used once in an enumeration (e.g. `the route and HTTP methods`), and generic plurals go without it
  (e.g. `Number of models to skip.`, `Property paths of related models.`).
- An enumeration of three or more items has a comma before the final `and` or `or` (the serial comma), e.g.
  `Gets the models with filtering, sorting, paging, and inclusions.`
- Comments and documentation are in English.

## Texts

- Exception messages, log messages, and API error details are full sentences with a period, with straight apostrophes
  (e.g. `The model doesn't exist.`).
- The validation messages end with a period too.
