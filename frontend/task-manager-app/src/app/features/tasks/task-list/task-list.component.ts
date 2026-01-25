import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AgGridAngular } from 'ag-grid-angular';
import { ColDef, GridReadyEvent, GridApi } from 'ag-grid-community';
import 'ag-grid-community/styles/ag-grid.css';
import 'ag-grid-community/styles/ag-theme-alpine.css';
import { TaskService, TaskFilters } from '../../../core/services/task.service';
import { CategoryService } from '../../../core/services/category.service';
import { Task, TaskStatus, TaskPriority } from '../../../core/models/task.model';
import { Category } from '../../../core/models/category.model';
import { TaskFormComponent } from '../task-form/task-form.component';

@Component({
  selector: 'app-task-list',
  standalone: true,
  imports: [CommonModule, FormsModule, TaskFormComponent, AgGridAngular],
  templateUrl: './task-list.component.html',
  styleUrl: './task-list.component.css'
})
export class TaskListComponent implements OnInit {
  private readonly taskService = inject(TaskService);
  private readonly categoryService = inject(CategoryService);
  private readonly router = inject(Router);

  tasks = signal<Task[]>([]);
  categories = signal<Category[]>([]);
  isLoading = signal(false);
  errorMessage = signal('');
  
  private gridApi!: GridApi;

  // Filters
  selectedStatus = signal<TaskStatus | ''>('');
  selectedCategory = signal<string>('');
  selectedPriority = signal<TaskPriority | ''>('');
  searchTerm = signal('');
  
  // Task form modal state
  showTaskForm = signal(false);
  selectedTaskId = signal<string | undefined>(undefined);

  statuses: TaskStatus[] = [
    TaskStatus.Pending,
    TaskStatus.InProgress,
    TaskStatus.Completed,
    TaskStatus.Cancelled
  ];
  
  priorities: TaskPriority[] = [
    TaskPriority.Low,
    TaskPriority.Medium,
    TaskPriority.High,
    TaskPriority.Critical
  ];

  // AG Grid configuration
  columnDefs: ColDef[] = [
    { 
      field: 'title', 
      headerName: 'Title',
      flex: 2,
      filter: 'agTextColumnFilter',
      sortable: true,
      cellRenderer: (params: any) => {
        return `<div class="font-semibold text-gray-900">${params.value}</div>`;
      }
    },
    { 
      field: 'categoryName', 
      headerName: 'Category',
      flex: 1,
      filter: 'agTextColumnFilter',
      sortable: true,
      cellRenderer: (params: any) => {
        const color = params.data.categoryColor || '#6366f1';
        return `<span class="inline-flex items-center px-2 py-1 rounded-full text-xs font-medium" style="background-color: ${color}20; color: ${color};">
          ${params.value}
        </span>`;
      }
    },
    {
      field: 'status',
      headerName: 'Status',
      flex: 1,
      filter: 'agSetColumnFilter',
      sortable: true,
      cellRenderer: (params: any) => {
        const classes = {
          Pending: 'bg-gray-100 text-gray-800',
          InProgress: 'bg-blue-100 text-blue-800',
          Completed: 'bg-green-100 text-green-800',
          Cancelled: 'bg-red-100 text-red-800'
        };
        return `<span class="inline-flex items-center px-2 py-1 rounded-full text-xs font-medium ${classes[params.value as TaskStatus]}">${params.value}</span>`;
      }
    },
    {
      field: 'priority',
      headerName: 'Priority',
      flex: 1,
      filter: 'agSetColumnFilter',
      sortable: true,
      cellRenderer: (params: any) => {
        const classes = {
          Critical: 'bg-red-100 text-red-800 border-red-200',
          High: 'bg-orange-100 text-orange-800 border-orange-200',
          Medium: 'bg-yellow-100 text-yellow-800 border-yellow-200',
          Low: 'bg-green-100 text-green-800 border-green-200'
        };
        return `<span class="inline-flex items-center px-2 py-1 rounded-full text-xs font-medium border ${classes[params.value as TaskPriority]}">
           ${params.value}
        </span>`;
      }
    },
    {
      field: 'dueDate',
      headerName: 'Due Date',
      flex: 1,
      filter: 'agDateColumnFilter',
      sortable: true,
      valueFormatter: (params: any) => {
        return new Date(params.value).toLocaleDateString();
      },
      cellClassRules: {
        'text-red-600 font-semibold': (params: any) => {
          const now = new Date();
          const due = new Date(params.value);
          return params.data.status !== 'Completed' && params.data.status !== 'Cancelled' && due < now;
        }
      }
    },
    {
      headerName: 'Actions',
      flex: 1,
      cellRenderer: (params: any) => {
        const isCompleted = params.data.status === 'Completed' || params.data.status === 'Cancelled';
        return `
          <div class="flex gap-2">
            <button class="view-btn text-blue-600 hover:text-blue-800 text-sm">View</button>
            ${!isCompleted ? '<button class="complete-btn text-green-600 hover:text-green-800 text-sm">Complete</button>' : ''}
          </div>
        `;
      }
    }
  ];

  defaultColDef: ColDef = {
    resizable: true,
    sortable: true,
    filter: true
  };

  async ngOnInit() {
    await Promise.all([
      this.loadCategories(),
      this.loadTasks()
    ]);
  }

  async loadCategories() {
    try {
      const categories = await this.categoryService.getAll();
      this.categories.set(categories);
    } catch (error) {
      console.error('Error loading categories:', error);
    }
  }

  async loadTasks() {
    this.isLoading.set(true);
    this.errorMessage.set('');

    try {
      const status = this.selectedStatus() || undefined;
      const priority = this.selectedPriority() || undefined;
      const categoryId = this.selectedCategory() || undefined;

      const response = await this.taskService.getAll({ status, categoryId, priority });
      this.tasks.set(response.data);
    } catch (error: any) {
      console.error('Error loading tasks:', error);
      this.errorMessage.set(error?.error?.message || 'Failed to load tasks');
    } finally {
      this.isLoading.set(false);
    }
  }

  onGridReady(params: GridReadyEvent) {
    this.gridApi = params.api;
  }

  onCellClicked(event: any) {
    const target = event.event.target as HTMLElement;
    
    if (target.classList.contains('view-btn')) {
      this.viewTask(event.data.id);
    } else if (target.classList.contains('complete-btn')) {
      this.completeTask(event.data.id);
    }
  }

  async onFilterChange() {
    await this.loadTasks();
  }

  clearFilters() {
    this.selectedStatus.set('');
    this.selectedCategory.set('');
    this.selectedPriority.set('');
    this.searchTerm.set('');
    this.loadTasks();
  }

  viewTask(taskId: string) {
    this.selectedTaskId.set(taskId);
    this.showTaskForm.set(true);
  }

  createTask() {
    this.selectedTaskId.set(undefined);
    this.showTaskForm.set(true);
  }

  onTaskFormSave() {
    this.showTaskForm.set(false);
    this.selectedTaskId.set(undefined);
    this.loadTasks();
  }

  onTaskFormCancel() {
    this.showTaskForm.set(false);
    this.selectedTaskId.set(undefined);
  }

  async completeTask(taskId: string) {
    try {
      await this.taskService.complete(taskId);
      await this.loadTasks();
    } catch (error: any) {
      console.error('Error completing task:', error);
      alert(error?.error?.message || 'Failed to complete task');
    }
  }
}
