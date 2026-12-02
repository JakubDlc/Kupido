export interface AuthCredentials {
  email: string;
  password: string;
}

export interface AuthResponse {
  token: string;
}

export interface ProblemDetails {
  detail?: string;
  title?: string;
  errors?: Record<string, string[]>;
}
