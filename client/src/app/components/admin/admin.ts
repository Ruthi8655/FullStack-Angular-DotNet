import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms'; 
import { RouterModule, Router } from '@angular/router';
import { GiftService } from '../../services/giftService';
import { AuthService } from '../../services/authService';
import { Gift } from '../../models/giftModel';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './admin.html',
  styleUrls: ['./admin.scss']
})
export class AdminComponent implements OnInit, OnDestroy {
  gifts: Gift[] = [];
  isModalOpen: boolean = false;
  categories: string[] = ['לבית', 'לילדים', 'חופשות', 'אלקטרוניקה', 'כלי כסף', 'שונות', 'שופינג'];
  private sub: Subscription = new Subscription();

  newGift: Gift = this.getEmptyGift();

  constructor(
    private giftService: GiftService,
    private authService: AuthService,
    private router: Router
  ) {}
//פונ שמחזירה את הID 
  trackByGiftId(index: number, gift: any): number {
    return gift.id;
  }

  ngOnInit() {
    this.giftService.refreshGifts();
    this.sub = this.giftService.gifts$.subscribe(data => {
      this.gifts = data;
    });
  }
//מחזיר מתנה חדשה מתי שנרצה להסיף מתנהו
  getEmptyGift(): Gift {
    return {
      id: 0,
      name: '',
      description: '',
      price: 0,
      caregory: '', 
      donorId: 0,
      imageURL: '',
      purchasersCount: 0
    };
  }
//הוספת מתנה חדשה שולח לפונקציה למעלה שמביאה מתנה ריקה
  openAddModal() {
    this.newGift = this.getEmptyGift();
    this.isModalOpen = true;
  }
//עריכת מתנה
  openEditModal(gift: Gift) {
    this.newGift = { ...gift }; 
    this.isModalOpen = true;
  }

  closeModal() {
    this.isModalOpen = false;
  }
//להוסיף או לערוך מתנה
  saveGift() {
    if (this.newGift.id === 0) {
      // הוספה
      this.giftService.addGift(this.newGift).subscribe({
        next: () => {
          alert('המתנה נוספה בהצלחה!');
          this.closeModal();
          this.giftService.refreshGifts();
        },
        error: (err) => console.error('שגיאה בהוספה:', err)
      });
    } else {
      // עריכה
      this.giftService.updateGift(this.newGift).subscribe({
        next: () => {
          alert('המתנה עודכנה בהצלחה!');
          this.closeModal();
          this.giftService.refreshGifts();
        },
        error: (err) => console.error('שגיאה בעדכון:', err)
      });
    }
  }
//מחיקת מתנה
  deleteGift(id: number | undefined) {
    if (id && confirm('האם למחוק מתנה זו?')) {
      this.giftService.deleteGift(id).subscribe(() => {
        this.giftService.refreshGifts();
      });
    }
  }
//הגרלה
  makeDraw(giftId: number) {
    if (confirm('האם לבצע הגרלה?')) {
      this.giftService.drawWinner(giftId).subscribe({
        next: (winner: any) => {
          const name = winner.name || winner.Name || 'זוכה';
          alert(`🎉 הזוכה הוא: ${name}`);
          this.giftService.refreshGifts();
        },
        error: (err) => alert('שגיאה בהגרלה: ' + (err.error?.message || 'שגיאה כללית'))
      });
    }
  }
//ביציאה מעביר אותו לעמוד  הכניסהשל
  onLogout() {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  ngOnDestroy() {
    this.sub.unsubscribe();
  }
}