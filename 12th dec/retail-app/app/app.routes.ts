import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Products } from './products/products';
import { ProductCard } from './product-card/product-card';
import { About } from './about/about';
import { Contact } from './contact/contact';
import { ProductDetails } from './product-details/product-details';
export const routes: Routes = [
    { path: '', component: Home },
    {path: 'products', component: Products},
    {path: 'about', component: About},
    {path: 'contact', component: Contact},
    {path: 'product-details', component: ProductDetails}
];
