import { Routes } from '@angular/router';
import { GiftListComponent } from './components/gift-list/gift-list';
import { LoginComponent } from './components/login/login';
import { RegisterComponent } from './components/register/register';
import { AdminComponent } from './components/admin/admin';
import { adminGuard } from './guards/admin.guard';
import { CartComponent } from './components/cart/cart';
import { DonorListComponent } from './components/donor-list/donor-list';
import { DonorManagementComponent } from './components/donor-management/donor-management'; // וודאי שהייבוא הזה קיים

export const routes: Routes = [
  { path: '', component: GiftListComponent }, 
  { path: 'gifts', component: GiftListComponent },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'cart', component: CartComponent },
  { path: 'donors', component: DonorListComponent },
  
  { path: 'management/donors', component: DonorManagementComponent, canActivate: [adminGuard] },
  
  { path: 'admin', component: AdminComponent, canActivate: [adminGuard] },
  { path: '**', redirectTo: '' }
];