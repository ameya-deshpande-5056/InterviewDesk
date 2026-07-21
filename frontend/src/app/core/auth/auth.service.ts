import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { API_BASE_URL } from '../config/api-base-url';
import { AuthSession, LoginRequest } from './auth.models';

const SESSION_KEY = 'interviewDesk.session';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly apiBaseUrl = inject(API_BASE_URL);
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly sessionSubject = new BehaviorSubject<AuthSession | null>(this.readSession());

  readonly session$ = this.sessionSubject.asObservable();

  get accessToken(): string | null {
    return this.sessionSubject.value?.accessToken ?? null;
  }

  get isAuthenticated(): boolean {
    return this.sessionSubject.value !== null;
  }

  get currentSession(): AuthSession | null {
    return this.sessionSubject.value;
  }

  login(request: LoginRequest): Observable<AuthSession> {
    return this.http.post<AuthSession>(`${this.apiBaseUrl}/auth/login`, request).pipe(
      tap(session => {
        localStorage.setItem(SESSION_KEY, JSON.stringify(session));
        this.sessionSubject.next(session);
      })
    );
  }

  logout(): void {
    localStorage.removeItem(SESSION_KEY);
    this.sessionSubject.next(null);
    void this.router.navigate(['/login']);
  }

  private readSession(): AuthSession | null {
    const value = localStorage.getItem(SESSION_KEY);

    if (value === null) {
      return null;
    }

    try {
      const session = JSON.parse(value) as AuthSession;

      if (Date.parse(session.expiresAtUtc) > Date.now() && session.accessToken) {
        return session;
      }
    } catch {
      // Invalid client state is cleared below.
    }

    localStorage.removeItem(SESSION_KEY);
    return null;
  }
}
