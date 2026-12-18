# Invoqs (Blazor client)

## What this is

Blazor Server front end for a skip hire and waste management business in Cyprus. Talks to
the `Invoqs.API` repo over HTTP. Every user-facing string is Greek.

Three separate git repos, side by side in one folder:

- `Invoqs` - this one
- `Invoqs.API` - the Web API
- `Invoqs-Deployment` - compose files, deploy scripts, nginx config

## Commands

```
dotnet run       http://localhost:5086, expects the API on http://localhost:5126
dotnet build
```

There is no test project here. The API base URL comes from the `API_BASE_URL` config key,
defaulting to `http://localhost:5126` in `Program.cs`.

## Adding a page

**Find the closest existing page and copy its markup section by section.** This is the
most important rule in this repo. There is no design system, no component library beyond
Bootstrap 5.3 and Bootstrap Icons from CDN, and no shared layout primitives, so visual
consistency only happens by copying. A page written from scratch will have different
fonts, different input sizes and a different layout, and it will show.

The reference pages worth copying are the Customers and Jobs ones: `Customers.razor` for
a card grid, `AddCustomer.razor` for a create form, `CustomerDetails.razor` for the
two-column detail layout (`col-lg-8` main, `col-lg-4` side cards),
`CustomerStatements.razor` for a table. Copy the `.razor.css` with it and rename the
classes rather than writing new CSS.

The house section order, which every page follows:

```
PageTitle, <Navbar />, container-fluid py-4, breadcrumb, error alert,
header row, filter card, stat cards, content, empty state
```

Every page:

- starts with `@rendermode InteractiveServer`
- renders its own `<Navbar />`, there is no shared layout doing it
- hard-codes Greek strings inline
- has a `.razor` markup file, a `.razor.cs` code-behind, and usually a `.razor.css`

New top-level sections get an `<li>` in `Components/UI/Navbar.razor`.

## Services

Client models in `Models/` are hand-written mirrors of the API DTOs. They are not
generated; add fields to both sides when the DTO changes.

Every service method follows the same five steps, as in `Services/CustomerStatementService.cs`:

1. `var token = await _authService.GetTokenAsync();`
2. `_authService.AddAuthorizationHeader(_httpClient, token);`
3. call a **relative** URL, the base address already ends in `/api/`
4. on `401`, `await _authService.LogoutAsync();` and return empty
5. deserialize with `PropertyNameCaseInsensitive = true`

How errors come back depends on the kind:

- **Create and update** return `(Model?, ApiValidationError?)` tuples, so the page can show
  field-level errors next to the inputs.
- **Business refusals** throw `InvalidOperationException` carrying the API's Greek message.
  The rules live on the server, so a `400` is a deliberate refusal with an explanation
  attached, not a malformed request. `Models/ApiError.cs` pulls the message out of the
  `{"error":"..."}` body.

Register new services in `Program.cs` as `AddScoped`.

## Conventions

- No localization framework. Greek strings are inline, and that is deliberate; do not
  introduce resource files without asking.
- PDF downloads go through `JSRuntime.InvokeVoidAsync("downloadFile", ...)` from
  `wwwroot/js/app.js`.
- Money is displayed with `.ToString("N2")` and a literal `€` prefix.
- Status badges come from a `StatusBadgeClass` / `StatusIcon` property on the model, not
  from markup conditionals.
