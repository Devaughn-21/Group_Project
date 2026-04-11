# MD Auto Shop — How It Works (For Dummies)



This document explains how the web app is built, what each part does, and where to find it in the project. Written so that if someone asks you a question during a demo or review, you know exactly where to point.

---

## Is this MVC or Razor Pages?

**This is a Razor Pages project — NOT MVC.**

Here is the key difference in plain English:

| | MVC | Razor Pages |
|---|---|---|
| Structure | Separate Controllers, Views, Models folders | Each page has its own `.cshtml` (view) + `.cshtml.cs` (logic) file side-by-side |
| How routing works | Routes go through a Controller action method | Routes go directly to the Page file by its folder path |
| Where the logic lives | In a Controller class | In a `PageModel` class right next to the view |

In this project, there are **no Controllers**. Every page in `Pages/` is self-contained. For example, `Pages/Products/Index.cshtml` is the view and `Pages/Products/Index.cshtml.cs` is the C# logic behind it. That pairing is the Razor Pages pattern.

You can confirm this in `Program.cs` — it calls `builder.Services.AddRazorPages()` and `app.MapRazorPages()`, not `AddControllersWithViews()`.

---

## The Big Picture — How a Request Flows

When a user visits a URL like `/Products`, here is what happens step by step:

```
Browser requests /Products
       ↓
ASP.NET Core matches the route to Pages/Products/Index.cshtml
       ↓
It runs OnGet() in Index.cshtml.cs (the PageModel)
       ↓
OnGet() calls ProductRepository.GetAll() to fetch data
       ↓
The data is stored in a property (Products list)
       ↓
The .cshtml file renders HTML using that data
       ↓
The HTML is sent back to the browser
```

---

## Project Folder Structure — Where Everything Lives

```
Assignment_1/
├── Models/                  ← Data shapes (what things look like)
├── Repositories/            ← Data storage (where data is kept and managed)
├── Pages/                   ← Every page the user sees
│   ├── Products/            ← Full CRUD for auto parts
│   ├── Services/            ← Full CRUD for auto services
│   ├── Shared/              ← Layout and reusable partial views
│   ├── Index.cshtml         ← Home page
│   ├── Login.cshtml         ← Login page
│   └── Dashboard.cshtml     ← Customer's personal dashboard
├── wwwroot/                 ← Static files (CSS, JS, images)
└── Program.cs               ← App startup and configuration
```

---

## Models — The Data Shapes

**Location:** `Assignment_1/Models/`

Models are simple C# classes that describe what a piece of data looks like. They also hold **validation rules** using attributes.

| File | What it represents |
|---|---|
| `Product.cs` | An auto part (name, price, category, stock quantity) |
| `ProductCategory.cs` | An enum — the categories a product can belong to (Engine, Brakes, Tires, etc.) |
| `Service.cs` | An auto service (name, price, duration in hours, category) |
| `ServiceCategory.cs` | An enum — the categories a service can belong to (Maintenance, Repair, etc.) |
| `Customer.cs` | A logged-in user (username, password, full name) |
| `ProductOrder.cs` | A record of a customer ordering a product |
| `ServiceBooking.cs` | A record of a customer booking a service |

**How validation works:**
Attributes like `[Required]`, `[MaxLength(100)]`, and `[Range(0.01, 9999.99)]` are placed directly on model properties. ASP.NET Core reads these automatically and refuses to save invalid data. On the front end, jQuery Validation reads them too and shows errors before the form even submits.

Example from `Product.cs`:
```csharp
[Required]
[MaxLength(100)]
[Display(Name = "Product Name")]
public string Name { get; set; }

[Range(0.01, 9999.99, ErrorMessage = "Price must be between $0.01 and $9999.99")]
public decimal Price { get; set; }
```

---

## Repositories — The Data Storage

**Location:** `Assignment_1/Repositories/`

Because this project has no database, all data lives in **static in-memory lists**. A repository is just a class that manages one of those lists and provides methods to read and write it.

| File | What it manages |
|---|---|
| `ProductRepository.cs` | List of Products. Pre-seeded with 6 sample parts. |
| `ServiceRepository.cs` | List of Services. Pre-seeded with 6 sample services. |
| `CustomerRepository.cs` | 3 hardcoded customer accounts used for login. |
| `OrderRepository.cs` | List of ProductOrders placed by customers. |
| `BookingRepository.cs` | List of ServiceBookings made by customers. |

