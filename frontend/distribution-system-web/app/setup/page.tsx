import { AuthLayout } from "@/components/auth/auth-layout";
import { BootstrapForm } from "@/components/auth/bootstrap-form";

export default function SetupPage() {
  return (
    <AuthLayout
      eyebrow="ONE-TIME SETUP"
      title="Create your first admin"
      description="Establish the first administrator for this workspace. The setup key is provided by your system operator."
    >
      <BootstrapForm />
    </AuthLayout>
  );
}
