import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { ProfilePage } from './profile-page';
import { ProfileService } from './profile.service';
import { NEVER } from 'rxjs';

describe('ProfilePage', () => {
  let fixture: ComponentFixture<ProfilePage>;

  beforeEach(() => {
    TestBed.configureTestingModule({ imports: [ProfilePage], providers: [provideRouter([]), { provide: ProfileService, useValue: { getProfile: () => NEVER, updateProfile: () => NEVER } }] });
    fixture = TestBed.createComponent(ProfilePage);
    (fixture.componentInstance as any).loading = false;
    fixture.detectChanges();
  });

  it('REQ-USR-01: rejects a name shorter than two characters', () => {
    const form = (fixture.componentInstance as any).form;
    const name = form.controls.name;
    name.setValue('A');
    name.markAsTouched();
    expect(name.invalid).toBe(true);
  });

  it('REQ-USR-01: renders the profile form', () => {
    expect(fixture.nativeElement.querySelector('#name')).not.toBeNull();
    expect(fixture.nativeElement.querySelector('#phone')).not.toBeNull();
  });
});
