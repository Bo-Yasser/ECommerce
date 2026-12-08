# E-Commerce Backend Platform

A feature-rich e-commerce backend built with **ASP.NET Core 10**, designed around explicit business rules, reliable transactional workflows, secure identity management, inventory consistency, multi-currency pricing, and provider-based integrations.

The solution follows **Clean Architecture** and uses a domain-oriented approach to keep business behavior independent from HTTP, persistence, and third-party services.

**Repository:** [Bo-Yasser/ECommerce](https://github.com/Bo-Yasser/ECommerce) · **Active development branch:** `Dev` · **Target framework:** `.NET 10`

---

## Table of Contents

- [Technology Stack](#technology-stack)
- [Architecture](#architecture)
- [Solution Structure](#solution-structure)
  - [Project Responsibilities](#project-responsibilities)
- [Core Modules](#core-modules)
- [Module Details](#module-details)
  - [Authentication and Identity](#authentication-and-identity)
  - [User and Address Management](#user-and-address-management)
  - [Product Catalog](#product-catalog)
  - [Shopping Basket and Guest Sessions](#shopping-basket-and-guest-sessions)
  - [Concurrency Control: RowVersion and Optimistic Concurrency](#concurrency-control-rowversion-and-optimistic-concurrency)
  - [Hybrid Multi-Currency Pricing](#hybrid-multi-currency-pricing)
  - [Inventory Management](#inventory-management)
  - [Payment Gateway Integration](#payment-gateway-integration)
  - [Product Images and Attachment Storage](#product-images-and-attachment-storage)
  - [Order Management](#order-management)
  - [Delivery Management](#delivery-management)
  - [Administration and Email Workflows](#administration-and-email-workflows)
- [Engineering and Cross-Cutting Concerns](#engineering-and-cross-cutting-concerns)
- [API Overview](#api-overview)
- [Getting Started](#getting-started)
  - [Prerequisites](#prerequisites)
  - [Clone and Restore](#clone-and-restore)
  - [Configure Secrets](#configure-secrets)
- [Configuration](#configuration)
- [Database Initialization](#database-initialization)
- [Running the API](#running-the-api)
- [Security Notes](#security-notes)
- [License](#license)

---

## Technology Stack

| Area | Technologies |
| --- | --- |
| Platform | C#, .NET 10, ASP.NET Core Web API |
| Data access | Entity Framework Core 10, SQL Server |
| Identity | ASP.NET Core Identity, JWT Bearer Authentication |
| Application messaging | MediatR, CQRS |
| Validation | FluentValidation |
| Object mapping | Mapster |
| Caching | .NET HybridCache, Redis, distributed in-memory cache, IMemoryCache |
| Payments | Stripe.NET |
| Exchange rates | Frankfurter API, HttpClient |
| Image processing | SkiaSharp |
| Image storage | Cloudinary |
| Email | MailKit, SMTP |
| API documentation | Swagger / Swashbuckle |
| API versioning | Asp.Versioning |

## Architecture

The solution applies **Clean Architecture** with clear dependency boundaries. The API layer handles HTTP concerns, the UseCases layer coordinates application workflows, the Domain layer owns business rules, and Infrastructure provides implementations for persistence, caching, identity, and external integrations.

```mermaid
flowchart TD
    Client[Web / Mobile Clients] --> API[ASP.NET Core API]
    API --> UC[UseCases<br/>CQRS · MediatR · Validation]
    UC --> Domain[Domain<br/>Entities · Value Objects · Business Rules]
    API --> Infra[Infrastructure Implementations]
    Infra -. implements application interfaces .-> UC
    Infra --> SQL[(SQL Server)]
    Infra --> Cache[(HybridCache / Redis)]
    Infra --> Stripe[Stripe]
    Infra --> FX[Frankfurter Exchange Rates]
    Infra --> Cloudinary[Cloudinary]
    Infra --> SMTP[SMTP / MailKit]
```

The Domain project does not depend on ASP.NET Core, Entity Framework Core, or external provider SDKs. Application workflows depend on interfaces, while Infrastructure supplies their concrete implementations through dependency injection.

## Solution Structure

```
ECommerce/
├── ECommerce.API/                 # Controllers, contracts, middleware, API configuration
├── ECommerce.Domain/              # Domain entities, aggregates, errors, repositories, specifications
├── ECommerce.UseCases/            # Commands, queries, handlers, validators, application abstractions
├── ECommerce.Infrastructure/      # EF Core, Identity, caching, payment, email, currency, storage
├── ECommerce.DatabaseInitializer/ # Database migrations and data seeding
└── ECommerce.slnx
```

### Project Responsibilities

**ECommerce.API** contains versioned controllers, request and response contracts, authentication configuration, CORS, Swagger, API response helpers, and centralized exception handling.

**ECommerce.Domain** contains business entities and aggregates, domain operations, enums, typed errors, the Result abstraction, repository contracts, and specification contracts.

**ECommerce.UseCases** contains CQRS commands and queries, handlers, request validators, response models, application interfaces, pricing utilities, and the MediatR validation pipeline.

**ECommerce.Infrastructure** implements persistence, ASP.NET Core Identity, token services, repositories, caching, exchange-rate retrieval, Stripe integration, email delivery, image processing, and Cloudinary storage.

**ECommerce.DatabaseInitializer** applies migrations for both database contexts and runs the configured seeders.

---

## Core Modules

Authentication & Authorization, User & Address Management, Product Catalog, Shopping Basket, Order Management, Inventory Management, Hybrid Multi-Currency Pricing, Payment Gateway Integration, Product Images & Attachment Storage, Delivery Management, Administration, Email Verification & Account Recovery.

## Module Details

### Authentication and Identity

The authentication module supports separate authentication flows for browser-based and mobile clients while sharing the same identity and session-management logic.

Registration starts as a pending registration rather than immediately creating an active account. A numeric email OTP is generated and sent to the user; the account is activated only after successful email confirmation. OTP handling includes expiration, failed-attempt limits, resend throttling, and protected OTP storage. Password recovery follows an email verification flow and revokes active sessions after a successful password reset.

Authentication uses short-lived JWT access tokens and persistent refresh tokens. Access tokens carry user identity, roles, a security stamp, and a session identifier. The API validates issuer, audience, signing key, and token lifetime, then checks that the token’s security stamp and session are still current.

Refresh tokens are generated using cryptographically secure randomness. Only their SHA-256 hashes are stored in the database. Refresh operations rotate the token inside a database transaction; reuse of a revoked refresh token is treated as a potentially compromised session and causes the remaining active tokens for that session to be revoked. The system also supports a configurable per-user session limit, revoking an individual session, and logging out from other devices.

**Web authentication** uses `HttpOnly`, `Secure`, `SameSite=Strict` cookies for the access and refresh tokens. The refresh cookie is scoped to the web session endpoints, and token values are not returned in the web login or refresh response body.

**Mobile authentication** returns the access token, refresh token, and access-token expiration in the response body. Mobile refresh and logout operations receive the refresh token in the request body. The mobile application is responsible for storing tokens in the platform’s secure storage facility, such as iOS Keychain or Android Keystore.

### User and Address Management

Authenticated users can manage their profile, change their password, and maintain saved shipping addresses. Address operations are scoped to the authenticated user, including retrieval, updates, deletion, and default-address selection. Administrative user operations include user lookup, role assignment or removal, and account locking or unlocking.

### Product Catalog

The catalog supports products, product brands, and product types. Product queries support pagination, filtering, sorting, and lookup by identifier. Product data can include a main image and additional product images, while product pricing supports the currency-resolution pipeline described below.

Product image operations are handled through the image-processing and storage abstractions rather than placing provider-specific logic in the application layer.

### Shopping Basket and Guest Sessions

The basket supports both authenticated customers and anonymous visitors. Basket data is stored through a dedicated `IBasketStore` abstraction backed by the .NET HybridCache implementation; Redis is used when a Redis connection is configured, with distributed in-memory caching available as a fallback.

For authenticated users, the buyer identifier comes from the authenticated identity. For guests, the API supports two session-identification mechanisms: a `guest-session` cookie for browser clients and an `X-Buyer-Id` header for mobile or other clients. The guest browser cookie is `HttpOnly`, `Secure`, `SameSite=Strict`, and configured with a 30-day lifetime. The client-provided guest identifier is used to locate the anonymous basket; it is not treated as an authenticated user identity.

Basket operations include adding products, increasing or setting item quantities, removing individual items, clearing the basket, and retrieving a currency-aware basket response. The response builder resolves product prices in the requested supported currency, reports available stock, and identifies unavailable or insufficiently stocked items.

After login, an authenticated customer can merge the guest basket into the account basket. The merge workflow combines matching product quantities, checks per-item quantity limits and current stock, removes products that are no longer available, adjusts quantities when stock is insufficient, and returns a list of merge adjustments. After a successful merge, the anonymous basket is removed and the guest session cookie is cleared.

### Concurrency Control: RowVersion and Optimistic Concurrency

**Optimistic concurrency** is implemented using SQL Server `rowversion` columns on `Product`, `DeliveryMethod`, `Stock`, and `Order`. `RefreshToken` also uses a rowversion concurrency token at the persistence level.

For product and delivery-method updates, stock adjustments, and order lifecycle operations, the client submits the version it last received with the corresponding resource. The application checks the expected version before applying the operation, while EF Core's `rowversion` concurrency check protects the database write against concurrent modifications.

Stale updates are returned as conflict responses rather than silently overwriting newer data.

### Hybrid Multi-Currency Pricing

The pricing system uses a configurable base currency, a configurable default display currency, and a list of supported customer currencies. The current configuration uses **USD** as the base currency, **EGP** as the default currency, and supports **EGP, USD, and EUR**.

Products and delivery methods can provide explicit prices for selected currencies through currency price overrides. When an explicit price is unavailable, the pricing resolver converts the base-currency price using an exchange-rate quote retrieved through the `IExchangeRateService` abstraction. The current provider implementation uses the Frankfurter API and caches retrieved rates in memory for six hours.

Basket and catalog responses can be requested in a supported currency. During order creation, the applicable exchange-rate quote is stored in an order snapshot along with the base currency, quote currency, rate, date, and provider. The order therefore retains the exchange-rate context used to resolve its purchase-time prices instead of recalculating historical prices from a later exchange rate. Payment amount conversion also accounts for the target currency’s minor-unit representation.

### Inventory Management

Inventory is modeled independently from the product catalog. Each product has a stock record, and inventory changes are represented by stock transactions rather than silently overwriting a quantity.

The stock aggregate exposes controlled operations for deduction, restoration, and manual quantity adjustment. Each transaction records the quantity before the change, the change amount, the resulting quantity, the transaction type, and optional notes or a reference to the related operation. Stock availability can be queried and classified as in stock, low stock, or out of stock.

Stock deduction during order placement and restoration during order cancellation are coordinated with the corresponding order operation through database transactions. Database constraints also protect against negative stock quantities.

### Payment Gateway Integration

Payment processing is separated from order orchestration through the `IPaymentGateway` and `IPaymentWebhookParser` abstractions. The application selects a gateway by provider identifier, while the Infrastructure layer contains the provider-specific implementation. **Stripe is the currently registered payment gateway implementation.** The abstraction allows additional gateways to be integrated without placing provider SDK calls in the Domain or UseCases projects.

An order can have multiple payment attempts, each with its own provider, attempt number, status, and provider reference. The payment workflow can create a new attempt or resume an existing attempt with the same provider. It also contains the reconciliation and safe-switching logic needed when additional gateway adapters are registered: the previous provider session must be resolved and terminal or safely closed before a different provider is used. With the current dependency-injection configuration, Stripe is the only registered gateway.

Stripe PaymentIntents are created with an idempotency key and metadata linking the payment attempt and order. Payment status is mapped into the application’s payment state model. Webhook handling validates the provider signature, identifies the related order and payment attempt, retrieves the payment from the provider for reconciliation, applies the verified status transition, and records processed provider events to make duplicate webhook delivery idempotent.

### Product Images and Attachment Storage

Image handling is divided into two application abstractions: `IImageProcessor` and `IImageStorage`. The current image processor uses SkiaSharp to inspect and decode uploaded images, validate supported formats and dimensions, enforce upload-size limits, and reject unsupported animated images. Processing is bounded to control concurrent image decoding.

The current storage adapter uses Cloudinary and returns both a secure URL and a provider storage key. Keeping processing and storage behind separate interfaces isolates application workflows from Cloudinary-specific SDK types and makes the storage implementation replaceable without changing product use cases.

### Order Management

Order creation is available to authenticated customers and starts from their stored basket. The application validates the basket products, requested quantities, stock availability, selected delivery method, and ownership of the shipping address before creating the order.

Orders preserve purchase-time information instead of relying on mutable catalog data. Product details and resolved unit prices are copied into order items, delivery information and shipping prices are snapshotted, and the selected currency and applicable exchange-rate quote are stored with the order. An optional idempotency key allows a repeated order-creation request from the same user to return the already-created order rather than create a duplicate.

Order creation and stock deduction are coordinated within a database transaction. The order aggregate controls its state transitions and payment-related state, while cancellation coordinates payment-session closure and stock restoration. Administrative workflows include order retrieval and lifecycle operations such as processing, shipping, and delivery, with carrier and tracking information recorded where applicable.

### Delivery Management

Delivery methods are managed independently and can be queried by customers. Each method contains delivery information and pricing, including explicit currency prices where configured. When an order is created, the selected delivery method’s relevant details and resolved price are copied into the order so later changes to the delivery-method catalog do not rewrite an existing order’s purchase-time information.

### Administration and Email Workflows

Administrative capabilities are protected by role-based authorization and cover user administration, product catalog management, brands and types, delivery methods, order operations, and stock management. Identity roles include the configured administrative and customer roles.

Email delivery is implemented through MailKit and SMTP. It is used for registration verification and account recovery workflows, with OTP generation, protection, expiration, and request controls handled by application services and configured policies.

---

## Engineering and Cross-Cutting Concerns

| Concern | Implementation |
| --- | --- |
| Application flow | CQRS with MediatR commands, queries, and handlers |
| Domain behavior | Rich domain entities, aggregate operations, private setters, and factory methods |
| Expected failures | A typed Result pattern with centralized domain/application errors |
| Validation | FluentValidation with a MediatR validation behavior |
| Query composition | A custom Specification Pattern with reusable filtering, ordering, includes, and projection support |
| Persistence | EF Core configurations, SQL Server constraints, and explicit unit-of-work boundaries |
| Audit metadata | EF Core interceptors for creation and update timestamps and user identifiers |
| Soft deletion | A SaveChanges interceptor that converts entity deletion into a soft-delete update |
| Concurrency | SQL Server rowversion across Product, DeliveryMethod, Stock, Order, and RefreshToken |
| API errors | Centralized exception handling and Problem Details-style error responses with trace identifiers |
| API responses | Consistent response envelopes and pagination metadata |
| API versioning | URL-segment and `X-Api-Version` version readers; default API version is `1.0` |
| Caching | HybridCache with optional Redis distributed backing and configured basket expiration policies |
| Configuration | Strongly typed Options, startup validation, and environment-based configuration |

The API uses the versioned route pattern `/api/v{version:apiVersion}/[controller]`. Swagger is enabled in Development and can also be enabled in other environments through `Swagger:EnableInProduction`. CORS allowed origins are configured explicitly, with credentials support for the browser authentication flow.

## API Overview

The main API areas are organized by controller and business capability:

| Controller | Responsibility |
| --- | --- |
| `AuthController` | Registration, email confirmation, OTP resend, web/mobile login, token refresh, logout, session revocation, password recovery |
| `UsersController` | Current-user profile, password changes, saved shipping addresses |
| `AdminUsersController` | Administrative user listing, role management, account locking and unlocking |
| `ProductsController` | Product catalog queries, product administration, image upload and management |
| `BrandsController` | Product brand management and queries |
| `TypesController` | Product type management and queries |
| `BasketController` | Guest and authenticated baskets, item operations, basket merge |
| `OrdersController` | Customer and administrative order queries, order creation, lifecycle operations, payment-session initiation |
| `PaymentsController` | Payment-provider webhook endpoint |
| `StocksController` | Administrative stock queries, transaction history, and concurrency-aware stock adjustments |
| `DeliveryMethodsController` | Delivery method queries and administration |

All routes are versioned. For example, the API base path for version 1.0 is `/api/v1.0`.

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server instance
- Redis (optional; the application falls back to distributed in-memory caching when no Redis connection is configured)
- Stripe account and webhook signing secret
- Cloudinary account for product image storage
- SMTP credentials for email delivery

The exchange-rate integration currently uses the Frankfurter API through `HttpClient`.

### Clone and Restore

```bash
git clone https://github.com/Bo-Yasser/ECommerce.git
cd ECommerce
git switch Dev
dotnet restore ECommerce.slnx
dotnet build ECommerce.slnx
```

### Configure Secrets

Supply the required configuration through environment variables, .NET User Secrets for local development, or a secure configuration provider in deployment. Do not commit credentials, signing keys, connection strings containing passwords, or provider secrets to source control.

The repository ignores `appsettings.Development.json`; use that file only for local configuration if preferred, and keep it out of commits.

## Configuration

The application binds and validates its configuration at startup. The following configuration sections are used by the application. Provide the required values for the features and integrations enabled in your environment:

| Configuration section | Important settings |
| --- | --- |
| `ConnectionStrings` | `DefaultConnection` for SQL Server; optional `Redis` connection |
| `Jwt` | `SecretKey`, `Issuer`, `Audience`, access-token lifetime, refresh-token lifetime, maximum sessions |
| `Seed:SuperAdmin` | `Email`, `Password`, optional `DisplayName` for the initial `SuperAdmin` account |
| `MailSettings` | SMTP `Host`, `Port`, `SenderName`, `SenderEmail`, and `Password` |
| `EmailVerification` | OTP length, expiration, failed-attempt limit, resend interval, lock duration |
| `Stripe` | `SecretKey`, `PublishableKey`, `WebhookSecret` |
| `Cloudinary` | `CloudName`, `ApiKey`, `ApiSecret`, `PublicIdPrefix` |
| `Currencies` | `BaseCurrency`, `DefaultCurrency`, `SupportedCurrencies` |
| `Cors` | `AllowedOrigins` for trusted browser clients |
| `CachedAggregate:Basket` | Absolute, sliding, and local cache expiration policies |
| `Swagger` | `EnableInProduction` when Swagger should be exposed outside Development |
| `OtpProtection` | `HmacKeyBase64` — Base64-encoded HMAC key that must decode to at least 32 bytes |

Example structure (replace every placeholder and secret with environment-specific values):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "<SQL_SERVER_CONNECTION_STRING>",
    "Redis": "<OPTIONAL_REDIS_CONNECTION_STRING>"
  },
  "Jwt": {
    "SecretKey": "<SECRET_OF_AT_LEAST_32_UTF8_BYTES>",
    "Issuer": "<JWT_ISSUER>",
    "Audience": "<JWT_AUDIENCE>",
    "AccessTokenExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 7,
    "MaxSessionsLimit": 5
  },
  "Seed": {
    "SuperAdmin": {
      "Email": "<SUPERADMIN_EMAIL>",
      "Password": "<STRONG_INITIAL_PASSWORD>",
      "DisplayName": "Super Admin"
    }
  },
  "MailSettings": {
    "Host": "<SMTP_HOST>",
    "Port": 587,
    "SenderName": "<SENDER_NAME>",
    "SenderEmail": "<SENDER_EMAIL>",
    "Password": "<SMTP_PASSWORD>"
  },
  "EmailVerification": {
    "CodeLength": 6,
    "ExpirationMinutes": 15,
    "MaxFailedAttempts": 5,
    "MaxMinutesToSendOtp": 1,
    "LockMinutes": 15
  },
  "Stripe": {
    "SecretKey": "<STRIPE_SECRET_KEY>",
    "PublishableKey": "<STRIPE_PUBLISHABLE_KEY>",
    "WebhookSecret": "<STRIPE_WEBHOOK_SECRET>"
  },
  "Cloudinary": {
    "CloudName": "<CLOUDINARY_CLOUD_NAME>",
    "ApiKey": "<CLOUDINARY_API_KEY>",
    "ApiSecret": "<CLOUDINARY_API_SECRET>",
    "PublicIdPrefix": "ecommerce/products"
  },
  "Currencies": {
    "BaseCurrency": "usd",
    "DefaultCurrency": "egp",
    "SupportedCurrencies": [ "egp", "usd", "eur" ]
  },
  "Cors": {
    "AllowedOrigins": [ "https://<YOUR_WEB_CLIENT>" ]
  },
  "OtpProtection": {
    "HmacKeyBase64": "<BASE64_KEY_OF_AT_LEAST_32_BYTES>"
  }
}
```

The JWT signing key must contain at least 32 UTF-8 bytes. The configured default currency must also be present in the supported-currencies list. Redis is optional; the other provider settings are validated when their integrations are registered.

## Database Initialization

The solution uses two EF Core contexts: `StoreDbContext` for commerce data and `IdentityStoreDbContext` for ASP.NET Core Identity and refresh tokens. Both are configured through `ConnectionStrings:DefaultConnection`, and each context maintains its own migration-history table.

Run the initializer after configuring the database connection and required infrastructure settings:

```bash
dotnet run --project ECommerce.DatabaseInitializer
```

The initializer applies migrations for both contexts and executes the registered seeders, including identity and catalog/delivery reference data.

In the Development environment, the API startup also applies migrations and runs the database seeding process automatically. For other environments, run the initializer as an explicit deployment step before starting the API.

## Running the API

```bash
dotnet run --project ECommerce.API
```

When running in Development, Swagger is enabled automatically. The exact local URL is provided by the selected ASP.NET Core launch profile. Confirm that the configured CORS origins match the web client origin when using cookie-based authentication.

## Security Notes

- Keep JWT signing keys, SMTP passwords, Stripe credentials, Cloudinary credentials, and production connection strings outside source control.
- Use HTTPS in deployed environments. The web authentication cookies are configured as `Secure` and `HttpOnly` with `SameSite=Strict`.
- Mobile clients receive tokens in the response body and must store them using operating-system-provided secure storage.
- Refresh tokens are stored as hashes, rotated on use, and checked for expiry and revocation.
- Access-token validation checks the current user security stamp and session state, allowing revoked sessions to be rejected before token expiry.
- Configure only trusted web origins in `Cors:AllowedOrigins`; credentialed CORS should not use wildcard origins.
- Keep the Stripe webhook signing secret private and expose the webhook endpoint only through HTTPS in deployed environments.

---

## License

No license file is currently defined in the repository. Add a license before explicitly granting reuse or redistribution rights.