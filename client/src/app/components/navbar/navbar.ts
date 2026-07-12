import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { CardService } from '../../services/cardService';
import { AuthService } from '../../services/authService';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './navbar.html',
  styleUrls: ['./navbar.scss']
})
export class NavbarComponent implements OnInit {
  cartItemsCount: number = 0;
  isLoggedIn: boolean = false;
  userName: string = '';
  isAdmin: boolean = false;

  constructor(
    private cardService: CardService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.cardService.cartCount$.subscribe(count => {
      this.cartItemsCount = count;
    });

    this.authService.currentUser$.subscribe(user => {
      this.isLoggedIn = !!user;
      if (user) {
        this.userName = user.name || user.firstName || 'אורח';
        this.isAdmin = this.authService.isAdmin();
        
        const userId = user.id || user.userId;
        if(userId) this.cardService.refreshCart(userId);
      } else {
        this.userName = '';
        this.isAdmin = false;
      }
    });
  }

  logout() {
    if (confirm('בטוח שברצונך להתנתק?')) {
      this.authService.logout();
      this.router.navigate(['/login']);
    }
  }
}