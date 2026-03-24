import { Injectable } from '@angular/core';

const ACCESS_TOKEN_KEY = 'retail_access_token';
const USER_PROFILE_KEY = 'retail_user_profile';

@Injectable({ providedIn: 'root' })
export class TokenStorageService {
  setAccessToken(token: string): void {
    localStorage.setItem(ACCESS_TOKEN_KEY, token);
  }

  getAccessToken(): string | null {
    return localStorage.getItem(ACCESS_TOKEN_KEY);
  }

  clearAccessToken(): void {
    localStorage.removeItem(ACCESS_TOKEN_KEY);
  }

  setProfile(profile: unknown): void {
    localStorage.setItem(USER_PROFILE_KEY, JSON.stringify(profile));
  }

  getProfile<T>(): T | null {
    const raw = localStorage.getItem(USER_PROFILE_KEY);
    return raw ? (JSON.parse(raw) as T) : null;
  }

  clearProfile(): void {
    localStorage.removeItem(USER_PROFILE_KEY);
  }

  clearAll(): void {
    this.clearAccessToken();
    this.clearProfile();
  }
}
