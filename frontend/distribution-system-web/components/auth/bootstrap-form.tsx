"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { FormEvent, useState } from "react";
import { Icon } from "@/components/ui/icon";

export function BootstrapForm() {
  const router = useRouter();
  const [showPassword, setShowPassword] = useState(false);
  const [error, setError] = useState("");
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError("");
    setIsSubmitting(true);
    const formData = new FormData(event.currentTarget);

    try {
      const response = await fetch("/api/auth/bootstrap", {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          "X-Bootstrap-Key": String(formData.get("bootstrapKey")),
        },
        body: JSON.stringify({
          username: formData.get("username"),
          fullName: formData.get("fullName"),
          email: formData.get("email") || null,
          password: formData.get("password"),
        }),
      });
      const result = await response.json() as { message?: string };
      if (!response.ok) {
        setError(result.message ?? (response.status === 409
          ? "Initial setup has already been completed. Sign in with an admin account."
          : "We couldn't complete initial setup. Check the key and try again."));
        return;
      }
      router.replace("/login?setup=complete");
    } catch {
      setError("A connection error occurred. Please try again.");
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <form className="auth-form setup-form" onSubmit={handleSubmit}>
      {error && <div className="form-alert" role="alert"><Icon name="alert" size={17} />{error}</div>}
      <label className="field-label" htmlFor="bootstrapKey">One-time setup key</label>
      <div className="input-wrap"><Icon name="key" size={17} /><input id="bootstrapKey" name="bootstrapKey" type="password" autoComplete="off" placeholder="Paste the key provided by your operator" required /></div>
      <div className="form-divider"><span>Administrator details</span></div>
      <div className="form-grid-two">
        <div><label className="field-label" htmlFor="fullName">Full name</label><div className="input-wrap"><Icon name="user" size={17} /><input id="fullName" name="fullName" type="text" autoComplete="name" maxLength={150} placeholder="Your full name" required /></div></div>
        <div><label className="field-label" htmlFor="username">Username</label><div className="input-wrap"><Icon name="user" size={17} /><input id="username" name="username" type="text" autoComplete="username" maxLength={50} placeholder="Choose a username" required /></div></div>
      </div>
      <label className="field-label" htmlFor="email">Email <span className="optional-label">Optional</span></label>
      <div className="input-wrap"><Icon name="mail" size={17} /><input id="email" name="email" type="email" autoComplete="email" maxLength={150} placeholder="you@company.com" /></div>
      <label className="field-label" htmlFor="password">Password <span className="optional-label">At least 12 characters</span></label>
      <div className="input-wrap"><Icon name="lock" size={17} /><input id="password" name="password" type={showPassword ? "text" : "password"} autoComplete="new-password" minLength={12} maxLength={200} placeholder="Create a strong password" required /><button className="input-action" type="button" aria-label={showPassword ? "Hide password" : "Show password"} onClick={() => setShowPassword(!showPassword)}><Icon name={showPassword ? "eyeOff" : "eye"} size={17} /></button></div>
      <button className="button button-primary auth-submit" type="submit" disabled={isSubmitting}>
        {isSubmitting ? "Creating administrator..." : "Create initial administrator"}<Icon name="chevron" size={17} />
      </button>
      <p className="auth-footnote"><Icon name="shield" size={15} />This one-time setup is locked after the first account is created.</p>
      <p className="auth-setup-link"><Link href="/login">Return to sign in</Link></p>
    </form>
  );
}
