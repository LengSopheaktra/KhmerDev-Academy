import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Category, OrderRecord, PosService, Product } from './services/pos.service';

export interface CartItem {
  product: Product;
  qty: number;
}

@Component({
  selector: 'app-root',
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  private posApi = inject(PosService);

  categories = signal<Category[]>([]);
  products = signal<Product[]>([]);
  orders = signal<OrderRecord[]>([]);
  cart = signal<CartItem[]>([]);

  selectedCateId = signal<string>('');
  searchText = signal<string>('');
  statusMsg = signal<string>('');
  apiError = signal<string>('');
  showAddProduct = signal<boolean>(false);

  newCateName = '';
  newCateRemark = '';

  newProduct: Omit<Product, 'id'> = {
    cateId: '',
    proname: '',
    price: 3.5,
    discount: 0,
    stock: 25,
    photo: 'https://images.unsplash.com/photo-1509042239860-f550ce710b93?w=600&h=600&fit=crop&q=80'
  };

  filteredProducts = computed(() => {
    const cid = this.selectedCateId();
    const q = this.searchText().trim().toLowerCase();
    return this.products().filter((p) => {
      const matchCate = !cid || p.cateId === cid;
      const matchQuery = !q || p.proname.toLowerCase().includes(q);
      return matchCate && matchQuery;
    });
  });

  cartTotalUsd = computed(() =>
    this.cart().reduce((sum, item) => {
      const unitNet = item.product.price * (1 - (item.product.discount || 0) / 100);
      return sum + unitNet * item.qty;
    }, 0)
  );

  cartTotalKhr = computed(() => Math.round((this.cartTotalUsd() * 4050) / 100) * 100);

  ngOnInit(): void {
    this.refreshAll();
  }

  refreshAll(): void {
    this.apiError.set('');
    this.posApi.getCategories().subscribe({
      next: (res) => {
        const list = res?.data ?? [];
        this.categories.set(list);
        if (!this.newProduct.cateId && list.length > 0) {
          this.newProduct.cateId = list[0].id || '';
        }
      },
      error: () => this.apiError.set('មិនអាចភ្ជាប់ C# Backend API (http://localhost:5155) — សូមពិនិត្យ dotnet run!')
    });

    this.posApi.getProducts().subscribe({
      next: (res) => this.products.set(res?.data ?? []),
      error: () => this.apiError.set('មិនអាចទាញ Product ពី C# Backend API បានទេ!')
    });

    this.posApi.getRecentOrders().subscribe({
      next: (res) => this.orders.set(res?.data ?? []),
      error: () => {}
    });
  }

  finalUnitPrice(p: Product): number {
    return p.price * (1 - (p.discount || 0) / 100);
  }

  addToCart(p: Product): void {
    if (!p.id || p.stock <= 0) return;
    this.cart.update((cur) => {
      const hit = cur.find((c) => c.product.id === p.id);
      if (hit) {
        return cur.map((c) => (c.product.id === p.id ? { ...c, qty: c.qty + 1 } : c));
      }
      return [...cur, { product: p, qty: 1 }];
    });
  }

  changeQty(proId: string | undefined, delta: number): void {
    if (!proId) return;
    this.cart.update((cur) =>
      cur
        .map((c) => (c.product.id === proId ? { ...c, qty: c.qty + delta } : c))
        .filter((c) => c.qty > 0)
    );
  }

  checkout(): void {
    const items = this.cart()
      .filter((c) => c.product.id)
      .map((c) => ({ productId: c.product.id!, qty: c.qty }));
    if (items.length === 0) return;

    this.posApi.checkout(items).subscribe({
      next: (res) => {
        this.statusMsg.set(`បង្កើតវិក្កយបត្រ ${res.data.orderNo} ($${res.data.totalUsd.toFixed(2)}) រក្សាទុកក្នុង MongoDB ជោគជ័យ!`);
        this.cart.set([]);
        this.refreshAll();
      },
      error: () => this.apiError.set('Checkout បរាជ័យ! សូមពិនិត្យ Backend C#។')
    });
  }

  saveCategory(): void {
    if (!this.newCateName.trim()) return;
    this.posApi.createCategory({
      catename: this.newCateName.trim(),
      cateremark: this.newCateRemark.trim(),
      catecode: 'Pheaktra',
      userid: 1
    }).subscribe({
      next: () => {
        this.newCateName = '';
        this.newCateRemark = '';
        this.statusMsg.set('បានបន្ថែម Category ថ្មីចូល MongoDB!');
        this.refreshAll();
      }
    });
  }

  saveProduct(): void {
    if (!this.newProduct.proname.trim() || this.newProduct.price <= 0) return;
    this.posApi.createProduct({ ...this.newProduct }).subscribe({
      next: () => {
        this.newProduct.proname = '';
        this.showAddProduct.set(false);
        this.statusMsg.set('បានបន្ថែមផលិតផលថ្មីចូល MongoDB!');
        this.refreshAll();
      }
    });
  }

  removeProduct(id: string | undefined): void {
    if (!id) return;
    this.posApi.deleteProduct(id).subscribe({
      next: () => {
        this.statusMsg.set('បានលុបផលិតផលចេញពី MongoDB!');
        this.refreshAll();
      }
    });
  }
}
