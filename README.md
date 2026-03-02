# ASP.NETCoreSD46IsmailiaD07

# 🔷 ASP.NET Core MVC – Filters & Middleware (.NET 9)

This project demonstrates:

- ✅ ASP.NET Core Request Pipeline
- ✅ Custom Middleware
- ✅ Built-in Middleware
- ✅ Action Filters (Sync & Async)
- ✅ Exception Filters
- ✅ Performance Filters
- ✅ Logging with ILogger
- ✅ Model Validation Filter
- ✅ TypeFilter & ServiceFilter usage
- ✅ Dependency Injection (IoC)

---

# 🚀 Technologies Used

- ASP.NET Core MVC
- .NET 7/8
- Dependency Injection (IoC)
- Logging (ILogger)
- Action Filters
- Middleware Pipeline

---

# 🧠 Program.cs Explained

## Application Entry Point

```csharp
var builder = WebApplication.CreateBuilder(args);
```

Creates:
- Dependency Injection container
- Configuration system
- Logging system
- Hosting environment

---

## Register Services (IoC Container)

```csharp
builder.Services.AddControllersWithViews();
```

Registers MVC services into the DI container.

Optional examples:

```csharp
options.Filters.Add<LogActionFilter>(); // Global Filter
builder.Services.AddSession();
builder.Services.AddExceptionHandler();
```

---

## Build Application

```csharp
var app = builder.Build();
```

Builds the HTTP pipeline.

---

# 🔄 Middleware Pipeline

Middleware executes in order (Top → Bottom).

Example:

```csharp
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
```

### Important Notes:

- `UseRouting()` → Enables endpoint routing
- `UseAuthorization()` → Checks user permissions
- `UseExceptionHandler()` → Handles global errors
- `UseHsts()` → Adds HTTP Strict Transport Security header

---

## Default Route

```csharp
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

Default URL format:

```
/Controller/Action/Id
```

---

# 🎯 Filters in ASP.NET Core

Filters allow you to run code:

- Before action execution
- After action execution
- On exception
- During model validation

---

# 📌 Custom Filters Implemented

---

# 1️⃣ MyCustomActionFilter (Synchronous)

```csharp
public class MyCustomActionFilter : Attribute, IActionFilter
```

### Executes:

- `OnActionExecuting()` → Before action
- `OnActionExecuted()` → After action

---

# 2️⃣ MyCustomAsyncActionFilter (Asynchronous)

```csharp
public class MyCustomAsyncActionFilter : Attribute, IAsyncActionFilter
```

Uses:

```csharp
await next();
```

Executes code before and after the action.

---

# 3️⃣ ExceptionFilter

```csharp
public class ExceptionFilter : Attribute, IExceptionFilter
```

Handles unhandled exceptions:

```csharp
context.Result = new ContentResult
{
    Content = "An error occurred while processing your request."
};
```

Prevents application crash.

---

# 4️⃣ PerformanceTimerFilter

Measures execution time of action:

```csharp
var stopwatch = Stopwatch.StartNew();
await next();
stopwatch.Stop();
```

Outputs:

```
Action executed in XXX ms
```

---

# 5️⃣ LoggerFilter (Dependency Injection Example)

```csharp
public class LoggerFilter : Attribute, IAsyncActionFilter
```

Uses:

```csharp
private readonly ILogger<LoggerFilter> _logger;
```

Logs:

- Information
- Warning
- Debug

---

## Using TypeFilter

```csharp
[TypeFilter(typeof(LoggerFilter))]
```

Why?

Because LoggerFilter needs dependency injection.

---

# 6️⃣ ValidateModelFilter

```csharp
public class ValidateModelFilter : Attribute, IActionFilter
```

Checks:

```csharp
if (!context.ModelState.IsValid)
{
    context.Result = new BadRequestObjectResult(context.ModelState);
}
```

Automatically returns:

```
400 Bad Request
```

If model validation fails.

---

# 🎮 FilterController

Demonstrates filter usage.

---

## Index1 – Sync Filter

```csharp
[MyCustomActionFilter]
```

---

## Index2 – Async Filter

```csharp
[MyCustomAsyncActionFilter]
```

---

## Index3 – Exception Filter

```csharp
[ExceptionFilter]
```

Throws test exception and handles it gracefully.

---

## Index4 – Performance Filter

```csharp
[PerformanceTimerFilter]
```

Simulates delay and measures execution time.

---

## Index5 – Logger Filter (DI)

```csharp
[TypeFilter(typeof(LoggerFilter))]
```

Logs action start & end times.

---

# 🏗 Filter Execution Order

1. Authorization Filters
2. Resource Filters
3. Action Filters
4. Exception Filters
5. Result Filters

---

# 🧩 Middleware vs Filters

| Middleware | Filters |
|------------|----------|
| Runs for every request | Runs only for MVC actions |
| Global | Can be applied per controller/action |
| Works before routing | Works after routing |
| Handles HTTP pipeline | Handles MVC pipeline |

---

# 📂 Folder Structure

```
/Controllers
    FilterController.cs

/Filters
    ExceptionFilter.cs
    LoggerFilter.cs
    MyCustomActionFilter.cs
    MyCustomAsyncActionFilter.cs
    PerformanceTimerFilter.cs
    ValidateModelFilter.cs

Program.cs
```

---

# 🧪 How to Test

Run application:

```bash
dotnet run
```

Test URLs:

```
/Filter/Index1
/Filter/Index2
/Filter/Index3
/Filter/Index4
/Filter/Index5
```

---

# ⭐ Key Learning Outcomes

- Understand ASP.NET Core pipeline
- Create custom filters
- Use Dependency Injection inside filters
- Handle exceptions globally
- Measure performance
- Implement logging
- Validate models automatically

---

# 👨‍💻 Author

Mohamed Hatem  
Software Engineer

---
