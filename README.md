# movie-api

## Things to remember

### Run api

```
dotnet run --project Fillum.API/Fillum.API.csproj
```

### Migrations

#### add migration

```
dotnet ef migrations add InitialCreate --project Fillum.Data --startup-project Fillum.API --output-dir Migrations
```

#### update migration

```
dotnet ef database update --project Fillum.Data --startup-project Fillum.API
```

#### TODOS

##### MovieController, post / put / get needs genreRepository.

- public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
