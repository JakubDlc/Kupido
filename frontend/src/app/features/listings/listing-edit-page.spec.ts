import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, Router, convertToParamMap, provideRouter } from '@angular/router';
import { NEVER, of, throwError } from 'rxjs';
import { ApiError } from '../../core/api';
import { NotificationService } from '../../core/notifications';
import { AuthService } from '../auth/auth.service';
import { fakeJwt } from '../messages/testing';
import { Listing, ListingDetail } from './listing.models';
import { ListingEditPage } from './listing-edit-page';
import { ListingService } from './listing.service';

const ownerId = '22222222-2222-2222-2222-222222222222';
const otherId = '33333333-3333-3333-3333-333333333333';

const existing: ListingDetail = {
  id: '11111111-1111-1111-1111-111111111111',
  title: 'Fahrrad',
  description: 'Gebrauchtes Stadtrad, kaum gefahren.',
  price: 149.9,
  category: 'Sport',
  location: 'Wien',
  condition: 'Gebraucht',
  imageUrls: ['https://example.invalid/fahrrad-1.jpg'],
  createdAt: '2026-12-10T10:00:00+00:00',
  sellerId: ownerId,
  sellerName: 'Anna Muster',
  isSold: false,
  favoriteCount: 0,
};

const saved: Listing = {
  id: existing.id,
  title: 'Rennrad',
  description: 'Gebrauchtes Stadtrad, kaum gefahren.',
  price: 199,
  category: 'Sport',
  location: 'Wien',
  condition: 'Gebraucht',
  imageUrls: ['https://example.invalid/fahrrad-1.jpg'],
  createdAt: existing.createdAt,
  sellerId: ownerId,
  isSold: false,
};

describe('ListingEditPage', () => {
  let fixture: ComponentFixture<ListingEditPage>;
  let getById: ReturnType<typeof vi.fn>;
  let update: ReturnType<typeof vi.fn>;
  let navigate: ReturnType<typeof vi.fn>;
  let component: any;

  function setup(options: {
    load?: () => unknown;
    save?: () => unknown;
    token?: string | null;
  } = {}): void {
    getById = vi.fn(options.load ?? (() => of(existing)));
    update = vi.fn(options.save ?? (() => of(saved)));
    TestBed.configureTestingModule({
      imports: [ListingEditPage],
      providers: [
        provideRouter([]),
        { provide: ListingService, useValue: { getById, update } },
        {
          provide: AuthService,
          useValue: {
            token: () => (options.token === undefined ? fakeJwt(ownerId) : options.token),
            signedIn: () => Boolean(options.token === undefined ? fakeJwt(ownerId) : options.token),
          },
        },
        {
          provide: ActivatedRoute,
          useValue: { snapshot: { paramMap: convertToParamMap({ id: existing.id }) } },
        },
      ],
    });
    fixture = TestBed.createComponent(ListingEditPage);
    component = fixture.componentInstance;
    navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    fixture.detectChanges();
  }

  it('REQ-INS-02: loads the listing and shows the filled form for its owner', () => {
    setup();

    expect(getById).toHaveBeenCalledWith(existing.id);
    expect(component.form.controls.title.value).toBe('Fahrrad');
    expect(component.form.controls.price.value).toBe(149.9);
    expect(component.imageUrls.length).toBe(1);
    expect(fixture.nativeElement.querySelector('#edit-title')?.value).toBe('Fahrrad');
  });

  it('REQ-INS-02: saves changes via PUT and opens the updated listing', () => {
    setup();
    component.form.patchValue({ title: 'Rennrad', price: 199 });

    component.submit();
    fixture.detectChanges();

    expect(update).toHaveBeenCalledWith(existing.id, {
      title: 'Rennrad',
      description: existing.description,
      price: 199,
      category: existing.category,
      location: existing.location,
      condition: existing.condition,
      imageUrls: existing.imageUrls,
    });
    expect(navigate).toHaveBeenCalledWith(['/listings', existing.id]);
    expect(TestBed.inject(NotificationService).notices().map((notice: { message: string }) => notice.message))
      .toContain('Inserat gespeichert.');
  });

  it('REQ-INS-02: does not edit a foreign listing and shows a message', () => {
    setup({ token: fakeJwt(otherId) });

    expect(fixture.nativeElement.textContent).toContain('Du darfst nur deine eigenen Inserate bearbeiten.');
    expect(fixture.nativeElement.querySelector('form')).toBeNull();
    expect(update).not.toHaveBeenCalled();
  });

  it('REQ-INS-02: blocks an invalid form and shows the field message', () => {
    setup();
    component.form.patchValue({ title: '' });

    component.submit();
    fixture.detectChanges();

    expect(update).not.toHaveBeenCalled();
    expect(navigate).not.toHaveBeenCalled();
    expect(fixture.nativeElement.textContent).toContain('Pflichtfeld.');
  });

  it('REQ-INS-02: marks the field reported by a 400 response', () => {
    setup({ save: () => throwError(() => new ApiError(400, { title: ['Bitte überprüfe dieses Feld.'] })) });
    component.form.patchValue({ title: 'Rennrad' });

    component.submit();
    fixture.detectChanges();

    expect(update).toHaveBeenCalledTimes(1);
    expect(navigate).not.toHaveBeenCalled();
    expect(component.form.controls.title.touched).toBe(true);
    expect(fixture.nativeElement.textContent).toContain('Bitte überprüfe dieses Feld.');
  });

  it('REQ-INS-02: shows a clear message for 401, 403 and 404 responses', () => {
    for (const [status, expected] of [
      [401, 'Du musst angemeldet sein'],
      [403, 'Du darfst nur deine eigenen Inserate bearbeiten.'],
      [404, 'Dieses Inserat gibt es nicht (mehr).'],
    ] as const) {
      TestBed.resetTestingModule();
      setup({ save: () => throwError(() => new ApiError(status, {})) });
      component.form.patchValue({ title: 'Rennrad' });

      component.submit();
      fixture.detectChanges();

      expect(navigate).not.toHaveBeenCalled();
      expect(fixture.nativeElement.textContent).toContain(expected);
    }
  });

  it('REQ-INS-02: shows a message when the listing does not exist', () => {
    setup({ load: () => throwError(() => new ApiError(404, {})) });

    expect(fixture.nativeElement.textContent).toContain('Dieses Inserat gibt es nicht (mehr).');
    expect(fixture.nativeElement.querySelector('form')).toBeNull();
  });

  it('REQ-INS-02: allows at most five image URLs', () => {
    setup();

    for (let index = 0; index < 6; index += 1) {
      component.addImage();
    }

    expect(component.imageUrls.length).toBe(5);
  });

  it('REQ-INS-02: keeps the request open while saving', () => {
    setup({ save: () => NEVER });
    component.form.patchValue({ title: 'Rennrad' });

    component.submit();
    component.submit();
    fixture.detectChanges();

    expect(update).toHaveBeenCalledTimes(1);
    const button: HTMLButtonElement = fixture.nativeElement.querySelector('button[type="submit"]');
    expect(button.disabled).toBe(false);
    expect(button.getAttribute('aria-busy')).toBe('true');
  });
});
