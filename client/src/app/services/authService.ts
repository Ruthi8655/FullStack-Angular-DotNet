import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject, tap } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'https://localhost:7224/api/Auth'; 

  public currentUser$ = new BehaviorSubject<any>(this.getCurrentUser());
  public isLoggedIn$ = new BehaviorSubject<boolean>(this.isLoggedIn());

  constructor(private http: HttpClient) { }


  setSession(token: string, name: string, fullResponse: any): void {
    localStorage.setItem('id_token', token);
    localStorage.setItem('user_name', name);
    
    const user = fullResponse.user || fullResponse;
    localStorage.setItem('user_data', JSON.stringify(user));
    
    this.currentUser$.next(user);
    this.isLoggedIn$.next(true);
  }


  getCurrentUser() {
    const userJson = localStorage.getItem('user_data');
    try {
      return userJson ? JSON.parse(userJson) : null;
    } catch (e) {
      return null;
    }
  }

isAdmin(): boolean {
  const user = this.getCurrentUser();
  if (!user) return false;
  
  const roleValue = user.role || user.Role;
  
  return roleValue?.toLowerCase() === 'admin';
}

  getCurrentUserId(): number | null {
    const user = this.getCurrentUser();
    if (!user) return null;
    return user.id || user.userId || null;
  }

  getToken(): string | null {
    return localStorage.getItem('id_token');
  }

  isLoggedIn(): boolean {
    return localStorage.getItem('id_token') !== null;
  }

  logout(): void {
    localStorage.clear();
    this.currentUser$.next(null);
    this.isLoggedIn$.next(false);
  }

  
  login(credentials: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/login`, credentials).pipe(
      tap((response: any) => {
        if (response && response.token) {
          this.setSession(response.token, response.firstName || response.userName, response);
        }
      })
    );
  }

  register(userData: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/register`, userData);
  }
}