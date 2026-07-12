import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, ReplaySubject, tap } from 'rxjs';

export interface Donor {
  id?: number;
  firstName: string;
  lastName: string;
  email: string;
  phone?: string;
  logoURL?: string; 
}

@Injectable({
  providedIn: 'root'
})
export class DonorService {
  private apiUrl = 'https://localhost:7224/api/Donor';
  
  private donorsSubject = new ReplaySubject<Donor[]>(1);
  public donors$ = this.donorsSubject.asObservable();

  constructor(private http: HttpClient) {
    this.refreshDonors(); 
  }

  refreshDonors(): void {
    this.http.get<Donor[]>(this.apiUrl).subscribe({
      next: (donors) => this.donorsSubject.next(donors),
      error: (err) => console.error('Error refreshing donors', err)
    });
  }

  getDonors(): Observable<Donor[]> {
    return this.http.get<Donor[]>(this.apiUrl);
  }

  addDonor(donor: Donor): Observable<any> {
    return this.http.post(this.apiUrl, donor).pipe(tap(() => this.refreshDonors()));
  }

  updateDonor(donor: Donor): Observable<any> {
    return this.http.put(`${this.apiUrl}/${donor.id}`, donor).pipe(tap(() => this.refreshDonors()));
  }

  deleteDonor(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`).pipe(tap(() => this.refreshDonors()));
  }
}