import { NextRequest } from "next/server";
import { proxyAuthenticatedRequest } from "@/lib/server/api";

export async function GET() {
  return proxyAuthenticatedRequest("/api/users");
}

export async function POST(request: NextRequest) {
  return proxyAuthenticatedRequest("/api/users", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: await request.text(),
  });
}
