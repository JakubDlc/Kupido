import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { NEVER, of, throwError } from 'rxjs';
import { ApiError } from '../../core/api';
import { NotificationService } from '../../core/notifications';
import { ListingCreatePage } from './listing-create-page';
import { Listing } from './listing.models';
import { ListingService } from './listing.service';

const created: Listing = {
  id: '11111111-1111-1111-1111-111111111111',
  title: 'Fahrrad',
  description: 'Gebrauchtes Stadtrad, kaum gefahren.',
  price: 149.9,
  category: 'Sport',
  location: 'Wien',
  condition: 'Gebraucht',
  imageUrls: ['https://example.invalid/fahrrad-1.jpg'],
  createdAt: '2026-12-10T10:00:00+00:00',
  sellerId: '22222222-2222-2222-2222-222222222222',
  isSold: false,
};

const validValues = {
  title: 'Fahrrad',
  description: 'Gebrauchtes Stadtrad, kaum gefahren.',
  price: 149.9,
  category: 'Sport',
  location: 'Wien',
  condition: 'Gebraucht',
};

describe('ListingCreatePage', () => {
  let fixture: ComponentFixture<ListingCreatePage>;
  let create: ReturnType<typeof vi.fn>;
  let navigate: ReturnType<typeof vi.fn>;
  let component: any;

  function setup(createResponse: () => unknown = () => of(created)): void {
    create = vi.fn(createResponse);
    TestBed.configureTestingModule({
      imports: [ListingCreatePage],
      providers: [
        provideRouter([]),
        { provide: ListingService, useValue: { create } },
      ],
    });
    fixture = TestBed.createComponent(ListingCreatePage);
    component = fixture.componentInstance;
    navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    fixture.detectChanges();
  }

  it('REQ-UI-01: organizes the form into sections', () => {
    setup();
    expect(fixture.nativeElement.querySelector('.form-section #basic-heading')).not.toBeNull();
    expect(fixture.nativeElement.querySelector('fieldset.images')).not.toBeNull();
  });

  it('REQ-INS-01: sends the form values and opens the new listing', () => {
    setup();
    component.form.patchValue(validValues);
    component.addImage();
    component.imageUrls.at(0).setValue('https://example.invalid/fahrrad-1.jpg');

    component.submit();

    expect(create).toHaveBeenCalledWith({
      ...validValues,
      imageUrls: ['https://example.invalid/fahrrad-1.jpg'],
    });
    expect(navigate).toHaveBeenCalledWith(['/listings', created.id]);
    expect(TestBed.inject(NotificationService).notices().map((notice: { message: string }) => notice.message))
      .toContain('Inserat erstellt.');
  });

  it('REQ-INS-01: blocks an invalid form and shows the field message', () => {
    setup();

    component.submit();
    fixture.detectChanges();

    expect(create).not.toHaveBeenCalled();
    expect(navigate).not.toHaveBeenCalled();
    expect(fixture.nativeElement.textContent).toContain('Pflichtfeld.');
  });

  it('REQ-INS-01: rejects more than five image URLs', () => {
    setup();

    for (let index = 0; index < 7; index += 1) {
      component.addImage();
    }

    expect(component.imageUrls.length).toBe(5);
  });

  it('REQ-INS-01: marks the field reported by a 400 response', () => {
    setup(() => throwError(() => new ApiError(400, { title: ['Bitte überprüfe dieses Feld.'] })));
    component.form.patchValue(validValues);

    component.submit();
    fixture.detectChanges();

    expect(create).toHaveBeenCalledTimes(1);
    expect(navigate).not.toHaveBeenCalled();
    expect(component.form.controls.title.touched).toBe(true);
    expect(fixture.nativeElement.textContent).toContain('Bitte überprüfe dieses Feld.');
  });

  it('REQ-INS-01: keeps the request open while saving', () => {
    setup(() => NEVER);
    component.form.patchValue(validValues);

    component.submit();
    component.submit();
    fixture.detectChanges();

    expect(create).toHaveBeenCalledTimes(1);
    // #81: busy-Buttons bleiben fokussierbar (aria-disabled statt disabled) und ignorieren Klicks selbst.
    const button: HTMLButtonElement = fixture.nativeElement.querySelector('button[type="submit"]');
    expect(button.disabled).toBe(false);
    expect(button.getAttribute('aria-busy')).toBe('true');
    expect(button.getAttribute('aria-disabled')).toBe('true');
  });

  it('REQ-INS-01: pressing Enter in the form while saving does not create a second listing', () => {
    setup(() => NEVER);
    component.form.patchValue(validValues);
    fixture.detectChanges();
    const host: HTMLElement = fixture.nativeElement;
    const submitButton = host.querySelector<HTMLButtonElement>('button[type="submit"]')!;

    submitButton.click();
    fixture.detectChanges();
    expect(create).toHaveBeenCalledTimes(1);

    // Enter in einem Eingabefeld: Der Browser löst dabei einen Klick auf den Standard-Submit-Button
    // des Formulars aus (implizites Absenden). jsdom bildet das nicht nach, deshalb wird der Klick hier
    // wie im Browser ausgelöst.
    const input = host.querySelector<HTMLInputElement>('input[formControlName="title"]')!;
    input.dispatchEvent(new KeyboardEvent('keydown', { key: 'Enter', bubbles: true, cancelable: true }));
    const implicitClick = new MouseEvent('click', { bubbles: true, cancelable: true });
    submitButton.dispatchEvent(implicitClick);
    fixture.detectChanges();

    expect(implicitClick.defaultPrevented).toBe(true);
    expect(create).toHaveBeenCalledTimes(1);
  });
});
