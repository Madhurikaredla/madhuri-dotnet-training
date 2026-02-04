Here’s the same comparison formatted as a **Markdown document** that you can drop directly into a repo (`nestjs-vs-dotnet.md`) or internal docs.

---

````md
# NestJS vs ASP.NET Core — Architectural Mapping

This document compares how common backend architecture concepts in **NestJS** translate into **ASP.NET Core Web API**.

---

## 🔄 Concept Mapping Table

| NestJS Concept | Purpose in NestJS | ASP.NET Core Equivalent | Purpose in ASP.NET Core |
|--------------|-----------------|----------------------|------------------------|
| **Controller** | Handles HTTP requests and responses | **Controller** (`ControllerBase`) | Handles API endpoints and returns responses |
| **Provider** | Injectable class containing business logic | **Service** (registered via DI) | Business logic layer injected into controllers |
| **Module** | Groups controllers and providers and configures DI | **Program.cs / Startup Configuration** | Configures services, middleware, DI container, and routing |

---

## 🧠 Concept Details

---

### ▶️ Controller

#### NestJS Example

```ts
@Controller('users')
export class UsersController {
  @Get()
  findAll() {}
}
````

#### ASP.NET Core Example

```csharp
[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll() => Ok();
}
```

---

### ▶️ Provider → Service

#### NestJS Provider

```ts
@Injectable()
export class UsersService {
  findAll() {}
}
```

#### ASP.NET Core Service

```csharp
public class UsersService : IUsersService
{
    public Task<IEnumerable<UserDto>> GetAllAsync() => ...
}
```

#### Registration in `Program.cs`

```csharp
builder.Services.AddScoped<IUsersService, UsersService>();
```

---

### ▶️ Module → Program.cs

#### NestJS Module

```ts
@Module({
  controllers: [UsersController],
  providers: [UsersService],
})
export class UsersModule {}
```

#### ASP.NET Core (`Program.cs`)

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IUsersService, UsersService>();

var app = builder.Build();

app.MapControllers();
app.Run();
```

---

## ✅ Summary

| NestJS                         | ASP.NET Core                              |
| ------------------------------ | ----------------------------------------- |
| Decorator-based DI via modules | Centralized DI registration in Program.cs |
| Feature modules                | Startup configuration                     |
| Providers injected             | Services injected                         |
| Controllers define routes      | Controllers define routes                 |

---

## 📌 Notes

* ASP.NET Core centralizes application setup in `Program.cs`.
* NestJS distributes setup across feature modules.
* Both rely heavily on Dependency Injection.
* Controllers in both frameworks focus only on request handling.
