import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ApiResponse,
  AuthResponse,
  LoginRequest,
  RegisterRequest,
  UserProfile
} from '../../features/auth/models/auth.models';
import { TokenStorageService } from './token-storage.service';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly baseUrl = `${environment.apiBaseUrl}/auth`;

  constructor(
    private readonly http: HttpClient,
    private readonly tokenStorage: TokenStorageService
  ) {}

  login(payload: LoginRequest): Observable<ApiResponse<AuthResponse>> {
    return this.http
      .post<ApiResponse<AuthResponse>>(`${this.baseUrl}/login`, payload)
      .pipe(tap((res: ApiResponse<AuthResponse>) => this.persistAuth(res.data)));
  }

  register(payload: RegisterRequest): Observable<ApiResponse<AuthResponse>> {
    return this.http
      .post<ApiResponse<AuthResponse>>(`${this.baseUrl}/register`, payload)
      .pipe(tap((res: ApiResponse<AuthResponse>) => this.persistAuth(res.data)));
  }

  profile(): Observable<ApiResponse<UserProfile>> {
    return this.http.get<ApiResponse<UserProfile>>(`${this.baseUrl}/profile`);
  }

  logout(): void {
    this.tokenStorage.clearAll();
  }

  isAuthenticated(): boolean {
    return !!this.tokenStorage.getAccessToken();
  }

  getCurrentUser(): UserProfile | null {
    return this.tokenStorage.getProfile<UserProfile>();
  }

  private persistAuth(data: AuthResponse): void {
    this.tokenStorage.setAccessToken(data.accessToken);
    this.tokenStorage.setProfile(data.user);
  }
}
