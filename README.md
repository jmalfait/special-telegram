# Product configurator prototype

This repository contains an **incomplete, non-payment-capable prototype**. It must
not be used for real transactions. The checkout, order persistence, mock and
Bancontact providers, QR codes, polling, webhooks, authentication and payment
confirmation are not implemented. The example `Payments` configuration is a
placeholder and is not consumed by a payment provider.

## Run locally

Install the .NET 11 SDK, then run:

```sh
dotnet restore PaymentApp.sln
dotnet test PaymentApp.sln
dotnet run --project src/PaymentApp --launch-profile https
```

Open the HTTPS address shown in the console. For local HTTPS, trust the .NET
development certificate if needed (`dotnet dev-certs https --trust`).

## Current architecture

The Blazor Interactive Server component sends option selections to server-side
code. The catalog is loaded from `src/PaymentApp/appsettings.json`, not from a
browser-provided price. `IPriceCalculationService` checks identifiers against
the selected active product, rejects duplicates and inactive options, and
returns a decimal total with price snapshots. The displayed total is provisional;
there is currently no saved order or payment. `IOrderReferenceGenerator` creates
random references, but no order creation workflow uses them yet.

## Work required before production

- Implement durable, transactional orders with immutable price snapshots and
  idempotent payment creation, including concurrency handling.
- Implement the payment service and providers, QR generation, expiry,
  polling, verified status transitions and authenticated, idempotent webhooks.
- Restrict mock controls to authenticated development users, and add rate
  limiting, security review, appropriate CSP and integration/component tests.
- Integrate Bancontact Pro only using the official merchant documentation and
  credentials; do not guess endpoints or authentication. Store secrets outside
  source control using configuration providers such as user secrets,
  environment variables or Azure Key Vault.
- Supply actual merchant identity, privacy notice, terms and cancellation
  information. Review consumer information, VAT treatment, refund rules,
  cancellation rights, privacy documentation and merchant-provider contracts
  for the actual business. This prototype does not guarantee legal compliance.
