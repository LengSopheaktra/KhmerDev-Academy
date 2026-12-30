import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Category {
  id?: string;
  catename: string;
  cateremark: string;
  catecode: string;
  userid: number;
}

export interface Product {
  id?: string;
  cateId: string;
  proname: string;
  price: number;
  discount: number;
  stock: number;
  photo: string;
}

export interface OrderRecord {
  id?: string;
  orderNo: string;
  totalUsd: number;
  createdAt: string;
  items: Array<{ proname: string; qty: number; lineTotal: number }>;
}

export interface ApiResponse<T> {
  success?: boolean;
  statusCode?: number;
  message?: string;
  data: T;
}

@Injectable({ providedIn: 'root' })
export class PosService {
  private http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5155/api';

  getCategories(): Observable<ApiResponse<Category[]>> {
    return this.http.get<ApiResponse<Category[]>>(`${this.baseUrl}/category`);
  }

  createCategory(body: Omit<Category, 'id'>): Observable<ApiResponse<Category>> {
    return this.http.post<ApiResponse<Category>>(`${this.baseUrl}/category`, body);
  }

  getProducts(cateId?: string): Observable<ApiResponse<Product[]>> {
    const q = cateId ? `?cateId=${encodeURIComponent(cateId)}` : '';
    return this.http.get<ApiResponse<Product[]>>(`${this.baseUrl}/product${q}`);
  }

  createProduct(body: Omit<Product, 'id'>): Observable<ApiResponse<Product>> {
    return this.http.post<ApiResponse<Product>>(`${this.baseUrl}/product`, body);
  }

  deleteProduct(id: string): Observable<ApiResponse<unknown>> {
    return this.http.delete<ApiResponse<unknown>>(`${this.baseUrl}/product/${id}`);
  }

  getRecentOrders(): Observable<ApiResponse<OrderRecord[]>> {
    return this.http.get<ApiResponse<OrderRecord[]>>(`${this.baseUrl}/order`);
  }

  checkout(items: Array<{ productId: string; qty: number }>): Observable<ApiResponse<OrderRecord>> {
    return this.http.post<ApiResponse<OrderRecord>>(`${this.baseUrl}/order/checkout`, { items });
  }
}
