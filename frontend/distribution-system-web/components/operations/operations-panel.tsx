"use client";

import { FormEvent, useEffect, useState } from "react";
import { Icon } from "@/components/ui/icon";
import type { UserProfile } from "@/lib/types";

export type WorkspaceView = "team" | "customers" | "products" | "orders" | "inventory" | "payments" | "warehouses" | "customer-portal";

type ApiRow = Record<string, unknown>;
type SelectOption = { id: string; label: string };
type Column = { key: string; label: string };
type ModuleDefinition = {
  title: string;
  description: string;
  endpoint: string;
  columns: Column[];
  roles: string[];
  createLabel?: string;
  createRoles?: string[];
  canDeactivate?: boolean;
  deactivateRoles?: string[];
  canEdit?: boolean;
  editRoles?: string[];
};

const modules: Record<Exclude<WorkspaceView, "team" | "inventory" | "payments" | "customer-portal">, ModuleDefinition> = {
  customers: {
    title: "Customers",
    description: "Customer accounts, contact details, and credit limits.",
    endpoint: "customers?pageNumber=1&pageSize=50",
    roles: ["Admin", "Manager", "Staff"],
    createLabel: "Add customer",
    canDeactivate: true,
    deactivateRoles: ["Admin"],
    canEdit: true,
    editRoles: ["Admin", "Manager", "Staff"],
    columns: [{ key: "customerCode", label: "CUSTOMER CODE" }, { key: "name", label: "NAME" }, { key: "phoneNumber", label: "PHONE" }, { key: "creditLimit", label: "CREDIT LIMIT" }, { key: "isActive", label: "STATUS" }, { key: "createdAt", label: "ADDED" }],
  },
  products: {
    title: "Products",
    description: "Catalog, pricing, and minimum stock thresholds.",
    endpoint: "products?pageNumber=1&pageSize=50",
    roles: ["Admin", "Manager", "Staff"],
    createLabel: "Add product",
    createRoles: ["Admin", "Manager"],
    canDeactivate: true,
    deactivateRoles: ["Admin"],
    canEdit: true,
    editRoles: ["Admin", "Manager"],
    columns: [{ key: "sku", label: "SKU" }, { key: "name", label: "PRODUCT" }, { key: "defaultPrice", label: "UNIT PRICE" }, { key: "unit", label: "UNIT" }, { key: "minimumStockLevel", label: "MIN. STOCK" }, { key: "isActive", label: "STATUS" }],
  },
  orders: {
    title: "Sales orders",
    description: "Review orders and confirm drafts when they are ready.",
    endpoint: "salesorders?pageNumber=1&pageSize=50",
    roles: ["Admin", "Manager", "Staff"],
    columns: [{ key: "orderNumber", label: "ORDER" }, { key: "customerId", label: "CUSTOMER" }, { key: "warehouseId", label: "WAREHOUSE" }, { key: "orderDate", label: "ORDER DATE" }, { key: "totalAmount", label: "TOTAL" }, { key: "status", label: "STATUS" }],
  },
  warehouses: {
    title: "Warehouses",
    description: "Locations used to receive, reserve, and dispatch stock.",
    endpoint: "warehouses",
    roles: ["Admin", "Manager", "Staff"],
    createLabel: "Add warehouse",
    createRoles: ["Admin"],
    canDeactivate: true,
    deactivateRoles: ["Admin"],
    columns: [{ key: "code", label: "CODE" }, { key: "name", label: "WAREHOUSE" }, { key: "address", label: "ADDRESS" }, { key: "isActive", label: "STATUS" }, { key: "createdAt", label: "ADDED" }],
  },
};

function formatCell(key: string, value: unknown): string {
  if (value === null || value === undefined || value === "") return "—";
  if (typeof value === "boolean") return value ? "Active" : "Inactive";
  if (typeof value === "number" && ["creditLimit", "defaultPrice", "totalAmount", "amount"].includes(key)) {
    return new Intl.NumberFormat("en-US", { style: "currency", currency: "USD", maximumFractionDigits: 2 }).format(value);
  }
  if (typeof value === "string" && ["createdAt", "orderDate", "paymentDate"].includes(key)) {
    const date = new Date(value);
    if (!Number.isNaN(date.getTime())) return new Intl.DateTimeFormat("en", { month: "short", day: "numeric", year: "numeric" }).format(date);
  }
  return String(value);
}

