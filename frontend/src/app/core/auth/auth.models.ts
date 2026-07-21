export enum UserRole {
  Employee = 1,
  SupportAgent = 2,
  Administrator = 3
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthSession {
  accessToken: string;
  expiresAtUtc: string;
  userId: string;
  fullName: string;
  role: UserRole;
}
