# Northstar Distribution web

A Next.js App Router frontend for DistributionSystem authentication and account management. It uses feature-oriented components, typed API contracts, and same-origin route handlers to keep bearer tokens out of browser JavaScript.

## Local development

1. Start the ASP.NET Core API. For HTTPS, ensure its development certificate is trusted by Node; otherwise use the API's configured HTTP development address.
2. Copy `.env.example` to `.env.local` and set `DISTRIBUTION_API_URL` to the API origin, without `/api` (the default backend HTTPS address is `https://localhost:7035`).
3. Run `npm install` if dependencies are not installed, then start the frontend:

   ```powershell
   npm run dev
   ```

4. Open `http://localhost:3000`. To create the first account, choose **Create the initial admin** and provide the backend's one-time bootstrap key, then sign in.

The backend must have `Bootstrap__SecretKey` configured for first-time setup. Bootstrap is available only while no users exist. Apply the backend EF migration before creating Customer accounts. Admins can add users with Admin, Manager, Staff, or Customer roles from **Team & access**; a Customer account must be linked to an active customer record. Customers sign in at **Sign in** and use **My account** to view only their own profile, orders, and payments.

## Project structure

- `app/`: App Router pages and same-origin API routes.
- `components/auth/`: Sign-in and initial-admin setup screens.
- `components/dashboard/`: Authenticated role-aware workspace and customer portal.
- `components/operations/`: API-backed customer, product, order, inventory, payment, and warehouse views.
- `components/users/`: User account creation/edit dialog.
- `components/ui/`: Shared UI elements and icons.
- `lib/server/`: API URL, session cookie, and authenticated proxy helpers.
- `lib/types.ts`: Shared frontend API types.

## Authentication and security

Login and protected backend requests go through Next.js server route handlers. The JWT is stored in an HttpOnly, SameSite=Lax cookie, expires with the API token, and is never placed in local storage or returned to client code. `Secure` is enabled in production. Backend authorization remains authoritative; hiding admin UI for non-admin roles is only a convenience.

## Build and checks

```powershell
npm run lint
npx tsc --noEmit
npm run build
```

## Deploy on Vercel

The easiest way to deploy your Next.js app is to use the [Vercel Platform](https://vercel.com/new?utm_medium=default-template&filter=next.js&utm_source=create-next-app&utm_campaign=create-next-app-readme) from the creators of Next.js.

Check out our [Next.js deployment documentation](https://nextjs.org/docs/app/building-your-application/deploying) for more details.
