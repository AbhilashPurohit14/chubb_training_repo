import { Component } from '@angular/core';

@Component({
  selector: 'app-product-list',
  imports: [],
  templateUrl: './product-list.html',
  styleUrl: './product-list.css'
})
export class ProductList {

  showProducts = true;

  products = [ // VSCODE -- VS 2026 API -- MS SQL Database
    { id: 101, product: 'Laptop', price: 55000, stock: 10 },
    { id: 102, product: 'Smartphone', price: 25000, stock: 3 },
    { id: 103, product: 'Keyboard', price: 1500, stock: 0 },
    { id: 104, product: 'Monitor', price: 12000, stock: 15 },
    { id: 105, product: 'Mouse', price: 800, stock: 2 }
  ];

  selectedProduct = 'Electronics';

  toggleProducts() {
    this.showProducts = !this.showProducts;
  }

  changeProduct(product: string) {
    this.selectedProduct = product;
  }

  deleteProduct(id: number) { // call delete api -- database -- delete product by id
    this.products = this.products.filter(p => p.id !== id);
  }

  clearProducts() {
    this.products = [];
  }

}