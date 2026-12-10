/** Test-Hilfen für das Nachrichten-Feature. */

/** Unsigniertes JWT mit `sub`; das Frontend liest nur den Payload. */
export function fakeJwt(sub: string): string {
  const encode = (value: object) =>
    btoa(JSON.stringify(value)).replace(/=+$/, '').replace(/\+/g, '-').replace(/\//g, '_');
  return `${encode({ alg: 'none' })}.${encode({ sub })}.sig`;
}

/** Text in ein Eingabefeld schreiben, wie es ein Benutzer täte. */
export function typeInto(element: HTMLTextAreaElement | HTMLInputElement, value: string): void {
  element.value = value;
  element.dispatchEvent(new Event('input'));
}
