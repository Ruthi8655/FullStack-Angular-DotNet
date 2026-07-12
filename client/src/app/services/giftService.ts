import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, ReplaySubject, map, tap } from 'rxjs'; 
import { Gift } from '../models/giftModel';

@Injectable({
  providedIn: 'root'
})
export class GiftService {
  private apiUrl = 'https://localhost:7224/api/Gift';

  private giftsSubject = new ReplaySubject<Gift[]>(1);
  public gifts$ = this.giftsSubject.asObservable();

  constructor(private http: HttpClient) {
    this.refreshGifts();
  }

private fixImagePaths(gifts: Gift[]): Gift[] {
  return gifts.map(g => {
    let finalPath = g.imageURL;
    
    if (!finalPath.includes('assets/')) {
      finalPath = 'assets/images/' + finalPath;
    }
    
    return {
      ...g,
      imageURL: finalPath
    };
  });
}

  refreshGifts(): void {
    this.http.get<Gift[]>(this.apiUrl).pipe(
      map(data => this.fixImagePaths(data))
    ).subscribe({
      next: (data) => this.giftsSubject.next(data),
      error: (err) => console.error('Error fetching gifts', err)
    });
  }

getFilteredGifts(name?: string, donorName?: string, minPurchasers?: number): Observable<Gift[]> {
  let params = new HttpParams();
  if (name) params = params.set('name', name);
  if (donorName) params = params.set('donorName', donorName);
  if (minPurchasers !== undefined) params = params.set('minPurchasers', minPurchasers.toString());
  
  return this.http.get<Gift[]>(this.apiUrl, { params }).pipe(
    map(data => this.fixImagePaths(data))
  );
}

// getFilteredGifts(name?: string, donorName?: string): Observable<Gift[]> {
//   let params = new HttpParams();
//   if (name) params = params.set('name', name);
//   if (donorName) params = params.set('donorName', donorName);
//   return this.http.get<Gift[]>(this.apiUrl, { params }).pipe(
//     map(data => this.fixImagePaths(data))
//   );
// }


  addGift(gift: Gift): Observable<Gift> {
    return this.http.post<Gift>(this.apiUrl, gift).pipe(tap(() => this.refreshGifts()));
  }

  updateGift(gift: Gift): Observable<Gift> {
    return this.http.put<Gift>(`${this.apiUrl}/${gift.id}`, gift).pipe(tap(() => this.refreshGifts()));
  }

  deleteGift(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`).pipe(tap(() => this.refreshGifts()));
  }

  drawWinner(giftId: number): Observable<any> {
  return this.http.post<any>(`${this.apiUrl}/draw/${giftId}`, {});
}

  updateGiftsList(gifts: Gift[]): void {
  this.giftsSubject.next(gifts);
}
}