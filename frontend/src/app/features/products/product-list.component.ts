import { AsyncPipe, CurrencyPipe } from '@angular/common';
import { Component, OnDestroy, inject } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatMenuModule } from '@angular/material/menu';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatTableModule } from '@angular/material/table';
import { Router } from '@angular/router';
import {
  BehaviorSubject,
  EMPTY,
  Observable,
  Subject,
  catchError,
  combineLatest,
  debounceTime,
  distinctUntilChanged,
  shareReplay,
  startWith,
  switchMap,
  takeUntil
} from 'rxjs';

import { NormalizedApiError } from '../../core/models/problem-details.model';
import { PagedResult, ProductQueryParams } from '../../core/models/paged-result.model';
import { Product } from '../../core/models/product.model';
import { AuthService } from '../../core/services/auth.service';
import { ProductService } from '../../core/services/product.service';
import { ProductFormDialogComponent } from './product-form-dialog.component';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [
    AsyncPipe,
    CurrencyPipe,
    MatButtonModule,
    MatCardModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatMenuModule,
    MatPaginatorModule,
    MatTableModule,
    ReactiveFormsModule
  ],
  templateUrl: './product-list.component.html',
  styleUrl: './product-list.component.css'
})
export class ProductListComponent implements OnDestroy {
  private readonly productService = inject(ProductService);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly dialog = inject(MatDialog);
  private readonly refreshSubject = new Subject<void>();
  private readonly destroySubject = new Subject<void>();
  private readonly pageStateSubject = new BehaviorSubject({ pageNumber: 1, pageSize: 10 });
  private readonly serverBannerErrorSubject = new BehaviorSubject<string | null>(null);

  readonly searchControl = new FormControl('', { nonNullable: true });
  readonly pageState$ = this.pageStateSubject.asObservable();
  readonly displayedColumns = ['name', 'price', 'stock', 'actions'];
  readonly serverBannerError$ = this.serverBannerErrorSubject.asObservable();
  readonly profileName = this.authService.getUsername() ?? 'Account';

  readonly pagedData$: Observable<PagedResult<Product>> = combineLatest([
    this.searchControl.valueChanges.pipe(
      startWith(this.searchControl.value),
      debounceTime(300),
      distinctUntilChanged()
    ),
    this.pageStateSubject.pipe(
      distinctUntilChanged(
        (previous, current) =>
          previous.pageNumber === current.pageNumber && previous.pageSize === current.pageSize
      )
    ),
    this.refreshSubject.pipe(startWith(undefined))
  ]).pipe(
    switchMap(([searchTerm, { pageNumber, pageSize }]) => {
      const query: ProductQueryParams = { searchTerm, pageNumber, pageSize };
      return this.productService.getPaged(query).pipe(
        catchError((err: NormalizedApiError) => {
          this.serverBannerErrorSubject.next(err.message);
          return EMPTY;
        })
      );
    }),
    startWith({
      items: [],
      totalCount: 0,
      pageNumber: 1,
      pageSize: 10,
      totalPages: 0,
      hasPreviousPage: false,
      hasNextPage: false
    }),
    shareReplay({ bufferSize: 1, refCount: true })
  );

  onPageChange(event: PageEvent): void {
    this.pageStateSubject.next({
      pageNumber: event.pageIndex + 1,
      pageSize: event.pageSize
    });
  }

  openProductDialog(product?: Product): void {
    this.serverBannerErrorSubject.next(null);

    this.dialog
      .open(ProductFormDialogComponent, {
        width: '520px',
        maxWidth: 'calc(100vw - 32px)',
        data: product ?? null
      })
      .afterClosed()
      .pipe(takeUntil(this.destroySubject))
      .subscribe((saved) => {
        if (saved) this.refreshSubject.next();
      });
  }

  editProduct(product: Product): void {
    this.openProductDialog(product);
  }

  logout(): void {
    this.authService.logout();
    void this.router.navigateByUrl('/login');
  }

  deleteProduct(id: number): void {
    this.productService
      .delete(id)
      .pipe(takeUntil(this.destroySubject))
      .subscribe({
        next: () => this.refreshSubject.next(),
        error: (err: NormalizedApiError) => this.serverBannerErrorSubject.next(err.message)
      });
  }

  ngOnDestroy(): void {
    this.destroySubject.next();
    this.destroySubject.complete();
  }
}
