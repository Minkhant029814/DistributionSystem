import { Suspense } from "react";
import { AuthLayout } from "@/components/auth/auth-layout";
import { LoginForm } from "@/components/auth/login-form";

function LoginContent() {
  return <LoginForm />;
}

export default function LoginPage() {
  return (
    <AuthLayout
      eyebrow="WELCOME BACK"
      title="Sign in to your workspace"
      description="Pick up where your team left off. Sign in with your account to continue."
    >
      <Suspense fallback={<div className="auth-loading">Preparing secure sign-in…</div>}><LoginContent /></Suspense>
    </AuthLayout>
  );
}
