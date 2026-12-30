import { NextRequest } from "next/server";
import { proxyAuthenticatedRequest } from "@/lib/server/api";

type RouteContext = { params: Promise<{ id: string }> };

export async function PATCH(_request: NextRequest, context: RouteContext) {
  const { id } = await context.params;
  return proxyAuthenticatedRequest(`/api/users/${encodeURIComponent(id)}/deactivate`, {
    method: "PATCH",
  });
}
