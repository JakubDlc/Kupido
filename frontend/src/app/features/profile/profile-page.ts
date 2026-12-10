import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { UiAlert, UiButton, UiControl, UiField, UiSpinner } from '../../shared/ui';
import { ProfileService } from './profile.service';

@Component({
  selector: 'app-profile-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, UiAlert, UiButton, UiControl, UiField, UiSpinner],
  templateUrl: './profile-page.html',
  styleUrl: './profile-page.css',
})
export class ProfilePage implements OnInit {
  private readonly service = inject(ProfileService);
  private readonly changeDetector = inject(ChangeDetectorRef);
  private readonly formBuilder = inject(FormBuilder);
  protected readonly form = this.formBuilder.nonNullable.group({
    name: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
    location: ['', [Validators.maxLength(100)]],
    phone: ['', [Validators.maxLength(30), Validators.pattern(/^[0-9+ /-]*$/)]],
  });
  protected email = '';
  protected loading = true;
  protected saving = false;
  protected feedback = '';
  protected error = '';

  ngOnInit(): void {
    this.service.getProfile().subscribe({
      next: profile => { this.email = profile.email; this.form.patchValue({ name: profile.name, location: profile.location ?? '', phone: profile.phone ?? '' }); this.loading = false; this.changeDetector.detectChanges(); },
      error: () => { this.error = 'Das Profil konnte nicht geladen werden.'; this.loading = false; this.changeDetector.detectChanges(); },
    });
  }

  protected initials(): string {
    const name = this.form.controls.name.value.trim();
    return (name.split(/\s+/).filter(Boolean).slice(0, 2).map(part => Array.from(part)[0]).join('') || Array.from(this.email)[0] || 'K').toUpperCase();
  }

  protected save(): void {
    if (this.saving) return;
    this.form.markAllAsTouched();
    if (this.form.invalid) return;
    this.saving = true; this.feedback = ''; this.error = '';
    this.service.updateProfile(this.form.getRawValue()).subscribe({
      next: profile => { this.email = profile.email; this.form.patchValue({ name: profile.name, location: profile.location ?? '', phone: profile.phone ?? '' }); this.feedback = 'Profil gespeichert.'; this.saving = false; this.changeDetector.detectChanges(); },
      error: () => { this.error = 'Das Profil konnte nicht gespeichert werden.'; this.saving = false; this.changeDetector.detectChanges(); },
    });
  }
}