function rowsFromResponse(data: unknown): ApiRow[] {
  if (Array.isArray(data)) return data as ApiRow[];
  if (data && typeof data === "object" && "items" in data && Array.isArray(data.items)) return data.items as ApiRow[];
  return [];
}

async function requestRows(endpoint: string): Promise<ApiRow[]> {
  const response = await fetch(`/api/backend/${endpoint}`, { cache: "no-store" });
  const data = await response.json().catch(() => null) as unknown;
  if (!response.ok) {
    const message = data && typeof data === "object" && "message" in data && typeof data.message === "string"
      ? data.message
      : "Unable to load this workspace data.";
    throw new Error(message);
  }
  return rowsFromResponse(data);
}

async function requestAllPagedRows(endpoint: string): Promise<ApiRow[]> {
  const pageSize = 100;
  const firstPage = await requestRows(`${endpoint}?pageNumber=1&pageSize=${pageSize}`);
  const results = [...firstPage];
  let pageNumber = 2;

  while (firstPage.length === pageSize && pageNumber <= 100) {
    const nextPage = await requestRows(`${endpoint}?pageNumber=${pageNumber}&pageSize=${pageSize}`);
    results.push(...nextPage);
    if (nextPage.length < pageSize) break;
    pageNumber += 1;
  }

  return results;
}

function SelectField({ label, name, options, required = false, disabled = false, value, onChange }: {
  label: string;
  name: string;
  options: SelectOption[];
  required?: boolean;
  disabled?: boolean;
  value?: string;
  onChange?: (value: string) => void;
}) {
  return <label className="operation-field"><span>{label}</span><select name={name} required={required} disabled={disabled} {...(value === undefined ? { defaultValue: "" } : { value })} onChange={(event) => onChange?.(event.target.value)}><option value="" disabled>Select {label.toLowerCase()}</option>{options.map((option) => <option key={option.id} value={option.id}>{option.label}</option>)}</select></label>;
}

function FormField({ label, name, type = "text", required = false, min, step, placeholder, defaultValue }: {
  label: string;
  name: string;
  type?: string;
  required?: boolean;
  min?: string;
  step?: string;
  placeholder?: string;
  defaultValue?: string;
}) {
  return <label className="operation-field"><span>{label}</span><input name={name} type={type} required={required} min={min} step={step} placeholder={placeholder} defaultValue={defaultValue} /></label>;
}

