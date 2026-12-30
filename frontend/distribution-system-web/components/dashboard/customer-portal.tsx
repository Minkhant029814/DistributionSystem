"use client";

import { useEffect, useMemo, useState } from "react";
import { Icon } from "@/components/ui/icon";

type PortalData = {
  customer: { customerCode: string; name: string; phoneNumber: string | null; address: string | null; creditLimit: number };
  orders: { orderNumber: string; orderDate: string; dueDate: string | null; status: string; paymentType: string; totalAmount: number }[];
  payments: { amount: number; method: string; status: string; referenceNumber: string | null; paymentDate: string }[];
};

function money(amount: number) {
  return new Intl.NumberFormat("en-US", { style: "currency", currency: "USD" }).format(amount);
}

function date(value: string) {
  const parsed = new Date(value);
  return Number.isNaN(parsed.getTime()) ? "—" : new Intl.DateTimeFormat("en", { month: "short", day: "numeric", year: "numeric" }).format(parsed);
}

function statusClass(status: string) {
  const normalized = status.toLowerCase();
  if (["delivered", "completed", "paid"].includes(normalized)) return "portal-status portal-status-complete";
  if (["cancelled", "failed", "overdue"].includes(normalized)) return "portal-status portal-status-attention";
  return "portal-status portal-status-pending";
}

export function CustomerPortal() {
  const [data, setData] = useState<PortalData | null>(null);
  const [error, setError] = useState("");
  const [isLoading, setIsLoading] = useState(true);
  const [reloadKey, setReloadKey] = useState(0);

  useEffect(() => {
    let isCurrent = true;
    fetch("/api/backend/customer-portal/me", { cache: "no-store" })
      .then(async (response) => {
        const result = await response.json() as PortalData | { message?: string };
        if (!response.ok) throw new Error("message" in result ? result.message ?? "Unable to load your account." : "Unable to load your account.");
        if (isCurrent) setData(result as PortalData);
      })
      .catch((requestError: unknown) => {
        if (isCurrent) setError(requestError instanceof Error ? requestError.message : "Unable to load your account.");
      })
      .finally(() => { if (isCurrent) setIsLoading(false); });
    return () => { isCurrent = false; };
  }, [reloadKey]);

  const totalPaid = useMemo(() => data?.payments.reduce((sum, payment) => sum + payment.amount, 0) ?? 0, [data]);
  const openOrders = useMemo(() => data?.orders.filter((order) => !["delivered", "cancelled"].includes(order.status.toLowerCase())).length ?? 0, [data]);
  const refreshPortal = () => {
    setError("");
    setIsLoading(true);
    setReloadKey((value) => value + 1);
  };

  if (!data && isLoading) return <section className="content-card"><div className="table-state"><span className="spinner" />Loading your account…</div></section>;
  if (!data && error) return <section className="content-card access-denied-card"><span className="access-denied-icon"><Icon name="alert" size={22} /></span><h2>Account details unavailable</h2><p>{error}</p><button className="button button-secondary" onClick={refreshPortal}>Try again</button></section>;
  if (!data) return null;

  return <div className="customer-portal-page">
    <section className="portal-hero">
      <div className="portal-hero-copy"><span className="portal-overline"><span className="secure-dot" />CUSTOMER PORTAL <span className="portal-code">{data.customer.customerCode}</span></span><h1>Welcome back, {data.customer.name.split(" ")[0]}.</h1><p>Your orders, payments, and account details are together in one secure place.</p></div>
      <button className="portal-refresh" onClick={refreshPortal} disabled={isLoading}><Icon name="clock" size={15} />{isLoading ? "Updating…" : "Refresh"}</button>
      <div className="portal-hero-decoration" aria-hidden="true"><span /><span /><span /></div>
    </section>
    {error && <div className="inline-error" role="alert"><Icon name="alert" size={16} />Some account details could not be refreshed. Showing your last loaded information.<button onClick={refreshPortal}>Retry</button></div>}
    <section className="portal-metrics" aria-label="Account summary">
      <article className="portal-metric"><span className="portal-metric-icon portal-metric-blue"><Icon name="chart" size={18} /></span><div><span>All orders</span><strong>{data.orders.length}</strong><small>{openOrders} in progress</small></div></article>
      <article className="portal-metric"><span className="portal-metric-icon portal-metric-green"><Icon name="check" size={18} /></span><div><span>Payments recorded</span><strong>{data.payments.length}</strong><small>{money(totalPaid)} total</small></div></article>
      <article className="portal-metric"><span className="portal-metric-icon portal-metric-violet"><Icon name="shield" size={18} /></span><div><span>Credit limit</span><strong>{money(data.customer.creditLimit)}</strong><small>On your account</small></div></article>
    </section>
    <section className="content-card portal-profile-card"><div className="portal-section-heading"><div><div className="section-kicker">ACCOUNT DETAILS</div><h2>{data.customer.name}</h2></div><span className="portal-account-tag">Customer</span></div><div className="portal-profile-details"><div><span>Customer code</span><strong>{data.customer.customerCode}</strong></div><div><span>Phone</span><strong>{data.customer.phoneNumber || "Not provided"}</strong></div><div><span>Address</span><strong>{data.customer.address || "Not provided"}</strong></div></div></section>
    <section className="content-card portal-table-card"><div className="portal-section-heading"><div><div className="section-kicker">ORDER HISTORY</div><h2>Your orders</h2><p>Recent orders placed for your customer account.</p></div><span className="portal-record-count">{data.orders.length} {data.orders.length === 1 ? "order" : "orders"}</span></div><div className="table-scroll"><table className="users-table portal-table"><thead><tr><th>ORDER</th><th>ORDER DATE</th><th>DUE DATE</th><th>PAYMENT TYPE</th><th>STATUS</th><th className="portal-number-cell">TOTAL</th></tr></thead><tbody>{data.orders.length ? data.orders.map((order) => <tr key={order.orderNumber}><td><strong className="portal-reference">{order.orderNumber}</strong></td><td>{date(order.orderDate)}</td><td>{order.dueDate ? date(order.dueDate) : "—"}</td><td>{order.paymentType}</td><td><span className={statusClass(order.status)}>{order.status}</span></td><td className="portal-number-cell">{money(order.totalAmount)}</td></tr>) : <tr><td colSpan={6}><div className="table-state">No orders yet. New orders will appear here.</div></td></tr>}</tbody></table></div></section>
    <section className="content-card portal-table-card"><div className="portal-section-heading"><div><div className="section-kicker">PAYMENT HISTORY</div><h2>Your payments</h2><p>Payments recorded against your customer account.</p></div><span className="portal-record-count">{data.payments.length} {data.payments.length === 1 ? "payment" : "payments"}</span></div><div className="table-scroll"><table className="users-table portal-table"><thead><tr><th>PAYMENT DATE</th><th>REFERENCE</th><th>METHOD</th><th>STATUS</th><th className="portal-number-cell">AMOUNT</th></tr></thead><tbody>{data.payments.length ? data.payments.map((payment, index) => <tr key={`${payment.referenceNumber ?? payment.paymentDate}-${index}`}><td>{date(payment.paymentDate)}</td><td>{payment.referenceNumber || "—"}</td><td>{payment.method}</td><td><span className={statusClass(payment.status)}>{payment.status}</span></td><td className="portal-number-cell">{money(payment.amount)}</td></tr>) : <tr><td colSpan={5}><div className="table-state">No payments yet. Recorded payments will appear here.</div></td></tr>}</tbody></table></div></section>
  </div>;
}
