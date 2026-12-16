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
  imageUrls: ['/api/images/aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa.png'],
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
  let uploadImage: ReturnType<typeof vi.fn>;
  let navigate: ReturnType<typeof vi.fn>;
  let createObjectURL: ReturnType<typeof vi.fn>;
  let revokeObjectURL: ReturnType<typeof vi.fn>;
  let component: any;
  let previewCount = 0;

  beforeAll(() => {
    createObjectURL = vi.fn(() => `blob:preview-${++previewCount}`);
    revokeObjectURL = vi.fn();
    Object.defineProperty(URL, 'createObjectURL', { value: createObjectURL, configurable: true, writable: true });
    Object.defineProperty(URL, 'revokeObjectURL', { value: revokeObjectURL, configurable: true, writable: true });
  });

  function setup(
    createResponse: () => unknown = () => of(created),
    uploadResponse: () => unknown = () => of(created),
  ): void {
    createObjectURL.mockClear();
    revokeObjectURL.mockClear();
    create = vi.fn(createResponse);
    uploadImage = vi.fn(uploadResponse);
    TestBed.configureTestingModule({
      imports: [ListingCreatePage],
      providers: [
        provideRouter([]),
        { provide: ListingService, useValue: { create, uploadImage } },
      ],
    });
    fixture = TestBed.createComponent(ListingCreatePage);
    component = fixture.componentInstance;
    navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    fixture.detectChanges();
  }

  function imageFile(name = 'foto.png', type = 'image/png', size = 1024): File {
    return new File([new Uint8Array(size)], name, { type });
  }

  function selectFiles(files: File[]): void {
    const input: HTMLInputElement = fixture.nativeElement.querySelector('#create-image-files');
    Object.defineProperty(input, 'files', { value: files, configurable: true });
    input.dispatchEvent(new Event('change'));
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

  it('REQ-INS-05: offers a file field for JPG, PNG and WebP with multiple selection', () => {
    setup();
    const input: HTMLInputElement = fixture.nativeElement.querySelector('#create-image-files');
    expect(input.type).toBe('file');
    expect(input.getAttribute('accept')).toBe('image/jpeg,image/png,image/webp');
    expect(input.multiple).toBe(true);
  });

  it('REQ-INS-05: shows previews for selected images and removes them individually', () => {
    setup();
    selectFiles([imageFile('a.png'), imageFile('b.jpg', 'image/jpeg')]);

    const previews = () => fixture.nativeElement.querySelectorAll('.preview img');
    expect(previews().length).toBe(2);
    expect(fixture.nativeElement.textContent).toContain('Titelbild');
    expect(createObjectURL).toHaveBeenCalledTimes(2);

    fixture.nativeElement.querySelector('.preview button').click();
    fixture.detectChanges();

    expect(previews().length).toBe(1);
    expect(revokeObjectURL).toHaveBeenCalledWith('blob:preview-1');
    expect(component.selectedImages().length).toBe(1);
  });

  it('REQ-INS-05: rejects a sixth image with a message and no upload', () => {
    setup();
    selectFiles([
      imageFile('1.png'),
      imageFile('2.png'),
      imageFile('3.png'),
      imageFile('4.png'),
      imageFile('5.png'),
      imageFile('6.png'),
    ]);

    expect(component.selectedImages().length).toBe(5);
    expect(fixture.nativeElement.textContent).toContain('höchstens 5 Bilder');
  });

  it('REQ-INS-05: rejects an image larger than 5 MB with a message and no upload', () => {
    setup();
    selectFiles([imageFile('riesig.jpg', 'image/jpeg', 5 * 1024 * 1024 + 1)]);

    expect(component.selectedImages().length).toBe(0);
    expect(fixture.nativeElement.textContent).toContain('höchstens 5 MB');

    component.form.patchValue(validValues);
    component.submit();
    expect(uploadImage).not.toHaveBeenCalled();
  });

  it('REQ-INS-05: rejects an unsupported file type with a message and no upload', () => {
    setup();
    selectFiles([imageFile('dokument.pdf', 'application/pdf')]);

    expect(component.selectedImages().length).toBe(0);
    expect(fixture.nativeElement.textContent).toContain('nur JPG, PNG und WebP');

    component.form.patchValue(validValues);
    component.submit();
    expect(uploadImage).not.toHaveBeenCalled();
  });

  it('REQ-INS-05: uploads selected images after creating the listing and opens the detail page', () => {
    setup();
    component.form.patchValue(validValues);
    selectFiles([imageFile('a.png'), imageFile('b.webp', 'image/webp')]);

    component.submit();
    fixture.detectChanges();

    expect(create).toHaveBeenCalledWith({ ...validValues, imageUrls: [] });
    expect(uploadImage).toHaveBeenCalledTimes(2);
    expect(uploadImage.mock.calls[0][0]).toBe(created.id);
    expect((uploadImage.mock.calls[0][1] as File).name).toBe('a.png');
    expect((uploadImage.mock.calls[1][1] as File).name).toBe('b.webp');
    expect(navigate).toHaveBeenCalledWith(['/listings', created.id]);
    expect(TestBed.inject(NotificationService).notices().map((notice: { message: string }) => notice.message))
      .toContain('Inserat erstellt.');
  });

  it('REQ-INS-05: keeps the submit button busy and focused while uploading', () => {
    setup(() => of(created), () => NEVER);
    component.form.patchValue(validValues);
    selectFiles([imageFile('a.png')]);
    fixture.detectChanges();

    const button: HTMLButtonElement = fixture.nativeElement.querySelector('button[type="submit"]');
    button.focus();
    button.click();
    fixture.detectChanges();

    expect(create).toHaveBeenCalledTimes(1);
    expect(uploadImage).toHaveBeenCalledTimes(1);
    expect(button.disabled).toBe(false);
    expect(button.getAttribute('aria-busy')).toBe('true');
    expect(button.getAttribute('aria-disabled')).toBe('true');
    expect(document.activeElement).toBe(button);

    component.submit();
    expect(create).toHaveBeenCalledTimes(1);
    expect(uploadImage).toHaveBeenCalledTimes(1);
  });

  it('REQ-INS-05: shows a server error on upload and keeps the form entries for a retry', () => {
    let attempts = 0;
    setup(
      () => of(created),
      () => (attempts++ === 0 ? throwError(() => new ApiError(403, {})) : of(created)),
    );
    component.form.patchValue(validValues);
    selectFiles([imageFile('a.png')]);

    component.submit();
    fixture.detectChanges();

    expect(create).toHaveBeenCalledTimes(1);
    expect(uploadImage).toHaveBeenCalledTimes(1);
    expect(navigate).not.toHaveBeenCalled();
    expect(fixture.nativeElement.textContent).toContain('Du darfst nur Bilder zu deinen eigenen Inseraten hinzufügen.');
    expect(component.form.controls.title.value).toBe('Fahrrad');
    expect(component.selectedImages().length).toBe(1);

    component.submit();
    fixture.detectChanges();

    expect(create).toHaveBeenCalledTimes(1);
    expect(uploadImage).toHaveBeenCalledTimes(2);
    expect(navigate).toHaveBeenCalledWith(['/listings', created.id]);
  });

  it('REQ-INS-05: shows a message for a 400 upload error without losing inputs', () => {
    setup(() => of(created), () => throwError(() => new ApiError(400, {})));
    component.form.patchValue(validValues);
    selectFiles([imageFile('a.png')]);

    component.submit();
    fixture.detectChanges();

    expect(create).toHaveBeenCalledTimes(1);
    expect(navigate).not.toHaveBeenCalled();
    expect(fixture.nativeElement.textContent).toContain('Das Bild konnte nicht hochgeladen werden.');
    expect(component.form.controls.description.value).toBe(validValues.description);
    expect(component.selectedImages().length).toBe(1);
  });
});
