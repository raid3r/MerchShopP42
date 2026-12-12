using MerchShopP42.Models;
using FluentValidation;
using MerchShopP42.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();

// База даних (EF Core, SQLite)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<MerchShopDb>(options =>
    options.UseSqlite(connectionString));

// Identity
builder.Services.AddIdentityCore<AppUser>(options =>
{
    options.Lockout.MaxFailedAccessAttempts = 3;

    // Налаштування пароля - вимоги до складності пароля
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 4;
    options.Password.RequiredUniqueChars = 0;

    options.User.RequireUniqueEmail = true;

    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedEmail = false;
    options.SignIn.RequireConfirmedPhoneNumber = false;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<MerchShopDb>()
    .AddSignInManager();


// JWT Authentication
// Secret key for signing JWT tokens 

var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];


builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.FromSeconds(30), // Додатковий час для перевірки терміну дії токена

            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwtKey)),
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("BackDoorPolicy", policy =>
    {
        policy.RequireAssertion(context =>
        {
            var httpContext = context.Resource as Microsoft.AspNetCore.Http.HttpContext;

            if (httpContext == null)
            {
                return false;
            }

            var backDoorHeader = httpContext.Request.Headers["X-BackDoor"].FirstOrDefault();
            var backDoorKey = builder.Configuration["BackDoor:Key"];

            if (backDoorHeader == backDoorKey)
            {
                return true;
            }

            return false;
        });
    });
});
builder.Services.AddScoped<TokenService>();

// Authorization: Bearer YOUR_TOKEN


// AutoMapper
builder.Services.AddAutoMapper(o => { }, typeof(Program));
// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Додаємо контролери
builder.Services.AddControllers();

// Репозиторії
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Сервіси
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IManagerOrderService, ManagerOrderService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

var app = builder.Build();

app.UseAuthentication(); // розуміє який користувач робить запит, перевіряє токен і роль користувача
app.UseAuthorization(); // перевіряє чи користувач має доступ до цього ресурсу


// /api/products -> ProductController -> GetProducts()
// /api/products -> MapGet("/api/products", async () =>


// Використовуємо статичні файли (wwwroot)
app.UseStaticFiles();
// Використовуємо маршрутизацію по замовчуванню на сторінку index.html (для SPA)
app.MapFallbackToFile("index.html");

app.MapControllers();

app.MapGet("/health", () => "OK");


var roles = new[] { Roles.Admin, Roles.Manager, Roles.User };
var roleManager = app.Services.CreateScope().ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
foreach (var item in roles)
{
    var roleExists = await roleManager.RoleExistsAsync(item);
    if (!roleExists)
    {
        await roleManager.CreateAsync(new IdentityRole(item));
    }
}


app.Run();


