import { Component, OnInit, Input, Output, EventEmitter, inject, signal, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { TaskService } from '../../../core/services/task.service';
import { CategoryService } from '../../../core/services/category.service';
import { Task, TaskPriority, TaskStatus, CreateTaskRequest, UpdateTaskRequest } from '../../../core/models/task.model';
import { Category } from '../../../core/models/category.model';

@Component({
  selector: 'app-task-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './task-form.component.html',
  styleUrl: './task-form.component.css'
})
export class TaskFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly taskService = inject(TaskService);
  private readonly categoryService = inject(CategoryService);

  @Input() taskId?: string;
  @Output() save = new EventEmitter<void>();
  @Output() cancel = new EventEmitter<void>();

  taskForm!: FormGroup;
  categories = signal<Category[]>([]);
  isLoading = signal(false);
  isSaving = signal(false);
  errorMessage = signal<string | null>(null);
  
  // Expose enums to template
  readonly priorities = [
    { value: TaskPriority.Low, label: 'Low', class: 'text-green-600' },
    { value: TaskPriority.Medium, label: 'Medium', class: 'text-yellow-600' },
    { value: TaskPriority.High, label: 'High', class: 'text-orange-600' },
    { value: TaskPriority.Critical, label: 'Critical', class: 'text-red-600' }
  ];

  get isEditMode(): boolean {
    return !!this.taskId;
  }

  get formTitle(): string {
    return this.isEditMode ? 'Edit Task' : 'Create New Task';
  }

  constructor() {
    this.initializeForm();
  }

  async ngOnInit() {
    await this.loadCategories();
    
    if (this.isEditMode && this.taskId) {
      await this.loadTask();
    }
  }

  private initializeForm() {
    this.taskForm = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(200)]],
      description: ['', Validators.maxLength(2000)],
      categoryId: ['', Validators.required],
      dueDate: [''],
      priority: [TaskPriority.Medium, Validators.required]
    });
  }

  private async loadCategories() {
    try {
      const response = await this.categoryService.getAll();
      this.categories.set(response.filter(c => c.isActive));
    } catch (error: any) {
      console.error('Error loading categories:', error);
      this.errorMessage.set(this.extractErrorMessage(error, 'Failed to load categories'));
    }
  }

  private async loadTask() {
    if (!this.taskId) return;

    this.isLoading.set(true);
    this.errorMessage.set(null);

    try {
      const task = await this.taskService.getById(this.taskId);
      
      // Format date for input[type="datetime-local"]
      const dueDateValue = task.dueDate 
        ? new Date(task.dueDate).toISOString().slice(0, 16)
        : '';

      this.taskForm.patchValue({
        title: task.title,
        description: task.description || '',
        categoryId: task.categoryId,
        dueDate: dueDateValue,
        priority: task.priority
      });
    } catch (error: any) {
      console.error('Error loading task:', error);
      this.errorMessage.set(this.extractErrorMessage(error, 'Failed to load task'));
    } finally {
      this.isLoading.set(false);
    }
  }

  async onSubmit() {
    if (this.taskForm.invalid) {
      this.taskForm.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set(null);

    try {
      const formValue = this.taskForm.value;
      
      const dueDate = formValue.dueDate ? new Date(formValue.dueDate).toISOString() : null;

      if (this.isEditMode && this.taskId) {
        const request: UpdateTaskRequest = {
          title: formValue.title,
          description: formValue.description || null,
          categoryId: formValue.categoryId,
          dueDate,
          priority: formValue.priority
        };
        await this.taskService.update(this.taskId, request);
      } else {
        const request: CreateTaskRequest = {
          title: formValue.title,
          description: formValue.description || null,
          categoryId: formValue.categoryId,
          dueDate,
          priority: formValue.priority,
          status: TaskStatus.Pending
        };
        await this.taskService.create(request);
      }

      this.save.emit();
    } catch (error: any) {
      console.error('Error saving task:', error);
      this.errorMessage.set(this.extractErrorMessage(error, 'Failed to save task'));
    } finally {
      this.isSaving.set(false);
    }
  }

  onCancel() {
    this.cancel.emit();
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.taskForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  getFieldError(fieldName: string): string {
    const field = this.taskForm.get(fieldName);
    if (!field || !field.errors) return '';

    if (field.errors['required']) return `${this.getFieldLabel(fieldName)} is required`;
    if (field.errors['maxlength']) {
      const maxLength = field.errors['maxlength'].requiredLength;
      return `${this.getFieldLabel(fieldName)} must be less than ${maxLength} characters`;
    }

    return 'Invalid value';
  }

  private getFieldLabel(fieldName: string): string {
    const labels: { [key: string]: string } = {
      title: 'Title',
      description: 'Description',
      categoryId: 'Category',
      assignedToUserId: 'Assigned User',
      dueDate: 'Due Date',
      priority: 'Priority'
    };
    return labels[fieldName] || fieldName;
  }

  private extractErrorMessage(error: any, fallbackMessage: string): string {
    if (!error?.error) return fallbackMessage;

    // Check for ASP.NET Core validation errors
    if (error.error.errors && typeof error.error.errors === 'object') {
      const validationErrors: string[] = [];
      for (const field in error.error.errors) {
        const fieldErrors = error.error.errors[field];
        if (Array.isArray(fieldErrors)) {
          validationErrors.push(...fieldErrors);
        }
      }
      return validationErrors.length > 0 
        ? validationErrors.join(', ') 
        : error.error.title || fallbackMessage;
    }

    // Check for custom error response with message property
    if (error.error.message) {
      return error.error.message;
    }

    return fallbackMessage;
  }
}
