import { AsyncPipe } from '@angular/common';
import { Component, OnDestroy, inject } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import {
  MAT_DIALOG_DATA,
  MatDialogModule,
  MatDialogRef
} from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { BehaviorSubject, Observable, Subject, map, takeUntil } from 'rxjs';

import { NormalizedApiError } from '../../core/models/problem-details.model';
import { Product } from '../../core/models/product.model';
import { ProductService } from '../../core/services/product.service';

@Component({
  selector: 'app-product-form-dialog',
  standalone: true,
  imports: [
    AsyncPipe,
    MatButtonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    ReactiveFormsModule
  ],
  templateUrl: './product-form-dialog.component.html',
  styleUrl: './product-form-dialog.component.css'
})
export class ProductFormDialogComponent implements OnDestroy {
  private readonly product = inject<Product | null>(MAT_DIALOG_DATA);
  private readonly productService = inject(ProductService);
  private readonly dialogRef = inject<MatDialogRef<ProductFormDialogComponent, boolean>>(
    MatDialogRef
  );
  private readonly destroySubject = new Subject<void>();
  private readonly isSubmittingSubject = new BehaviorSubject(false);
  private readonly serverBannerErrorSubject = new BehaviorSubject<string | null>(null);
  private readonly serverFieldErrorsSubject = new BehaviorSubject<Record<string, string[]>>({});

  readonly isEditing = this.product !== null;
  readonly isSubmitting$ = this.isSubmittingSubject.asObservable();
  readonly serverBannerError$ = this.serverBannerErrorSubject.asObservable();
  readonly serverFieldErrors$ = this.serverFieldErrorsSubject.asObservable();

  readonly productForm = new FormGroup({
    id: new FormControl(this.product?.id ?? 0, { nonNullable: true }),
    name: new FormControl(this.product?.name ?? '', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(2)]
    }),
    price: new FormControl(this.product?.price ?? 0, {
      nonNullable: true,
      validators: [Validators.required, Validators.min(0.01)]
    }),
    stock: new FormControl(this.product?.stock ?? 0, {
      nonNullable: true,
      validators: [Validators.required, Validators.min(0)]
    })
  });

  onSubmit(): void {
    this.productForm.markAllAsTouched();
    if (this.productForm.invalid || this.isSubmittingSubject.value) return;

    this.serverBannerErrorSubject.next(null);
    this.serverFieldErrorsSubject.next({});
    this.isSubmittingSubject.next(true);

    const current = this.productForm.getRawValue();
    const request$: Observable<void> = this.isEditing
      ? this.productService.update(current)
      : this.productService
          .create({
            name: current.name,
            price: current.price,
            stock: current.stock
          })
          .pipe(map((): void => undefined));

    request$.pipe(takeUntil(this.destroySubject)).subscribe({
      next: () => this.dialogRef.close(true),
      error: (err: NormalizedApiError) => {
        this.isSubmittingSubject.next(false);
        this.serverBannerErrorSubject.next(err.message);
        this.serverFieldErrorsSubject.next(err.fieldErrors);
      }
    });
  }

  ngOnDestroy(): void {
    this.destroySubject.next();
    this.destroySubject.complete();
  }
}
