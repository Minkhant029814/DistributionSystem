import { NextRequest, NextResponse } from "next/server";
import { proxyAuthenticatedRequest } from "@/lib/server/api";

const allowedPath = /^(customer-portal\/me|customers(?:\/\d+)?|products(?:\/\d+)?|salesorders(?:\/\d+(?:\/confirm)?)?|payments(?:\/\d+|\/customer\/\d+)?|warehouses(?:\/\d+)?|inventory(?:\/stock-in|\/adjustment|\/\d+\/\d+(?:\/transactions)?)?)$/;

async function proxy(
  request: NextRequest,
  context: { params: Promise<{ path: string[] }> },
) {
  const { path } = await context.params;
  const safePath = path.map((segment) => encodeURIComponent(segment)).join("/");
  if (!allowedPath.test(safePath)) {
    return NextResponse.json({ message: "This API operation is not available." }, { status: 404 });
  }

  const hasBody = !["GET", "HEAD"].includes(request.method);
  return proxyAuthenticatedRequest(
    `/api/${safePath}${request.nextUrl.search}`,
    {
      method: request.method,
      ...(hasBody ? { body: await request.text() } : {}),
      ...(hasBody && request.headers.get("Content-Type")
        ? { headers: { "Content-Type": request.headers.get("Content-Type")! } }
        : {}),
    },
  );
}

export const GET = proxy;
export const POST = proxy;
export const PUT = proxy;
export const PATCH = proxy;
export const DELETE = proxy;