/*
 
+Моделі (EF Core)

Product: Id, Name, Price, IsAvailable
Order: Id, Status (Cart / Placed), CreatedAt, PlacedAt (може бути null), List<OrderItem> Items
OrderItem: Id, OrderId, ProductId, Quantity, UnitPrice (ціна, зафіксована в момент додавання)

Кошик — це просто замовлення зі статусом Cart.

+Додайте 5–6 товарів через seed-дані.
`
Entity Framework (SQLite, Tools, Design)
AutoMapper (DTOs, Mapping Profiles)
FluentValidation (DTOs Validation)

+ Список NuGet-пакетів:
Microsoft.EntityFrameworkCore.Sqlite
Microsoft.EntityFrameworkCore.Design
Microsoft.EntityFrameworkCore.Tools
AutoMapper
FluentValidation
FluentValidation.DependencyInjectionExtensions


Тестування та перевірка - http файли

---

Частина 1 — Каталог

GET /api/products — список ProductDto (Id, Name, Price), лише товари з IsAvailable = true
GET /api/products/{id} — один товар або 404

Частина 2 — Кошик

POST /api/orders — створює порожній кошик, повертає 201 і його id
GET /api/orders/{id} — перегляд кошика (OrderDto): позиції з назвою, кількістю, ціною та сумою рядка + загальна сума
POST /api/orders/{id}/items — тіло { "productId": 3, "quantity": 2 }. Якщо товар уже є в кошику, збільшити кількість
DELETE /api/orders/{id}/items/{productId} — прибрати позицію з кошика

Частина 2.1
POST /api/orders/{id}/clear — очистити всі позиції, але не видаляти сам кошик. Порожній кошик не можна оформити
POST /api/orders/{id}/items - дозволимо приймати від'ємну кількість (quantity < 0) для зменшення кількості. Якщо кількість стає <= 0, видаляємо позицію з кошика.


+OrderStatus::Cart / OrderStatus::Placed
+OrderItemDto: ProductId, Name, Quantity, UnitPrice, TotalPrice
+OrderDto: Id, Status, CreatedAt, PlacedAt, List<OrderItemDto>, TotalAmount
+OrderMapping: Order -> OrderDto, OrderItem -> OrderItemDto
+AddOrderItemDto: ProductId, Quantity (вхідне DTO)
+AddOrderItemDtoValidator: ProductId > 0, ProductId існує в базі та він наявний, Quantity > 0
OrderController

Частина 3 — Оформлення замовлення

POST /api/orders/{id}/checkout — статус стає Placed, записується PlacedAt
Порожній кошик оформити не можна: 400
Після оформлення будь-яке додавання чи видалення повертає 409 Conflict із зрозумілим повідомленням



Створи фронтенд для цього API 
Тільки js без фрейсворків, використовуючи fetch для запитів до API
стилізуй це як сучасний магазин мерчу 
реалізуй перегляд товарів, додавання в кошик, перегляд кошика, 
видалення товарів з кошика, 
оформлення замовлення
використай усі методи API. в бекенд змін не вносити.
якщо методів не вистачає скажи про це


---
Створити юніт-тести для OrderService та OrderController, використовуючи xUnit та Moq.


Microsoft.AspNetCore.Mvc.Testing
Microsoft.EntityFrameworkCore.InMemory


ASP.NET Identity + Microsoft.AspNetCore.Identity.EntityFrameworkCore                          + JWT


Microsoft.AspNetCore.Authentication.JwtBearer


eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJlOTRjOWVmYS1hN2ZmLTRmYzYtODhlYi1mOWZmMWE0ZDE4ZWUiLCJlbWFpbCI6InRlc3QxQHRlc3QuY29tIiwiRGlzcGxheU5hbWUiOiJUZXN0IFVzZXIgMSIsImp0aSI6ImRmYmI2NWFiLWI3Y2MtNDkyNy05YmZmLWEzYmQ4ODRjNTNkNyIsImV4cCI6MTc5Njc1NTA1NCwiaXNzIjoiTWVyY2hTaG9wUDQyIiwiYXVkIjoid3d3Lm1lcmNoc2hvcHA0Mi5jb20ifQ.S4OhhuhyXk2WAk93ep3Rm_phyUsygVVZaZtk0FKDu50


header: алгоритм підпису

eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9
.

payload: вміст даних

eyJzdWIiOiJlOTRjOWVmYS1hN2ZmLTRmYzYtODhlYi1mOWZmMWE0ZDE4ZWUiLCJlbWFpbCI6InRlc3QxQHRlc3QuY29tIiwiRGlzcGxheU5hbWUiOiJUZXN0IFVzZXIgMSIsImp0aSI6ImRmYmI2NWFiLWI3Y2MtNDkyNy05YmZmLWEzYmQ4ODRjNTNkNyIsImV4cCI6MTc5Njc1NTA1NCwiaXNzIjoiTWVyY2hTaG9wUDQyIiwiYXVkIjoid3d3Lm1lcmNoc2hvcHA0Mi5jb20ifQ
.

signature: контрольний хеш, створений HMACSHA256(заголовок + дані + секретний ключ)

S4OhhuhyXk2WAk93ep3Rm_phyUsygVVZaZtk0FKDu50



Додати пакет Microsoft.AspNetCore.Authentication.JwtBearer

Переробити авторизацію на JWT токени 

 */


