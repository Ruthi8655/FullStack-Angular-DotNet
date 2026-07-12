import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DonorService, Donor } from '../../services/donorService';
import { Observable } from 'rxjs';

@Component({
selector: 'app-donor-list',
standalone: true,
imports: [CommonModule],
templateUrl: './donor-list.html',
styleUrls: ['./donor-list.scss']
})
export class DonorListComponent implements OnInit {
donors$: Observable<Donor[]>;

constructor(private donorService: DonorService) {
this.donors$ = this.donorService.donors$;
}

ngOnInit(): void {
this.donorService.refreshDonors();
}
}