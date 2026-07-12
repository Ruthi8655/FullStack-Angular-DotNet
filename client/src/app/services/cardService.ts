import { Injectable } from '@angular/core'; import { HttpClient, HttpHeaders } from '@angular/common/http'; import { Observable, BehaviorSubject, tap } from 'rxjs'; import { AuthService } from './authService';

@Injectable({ providedIn: 'root' }) export class CardService {
    private apiUrl = 'https://localhost:7224/api/Card';

    private cartCountSubject = new BehaviorSubject<number>(0); 
    public cartCount$ = this.cartCountSubject.asObservable();

    private cartItemsSubject = new BehaviorSubject<any[]>([]); 
    public cartItems$ = this.cartItemsSubject.asObservable();

    constructor(private http: HttpClient, private authService: AuthService) { 
        const userId = this.authService.getCurrentUserId(); 
        if (userId) this.refreshCart(userId); 
    }

    private getHeaders(): HttpHeaders {
         const token = this.authService.getToken(); 
         return new HttpHeaders().set('Authorization', `Bearer ${token}`); 
        }

    refreshCart(userId: number): void { 
        const url = this.apiUrl + '/drafts/' + userId; 
        this.http.get<any[]>(url, { headers: this.getHeaders() }).subscribe({ next: (items) => { 
            this.cartItemsSubject.next(items); 
            this.cartCountSubject.next(items.length); 
        }, 
        error: (err) => console.error('Error loading cart:', err) }); 
    }
//הוספה לסל
    purchaseCard(card: any): Observable<any> { 
        const url = this.apiUrl + '/bulk'; 
        return this.http.post(url, [card], { headers: this.getHeaders() }).pipe(tap(() => { 
            const userId = this.authService.getCurrentUserId(); 
            if (userId) this.refreshCart(userId); })); 
        }

    deleteCard(cardId: number): Observable<any> { 
        const url = this.apiUrl + '/' + cardId; 
        return this.http.delete(url, { headers: this.getHeaders() }).pipe(tap(() => { 
            const userId = this.authService.getCurrentUserId(); 
            if (userId) this.refreshCart(userId); })); 
        }

    confirmPurchase(userId: number): Observable<any> {
        return this.http.post(`${this.apiUrl}/confirm/${userId}`, {}).pipe(
            tap(() => {
                this.refreshCart(userId);
            })
        );
    }
}