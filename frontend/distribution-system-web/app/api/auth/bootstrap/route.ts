import { NextRequest, NextResponse } from "next/server";
import { getBackendUrl } from "@/lib/server/api";

export async function POST(request: NextRequest) {
  const bootstrapKey = request.headers.get("X-Bootstrap-Key");
  if (!bootstrapKey) {
    return NextResponse.json({ message: "Bootstrap key is required." }, { status: 400 });
  }

  let body: unknown;
  try {
    body = await request.json();
  } catch {
    return NextResponse.json({ message: "Enter valid account details." }, { status: 400 });
  }

  let upstream: Response;
  try {
    upstream = await fetch(getBackendUrl("/api/authentication/bootstrap"), {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        "X-Bootstrap-Key": bootstrapKey,
      },
      body: JSON.stringify(body),
      cache: "no-store",
    });
  } catch {
    return NextResponse.json(
      { message: "The distribution API could not be reached. Check the server configuration and try again." },
      { status: 502 },
    );
  }

  const responseBody = await upstream.text();
  return new NextResponse(responseBody, {
    status: upstream.status,
    headers: {
      "Content-Type": upstream.headers.get("Content-Type") ?? "application/json",
      "Cache-Control": "no-store",
    },
  });
}
