import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { Category, CreateCategoryRequest, UpdateCategoryRequest } from '../models/category.model';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class CategoryService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/categories`;

  async getAll(includeInactive = false): Promise<Category[]> {
    const categories = await firstValueFrom(
      this.http.get<Category[]>(`${this.baseUrl}?includeInactive=${includeInactive}`)
    );
    
    // Convert date strings to Date objects
    return categories.map(c => ({
      ...c,
      createdAt: new Date(c.createdAt),
      updatedAt: new Date(c.updatedAt)
    }));
  }

  async getById(id: string): Promise<Category> {
    const category = await firstValueFrom(
      this.http.get<Category>(`${this.baseUrl}/${id}`)
    );

    return {
      ...category,
      createdAt: new Date(category.createdAt),
      updatedAt: new Date(category.updatedAt)
    };
  }

  async create(request: CreateCategoryRequest): Promise<Category> {
    const category = await firstValueFrom(
      this.http.post<Category>(this.baseUrl, request)
    );

    return {
      ...category,
      createdAt: new Date(category.createdAt),
      updatedAt: new Date(category.updatedAt)
    };
  }

  async update(id: string, request: UpdateCategoryRequest): Promise<Category> {
    const category = await firstValueFrom(
      this.http.put<Category>(`${this.baseUrl}/${id}`, request)
    );

    return {
      ...category,
      createdAt: new Date(category.createdAt),
      updatedAt: new Date(category.updatedAt)
    };
  }
}
