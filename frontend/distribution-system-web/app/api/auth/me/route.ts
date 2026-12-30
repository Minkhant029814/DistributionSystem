import { proxyAuthenticatedRequest } from "@/lib/server/api";

export async function GET() {
  return proxyAuthenticatedRequest("/api/authentication/me");
}
