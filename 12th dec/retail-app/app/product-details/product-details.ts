import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Product } from '../product';

@Component({
  selector: 'app-product-details',
  imports: [],
  templateUrl: './product-details.html',
  styleUrl: './product-details.css'
})
export class ProductDetails implements OnInit {

  route = inject(ActivatedRoute);
  productService = inject(Product);

  product: any;

  async ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id');

    const response = await fetch(`https://dummyjson.com/products/${id}`);
    const data = await response.json();

    this.product = data;
  }
}