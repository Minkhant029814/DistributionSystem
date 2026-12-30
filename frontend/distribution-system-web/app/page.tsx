import { Suspense } from "react";
import { redirect } from "next/navigation";
import { AdminDashboard } from "@/components/dashboard/admin-dashboard";
import { getAccessToken, getBackendUrl } from "@/lib/server/api";
import type { UserProfile } from "@/lib/types";

export default function HomePage() {
  return (
    <Suspense fallback={<div className="session-loading">Loading your secure workspace…</div>}>
      <AuthenticatedWorkspace />
    </Suspense>
  );
}

async function AuthenticatedWorkspace() {
  const token = await getAccessToken();
  if (!token) redirect("/login");

  const response = await fetch(getBackendUrl("/api/authentication/me"), {
    headers: { Authorization: `Bearer ${token}` },
    cache: "no-store",
  }).catch(() => null);

  if (!response?.ok) redirect("/login");
  const profile = await response.json() as UserProfile;
  return <AdminDashboard profile={profile} />;
}
