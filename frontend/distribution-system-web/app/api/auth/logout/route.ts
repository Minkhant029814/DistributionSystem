import { NextResponse } from "next/server";
import { clearAccessTokenCookie } from "@/lib/server/api";

export async function POST() {
  const response = NextResponse.json({ signedOut: true });
  clearAccessTokenCookie(response);
  return response;
}
