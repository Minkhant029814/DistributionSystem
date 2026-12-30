export type UserRole = "Admin" | "Manager" | "Staff" | "Customer";

export interface UserProfile {
  id: number;
  username: string;
  fullName: string;
  email: string | null;
  roleId: number;
  customerId: number | null;
  role: UserRole | string;
  isActive: boolean;
  createdAt: string;
  updatedAt: string | null;
}

export interface LoginResult {
  accessToken: string;
  expiresAt: string;
  userId: number;
  username: string;
  fullName: string;
  role: UserRole | string;
}

export interface ApiError {
  statusCode?: number;
  message?: string;
}