export function OperationsPanel({ view, profile }: { view: Exclude<WorkspaceView, "team" | "customer-portal">; profile: UserProfile }) {
  const [rows, setRows] = useState<ApiRow[]>([]);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [isLoading, setIsLoading] = useState(view !== "payments" && view !== "inventory");
  const [filterId, setFilterId] = useState("");
  const [paymentCustomerId, setPaymentCustomerId] = useState("");
  const [paymentOrderId, setPaymentOrderId] = useState("");
  const [editingRow, setEditingRow] = useState<ApiRow | null>(null);
  const [selectedOrder, setSelectedOrder] = useState<ApiRow | null>(null);
  const [referenceData, setReferenceData] = useState<Record<string, ApiRow[]>>({});
  const [referenceError, setReferenceError] = useState("");
  const [reloadKey, setReloadKey] = useState(0);

  const definition = view === "inventory" || view === "payments" ? null : modules[view];
  const title = definition?.title ?? (view === "inventory" ? "Inventory" : "Payments");
  const description = definition?.description ?? (view === "inventory" ? profile.role === "Staff" ? "View current stock availability across warehouses." : "Check stock levels and record incoming stock." : "Review customer payments and allocations.");
  const canAccess = definition?.roles.includes(profile.role) ?? (view === "inventory" ? ["Admin", "Manager", "Staff"].includes(profile.role) : ["Admin", "Manager", "Staff"].includes(profile.role));
  const endpoint = definition?.endpoint ?? (view === "payments" && filterId ? `payments/customer/${encodeURIComponent(filterId)}` : "");
  const showDeactivateAction = Boolean(definition?.canDeactivate && (!definition.deactivateRoles || definition.deactivateRoles.includes(profile.role)));
  const showEditAction = Boolean(definition?.canEdit && (!definition.editRoles || definition.editRoles.includes(profile.role)));
  const actionColumnCount = Number(view === "orders") + Number(showEditAction) + Number(showDeactivateAction);
  const customers = (referenceData.customers ?? []).filter((row) => row.isActive !== false);
  const products = (referenceData.products ?? []).filter((row) => row.isActive !== false);
  const warehouses = (referenceData.warehouses ?? []).filter((row) => row.isActive !== false);
  const customerOptions = customers.map((row) => ({ id: String(row.id), label: `${String(row.name ?? "Customer")} · ${String(row.customerCode ?? "")}` }));
  const productOptions = products.map((row) => ({ id: String(row.id), label: `${String(row.name ?? "Product")} · ${String(row.sku ?? "")}` }));
  const warehouseOptions = warehouses.map((row) => ({ id: String(row.id), label: `${String(row.name ?? "Warehouse")} · ${String(row.code ?? "")}` }));
  const paymentOrderOptions = (referenceData.salesorders ?? [])
    .filter((row) => paymentCustomerId && String(row.customerId) === paymentCustomerId && String(row.status).toLowerCase() !== "cancelled")
    .map((row) => ({ id: String(row.id), label: `${String(row.orderNumber ?? "Order")} · ${formatCell("totalAmount", row.totalAmount)} · ${String(row.status ?? "")}` }));
  const referenceLabel = (key: string, value: unknown) => {
    const source = key === "customerId" ? customers : key === "productId" ? products : warehouses;
    const row = source.find((item) => String(item.id) === String(value));
    if (!row) return "Unavailable";
    if (key === "customerId") return `${String(row.name ?? "Customer")} · ${String(row.customerCode ?? "")}`;
    if (key === "productId") return `${String(row.name ?? "Product")} · ${String(row.sku ?? "")}`;
    return `${String(row.name ?? "Warehouse")} · ${String(row.code ?? "")}`;
  };

  useEffect(() => {
    if (!canAccess || !["orders", "inventory", "payments"].includes(view)) return;
    let isCurrent = true;
    const resources = view === "orders"
      ? ["customers", "products", "warehouses"]
      : view === "inventory"
        ? ["products", "warehouses"]
        : ["customers", "salesorders"];

    Promise.all(resources.map(async (resource) => {
      const rows = resource === "warehouses"
        ? await requestRows("warehouses")
        : await requestAllPagedRows(resource);
      return [resource, rows] as const;
    }))
      .then((entries) => { if (isCurrent) { setReferenceError(""); setReferenceData((current) => ({ ...current, ...Object.fromEntries(entries) })); } })
      .catch((requestError: unknown) => {
        if (isCurrent) setReferenceError(requestError instanceof Error ? requestError.message : "Unable to load the selection lists.");
      });

    return () => { isCurrent = false; };
  }, [canAccess, view, reloadKey]);

  useEffect(() => {
    if (!canAccess || !endpoint) return;
    let isCurrent = true;
    requestRows(endpoint)
      .then((result) => { if (isCurrent) setRows(result); })
      .catch((requestError: unknown) => {
        if (isCurrent) setError(requestError instanceof Error ? requestError.message : "Unable to load this workspace data.");
      })
      .finally(() => { if (isCurrent) setIsLoading(false); });
    return () => { isCurrent = false; };
  }, [canAccess, endpoint, reloadKey]);

  async function submitCreate(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!definition?.createLabel) return;
    const form = event.currentTarget;
    const data = new FormData(form);
    let payload: ApiRow;
    if (view === "customers") {
      payload = { customerCode: data.get("customerCode"), name: data.get("name"), phoneNumber: data.get("phoneNumber") || null, address: data.get("address") || null, creditLimit: profile.role === "Staff" ? 0 : Number(data.get("creditLimit")) };
    } else if (view === "products") {
      payload = { sku: data.get("sku"), name: data.get("name"), description: data.get("description") || null, defaultPrice: Number(data.get("defaultPrice")), unit: data.get("unit"), minimumStockLevel: Number(data.get("minimumStockLevel")) };
    } else if (view === "warehouses") {
      payload = { code: data.get("code"), name: data.get("name"), address: data.get("address") || null };
    } else {
      return;
    }
    await sendRequest(definition.endpoint.split("?")[0], "POST", payload, form, setError, setNotice, () => setReloadKey((value) => value + 1));
  }

  async function submitUpdate(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!editingRow || !definition?.canEdit) return;
    const form = event.currentTarget;
    const data = new FormData(form);
    const payload = view === "customers"
      ? { name: data.get("name"), phoneNumber: data.get("phoneNumber") || null, address: data.get("address") || null, creditLimit: profile.role === "Staff" ? Number(editingRow.creditLimit ?? 0) : Number(data.get("creditLimit")) }
      : { name: data.get("name"), description: data.get("description") || null, defaultPrice: Number(data.get("defaultPrice")), unit: data.get("unit"), minimumStockLevel: Number(data.get("minimumStockLevel")) };
    await sendRequest(`${view}/${encodeURIComponent(String(editingRow.id))}`, "PUT", payload, form, setError, setNotice, () => { setEditingRow(null); setReloadKey((value) => value + 1); });
  }

  async function viewOrderDetails(row: ApiRow) {
    const id = Number(row.id);
    if (!Number.isSafeInteger(id) || id <= 0) return;
    setError("");
    try {
      const response = await fetch(`/api/backend/salesorders/${encodeURIComponent(String(id))}`, { cache: "no-store" });
      const data = await response.json().catch(() => null) as unknown;
      if (!response.ok || !data || typeof data !== "object") {
        const message = data && typeof data === "object" && "message" in data && typeof data.message === "string" ? data.message : "Unable to load order details.";
        throw new Error(message);
      }
      setSelectedOrder(data as ApiRow);
    } catch (requestError) {
      setError(requestError instanceof Error ? requestError.message : "Unable to load order details.");
    }
  }

  async function submitOrder(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const data = new FormData(form);
    const paymentType = Number(data.get("paymentType"));
    const payload = {
      customerId: Number(data.get("customerId")),
      warehouseId: Number(data.get("warehouseId")),
      paymentType,
      dueDate: paymentType === 2 ? data.get("dueDate") : null,
      items: [{ productId: Number(data.get("productId")), quantity: Number(data.get("quantity")) }],
    };
    await sendRequest("salesorders", "POST", payload, form, setError, setNotice, () => setReloadKey((value) => value + 1));
  }

  async function submitStockIn(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const data = new FormData(form);
    const payload = { warehouseId: Number(data.get("warehouseId")), productId: Number(data.get("productId")), quantity: Number(data.get("quantity")), notes: data.get("notes") || null };
    await sendRequest("inventory/stock-in", "POST", payload, form, setError, setNotice, () => { form.reset(); });
  }

  async function submitAdjustment(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const data = new FormData(form);
    const payload = { warehouseId: Number(data.get("warehouseId")), productId: Number(data.get("productId")), quantity: Number(data.get("quantity")), notes: data.get("notes") };
    await sendRequest("inventory/adjustment", "POST", payload, form, setError, setNotice, () => { form.reset(); });
  }

  async function checkInventory(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const data = new FormData(event.currentTarget);
    const warehouseId = String(data.get("warehouseId"));
    const productId = String(data.get("productId"));
    if (!warehouseId || !productId) return;
    setError("");
    setNotice("");
    setIsLoading(true);
    try {
      const response = await fetch(`/api/backend/inventory/${encodeURIComponent(warehouseId)}/${encodeURIComponent(productId)}`, { cache: "no-store" });
      const data = await response.json() as ApiRow | { message?: string };
      if (!response.ok) {
        setError("message" in data && typeof data.message === "string" ? data.message : "Unable to retrieve stock balance.");
        setRows([]);
      } else {
        setRows([data as ApiRow]);
      }
    } catch {
      setError("A connection error occurred while retrieving stock.");
      setRows([]);
    } finally {
      setIsLoading(false);
    }
  }

  async function createPayment(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const data = new FormData(form);
    const amount = Number(data.get("amount"));
    const payload = {
      customerId: Number(data.get("customerId")),
      amount,
      method: Number(data.get("method")),
      paymentDate: new Date(String(data.get("paymentDate"))).toISOString(),
      referenceNumber: data.get("referenceNumber") || null,
      allocations: [{ salesOrderId: Number(data.get("salesOrderId")), amount: Number(data.get("allocationAmount")) }],
    };
    await sendRequest("payments", "POST", payload, form, setError, setNotice, () => { form.reset(); setPaymentCustomerId(""); setPaymentOrderId(""); setFilterId(String(payload.customerId)); setReloadKey((value) => value + 1); });
  }

  async function confirmOrder(row: ApiRow) {
    const id = Number(row.id);
    if (!Number.isSafeInteger(id) || id <= 0) return;
    const overrideReason = profile.role === "Manager"
      ? window.prompt("If this customer has overdue credit orders, enter the reason for overriding the restriction. Leave blank if no override is needed.")
      : null;
    if (profile.role === "Manager" && overrideReason === null) return;
    await sendRequest(`salesorders/${id}/confirm`, "POST", { overrideReason }, undefined, setError, setNotice, () => setReloadKey((value) => value + 1));
  }

  async function deactivate(row: ApiRow) {
    const id = Number(row.id);
    const label = String(row.name ?? row.code ?? row.sku ?? "this record");
    if (!Number.isSafeInteger(id) || id <= 0 || !window.confirm(`Deactivate ${label}?`)) return;
    await sendRequest(`${view}/${id}`, "DELETE", undefined, undefined, setError, setNotice, () => setReloadKey((value) => value + 1));
  }

  if (!canAccess) {
    return <section className="content-card access-denied-card"><span className="access-denied-icon"><Icon name="lock" size={22} /></span><h2>Role access required</h2><p>Your {profile.role} account does not have permission to access {title.toLowerCase()}.</p></section>;
  }

  return <>
    <div className="page-heading-row"><div><div className="page-eyebrow">OPERATIONS</div><h1>{title}</h1><p className="page-subtitle">{description}</p></div></div>
    {referenceError && <div className="inline-error" role="alert"><Icon name="alert" size={16} />{referenceError}<button onClick={() => setReloadKey((value) => value + 1)}>Retry</button></div>}
    {view === "payments" && <section className="content-card operation-filter-card"><form className="operation-filter-form" onSubmit={(event) => { event.preventDefault(); const data = new FormData(event.currentTarget); setIsLoading(true); setFilterId(String(data.get("customerId") ?? "")); }}><SelectField label="Customer" name="customerId" options={customerOptions} required /><button className="button button-primary" type="submit"><Icon name="search" size={16} />Find payments</button></form></section>}
    {view === "inventory" && <section className="content-card operation-filter-card"><div className="operation-card-title"><div><h2>Stock lookup</h2><p>Retrieve the current balance for a warehouse and product.</p></div></div><form className="operation-filter-form" onSubmit={checkInventory}><SelectField label="Warehouse" name="warehouseId" options={warehouseOptions} required /><SelectField label="Product" name="productId" options={productOptions} required /><button className="button button-primary" type="submit"><Icon name="search" size={16} />Check stock</button></form></section>}
    {view === "orders" && <details className="content-card operation-create-card"><summary><span className="operation-create-label"><Icon name="plus" size={16} />Create sales order</span><span className="operation-create-hint">Add an order with one product line</span></summary><form className="operation-form" onSubmit={submitOrder}><SelectField label="Customer" name="customerId" options={customerOptions} required /><SelectField label="Warehouse" name="warehouseId" options={warehouseOptions} required /><SelectField label="Product" name="productId" options={productOptions} required /><FormField label="Quantity" name="quantity" type="number" min="0.001" step="0.001" required /><label className="operation-field"><span>Payment type</span><select name="paymentType"><option value="1">Cash</option><option value="2">Credit</option></select></label><FormField label="Due date (credit only)" name="dueDate" type="date" /><button className="button button-primary" type="submit">Create order</button></form></details>}
    {view === "inventory" && profile.role !== "Staff" && <details className="content-card operation-create-card"><summary><span className="operation-create-label"><Icon name="plus" size={16} />Receive stock</span><span className="operation-create-hint">Record incoming inventory</span></summary><form className="operation-form" onSubmit={submitStockIn}><SelectField label="Warehouse" name="warehouseId" options={warehouseOptions} required /><SelectField label="Product" name="productId" options={productOptions} required /><FormField label="Quantity" name="quantity" type="number" min="0.001" step="0.001" required /><FormField label="Notes" name="notes" placeholder="Optional receiving note" /><button className="button button-primary" type="submit">Receive stock</button></form></details>}
    {view === "inventory" && profile.role !== "Staff" && <details className="content-card operation-create-card"><summary><span className="operation-create-label"><Icon name="edit" size={16} />Adjust stock</span><span className="operation-create-hint">Use a negative quantity to reduce stock</span></summary><form className="operation-form" onSubmit={submitAdjustment}><SelectField label="Warehouse" name="warehouseId" options={warehouseOptions} required /><SelectField label="Product" name="productId" options={productOptions} required /><FormField label="Quantity change" name="quantity" type="number" step="0.001" required placeholder="e.g. 5 or -2" /><FormField label="Reason" name="notes" required placeholder="Explain the adjustment" /><button className="button button-primary" type="submit">Save adjustment</button></form></details>}
    {view === "payments" && profile.role !== "Admin" && <details className="content-card operation-create-card"><summary><span className="operation-create-label"><Icon name="plus" size={16} />Record payment</span><span className="operation-create-hint">Allocate a payment to a sales order</span></summary><form className="operation-form" onSubmit={createPayment}><SelectField label="Customer" name="customerId" options={customerOptions} required value={paymentCustomerId} onChange={(value) => { setPaymentCustomerId(value); setPaymentOrderId(""); }} /><SelectField label="Sales order" name="salesOrderId" options={paymentOrderOptions} required disabled={!paymentCustomerId} value={paymentOrderId} onChange={setPaymentOrderId} /><FormField label="Payment amount" name="amount" type="number" min="0.01" step="0.01" required /><FormField label="Allocated amount" name="allocationAmount" type="number" min="0.01" step="0.01" required /><label className="operation-field"><span>Method</span><select name="method"><option value="1">Cash</option><option value="2">Bank transfer</option><option value="3">Mobile wallet</option></select></label><FormField label="Payment date" name="paymentDate" type="date" required /><FormField label="Reference" name="referenceNumber" placeholder="Optional reference" /><button className="button button-primary" type="submit" disabled={!paymentOrderOptions.length}>Record payment</button></form></details>}
    {definition?.createLabel && (!definition.createRoles || definition.createRoles.includes(profile.role)) && <details className="content-card operation-create-card"><summary><span className="operation-create-label"><Icon name="plus" size={16} />{definition.createLabel}</span><span className="operation-create-hint">Enter the details below</span></summary><form className="operation-form" onSubmit={submitCreate}>
      {view === "customers" && <><FormField label="Customer code" name="customerCode" required /><FormField label="Name" name="name" required /><FormField label="Phone" name="phoneNumber" />{profile.role !== "Staff" && <FormField label="Credit limit" name="creditLimit" type="number" min="0" step="0.01" required />}<FormField label="Address" name="address" /></>}
      {view === "products" && <><FormField label="SKU" name="sku" required /><FormField label="Product name" name="name" required /><FormField label="Unit price" name="defaultPrice" type="number" min="0" step="0.01" required /><FormField label="Unit" name="unit" required placeholder="e.g. box" /><FormField label="Minimum stock" name="minimumStockLevel" type="number" min="0" step="0.001" required /><FormField label="Description" name="description" /></>}
      {view === "warehouses" && <><FormField label="Warehouse code" name="code" required /><FormField label="Name" name="name" required /><FormField label="Address" name="address" /></>}
      <button className="button button-primary" type="submit">{definition.createLabel}</button>
    </form></details>}
    {error && <div className="inline-error" role="alert"><Icon name="alert" size={16} />{error}<button onClick={() => setReloadKey((value) => value + 1)}>Try again</button></div>}
    {notice && <div className="form-success operation-notice" role="status"><Icon name="check" size={16} />{notice}</div>}
    {selectedOrder && view === "orders" && <section className="content-card operation-filter-card"><div className="operation-card-title"><div><h2>Order {String(selectedOrder.orderNumber ?? "details")}</h2><p>{referenceLabel("customerId", selectedOrder.customerId)} · {referenceLabel("warehouseId", selectedOrder.warehouseId)}</p></div><button className="button button-secondary" type="button" onClick={() => setSelectedOrder(null)}>Close</button></div><p>Status: <strong>{String(selectedOrder.status ?? "—")}</strong> · Total: <strong>{formatCell("totalAmount", selectedOrder.totalAmount)}</strong></p><div className="table-scroll"><table className="users-table"><thead><tr><th>PRODUCT</th><th>QUANTITY</th><th>UNIT PRICE</th><th>LINE TOTAL</th></tr></thead><tbody>{Array.isArray(selectedOrder.items) ? selectedOrder.items.filter((item): item is ApiRow => Boolean(item) && typeof item === "object").map((item, index) => <tr key={`${String(item.productId)}-${index}`}><td>{referenceLabel("productId", item.productId)}</td><td>{String(item.quantity ?? "—")}</td><td>{formatCell("amount", item.unitPrice)}</td><td>{formatCell("amount", item.lineTotal)}</td></tr>) : <tr><td colSpan={4}>No line items returned.</td></tr>}</tbody></table></div></section>}
    {editingRow && showEditAction && <section className="content-card operation-create-card"><div className="operation-card-title"><div><h2>Update {view === "customers" ? "customer" : "product"}</h2><p>Changes are recorded on this business profile.</p></div><button className="button button-secondary" type="button" onClick={() => setEditingRow(null)}>Cancel</button></div><form className="operation-form" onSubmit={submitUpdate}>
      {view === "customers" && <><FormField label="Name" name="name" required defaultValue={String(editingRow.name ?? "")} /><FormField label="Phone" name="phoneNumber" defaultValue={String(editingRow.phoneNumber ?? "")} />{profile.role !== "Staff" && <FormField label="Credit limit" name="creditLimit" type="number" min="0" step="0.01" required defaultValue={String(editingRow.creditLimit ?? 0)} />}<FormField label="Address" name="address" defaultValue={String(editingRow.address ?? "")} /></>}
      {view === "products" && <><FormField label="Product name" name="name" required defaultValue={String(editingRow.name ?? "")} /><FormField label="Unit price" name="defaultPrice" type="number" min="0" step="0.01" required defaultValue={String(editingRow.defaultPrice ?? 0)} /><FormField label="Unit" name="unit" required defaultValue={String(editingRow.unit ?? "")} /><FormField label="Minimum stock" name="minimumStockLevel" type="number" min="0" step="0.001" required defaultValue={String(editingRow.minimumStockLevel ?? 0)} /><FormField label="Description" name="description" defaultValue={String(editingRow.description ?? "")} /></>}
      <button className="button button-primary" type="submit">Save changes</button>
    </form></section>}
    {(view !== "inventory" || rows.length > 0) && <section className="content-card directory-card operation-table-card"><div className="directory-toolbar"><div className="directory-count"><strong>{rows.length}</strong><span>{rows.length === 1 ? "record" : "records"}</span></div><button className="button button-secondary button-refresh" onClick={() => { setError(""); setIsLoading(true); setReloadKey((value) => value + 1); }}><Icon name="clock" size={15} />Refresh</button></div><div className="table-scroll"><table className="users-table"><thead><tr>{(definition?.columns ?? columnsFor(view)).map((column) => <th key={column.key}>{column.label}</th>)}{view === "orders" && ["Admin", "Manager"].includes(profile.role) && <th>ACTION</th>}{showEditAction && <th>ACTION</th>}{showDeactivateAction && <th>ACTION</th>}</tr></thead><tbody>
      {isLoading ? <tr><td colSpan={(definition?.columns ?? columnsFor(view)).length + actionColumnCount}><div className="table-state"><span className="spinner" />Loading records…</div></td></tr> : rows.length === 0 ? <tr><td colSpan={(definition?.columns ?? columnsFor(view)).length + actionColumnCount}><div className="table-state empty-state"><span className="empty-state-icon"><Icon name="box" size={22} /></span><strong>{view === "payments" && !filterId ? "Choose a customer to get started" : "No records to show"}</strong><span>{view === "payments" && !filterId ? "Choose a customer above to review their payments." : "Try refreshing or create a new record."}</span></div></td></tr> : rows.map((row, index) => <tr key={String(row.id ?? index)}>{(definition?.columns ?? columnsFor(view)).map((column) => <td key={column.key}>{column.key === "status" || column.key === "isActive" ? <span className={`status-pill ${String(row[column.key]).toLowerCase() === "active" || row[column.key] === true || String(row[column.key]).toLowerCase() === "draft" ? "status-active" : "status-inactive"}`}><span />{formatCell(column.key, row[column.key])}</span> : ["customerId", "warehouseId", "productId"].includes(column.key) ? referenceLabel(column.key, row[column.key]) : column.key === "createdByUserId" ? row[column.key] ? `User #${String(row[column.key])}` : "Legacy record" : formatCell(column.key, row[column.key])}</td>)}{view === "orders" && <td><button className="button button-secondary button-small" onClick={() => void viewOrderDetails(row)}>Details</button>{["Admin", "Manager"].includes(profile.role) && String(row.status).toLowerCase() === "draft" && <button className="button button-secondary button-small" onClick={() => void confirmOrder(row)}>Confirm</button>}</td>}{showEditAction && <td><button className="button button-secondary button-small" onClick={() => { setError(""); setEditingRow(row); }}>Edit</button></td>}{showDeactivateAction && <td>{row.isActive === true && <button className="row-action row-action-danger" aria-label={`Deactivate ${String(row.name ?? row.code ?? row.sku)}`} onClick={() => void deactivate(row)}><Icon name="lock" size={15} /></button>}</td>}</tr>)}</tbody></table></div><div className="table-footer"><span>Showing <strong>{rows.length}</strong> {rows.length === 1 ? "record" : "records"}</span><span className="table-footer-secure"><Icon name="shield" size={14} />Access controlled by your role</span></div></section>}
  </>;
}

