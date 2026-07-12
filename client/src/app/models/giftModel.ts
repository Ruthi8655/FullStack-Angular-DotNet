import { User } from './userModel';

export interface Gift {
  id: number;
  name: string;
  description: string;
  price: number;
  caregory: string; 
  donorId: number;
  donorName?: string; 
  winnerId?: number;
  winner?: User;
  imageURL: string;
  purchasersCount: number;
}