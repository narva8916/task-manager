export enum TaskStatus {
  Pending = 'Pending',
  InProgress = 'InProgress',
  Completed = 'Completed',
  Cancelled = 'Cancelled'
}

export enum TaskPriority {
  Low = 'Low',
  Medium = 'Medium',
  High = 'High',
  Critical = 'Critical'
}

export interface Task {
  id: string;
  title: string;
  description: string;
  categoryId: string;
  categoryName: string;
  categoryColor?: string;
  createdByUserId: string;
  createdByUsername: string;
  createdByFullName: string;
  dueDate: Date;
  status: TaskStatus;
  priority: TaskPriority;
  completedAt?: Date;
  createdAt: Date;
  updatedAt: Date;
}

export interface CreateTaskRequest {
  title: string;
  description: string | null;
  categoryId: string;
  dueDate: string | null;
  priority: TaskPriority;
  status: TaskStatus;
}

export interface UpdateTaskRequest {
  title: string;
  description: string | null;
  categoryId: string;
  dueDate: string | null;
  priority: TaskPriority;
}

export interface PaginatedResponse<T> {
  data: T[];
  meta: PaginationMeta;
}

export interface PaginationMeta {
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}
