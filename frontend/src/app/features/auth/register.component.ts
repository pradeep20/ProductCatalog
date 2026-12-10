import { AsyncPipe } from '@angular/common';
import { Component, OnDestroy, inject } from '@angular/core';
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  ValidatorFn,
  Validators
} from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { Router, RouterLink } from '@angular/router';
import { BehaviorSubject, Subject, takeUntil } from 'rxjs';

import { NormalizedApiError } from '../../core/models/problem-details.model';
import { AuthService } from '../../core/services/auth.service';

const passwordsMatchValidator: ValidatorFn = (control): ValidationErrors | null => {
  const password = control.get('password')?.value;
  const confirmation = control.get('confirmPassword')?.value;

  return password === confirmation ? null : { passwordMismatch: true };
};

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [
    AsyncPipe,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    ReactiveFormsModule,
    RouterLink
  ],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css'
})
export class RegisterComponent implements OnDestroy {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly destroySubject = new Subject<void>();
  private readonly isSubmittingSubject = new BehaviorSubject(false);
  private readonly errorSubject = new BehaviorSubject<string | null>(null);

  readonly isSubmitting$ = this.isSubmittingSubject.asObservable();
  readonly error$ = this.errorSubject.asObservable();
  readonly registerForm = new FormGroup(
    {
      username: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.minLength(3), Validators.maxLength(64)]
      }),
      password: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.minLength(8), Validators.maxLength(128)]
      }),
      confirmPassword: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(128)]
      })
    },
    { validators: passwordsMatchValidator }
  );

  onSubmit(): void {
    this.registerForm.markAllAsTouched();
    if (this.registerForm.invalid || this.isSubmittingSubject.value) return;

    this.errorSubject.next(null);
    this.isSubmittingSubject.next(true);
    const { username, password } = this.registerForm.getRawValue();

    this.authService
      .register({ username, password })
      .pipe(takeUntil(this.destroySubject))
      .subscribe({
        next: () => void this.router.navigateByUrl('/products', { replaceUrl: true }),
        error: (error: NormalizedApiError) => {
          this.isSubmittingSubject.next(false);
          this.errorSubject.next(error.message);
        }
      });
  }

  ngOnDestroy(): void {
    this.destroySubject.next();
    this.destroySubject.complete();
  }
}
