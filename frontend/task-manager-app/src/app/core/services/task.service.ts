import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import {
  Task,
  CreateTaskRequest,
  UpdateTaskRequest,
  PaginatedResponse,
  TaskStatus,
  TaskPriority
} from '../models/task.model';
import { environment } from '../../../environments/environment';

export interface TaskFilters {
  page?: number;
  pageSize?: number;
  status?: TaskStatus;
  categoryId?: string;
  priority?: TaskPriority;
  searchTerm?: string;
  sortBy?: string;
  sortDescending?: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class TaskService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/tasks`;

  async getAll(filters?: TaskFilters): Promise<PaginatedResponse<Task>> {
    let params = new HttpParams();

    if (filters) {
      if (filters.page) params = params.set('page', filters.page.toString());
      if (filters.pageSize) params = params.set('pageSize', filters.pageSize.toString());
      if (filters.status) params = params.set('status', filters.status);
      if (filters.categoryId) params = params.set('categoryId', filters.categoryId);
      if (filters.priority) params = params.set('priority', filters.priority);
      if (filters.searchTerm) params = params.set('searchTerm', filters.searchTerm);
      if (filters.sortBy) params = params.set('sortBy', filters.sortBy);
      if (filters.sortDescending !== undefined) params = params.set('sortDescending', filters.sortDescending.toString());
    }

    const response = await firstValueFrom(
      this.http.get<PaginatedResponse<Task>>(this.baseUrl, { params })
    );

    return {
      ...response,
      data: response.data.map(this.mapTaskDates)
    };
  }

  async getById(id: string): Promise<Task> {
    const task = await firstValueFrom(
      this.http.get<Task>(`${this.baseUrl}/${id}`)
    );

    return this.mapTaskDates(task);
  }

  async create(request: CreateTaskRequest): Promise<Task> {
    const task = await firstValueFrom(
      this.http.post<Task>(this.baseUrl, request)
    );

    return this.mapTaskDates(task);
  }

  async update(id: string, request: UpdateTaskRequest): Promise<Task> {
    const task = await firstValueFrom(
      this.http.put<Task>(`${this.baseUrl}/${id}`, request)
    );

    return this.mapTaskDates(task);
  }

  async complete(id: string): Promise<Task> {
    const task = await firstValueFrom(
      this.http.post<Task>(`${this.baseUrl}/${id}/complete`, {})
    );

    return this.mapTaskDates(task);
  }

  private mapTaskDates(task: Task): Task {
    return {
      ...task,
      dueDate: new Date(task.dueDate),
      createdAt: new Date(task.createdAt),
      updatedAt: new Date(task.updatedAt),
      completedAt: task.completedAt ? new Date(task.completedAt) : undefined
    };
  }
}
