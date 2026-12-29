import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Product } from '../prod';
import { ProductService } from '../product';

@Component({
  selector: 'app-products',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './products.html'
})
export class Products implements OnInit {
  private productService = inject(ProductService);
  private fb = inject(FormBuilder);

  products = signal<Product[]>([]);
  editingProductId = signal<number | null>(null);
  errorMessage = signal<string>('');

  productForm: FormGroup = this.fb.group({
    title: ['', Validators.required],
    description: [''],
    category: ['', Validators.required],
    price: [0, [Validators.required, Validators.min(0.01)]],
    stock: [0, [Validators.required, Validators.min(0)]],
    thumbnail: ['', Validators.required]
  });

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.productService.getProducts().subscribe({
      next: (data) => {
        this.products.set(data);
        this.errorMessage.set('');
      },
      error: () => this.errorMessage.set('Failed to load products from the API.')
    });
  }

  onSubmit(): void {
    if (this.productForm.invalid) return;

    const formValue = this.productForm.value;
    const currentEditId = this.editingProductId();

    if (currentEditId !== null) {
      const updatedProduct: Product = { id: currentEditId, ...formValue };
      this.productService.updateProduct(currentEditId, updatedProduct).subscribe({
        next: () => {
          this.resetForm();
          this.loadProducts();
        },
        error: () => this.errorMessage.set('Failed to update product.')
      });
    } else {
      this.productService.createProduct(formValue).subscribe({
        next: () => {
          this.resetForm();
          this.loadProducts();
        },
        error: () => this.errorMessage.set('Failed to create product.')
      });
    }
  }

  editProduct(product: Product): void {
    this.editingProductId.set(product.id!);
    this.productForm.patchValue(product);
  }

  deleteProduct(id: number): void {
    this.productService.deleteProduct(id).subscribe({
      next: () => this.loadProducts(),
      error: () => this.errorMessage.set('Failed to delete product.')
    });
  }

  resetForm(): void {
    this.editingProductId.set(null);
    this.productForm.reset({ price: 0, stock: 0 });
  }
}