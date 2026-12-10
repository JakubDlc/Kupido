import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { ApiError } from '../../core/api';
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
});
