export interface Product {
  id: number;
  name: string;
  price: number;
  stock: number;
}

export type CreateProductRequest = Omit<Product, 'id'>;
export type UpdateProductRequest = Product;