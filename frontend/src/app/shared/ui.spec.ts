import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { describe, expect, it, vi } from 'vitest';
import { UiButton, UiCheckbox, UiDialog, UiField, UiImage, UiListingCard, UiPagination } from './ui';

@Component({
  imports: [UiButton, UiCheckbox, UiDialog, UiField, UiListingCard, UiPagination],
  template: `
    <button uiButton [busy]="true">Speichern</button>
    <ui-field fieldId="title" label="Titel" error="Pflichtfeld" required>
      <input id="title" required aria-invalid="true" aria-describedby="title-error">
    </ui-field>
    <label uiCheckbox><input type="checkbox">Abholen</label>
    <ui-dialog title="Vorschau"><p>Details</p></ui-dialog>
    <ui-listing-card title="Fahrrad" [price]="120" location="Graz" condition="Gebraucht" />
    <ui-pagination [page]="2" [pageCount]="3" (pageChange)="select($event)" />
  `,
})
class TestView {
  select = vi.fn();
}

describe('Gemeinsame Komponenten', () => {
  it('REQ-UI-01: shared controls expose native accessibility semantics', () => {
    const view = TestBed.createComponent(TestView);
    view.detectChanges();
    const host: HTMLElement = view.nativeElement;
    const busy = host.querySelector<HTMLButtonElement>('button[aria-busy=true]');
    expect(busy?.disabled).toBe(false);
    expect(busy?.getAttribute('aria-disabled')).toBe('true');
    expect(host.querySelector('label[for=title]')?.textContent).toContain('Titel');
    expect(host.querySelector('#title-error')?.textContent).toContain('Pflichtfeld');
    expect(host.querySelector('input[type=checkbox]')?.closest('label')?.textContent).toContain('Abholen');
    expect(host.querySelector('dialog')?.getAttribute('aria-label')).toBe('Vorschau');
    expect(host.querySelector('ui-listing-card')?.textContent).toContain('Graz');
    host.querySelector<HTMLButtonElement>('button[aria-label="Nächste Seite"]')?.click();
    expect(view.componentInstance.select).toHaveBeenCalledWith(3);
  });

  it('REQ-UI-01: listing card renders its title as plain text without a link', () => {
    const view = TestBed.createComponent(TestView);
    view.detectChanges();
    const card: HTMLElement = view.nativeElement.querySelector('ui-listing-card');
    expect(card.querySelector('h2')?.textContent?.trim()).toBe('Fahrrad');
    expect(card.querySelector('a')).toBeNull();
  });

  it('REQ-FAV-01: listing card with a link renders the title as a link to that target', () => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const view = TestBed.createComponent(UiListingCard);
    view.componentRef.setInput('title', 'Fahrrad');
    view.componentRef.setInput('price', 120);
    view.componentRef.setInput('location', 'Graz');
    view.componentRef.setInput('condition', 'Gebraucht');
    view.componentRef.setInput('link', ['/listings', '42']);
    view.detectChanges();
    const link = view.nativeElement.querySelector('h2 a') as HTMLAnchorElement | null;
    expect(link?.textContent?.trim()).toBe('Fahrrad');
    expect(link?.getAttribute('href')).toBe('/listings/42');
  });

  it('REQ-UI-01: image errors show a fallback and a replacement source can load', () => {
    const view = TestBed.createComponent(UiImage);
    view.componentRef.setInput('src', '/missing.jpg');
    view.componentRef.setInput('alt', 'Seitenansicht');
    view.detectChanges();
    const host: HTMLElement = view.nativeElement;
    const image = host.querySelector('img');
    expect(image?.alt).toBe('Seitenansicht');
    image?.dispatchEvent(new Event('error'));
    view.detectChanges();
    expect(host.querySelector('img')).toBeNull();
    expect(host.textContent).toContain('Kein Foto verfügbar');
    view.componentRef.setInput('src', '/new.jpg');
    view.detectChanges();
    expect(host.querySelector('img')?.getAttribute('src')).toBe('/new.jpg');
  });

  it('REQ-UI-01: hides pagination for empty results', () => {
    const view = TestBed.createComponent(UiPagination);
    view.componentRef.setInput('page', 1);
    view.componentRef.setInput('pageCount', 0);
    view.detectChanges();
    expect(view.nativeElement.querySelector('nav')).toBeNull();
  });

  describe('uiButton busy (REQ-UI-01)', () => {
    @Component({
      imports: [UiButton],
      template: `
        <button uiButton type="button" [busy]="busy()" (click)="clicked()">Speichern</button>
        <form (submit)="submitted()">
          <input name="title">
          <button uiButton type="submit" [busy]="busy()">Absenden</button>
        </form>
      `,
    })
    class BusyView {
      busy = signal(true);
      clicked = vi.fn();
      submitted = vi.fn();
    }

    function render(busy: boolean) {
      const view = TestBed.createComponent(BusyView);
      view.componentInstance.busy.set(busy);
      view.detectChanges();
      const host: HTMLElement = view.nativeElement;
      document.body.appendChild(host);
      return { view, host, button: host.querySelector<HTMLButtonElement>('button[type=button]')! };
    }

    it('REQ-UI-01: busy button stays focusable and keeps focus', () => {
      const { view, button } = render(false);
      button.focus();
      view.componentInstance.busy.set(true);
      view.detectChanges();

      expect(button.disabled).toBe(false);
      expect(button.getAttribute('aria-busy')).toBe('true');
      expect(button.getAttribute('aria-disabled')).toBe('true');
      expect(document.activeElement).toBe(button);
    });

    it('REQ-UI-01: click on a busy button does not reach the caller', () => {
      const { view, button } = render(true);
      button.click();
      expect(view.componentInstance.clicked).not.toHaveBeenCalled();
    });

    it('REQ-UI-01: busy submit button does not submit its form', () => {
      const { view, host } = render(true);
      const event = new MouseEvent('click', { bubbles: true, cancelable: true });
      host.querySelector<HTMLButtonElement>('button[type=submit]')!.dispatchEvent(event);
      expect(event.defaultPrevented).toBe(true);
      expect(view.componentInstance.submitted).not.toHaveBeenCalled();
    });

    it('REQ-UI-01: idle button is clickable and has no busy attributes', () => {
      const { view, button } = render(false);
      button.click();
      expect(view.componentInstance.clicked).toHaveBeenCalledTimes(1);
      expect(button.hasAttribute('aria-busy')).toBe(false);
      expect(button.hasAttribute('aria-disabled')).toBe(false);
    });
  });
});
