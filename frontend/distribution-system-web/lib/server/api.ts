import "server-only";
import { cookies } from "next/headers";
import { NextResponse } from "next/server";

const tokenCookieName = "distribution_access_token";

export function getBackendUrl(path: string): string {
  const baseUrl = process.env.DISTRIBUTION_API_URL?.trim();
  if (!baseUrl) {
    throw new Error("DISTRIBUTION_API_URL is not configured.");
  }

  return `${baseUrl.replace(/\/+$/, "")}${path}`;
}

export async function getAccessToken(): Promise<string | null> {
  return (await cookies()).get(tokenCookieName)?.value ?? null;
}

export function setAccessTokenCookie(
  response: NextResponse,
  accessToken: string,
  expiresAt: string,
): void {
  const expiresAtMs = Date.parse(expiresAt);
  if (!Number.isFinite(expiresAtMs) || expiresAtMs <= Date.now()) {
    throw new Error("Authentication response contained an invalid expiration time.");
  }

  response.cookies.set(tokenCookieName, accessToken, {
    httpOnly: true,
    secure: process.env.NODE_ENV === "production",
    sameSite: "lax",
    path: "/",
    expires: new Date(expiresAtMs),
  });
}

export function clearAccessTokenCookie(response: NextResponse): void {
  response.cookies.set(tokenCookieName, "", {
    httpOnly: true,
    secure: process.env.NODE_ENV === "production",
    sameSite: "lax",
    path: "/",
    expires: new Date(0),
  });
}

export async function proxyAuthenticatedRequest(
  path: string,
  init: RequestInit = {},
): Promise<NextResponse> {
  const token = await getAccessToken();
  if (!token) {
    return NextResponse.json({ message: "Sign in to continue." }, { status: 401 });
  }

  let upstream: Response;
  try {
    upstream = await fetch(getBackendUrl(path), {
      ...init,
      cache: "no-store",
      headers: {
        ...Object.fromEntries(new Headers(init.headers).entries()),
        Authorization: `Bearer ${token}`,
      },
    });
  } catch {
    return NextResponse.json(
      { message: "The distribution API could not be reached. Check the server configuration and try again." },
      { status: 502 },
    );
  }

  const body = upstream.status === 204 ? null : await upstream.text();
  const response = new NextResponse(body, {
    status: upstream.status,
    headers: {
      "Content-Type": upstream.headers.get("Content-Type") ?? "application/json",
      "Cache-Control": "no-store",
    },
  });

  if (upstream.status === 401) {
    clearAccessTokenCookie(response);
  }

  return response;
}