function columnsFor(view: WorkspaceView): Column[] {
  if (view === "inventory") return [{ key: "warehouseId", label: "WAREHOUSE" }, { key: "productId", label: "PRODUCT" }, { key: "onHandQuantity", label: "ON HAND" }, { key: "reservedQuantity", label: "RESERVED" }, { key: "availableQuantity", label: "AVAILABLE" }, { key: "updatedAt", label: "UPDATED" }];
  return [{ key: "id", label: "ID" }, { key: "customerId", label: "CUSTOMER" }, { key: "amount", label: "AMOUNT" }, { key: "method", label: "METHOD" }, { key: "status", label: "STATUS" }, { key: "paymentDate", label: "PAYMENT DATE" }, { key: "createdByUserId", label: "RECORDED BY USER" }];
}

async function sendRequest(
  endpoint: string,
  method: string,
  payload: ApiRow | undefined,
  form: HTMLFormElement | undefined,
  setError: (message: string) => void,
  setNotice: (message: string) => void,
  onSuccess: () => void,
) {
  setError("");
  setNotice("");
  try {
    const response = await fetch(`/api/backend/${endpoint}`, {
      method,
      ...(payload ? { headers: { "Content-Type": "application/json" }, body: JSON.stringify(payload) } : {}),
    });
    const result = await response.json().catch(() => null) as { message?: string } | null;
    if (!response.ok) {
      setError(result?.message ?? "The requested change could not be completed.");
      return;
    }
    form?.reset();
    setNotice("Changes saved successfully.");
    onSuccess();
  } catch {
    setError("A connection error occurred. Please try again.");
  }
}
