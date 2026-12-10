export interface ValidationProblemDetails {
  type?: string;
  title?: string;
  status: number;
  instance?: string;
  error?: string;
  errors?: Record<string, string[]>;
}

export interface NormalizedApiError {
  status: number;
  message: string;
  fieldErrors: Record<string, string[]>;
}