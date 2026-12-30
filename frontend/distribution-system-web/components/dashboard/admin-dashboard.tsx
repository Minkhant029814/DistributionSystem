"use client";

import { useCallback, useEffect, useMemo, useState } from "react";
import { useRouter } from "next/navigation";
import { Icon, IconName } from "@/components/ui/icon";
import { UserDialog } from "@/components/users/user-dialog";
import { OperationsPanel } from "@/components/operations/operations-panel";
import { CustomerPortal } from "@/components/dashboard/customer-portal";
import type { WorkspaceView } from "@/components/operations/operations-panel";
import type { UserProfile } from "@/lib/types";

type View = "overview" | WorkspaceView;

const roleViews: Record<string, View[]> = {
  Admin: ["overview", "customers", "products", "orders", "inventory", "payments", "warehouses", "team"],
  Manager: ["overview", "customers", "products", "orders", "inventory", "payments", "warehouses"],
  Staff: ["overview", "customers", "products", "orders", "inventory", "payments", "warehouses"],
  Customer: ["overview", "customer-portal"],
};

const roleQuickLinks: Record<string, { view: View; label: string; detail: string; icon: IconName }[]> = {
  Manager: [
    { view: "orders", label: "Review orders", detail: "Check drafts and confirm orders", icon: "chart" },
    { view: "inventory", label: "Check inventory", detail: "Review stock across locations", icon: "box" },
    { view: "warehouses", label: "Warehouses", detail: "View fulfillment locations", icon: "grid" },
  ],
  Staff: [
    { view: "orders", label: "Sales orders", detail: "Create and review customer orders", icon: "chart" },
    { view: "customers", label: "Customers", detail: "Find and update customer records", icon: "users" },
    { view: "products", label: "Products", detail: "Browse the product catalog", icon: "box" },
    { view: "payments", label: "Payments", detail: "Record and review your payments", icon: "key" },
    { view: "inventory", label: "Inventory availability", detail: "Check available stock", icon: "box" },
    { view: "warehouses", label: "Warehouses", detail: "View fulfillment locations", icon: "grid" },
  ],
  Customer: [
    { view: "customer-portal", label: "Open my account", detail: "View your profile, orders, and payments", icon: "users" },
  ],
};

const viewTitles: Record<View, string> = {
  overview: "Overview",
  team: "Team & access",
  customers: "Customers",
  products: "Products",
  orders: "Sales orders",
  inventory: "Inventory",
  payments: "Payments",
  warehouses: "Warehouses",
  "customer-portal": "My account",
};

function initials(name: string) {
  return name.trim().split(/\s+/).slice(0, 2).map((part) => part[0]?.toUpperCase() ?? "").join("");
}

function formatDate(value: string) {
  return new Intl.DateTimeFormat("en", { month: "short", day: "numeric", year: "numeric" }).format(new Date(value));
}

async function requestUsers(): Promise<UserProfile[]> {
  const response = await fetch("/api/users", { cache: "no-store" });
  const data = await response.json() as UserProfile[] | { message?: string };
  if (!response.ok) {
    const message = !Array.isArray(data) ? data.message ?? "Unable to load team accounts." : "Unable to load team accounts.";
    throw Object.assign(new Error(message), { status: response.status });
  }
  return Array.isArray(data) ? data : [];
}

