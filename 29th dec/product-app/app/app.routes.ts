import { Routes } from '@angular/router';
import { Products } from './products/products';
import { ProductDetails } from './product-details/product-details';

export const routes: Routes = [
  { path: '', component: Products },
  { path: 'product/:id', component: ProductDetails }
];
