/** Größte Länge einer Nachricht, wie von der API erzwungen (#61). */
export const MAX_MESSAGE_LENGTH = 2000;

export interface Participant {
  id: string;
  displayName: string | null;
}

export interface Message {
  id: string;
  conversationId: string;
  senderId: string;
  content: string;
  sentAt: string;
}

export interface ConversationSummary {
  id: string;
  listingId: string;
  listingTitle: string;
  otherParticipant: Participant;
  lastMessagePreview: string;
  lastMessageAt: string;
  hasUnread: boolean;
}

export interface ConversationDetail {
  id: string;
  listingId: string;
  listingTitle: string;
  otherParticipant: Participant;
  messages: Message[];
}

export interface ConversationPage {
  items: ConversationSummary[];
  page: number;
  pageSize: number;
  totalCount: number;
}
