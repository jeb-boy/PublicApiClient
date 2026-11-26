# PublicApiClient

A .NET 8 console service that calls JSONPlaceholder using `IHttpClientFactory` (`AddHttpClient`), async/await, a typed DTO, validation, and error handling.

## API
- JSONPlaceholder documentation: https://jsonplaceholder.typicode.com/guide/
- Endpoint: `GET https://jsonplaceholder.typicode.com/posts/1`
- Check with your instructor that this API is approved before submitting.

## Requirements
- .NET 8 SDK
- Internet connection for the live request

## Run
From this project folder:
```bash
dotnet restore
dotnet run --project src/PublicApiClient
```

## Test
```bash
dotnet test
```
Automated tests use a fake HTTP handler and do not need the live API.

## Test cases
| Case | Expected result |
|---|---|
| Success: HTTP 200 + valid JSON | Typed post is returned |
| Failure 1: HTTP 404 | Clear not-found API error |
| Failure 2: cancellation/timeout | Cancellation is propagated to caller |
| Failure 3: malformed JSON | Clear malformed JSON error |
| Additional: invalid DTO values | Data rejected before display |

## Structure
- `Models/PostDto.cs`: typed response DTO
- `Services/PostService.cs`: HTTP request, deserialization, validation, and error handling
- `Services/PostApiException.cs`: readable API exception
- `Program.cs`: dependency injection and console output
- `tests/`: xUnit automated tests

## Screenshot for submission
1. Open this folder in VS Code.
2. Select Terminal > New Terminal.
3. Run `dotnet run --project src/PublicApiClient`.
4. When the post details appear, press **Win + Shift + S** and capture the terminal.
5. Run `dotnet test` and capture the passing test summary too.

`sample-output.png` is only an illustrative preview, not proof of an actual run. Replace it with your own screenshot after running the program.