**Common methods on each repository:**
- `GetAll()` — return every record
- `GetById(id)` — return one record by its ID
- `Add(item)` — add a new record (auto-assigns an ID)
- `Update(item)` — replace an existing record's fields
- `Delete(id)` — remove a record by ID

**Important note:** Because the data is in-memory, it **resets every time the app restarts**. There is no database file being written to disk.

---

## Pages — What the User Sees

**Location:** `Assignment_1/Pages/`

Every page has two files:
- `.cshtml` — the HTML template (the view)
- `.cshtml.cs` — the C# logic (the PageModel)

### Home Page
**Files:** `Pages/Index.cshtml` + `Pages/Index.cshtml.cs`

The landing page. Shows the shop name, a hero banner, and three cards linking to Products, Services, and Login. The `.cs` file does nothing except let the page load (`OnGet()` is empty).

---

### Products — Full CRUD
**Location:** `Pages/Products/`

| Page | URL | What it does |
|---|---|---|
| `Index` | `/Products` | Lists all products. Has a category filter dropdown. Shows each product via the `_ProductCard` partial. |
| `Create` | `/Products/Create` | Form to add a new product. Validates on submit. On success, sets a TempData success message and redirects to Index. |
| `Edit` | `/Products/Edit/3` | Loads an existing product into the form. Same validation as Create. Saves changes on submit. |
| `Delete` | `/Products/Delete/3` | Shows product info and asks for confirmation. On POST, deletes the product and redirects. |
| `Details` | `/Products/Details/3` | Read-only view of all fields for one product. Has Edit and Delete buttons. |

The number in the URL (e.g., `/3`) is the product's ID, passed as a route parameter.

---

### Services — Full CRUD
**Location:** `Pages/Services/`

Exact same structure as Products, but for auto services. The only difference is the fields (services have `DurationHours` instead of `StockQuantity`).

---

### Login Page
**Files:** `Pages/Login.cshtml` + `Pages/Login.cshtml.cs`

Shows a username/password form. On submit, it calls `CustomerRepository.Authenticate()` which checks the hardcoded user list. If valid, it stores the customer's ID and name in **Session** and redirects to the Dashboard. If invalid, it adds a model error and shows the form again.

**Demo accounts you can use:**
- `john` / `password1`
- `jane` / `password2`
- `dev` / `password3`

---

### Dashboard Page
**Files:** `Pages/Dashboard.cshtml` + `Pages/Dashboard.cshtml.cs`

Only accessible when logged in. On `OnGet()`, it checks if a `CustomerId` exists in the session. If not, it redirects to Login. If yes, it loads that customer's orders and bookings and displays them in two tables side by side. There is a Logout button that clears the session and redirects back to Login.

---

## Shared — Layout and Partial Views

**Location:** `Pages/Shared/`

| File | What it does |
|---|---|
| `_Layout.cshtml` | The master HTML template. Every page is rendered inside this. Contains the navbar, footer, and the spot where `@RenderBody()` injects each page's content. |
| `_TempDataMessages.cshtml` | A partial view that displays green (success) or red (error) alerts when TempData contains a message. Included in `_Layout.cshtml` so it appears on every page automatically. |
| `_ProductCard.cshtml` | A reusable card component for displaying a product. Used in `Products/Index.cshtml` in a loop. |
| `_ServiceCard.cshtml` | Same as above, but for services. Used in `Services/Index.cshtml`. |
| `_ValidationScriptsPartial.cshtml` | Built-in Razor Pages partial that loads jQuery Validation so forms validate on the client side before submitting. |

---

## TempData — Flash Messages After Actions

TempData is a short-lived storage mechanism. Data placed in it survives exactly **one redirect** and is then automatically cleared. This makes it perfect for "success" messages after creating, editing, or deleting something.

**How it's used in this project:**

1. In the PageModel (e.g., `Products/Create.cshtml.cs`):
```csharp
TempData["SuccessMessage"] = "Product \"Oil Filter\" was added successfully.";
return RedirectToPage("Index");
```

2. After the redirect, `_TempDataMessages.cshtml` reads TempData and displays a dismissible Bootstrap alert.

