import { Component, inject, OnInit } from '@angular/core';
import { Product } from '../product';
import { ProductCard } from '../product-card/product-card';
import { ActivatedRoute } from '@angular/router';

@Component({
  imports: [ProductCard],
  selector: 'app-products',
  styleUrl: './products.css',
  templateUrl: './products.html',
})
export class Products implements OnInit {
  productService = inject(Product);
  products: any[] = [];
  route = inject(ActivatedRoute)

  async ngOnInit() {
    console.log('Products component initialized');

      const search = this.route.snapshot.queryParamMap.get('search') || '';

      console.log('Search term:', search);

      if (search.trim()) {
          this.products = await this.productService.searchProducts(search);
      } else {
          this.products = await this.productService.getProducts();
      }

      console.log('Fetched products:', this.products);
  }
}
