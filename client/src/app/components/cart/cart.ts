import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { CardService } from '../../services/cardService';
import { AuthService } from '../../services/authService';
import { GiftService } from '../../services/giftService';
import { Subscription } from 'rxjs';

@Component({
selector: 'app-cart',
standalone: true,
imports: [CommonModule, RouterModule],
templateUrl: './cart.html',
styleUrls: ['./cart.scss']
})
export class CartComponent implements OnInit, OnDestroy {
cartItems: any[] = [];
userId: number | null = null;
loading: boolean = true;
private cartSub: Subscription | null = null;

constructor(private cardService: CardService, private authService: AuthService, private giftService: GiftService) {}

ngOnInit(): void {
this.cartSub = this.cardService.cartItems$.subscribe(items => {
this.cartItems = items;
this.loading = false;
});

}
//מחיקת מתנה
removeItem(cardId: number): void {
if (confirm('למחוק את הכרטיס הזה מהסל?')) {
this.cardService.deleteCard(cardId).subscribe({
next: () => {
if (this.userId) {
this.cardService.refreshCart(this.userId);
}
},
error: (err) => console.error('שגיאה במחיקה:', err)
});
}
}
//קבלת מחיר סופי
getTotalPrice(): number {
return this.cartItems.reduce((sum, item) => sum + (item.price || 0), 0);
}

trackByCardId(index: number, item: any): number {
return item.id;
}
//אישור רכישה
confirmAll(): void {
  const userId = this.authService.getCurrentUserId(); 
  if (userId) {
    this.cardService.confirmPurchase(userId).subscribe({
      next: () => {
        alert('הרכישה בוצעה בהצלחה! תודה שתרמת.');
        this.giftService.refreshGifts();
      },
      error: (err) => alert('שגיאה באישור הרכישה')
    });
  }
}

ngOnDestroy(): void {
if (this.cartSub) {
this.cartSub.unsubscribe();
}
}
}