import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DonorService, Donor } from '../../services/donorService';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-donor-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './donor-management.html',
  styleUrls: ['./donor-management.scss']
})
export class DonorManagementComponent implements OnInit {
  donors$: Observable<Donor[]>;
  
  newDonor: Donor = { 
    firstName: '', 
    lastName: '', 
    email: '', 
    phone: '', 
    logoURL: '' 
  };

  constructor(private donorService: DonorService) {
    this.donors$ = this.donorService.donors$;
  }

  ngOnInit(): void {
    this.donorService.refreshDonors();
  }
//עריכת תורם
  editDonor(donor: Donor) {
    this.newDonor = { ...donor };
    window.scrollTo(0, 0); 
  }
//שמירת תורם
  saveDonor() {
    if (!this.newDonor.firstName || !this.newDonor.email) {
      alert('נא למלא שדות חובה (שם ואימייל)');
      return;
    }

    if (this.newDonor.id) {
      this.donorService.updateDonor(this.newDonor).subscribe({
        next: () => {
          alert('התורם עודכן בהצלחה!');
          this.resetForm();
        },
        error: (err) => alert('שגיאה בעדכון: ' + err.message)
      });
    } else {
      this.donorService.addDonor(this.newDonor).subscribe({
        next: () => {
          alert('התורם נוסף בהצלחה!');
          this.resetForm();
        },
        error: (err) => alert('שגיאה בהוספה: ' + err.message)
      });
    }
  }
//מחיקת תורם
  deleteDonor(id: number | undefined) {
    if (id && confirm('האם את בטוחה שברצונך למחוק תורם זה? זה עלול למחוק גם את המתנות שלו!')) {
      this.donorService.deleteDonor(id).subscribe({
        next: () => alert('התורם נמחק'),
        error: (err) => alert('לא ניתן למחוק תורם עם מתנות פעילות')
      });
    }
  }
//לאפס את הטופס
  resetForm() {
    this.newDonor = { firstName: '', lastName: '', email: '', phone: '', logoURL: '' };
  }

  trackByDonorId(index: number, donor: Donor): number | undefined {
    return donor.id;
  }
}