import { NextRequest } from "next/server";
import { proxyAuthenticatedRequest } from "@/lib/server/api";

type RouteContext = { params: Promise<{ id: string }> };

export async function GET(_request: NextRequest, context: RouteContext) {
  const { id } = await context.params;
  return proxyAuthenticatedRequest(`/api/users/${encodeURIComponent(id)}`);
}

export async function PUT(request: NextRequest, context: RouteContext) {
  const { id } = await context.params;
  return proxyAuthenticatedRequest(`/api/users/${encodeURIComponent(id)}`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: await request.text(),
  });
}
