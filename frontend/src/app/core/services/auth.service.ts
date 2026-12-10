import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, tap } from 'rxjs';

export interface LoginCredentials {
  username: string;
  password: string;
}

export interface AuthTokenResponse {
  accessToken: string;
  expiresAtUtc: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly tokenStorageKey = 'product-app.access-token';
  private readonly expirationStorageKey = 'product-app.token-expiration';
  private readonly usernameStorageKey = 'product-app.username';

  login(credentials: LoginCredentials): Observable<AuthTokenResponse> {
    return this.authenticate('/api/auth/login', credentials);
  }

  register(credentials: LoginCredentials): Observable<AuthTokenResponse> {
    return this.authenticate('/api/auth/register', credentials);
  }

  getAccessToken(): string | null {
    const token = sessionStorage.getItem(this.tokenStorageKey);
    const expiration = sessionStorage.getItem(this.expirationStorageKey);

    if (!token || !expiration) return null;

    const expirationTime = Date.parse(expiration);
    if (!Number.isFinite(expirationTime) || expirationTime <= Date.now()) {
      this.logout();
      return null;
    }

    return token;
  }

  isAuthenticated(): boolean {
    return this.getAccessToken() !== null;
  }

  logout(): void {
    sessionStorage.removeItem(this.tokenStorageKey);
    sessionStorage.removeItem(this.expirationStorageKey);
    sessionStorage.removeItem(this.usernameStorageKey);
  }

  getUsername(): string | null {
    return sessionStorage.getItem(this.usernameStorageKey);
  }

  private authenticate(
    endpoint: string,
    credentials: LoginCredentials
  ): Observable<AuthTokenResponse> {
    return this.http.post<AuthTokenResponse>(endpoint, credentials).pipe(
      tap((response) => {
        sessionStorage.setItem(this.tokenStorageKey, response.accessToken);
        sessionStorage.setItem(this.expirationStorageKey, response.expiresAtUtc);
        sessionStorage.setItem(this.usernameStorageKey, credentials.username.trim());
      })
    );
  }
}
