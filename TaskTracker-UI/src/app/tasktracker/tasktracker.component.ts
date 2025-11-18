import { Component, Inject, PLATFORM_ID } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableDataSource } from '@angular/material/table';
import { Router } from '@angular/router';
import { Task } from '../Interface/Tasks';
import { TasktrackerService } from '../service/tasktracker.service';
import { MaterialModule } from '../material.module';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-tasktracker',
  standalone: true,
  imports: [CommonModule, MaterialModule, ReactiveFormsModule, FormsModule],
  templateUrl: './tasktracker.component.html',
  styleUrl: './tasktracker.component.scss'
})
export class Tasktracker {

  displayedColumns: string[] = ['title', 'description', 'status', 'priority', 'Action'];
  selectedSort: string = 'dueDate:asc';
  filter: string | undefined;
  TaskList: MatTableDataSource<Task> = new MatTableDataSource<Task>([]);

  constructor(
    private service: TasktrackerService, private router: Router, private snackBar: MatSnackBar,
    @Inject(PLATFORM_ID) private platformId: Object
  ) { }

  ngOnInit(): void {
    this.getTasks();
  }

  goToCreateTask() {
    this.router.navigate(['/tasks/new']);
  }

  deleteTask(id: number) {
    this.service.deleteTask(id).subscribe(res => {
      this.getTasks();

      this.snackBar.open('Successfully removed Task', '!!', {
        duration: 10000,
        horizontalPosition: 'right',
        verticalPosition: 'top',
        panelClass: ['custom-success-snackbar']
      })
    })
  }

  editTask(id: number) {
    this.router.navigate(['/tasks', id, 'edit']);
  }

  get hasTasks(): boolean {
    return this.TaskList && this.TaskList.data && this.TaskList.data.length > 0;
  }

  getTasks() {
    this.service.getTasks(this.filter, this.selectedSort).subscribe({
      next: (res: Task[]) => {
        this.TaskList = new MatTableDataSource(res);
        this.TaskList.filterPredicate = (data: Task, filter: string) => {
          const lowerFilter = filter.trim().toLowerCase();
          return (
            data.title.toLowerCase().includes(lowerFilter) ||
            data.description.toLowerCase().includes(lowerFilter)
          );
        };
      },
      error: (err) => console.error('Error fetching tasks:', err)
    });
  }


  onSortChange(sortValue: string) {
    this.selectedSort = sortValue;
    this.getTasks();
  }

  applyFilter(filterValue: string) {
    this.filter = filterValue;
    if (this.TaskList) {
      this.TaskList.filter = filterValue.trim().toLowerCase();
    }
  }

  clearFilter() {
    this.filter = '';
    this.applyFilter('');
  }
}

