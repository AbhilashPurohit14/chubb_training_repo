import { Service } from '@angular/core';

@Service()
export class Product {
    async getProducts() {
        const response = await fetch('https://dummyjson.com/products?limit=12&skip=10');
        const data = await response.json();

        console.log('API response:', data);

        return data.products;
    }
    async searchProducts(search: string) {
    const response = await fetch(
        `https://dummyjson.com/products/search?q=${encodeURIComponent(search)}`
    );
    const data = await response.json();
    return data.products;
}
}
