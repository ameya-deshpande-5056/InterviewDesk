export enum TicketPriority {
  Low = 1,
  Medium = 2,
  High = 3,
  Critical = 4
}

export enum TicketStatus {
  New = 1,
  InProgress = 2,
  Resolved = 3,
  Closed = 4
}

export interface PagedResult<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface TicketListItem {
  id: string;
  number: string;
  title: string;
  priority: TicketPriority;
  status: TicketStatus;
  createdAtUtc: string;
}

export interface TicketComment {
  id: string;
  authorId: string;
  body: string;
  createdAtUtc: string;
}

export interface TicketDetails extends TicketListItem {
  description: string;
  categoryId: string;
  createdByUserId: string;
  assignedToUserId: string | null;
  updatedAtUtc: string;
  rowVersion: string;
  comments: TicketComment[];
}

export interface ReferenceItem {
  id: string;
  name: string;
}

export interface SaveTicketRequest {
  title: string;
  description: string;
  priority: TicketPriority;
  categoryId: string;
}

export interface UpdateTicketRequest extends SaveTicketRequest {
  rowVersion: string;
}

export interface AttachmentUploadResponse {
  originalName: string;
  storageName: string;
  contentType: string;
  length: number;
}