3. On the next page load TempData is automatically cleared — the message only shows once.

---

## Session — Keeping the User Logged In

Session is how the app remembers who is logged in between requests (HTTP is stateless by default).

**How login works:**
1. User submits username/password on `/Login`
2. `CustomerRepository.Authenticate()` finds the matching customer
3. The customer's ID and name are stored in session:
   ```csharp
   HttpContext.Session.SetInt32("CustomerId", customer.Id);
   HttpContext.Session.SetString("CustomerName", customer.FullName);
   ```
4. On every subsequent request, the Dashboard checks for that session value:
   ```csharp
   var customerId = HttpContext.Session.GetInt32("CustomerId");
   if (customerId == null) return RedirectToPage("/Login");
   ```
5. On logout, `HttpContext.Session.Clear()` wipes the session.

Session is configured in `Program.cs` with a 30-minute idle timeout.

---

## Program.cs — App Startup

**File:** `Assignment_1/Program.cs`

This is where the app is configured before it starts. The key lines are:

```csharp
builder.Services.AddRazorPages();       // Enables Razor Pages
builder.Services.AddSession(...);       // Enables session support

app.UseSession();                       // Activates session middleware
app.MapRazorPages();                    // Maps URL routes to Pages/
```

Everything else (HTTPS redirect, routing, authorization) is standard ASP.NET Core middleware boilerplate.

---

## wwwroot — Static Files

**Location:** `Assignment_1/wwwroot/`

These files are served directly to the browser without any server-side processing.

| Folder/File | What it contains |
|---|---|
| `css/site.css` | Custom styles — hero section, card hover effects, color theme |
| `js/site.js` | Empty by default (no custom JS added) |
| `lib/bootstrap/` | Bootstrap 5 — the CSS framework used for layout, buttons, cards, alerts, etc. |
| `lib/jquery/` | jQuery — required by jQuery Validation |
| `lib/jquery-validation/` | jQuery Validation plugin — powers client-side form validation |

---

## Filtering — How the Search/Filter Works

On `Products/Index` and `Services/Index`, there is a category dropdown. When you change it, the form submits via GET with a `categoryFilter` query string parameter (e.g., `/Products?categoryFilter=Brakes`).

The `OnGet()` handler receives that parameter:
```csharp
public void OnGet(string categoryFilter = "")
{
    if (Enum.TryParse<ProductCategory>(categoryFilter, out var cat))
        Products = ProductRepository.GetByCategory(cat);
    else
        Products = ProductRepository.GetAll();
}
```

No JavaScript needed — it's a plain HTML form with `method="get"`.

---

## Common Questions You Might Be Asked

**Q: Where is the database?**
A: There is no database. All data is stored in static in-memory lists inside the Repository classes. It resets on every app restart.

**Q: How does validation work?**
A: Model validation attributes (e.g., `[Required]`, `[Range]`) are defined on the Model class. ASP.NET Core checks `ModelState.IsValid` in the PageModel before saving. jQuery Validation also runs on the client side before the form submits, using the same attributes.

**Q: What is a partial view?**
A: A partial view is a reusable chunk of HTML you can include inside other pages using `<partial name="..." />`. In this project: `_TempDataMessages` shows alerts, `_ProductCard` and `_ServiceCard` display item cards in the index pages.

**Q: How does the navbar know whether to show Login or My Account?**
A: The `_Layout.cshtml` checks the session directly: `@if (Context.Session.GetInt32("CustomerId") != null)`. If the session has a customer ID, it shows "My Account (Name)". Otherwise it shows "Login".

**Q: What is `[BindProperty]` for?**
A: When a form is submitted (POST), ASP.NET Core needs to map the form fields back to a C# object. `[BindProperty]` on a property in the PageModel tells the framework "fill this object from the incoming form data automatically."

**Q: What does `TempData` do?**
A: TempData stores a value that survives exactly one redirect. It is used to show a success or error message after a create/edit/delete operation, without the message showing up again if the user refreshes.

**Q: What is the difference between `OnGet()` and `OnPost()`?**
A: `OnGet()` runs when the user navigates to a page (browser sends a GET request). `OnPost()` runs when a form is submitted (browser sends a POST request). Razor Pages automatically routes to the right handler based on the HTTP method.
