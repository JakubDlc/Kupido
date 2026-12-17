import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { ProfileService } from './profile.service';
import { MyListingsPage } from './my-listings-page';
import { NEVER } from 'rxjs';

describe('MyListingsPage', () => {
  let fixture: ComponentFixture<MyListingsPage>;

  beforeEach(() => {
    TestBed.configureTestingModule({ imports: [MyListingsPage], providers: [{ provide: ProfileService, useValue: { getMyListings: () => NEVER } }, provideRouter([])] });
    fixture = TestBed.createComponent(MyListingsPage);
  });

  it('REQ-USR-02: renders an empty state and CTA', () => {
    (fixture.componentInstance as any).loading = false;
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('Noch keine Inserate');
    expect(fixture.nativeElement.querySelector('a[href="/listings/create"]')).not.toBeNull();
  });

  it('REQ-USR-02: renders sold status from the API', () => {
    (fixture.componentInstance as any).loading = false;
    (fixture.componentInstance as any).listings = [{ id: '1', title: 'Rad', price: 10, imageUrls: [], isSold: true }];
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('Verkauft');
  });

  it('REQ-INS-02: links each own listing to the edit page', () => {
    (fixture.componentInstance as any).loading = false;
    (fixture.componentInstance as any).listings = [{ id: '1', title: 'Rad', price: 10, imageUrls: [], isSold: false }];
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('a[href="/listings/1/edit"]')).not.toBeNull();
  });
});
