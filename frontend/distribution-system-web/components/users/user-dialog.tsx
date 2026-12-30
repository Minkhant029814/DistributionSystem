"use client";

import { FormEvent, useEffect, useState } from "react";
import type { UserProfile, UserRole } from "@/lib/types";
import { Icon } from "@/components/ui/icon";

const roles: UserRole[] = ["Admin", "Manager", "Staff", "Customer"];

type CustomerChoice = { id: number; customerCode: string; name: string };

export function UserDialog({
  user,
  onClose,
  onSaved,
}: {
  user: UserProfile | null;
  onClose: () => void;
  onSaved: () => Promise<void>;
}) {
  const [username, setUsername] = useState(user?.username ?? "");
  const [fullName, setFullName] = useState(user?.fullName ?? "");
  const [email, setEmail] = useState(user?.email ?? "");
  const [role, setRole] = useState<UserRole>(roles.find((candidate) => candidate === user?.role) ?? "Staff");
  const [customerId, setCustomerId] = useState(user?.customerId ? String(user.customerId) : "");
  const [customers, setCustomers] = useState<CustomerChoice[]>([]);
  const [customerSearch, setCustomerSearch] = useState("");
  const [isLoadingCustomers, setIsLoadingCustomers] = useState(user?.role === "Customer");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [isSaving, setIsSaving] = useState(false);

  useEffect(() => {
    if (role !== "Customer") return;
    let isCurrent = true;
    const search = new URLSearchParams({ pageNumber: "1", pageSize: "100", isActive: "true" });
    if (customerSearch.trim()) search.set("search", customerSearch.trim());
    fetch(`/api/backend/customers?${search.toString()}`, { cache: "no-store" })
      .then(async (response) => {
        const result = await response.json() as { items?: CustomerChoice[]; message?: string };
        if (!response.ok) throw new Error(result.message ?? "Unable to load active customers.");
        if (isCurrent) setCustomers(result.items ?? []);
      })
      .catch((requestError: unknown) => {
        if (isCurrent) setError(requestError instanceof Error ? requestError.message : "Unable to load active customers.");
      })
      .finally(() => { if (isCurrent) setIsLoadingCustomers(false); });
    return () => { isCurrent = false; };
  }, [role, customerSearch]);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError("");
    setIsSaving(true);
    const isEditing = user !== null;
    const payload = {
      username,
      fullName,
      email: email || null,
      role,
      ...(role === "Customer" ? { customerId: Number(customerId) } : { customerId: null }),
      ...(isEditing ? (password ? { password } : {}) : { password }),
    };

    try {
      const response = await fetch(isEditing ? `/api/users/${user.id}` : "/api/users", {
        method: isEditing ? "PUT" : "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(payload),
      });
      const result = await response.json().catch(() => null) as { message?: string } | null;
      if (!response.ok) {
        setError(result?.message ?? "We couldn't save this account. Please try again.");
        return;
      }
      await onSaved();
      onClose();
    } catch {
      setError("A connection error occurred. Please try again.");
    } finally {
      setIsSaving(false);
    }
  }

  return (
    <div className="dialog-backdrop" onMouseDown={(event) => { if (event.target === event.currentTarget) onClose(); }}>
      <section className="user-dialog" role="dialog" aria-modal="true" aria-labelledby="user-dialog-title">
        <div className="dialog-header">
          <div className="dialog-icon"><Icon name={user ? "edit" : "user"} size={19} /></div>
          <div><h2 id="user-dialog-title">{user ? "Edit team member" : "Add team member"}</h2><p>{user ? "Update account details and access." : "Create a secure account for a new teammate."}</p></div>
          <button type="button" className="icon-button dialog-close" aria-label="Close dialog" onClick={onClose}><Icon name="close" /></button>
        </div>
        <form className="user-form" onSubmit={handleSubmit}>
          {error && <div className="form-alert" role="alert"><Icon name="alert" size={17} />{error}</div>}
          <div className="form-grid-two">
            <div className="form-field"><label htmlFor="user-full-name">Full name</label><input id="user-full-name" value={fullName} onChange={(event) => setFullName(event.target.value)} maxLength={150} placeholder="e.g. Jamie Morgan" required /></div>
            <div className="form-field"><label htmlFor="user-username">Username</label><input id="user-username" value={username} onChange={(event) => setUsername(event.target.value)} maxLength={50} placeholder="e.g. jamie.morgan" required /></div>
          </div>
          <div className="form-grid-two">
            <div className="form-field"><label htmlFor="user-email">Email <span className="optional-label">Optional</span></label><input id="user-email" type="email" value={email} onChange={(event) => setEmail(event.target.value)} maxLength={150} placeholder="jamie@company.com" /></div>
            <div className="form-field"><label htmlFor="user-role">Role</label><select id="user-role" value={role} onChange={(event) => { const nextRole = event.target.value as UserRole; setRole(nextRole); if (nextRole === "Customer") setIsLoadingCustomers(true); }}>{roles.map((item) => <option key={item} value={item}>{item}</option>)}</select></div>
          </div>
          {role === "Customer" && <div className="form-field"><label htmlFor="customer-search">Find active customer</label><input id="customer-search" type="search" value={customerSearch} onChange={(event) => { setCustomerSearch(event.target.value); setIsLoadingCustomers(true); }} placeholder="Search by name, code, or phone" /><label htmlFor="user-customer">Linked customer record</label><select id="user-customer" value={customerId} onChange={(event) => setCustomerId(event.target.value)} required disabled={isLoadingCustomers}><option value="">{isLoadingCustomers ? "Loading active customers…" : "Select a customer"}</option>{customerId && !customers.some((customer) => String(customer.id) === customerId) && <option value={customerId}>Linked customer #{customerId}</option>}{customers.map((customer) => <option key={customer.id} value={customer.id}>{customer.customerCode} — {customer.name}</option>)}</select><span className="optional-label">Each customer record can have one sign-in account.</span></div>}
          <div className="form-field"><label htmlFor="user-password">{user ? "New password" : "Temporary password"} <span className="optional-label">{user ? "Leave blank to keep current" : "At least 12 characters"}</span></label><input id="user-password" type="password" autoComplete="new-password" value={password} onChange={(event) => setPassword(event.target.value)} minLength={12} maxLength={200} required={!user} placeholder={user ? "Leave blank to keep current password" : "Set an initial password"} /></div>
          {!user && <div className="dialog-note"><Icon name="shield" size={16} /><span>Share the temporary password with this teammate securely. Their password is never shown again.</span></div>}
          <div className="dialog-actions"><button type="button" className="button button-secondary" onClick={onClose} disabled={isSaving}>Cancel</button><button type="submit" className="button button-primary" disabled={isSaving || (role === "Customer" && isLoadingCustomers)}>{isSaving ? "Saving..." : user ? "Save changes" : "Create account"}</button></div>
        </form>
      </section>
    </div>
  );
}
