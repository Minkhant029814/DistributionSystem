# User accounts and authentication

## Initial administrator setup

Configure `Bootstrap__SecretKey` as an environment variable with a randomly generated secret of at least 32 bytes. Keep it out of source control and send it only over HTTPS. The bootstrap endpoint is disabled when the setting is missing or too short.

While the `users` table is empty, make one request:

```http
POST /api/authentication/bootstrap
X-Bootstrap-Key: <configured secret>
Content-Type: application/json

{
  "username": "owner",
  "fullName": "System Owner",
  "email": "owner@example.com",
  "password": "<at least 12 characters>"
}
```

Bootstrap is one-time and serialized with a database transaction. A successful response contains the Admin account details but not its password or password hash. Disable or remove `Bootstrap__SecretKey` after setup.

## Sign-in, user management, and customer portal

Before using Customer accounts, apply the schema update:

```powershell
dotnet ef database update --project DistributionSystem.Infrastructure --startup-project DistributionSystem.API
```

- `POST /api/authentication/login` accepts a username and password and returns a JWT for Admin, Manager, Staff, or Customer accounts.
- `GET /api/authentication/me` requires a valid bearer token.
- All `/api/users` endpoints require the Admin role. Admins can create accounts with the Admin, Manager, Staff, or Customer role.
- A Customer account must be linked to one active customer record. Only one sign-in account can be linked to each customer record; other roles cannot be linked to customer records.
- Customer users sign in at the same login page and use `GET /api/customer-portal/me` to view their own profile, orders, and payment history. The customer record is resolved from the authenticated account, never from a client-supplied customer ID.
- Passwords must be at least 12 characters and are stored using the configured ASP.NET Core password hasher.
- Inactive users and Customer accounts linked to inactive customer records cannot sign in. The final active Admin cannot be deactivated or reassigned to another role.

The role permissions are enforced server-side: Admin can manage users and access system-wide business data, including payment records, but payment access is read-only. Only Manager and Staff can record payments. Payments are append-only: there are no update or delete endpoints, and each newly recorded payment stores the authenticated creating user's ID and timestamp for auditability; historical payments may have no recorded creator. Manager can create and update products and customers, view warehouse information, manage inventory and inventory transactions, create and confirm sales orders, and view/record customer payments; only Admin can deactivate customers/products or create/deactivate warehouses. A Manager may override an overdue-credit confirmation block only with a non-empty reason, which is stored in order status history with the authenticated Manager's user ID. Credit-limit violations remain enforced. Staff can view products, prices, warehouses, and inventory balances; create customers with a zero credit limit and update their contact details without changing credit limits; create orders and view order details; and record payments. Staff payment history is restricted to payments recorded by that Staff account, while Admin and Manager can view system-wide payment history. Staff cannot create/update/deactivate products, modify inventory, confirm orders, or manage users. Customer can access only its own customer portal. Unauthenticated requests receive 401 and authenticated requests lacking a required role receive 403.

Confirmed-order cancellation approval, order dispatch/delivery actions, customer outstanding-balance and overdue-account monitoring endpoints, and operational reports are not yet exposed as usable API/UI workflows. The domain prevents cancelling dispatched orders, but the application currently has no cancellation endpoint.
