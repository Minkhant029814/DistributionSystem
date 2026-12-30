import { NextRequest, NextResponse } from "next/server";
import { getBackendUrl, setAccessTokenCookie } from "@/lib/server/api";
function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === "object" && value !== null;
}

export async function POST(request: NextRequest) {
  let body: unknown;
  try {
    body = await request.json();
  } catch {
    return NextResponse.json({ message: "Enter a valid sign-in request." }, { status: 400 });
  }

  let upstream: Response;
  try {
    upstream = await fetch(getBackendUrl("/api/authentication/login"), {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(body),
      cache: "no-store",
    });
  } catch {
    return NextResponse.json(
      { message: "The distribution API could not be reached. Check the server configuration and try again." },
      { status: 502 },
    );
  }

  const payload: unknown = await upstream.json().catch(() => null);
  if (!upstream.ok) {
    const message = isRecord(payload)
      ? typeof payload.message === "string"
        ? payload.message
        : typeof payload.Message === "string"
          ? payload.Message
          : "Unable to sign in."
      : "Unable to sign in.";

    return NextResponse.json(
      { message },
      { status: upstream.status },
    );
  }

  if (
    !isRecord(payload) ||
    typeof payload.accessToken !== "string" ||
    !payload.accessToken ||
    typeof payload.expiresAt !== "string" ||
    !payload.expiresAt
  ) {
    return NextResponse.json({ message: "The API returned an invalid sign-in response." }, { status: 502 });
  }

  const response = NextResponse.json({
    userId: payload.userId,
    username: payload.username,
    fullName: payload.fullName,
    role: payload.role,
    expiresAt: payload.expiresAt,
  });
  setAccessTokenCookie(response, payload.accessToken, payload.expiresAt);
  return response;
}
