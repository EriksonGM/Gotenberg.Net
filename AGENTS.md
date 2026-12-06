# AGENTS.md

## Build and verify

- From the root, run `dotnet build Gotenberg.Net.csproj -c Release` for compile checks and `dotnet pack Gotenberg.Net.csproj -c Release -o artifacts` to build the NuGet package with `README.md` embedded.
- This is a single `net8.0` library with no checked-in test project or hosted service. Keep scratch C# consumers outside the repo: the root project includes `.cs` files recursively.
- For a live prefix/debug check, run Gotenberg with `API_ROOT_PATH=/sdk/` and `API_ENABLE_DEBUG_ROUTE=true`, then construct the client with `http://localhost:<port>/sdk` to exercise trailing-slash normalization.

## Endpoint and transport conventions

- Keep one public asynchronous endpoint method per file in its partial endpoint class. Keep source, comments, and README examples in English.
- Check the HTTP method, path, and field names against the [9.x OpenAPI](https://gotenberg.dev/openapi.yaml) or [8.x route docs](https://gotenberg.dev/docs/8.x/getting-started/routes). `Pdf/` targets `/forms/pdf/` in 9.x; `PdfEngines/` targets `/forms/pdfengines/` in 8.x. The client does not switch between them automatically.
- Route methods delegate to `GotenbergClient.SendAsync` (via `PostFormAsync` for multipart POSTs). Keep route resolution there so direct construction and DI both preserve any path prefix in the instance URL.
- `GotenbergForm` preserves exact field names and sends JSON options as text parts within multipart. Upload factories open a fresh stream per send; disposing the request closes those streams.
- `SendAsync` streams the response and returns HTTP failures to callers. Preserve that behavior: callers dispose `GotenbergResponse` and opt into exceptions with `EnsureSuccessStatusCodeAsync`.
