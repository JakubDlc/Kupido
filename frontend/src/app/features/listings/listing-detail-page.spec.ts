import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ApiError, provideKupidoApi } from '../../core/api';
import { AuthService } from '../auth/auth.service';
import { ListingDetail } from './listing.models';
import { ListingDetailPage } from './listing-detail-page';
import { ListingService } from './listing.service';

const detail: ListingDetail = {
  id: '11111111-1111-1111-1111-111111111111',
  title: 'Fahrrad',
  description: 'Gebrauchtes Stadtrad, kaum gefahren.',
  price: 149.9,
  category: 'Sport',
  location: 'Wien',
  condition: 'Gebraucht',
  imageUrls: ['https://example.invalid/fahrrad-1.jpg', 'https://example.invalid/fahrrad-2.jpg'],
  createdAt: '2026-12-09T10:00:00+00:00',
  sellerId: '22222222-2222-2222-2222-222222222222',
  sellerName: 'Anna Muster',
  isSold: false,
};

describe('ListingDetailPage', () => {
  function createComponent(getById: (id: string) => unknown): ComponentFixture<ListingDetailPage> {
    TestBed.configureTestingModule({
      imports: [ListingDetailPage],
      providers: [
        provideRouter([]),
        provideKupidoApi(),
        provideHttpClientTesting(),
        { provide: AuthService, useValue: { token: () => null, signedIn: () => false } },
        { provide: ListingService, useValue: { getById } },
        {
          provide: ActivatedRoute,
          useValue: { snapshot: { paramMap: convertToParamMap({ id: detail.id }) } },
        },
      ],
    });
    return TestBed.createComponent(ListingDetailPage);
  }

  it('REQ-INS-04: renders images, listing data and seller name', () => {
    const fixture = createComponent(() => of(detail));

    fixture.detectChanges();

    const element: HTMLElement = fixture.nativeElement;
    expect(element.textContent).toContain('Fahrrad');
    expect(element.textContent).toContain('Gebrauchtes Stadtrad, kaum gefahren.');
    expect(element.textContent).toContain('149,9');
    expect(element.textContent).toContain('Wien');
    expect(element.textContent).toContain('Gebraucht');
    expect(element.textContent).toContain('Anna Muster');
    expect(element.querySelectorAll('img').length).toBe(2);
    expect(element.querySelector('.listing-detail .gallery')).not.toBeNull();
    expect(element.querySelector('.listing-detail .detail-info h1')?.textContent).toContain('Fahrrad');
  });

  it('REQ-INS-04: shows a message when the listing does not exist', () => {
    const fixture = createComponent(() => throwError(() => new ApiError(404, {})));

    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('gibt es nicht');
  });

  it('REQ-FAV-01: shows the favorite button for the listing', () => {
    const fixture = createComponent(() => of(detail));

    fixture.detectChanges();

    const button: HTMLButtonElement | null = fixture.nativeElement.querySelector('app-favorite-button button');
    expect(button?.textContent).toContain('Merken');
  });

  it('REQ-FAV-01: shows no favorite button when the listing does not exist', () => {
    const fixture = createComponent(() => throwError(() => new ApiError(404, {})));

    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('app-favorite-button')).toBeNull();
  });

  it('REQ-MSG-01: shows the contact section on the detail page (guests get a login hint)', () => {
    const fixture = createComponent(() => of(detail));

    fixture.detectChanges();

    const contact: HTMLElement | null = fixture.nativeElement.querySelector('app-contact-seller-form');
    expect(contact).not.toBeNull();
    // Gast (AuthService-Mock ohne Token): Hinweis mit Login-Link statt Formular.
    expect(contact!.textContent).toContain('Melde dich an');
    expect(contact!.querySelector('a[href^="/login"]')).not.toBeNull();
  });

  it('REQ-MSG-01: shows no contact form when the listing does not exist', () => {
    const fixture = createComponent(() => throwError(() => new ApiError(404, {})));

    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('app-contact-seller-form')).toBeNull();
  });
});
