import { Participant } from './messages.models';

/** Anzeigename des Gegenübers; ohne Namen im Profil ein neutraler Ersatztext. */
export function participantName(participant: Participant): string {
  return participant.displayName?.trim() || 'Unbekannter Benutzer';
}
