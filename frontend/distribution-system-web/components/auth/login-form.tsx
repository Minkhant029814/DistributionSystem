"use client";

import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { FormEvent, useState } from "react";
import { Icon } from "@/components/ui/icon";

export function LoginForm() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const setupComplete = searchParams.get("setup") === "complete";
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [error, setError] = useState("");
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError("");
    setIsSubmitting(true);

    try {
      const response = await fetch("/api/auth/login", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ username, password }),
      });
      const result = await response.json() as { message?: string };
      if (!response.ok) {
        setError(result.message ?? "We couldn't sign you in. Check your details and try again.");
        return;
      }
      router.replace("/");
      router.refresh();
    } catch {
      setError("A connection error occurred. Please try again.");
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <form className="auth-form" onSubmit={handleSubmit}>
      {setupComplete && <div className="form-success" role="status"><Icon name="check" size={17} />Admin account created. Sign in with your new credentials.</div>}
      {error && <div className="form-alert" role="alert"><Icon name="alert" size={17} />{error}</div>}
      <label className="field-label" htmlFor="username">Username</label>
      <div className="input-wrap">
        <Icon name="user" size={17} />
        <input
          id="username"
          name="username"
          type="text"
          autoComplete="username"
          placeholder="Enter your username"
          value={username}
          onChange={(event) => setUsername(event.target.value)}
          maxLength={50}
          required
          autoFocus
        />
      </div>
      <div className="field-label-row"><label className="field-label" htmlFor="password">Password</label></div>
      <div className="input-wrap">
        <Icon name="lock" size={17} />
        <input
          id="password"
          name="password"
          type={showPassword ? "text" : "password"}
          autoComplete="current-password"
          placeholder="Enter your password"
          value={password}
          onChange={(event) => setPassword(event.target.value)}
          maxLength={200}
          required
        />
        <button className="input-action" type="button" aria-label={showPassword ? "Hide password" : "Show password"} onClick={() => setShowPassword(!showPassword)}>
          <Icon name={showPassword ? "eyeOff" : "eye"} size={17} />
        </button>
      </div>
      <button className="button button-primary auth-submit" type="submit" disabled={isSubmitting}>
        {isSubmitting ? "Signing in..." : "Sign in securely"}<Icon name="chevron" size={17} />
      </button>
      <p className="auth-footnote"><Icon name="shield" size={15} />Your connection is protected with secure authentication.</p>
      <p className="auth-setup-link">Setting up for the first time? <Link href="/setup">Create the initial admin <Icon name="arrow" size={13} /></Link></p>
    </form>
  );
}
