import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { GiftService } from '../../services/giftService';
import { CardService } from '../../services/cardService';
import { AuthService } from '../../services/authService';
import { Gift } from '../../models/giftModel';
import { Observable } from 'rxjs';

@Component({
selector: 'app-gift-list',
standalone: true,
imports: [CommonModule, FormsModule],
templateUrl: './gift-list.html',
styleUrls: ['./gift-list.scss']
})
export class GiftListComponent implements OnInit {
gifts$: Observable<Gift[]>;

filterName: string = '';
filterDonor: string = '';
filterMinPurchasers: number | null = null;

constructor(
private giftService: GiftService,
private cardService: CardService,
private authService: AuthService,
private router: Router
) {
this.gifts$ = this.giftService.gifts$;
}

ngOnInit(): void {
this.giftService.refreshGifts();
}
//הוספה לסל
buyCard(giftId: number | undefined): void {
const userId = this.authService.getCurrentUserId();
if (!userId) {
alert('יש להתחבר למערכת כדי להוסיף מוצרים לסל');
this.router.navigate(['/login']);
return;
}
const cardData = { UserId: userId, GiftId: giftId, Status: 'Draft' };
this.cardService.purchaseCard(cardData).subscribe({
next: () => alert('המתנה נוספה לסל! 🎁'),
error: (err) => console.error(err)
});
}
//סינון לפי שם תורם ומתנה
onFilterChange(): void {
  this.giftService.getFilteredGifts(
    this.filterName, 
    this.filterDonor, 
    this.filterMinPurchasers ?? undefined
  ).subscribe({
    next: (filteredGifts) => {
      this.giftService.updateGiftsList(filteredGifts);
    },
    error: (err) => console.error('שגיאה בסינון:', err)
  });
}

trackByGiftId(index: number, gift: Gift): number {
return gift.id;
}
}