function DashboardSidebar({ 
  profile,
  activeView,
  onViewChange,
  onLogout,
  mobileOpen,
  onMobileClose,
}: {
  profile: UserProfile;
  activeView: View;
  onViewChange: (view: View) => void;
  onLogout: () => void;
  mobileOpen: boolean;
  onMobileClose: () => void;
}) {
  const allItems: { id: View; label: string; icon: IconName }[] = [
    { id: "overview", label: "Overview", icon: "grid" },
    { id: "customers", label: "Customers", icon: "users" },
    { id: "products", label: "Products", icon: "box" },
    { id: "orders", label: "Sales orders", icon: "chart" },
    { id: "inventory", label: "Inventory", icon: "box" },
    { id: "payments", label: "Payments", icon: "key" },
    { id: "warehouses", label: "Warehouses", icon: "grid" },
    { id: "team", label: "Team & access", icon: "shield" },
    { id: "customer-portal", label: "My account", icon: "users" },
  ];
  const allowedViews = roleViews[profile.role] ?? ["overview"];
  const items = allItems.filter((item) => allowedViews.includes(item.id));
  return <>
    {mobileOpen && <button className="sidebar-scrim" aria-label="Close navigation" onClick={onMobileClose} />}
    <aside className={`sidebar ${mobileOpen ? "sidebar-open" : ""}`}>
      <div className="sidebar-brand"><span className="brand-mark"><Icon name="box" size={20} /></span><span className="brand-name">Northstar <span>distribution</span></span><button className="icon-button sidebar-mobile-close" aria-label="Close navigation" onClick={onMobileClose}><Icon name="close" /></button></div>
      <div className="workspace-switcher"><span className="workspace-avatar">N</span><span className="workspace-name"><strong>Northstar Co.</strong><small>{profile.role === "Customer" ? "Customer account" : `${profile.role} workspace`}</small></span><Icon name="chevron" size={15} /></div>
      <div className="nav-caption">{profile.role === "Customer" ? "YOUR ACCOUNT" : "WORKSPACE"}</div>
      <nav className="main-nav" aria-label="Main navigation">
        {items.map((item) => <button key={item.id} className={`nav-item ${activeView === item.id ? "nav-item-active" : ""}`} aria-current={activeView === item.id ? "page" : undefined} onClick={() => { onViewChange(item.id); onMobileClose(); }}><Icon name={item.icon} size={18} /><span>{item.label}</span></button>)}
      </nav>
      <div className="sidebar-spacer" />
      <div className="sidebar-help"><div className="help-icon"><Icon name="spark" size={17} /></div><strong>Need a hand?</strong><span>Your operations team is here to help.</span><a href="mailto:support@northstar.example">Contact support <Icon name="arrow" size={13} /></a></div>
      <div className="sidebar-profile"><div className="avatar avatar-sidebar">{initials(profile.fullName)}</div><span className="profile-copy"><strong>{profile.fullName}</strong><small>{profile.role} account</small></span><button className="icon-button logout-button" aria-label="Sign out" title="Sign out" onClick={onLogout}><Icon name="logout" size={17} /></button></div>
    </aside>
  </>;
}

export function AdminDashboard({ profile }: { profile: UserProfile }) {
  const router = useRouter();
  const [activeView, setActiveView] = useState<View>("overview");
  const [mobileOpen, setMobileOpen] = useState(false);
  const [users, setUsers] = useState<UserProfile[]>([]);
  const [isLoading, setIsLoading] = useState(profile.role === "Admin");
  const [error, setError] = useState("");
  const [query, setQuery] = useState("");
  const [statusFilter, setStatusFilter] = useState("all");
  const [roleFilter, setRoleFilter] = useState("all");
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingUser, setEditingUser] = useState<UserProfile | null>(null);

  const loadUsers = useCallback(async () => {
    if (profile.role !== "Admin") return;
    setError("");
    setIsLoading(true);
    try {
      setUsers(await requestUsers());
    } catch (requestError) {
      const message = requestError instanceof Error
        ? requestError.message
        : "A connection error occurred while loading team accounts.";
      setError(message);
      if (requestError && typeof requestError === "object" && "status" in requestError && requestError.status === 401)
        router.replace("/login");
    } finally {
      setIsLoading(false);
    }
  }, [profile.role, router]);

  useEffect(() => {
    if (profile.role !== "Admin") return;
    let isCurrent = true;
    requestUsers()
      .then((result) => { if (isCurrent) setUsers(result); })
      .catch((requestError: unknown) => {
        if (!isCurrent) return;
        setError(requestError instanceof Error ? requestError.message : "Unable to load team accounts.");
        if (requestError && typeof requestError === "object" && "status" in requestError && requestError.status === 401)
          router.replace("/login");
      })
      .finally(() => { if (isCurrent) setIsLoading(false); });
    return () => { isCurrent = false; };
  }, [profile.role, router]);

  const visibleUsers = useMemo(() => {
    const normalizedQuery = query.trim().toLowerCase();
    return users.filter((user) => {
      const matchesQuery = !normalizedQuery || [user.fullName, user.username, user.email ?? ""].some((value) => value.toLowerCase().includes(normalizedQuery));
      const matchesStatus = statusFilter === "all" || (statusFilter === "active" ? user.isActive : !user.isActive);
      const matchesRole = roleFilter === "all" || user.role === roleFilter;
      return matchesQuery && matchesStatus && matchesRole;
    });
  }, [users, query, statusFilter, roleFilter]);

  const activeCount = users.filter((user) => user.isActive).length;
  const adminCount = users.filter((user) => user.role === "Admin" && user.isActive).length;
  const managerCount = users.filter((user) => user.role === "Manager" && user.isActive).length;

  async function signOut() {
    await fetch("/api/auth/logout", { method: "POST" });
    router.replace("/login");
    router.refresh();
  }

  function openCreateDialog() {
    setEditingUser(null);
    setDialogOpen(true);
  }

  function openEditDialog(user: UserProfile) {
    setEditingUser(user);
    setDialogOpen(true);
  }

  async function deactivateUser(user: UserProfile) {
    if (!window.confirm(`Deactivate ${user.fullName}? They will no longer be able to sign in.`)) return;
    setError("");
    try {
      const response = await fetch(`/api/users/${user.id}/deactivate`, { method: "PATCH" });
      const result = await response.json().catch(() => null) as { message?: string } | null;
      if (!response.ok) {
        setError(result?.message ?? "Unable to deactivate this account.");
        return;
      }
      await loadUsers();
    } catch {
      setError("A connection error occurred. Please try again.");
    }
  }

  const isAdmin = profile.role === "Admin";

  return <div className="app-shell">
    <DashboardSidebar profile={profile} activeView={activeView} onViewChange={(view) => {
      if (!roleViews[profile.role]?.includes(view)) return;
      setActiveView(view);
    }} onLogout={() => void signOut()} mobileOpen={mobileOpen} onMobileClose={() => setMobileOpen(false)} />
    <main className="dashboard-main">
      <header className="topbar"><button className="icon-button mobile-menu-button" aria-label="Open navigation" onClick={() => setMobileOpen(true)}><Icon name="menu" /></button><div className="breadcrumbs"><span>Workspace</span><Icon name="chevron" size={14} /><strong>{viewTitles[activeView]}</strong></div><div className="topbar-right"><span className="secure-label"><span className="secure-dot" />Secure session</span><span className="topbar-divider" /><span className="topbar-user-name">{profile.fullName}</span><div className="avatar avatar-topbar">{initials(profile.fullName)}</div></div></header>
      <div className="dashboard-content">
        {activeView === "overview" ? <>
          <div className="welcome-row"><div><div className="page-eyebrow">{new Intl.DateTimeFormat("en", { weekday: "long", month: "long", day: "numeric" }).format(new Date())}</div><h1>Good to have you, {profile.fullName.split(" ")[0]}<span className="welcome-period">.</span></h1><p className="page-subtitle">Here&apos;s your workspace at a glance.</p></div><div className="welcome-badge"><span className="welcome-badge-icon"><Icon name="spark" size={16} /></span>Workspace is protected</div></div>
          {isAdmin ? <>
            <section className="metrics-grid" aria-label="Account summary">
              <article className="metric-card"><div className="metric-top"><span>Total team members</span><span className="metric-icon metric-icon-blue"><Icon name="users" size={18} /></span></div><div className="metric-value">{users.length}<span className="metric-context">accounts</span></div><div className="metric-bottom">All accounts in your workspace</div></article>
              <article className="metric-card"><div className="metric-top"><span>Active accounts</span><span className="metric-icon metric-icon-green"><Icon name="check" size={18} /></span></div><div className="metric-value">{activeCount}<span className="metric-context">active</span></div><div className="metric-bottom"><span className="inline-status-dot" />Currently able to sign in</div></article>
              <article className="metric-card"><div className="metric-top"><span>Administrators</span><span className="metric-icon metric-icon-violet"><Icon name="shield" size={18} /></span></div><div className="metric-value">{adminCount}<span className="metric-context">admins</span></div><div className="metric-bottom">Privileged access holders</div></article>
              <article className="metric-card"><div className="metric-top"><span>Managers</span><span className="metric-icon metric-icon-amber"><Icon name="chart" size={18} /></span></div><div className="metric-value">{managerCount}<span className="metric-context">managers</span></div><div className="metric-bottom">Active management accounts</div></article>
            </section>
            <section className="content-card recent-card"><div className="card-heading"><div><div className="section-kicker">PEOPLE & PERMISSIONS</div><h2>Team access</h2><p>Manage the people who keep your operations moving.</p></div><button className="button button-primary" onClick={openCreateDialog}><Icon name="plus" size={17} />Add team member</button></div><div className="recent-divider" /><div className="recent-summary"><span className="recent-summary-icon"><Icon name="users" size={18} /></span><div><strong>{users.length ? `${users.length} accounts in your workspace` : "Your team space is ready"}</strong><span>{users.length ? `${activeCount} active · ${users.length - activeCount} inactive` : "Invite a teammate to get started."}</span></div><button className="text-button" onClick={() => setActiveView("team")}>View directory <Icon name="arrow" size={14} /></button></div></section>
            <section className="security-note"><span className="security-note-icon"><Icon name="lock" size={17} /></span><div><strong>Good security starts with the right access.</strong><span>Assign each teammate the role they need. You can update or deactivate access at any time.</span></div><button className="text-button" onClick={() => setActiveView("team")}>Manage access <Icon name="arrow" size={14} /></button></section>
          </> : <>
            <section className={`role-home role-home-${profile.role.toLowerCase()}`}>
              <span className="role-home-icon"><Icon name={profile.role === "Manager" ? "chart" : profile.role === "Customer" ? "users" : "box"} size={23} /></span>
              <div className="section-kicker">{profile.role === "Customer" ? "CUSTOMER ACCOUNT" : `${profile.role.toUpperCase()} WORKSPACE`}</div>
              <h2>{profile.role === "Customer" ? "Your account, all in one place" : profile.role === "Manager" ? "Operations at a glance" : "Ready for the day"}</h2>
              <p>{profile.role === "Customer" ? "Keep track of your orders and payment history with a secure view linked to your customer account." : profile.role === "Manager" ? "Review order activity, keep inventory moving, and manage the locations supporting your team." : "Get to the day-to-day customer, product, order, and payment tools you use most."}</p>
              <div className="role-access-list"><span><Icon name="check" size={15} />Signed in as <strong>{profile.role}</strong></span><span><Icon name="shield" size={15} />Your available tools reflect your assigned access</span></div>
            </section>
            <section className="quick-links-section" aria-label={`${profile.role} shortcuts`}>
              <div className="quick-links-heading"><div><div className="section-kicker">QUICK ACCESS</div><h2>{profile.role === "Customer" ? "Your customer portal" : "Pick up where you left off"}</h2></div></div>
              <div className="quick-links-grid">{(roleQuickLinks[profile.role] ?? []).map((link) => <button type="button" className="quick-link-card" key={link.view} onClick={() => setActiveView(link.view)}><span className="quick-link-icon"><Icon name={link.icon} size={19} /></span><span className="quick-link-copy"><strong>{link.label}</strong><small>{link.detail}</small></span><Icon name="arrow" size={15} /></button>)}</div>
            </section>
          </>}
        </> : activeView === "team" ? <>
          <div className="page-heading-row"><div><div className="page-eyebrow">PEOPLE & PERMISSIONS</div><h1>Team & access</h1><p className="page-subtitle">Manage user accounts, roles, and workspace access.</p></div><button className="button button-primary" onClick={openCreateDialog}><Icon name="plus" size={17} />Add team member</button></div>
          {!isAdmin ? <section className="content-card access-denied-card"><span className="access-denied-icon"><Icon name="lock" size={22} /></span><h2>Administrator access required</h2><p>The team directory contains sensitive account information. Ask an administrator to help manage your access.</p><button className="button button-secondary" onClick={() => setActiveView("overview")}>Back to overview</button></section> : <section className="content-card directory-card">
            <div className="directory-toolbar"><div className="directory-count"><strong>{users.length}</strong><span>{users.length === 1 ? "team member" : "team members"}</span></div><div className="directory-controls"><label className="search-box"><Icon name="search" size={17} /><input type="search" value={query} onChange={(event) => setQuery(event.target.value)} placeholder="Search people" aria-label="Search people" /></label><select className="filter-select" value={roleFilter} onChange={(event) => setRoleFilter(event.target.value)} aria-label="Filter by role"><option value="all">All roles</option><option value="Admin">Admin</option><option value="Manager">Manager</option><option value="Staff">Staff</option><option value="Customer">Customer</option></select><select className="filter-select" value={statusFilter} onChange={(event) => setStatusFilter(event.target.value)} aria-label="Filter by status"><option value="all">Any status</option><option value="active">Active</option><option value="inactive">Inactive</option></select></div></div>
            {error && <div className="inline-error" role="alert"><Icon name="alert" size={16} />{error}<button onClick={() => void loadUsers()}>Try again</button></div>}
            <div className="table-scroll"><table className="users-table"><thead><tr><th>TEAM MEMBER</th><th>ROLE</th><th>STATUS</th><th>DATE ADDED</th><th><span className="sr-only">Actions</span></th></tr></thead><tbody>
              {isLoading ? <tr><td colSpan={5}><div className="table-state"><span className="spinner" />Loading team accounts…</div></td></tr> : visibleUsers.length === 0 ? <tr><td colSpan={5}><div className="table-state empty-state"><span className="empty-state-icon"><Icon name="users" size={22} /></span><strong>{users.length ? "No matching people" : "No team members yet"}</strong><span>{users.length ? "Try adjusting your search or filters." : "Add your first teammate to get started."}</span>{!users.length && <button className="button button-primary button-small" onClick={openCreateDialog}><Icon name="plus" size={15} />Add team member</button>}</div></td></tr> : visibleUsers.map((user) => <tr key={user.id}>
                <td><div className="table-person"><div className={`avatar avatar-table avatar-tone-${user.id % 5}`}>{initials(user.fullName)}</div><div className="person-copy"><strong>{user.fullName}</strong><span>{user.email || `@${user.username}`}</span></div></div></td>
                <td><span className={`role-pill role-${user.role.toLowerCase()}`}>{user.role === "Admin" && <Icon name="shield" size={13} />}{user.role}</span></td>
                <td><span className={`status-pill ${user.isActive ? "status-active" : "status-inactive"}`}><span />{user.isActive ? "Active" : "Inactive"}</span></td>
                <td className="date-cell">{formatDate(user.createdAt)}</td>
                <td><div className="row-actions"><button className="row-action" onClick={() => openEditDialog(user)} aria-label={`Edit ${user.fullName}`} title="Edit account"><Icon name="edit" size={16} /></button>{user.isActive && <button className="row-action row-action-danger" onClick={() => void deactivateUser(user)} aria-label={`Deactivate ${user.fullName}`} title="Deactivate account"><Icon name="lock" size={16} /></button>}</div></td>
              </tr>)}
            </tbody></table></div>
            {!isLoading && visibleUsers.length > 0 && <div className="table-footer"><span>Showing <strong>{visibleUsers.length}</strong> of <strong>{users.length}</strong> accounts</span><span className="table-footer-secure"><Icon name="shield" size={14} />Account data is visible to admins only</span></div>}
          </section>}
        </> : activeView === "customer-portal" ? <CustomerPortal /> : <OperationsPanel view={activeView} profile={profile} />}
      </div>
    </main>
    {dialogOpen && <UserDialog user={editingUser} onClose={() => setDialogOpen(false)} onSaved={loadUsers} />}
  </div>;
}
