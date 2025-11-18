import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { TasktrackerService } from '../service/tasktracker.service';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MaterialModule } from '../material.module';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-task-details',
  standalone: true,
  imports: [CommonModule, MaterialModule, ReactiveFormsModule],
  templateUrl: './task-details.component.html',
  styleUrl: './task-details.component.scss'
})
export class TaskDetailsComponent implements OnInit {


  constructor(
    private service: TasktrackerService, private router: Router, private route: ActivatedRoute, private fb: FormBuilder, private snackBar: MatSnackBar
  ) { }

  taskForm!: FormGroup;

  preventTyping(event: KeyboardEvent) {
    event.preventDefault();
  }
  ngOnInit() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.service.getTasksById(id).subscribe(res => {
      const formattedDueDate = res.dueDate ? new Date(res.dueDate).toISOString().substring(0, 10) : '';
      const formattedCreatedAt = res.createdAt ? new Date(res.createdAt).toISOString().substring(0, 10) : '';
      this.taskForm = this.fb.group({
        title: [res.title],
        description: [res.description],
        priority: [res.priority],
        status: [res.status],
        createdAt: [{ value: formattedCreatedAt, disabled: true }],
        dueDate: [formattedDueDate]
      });
    });
  }

  goBack() {
    this.router.navigate(['']);
  }

  saveTask() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (this.taskForm.valid) {
      const updatedTask = this.taskForm.getRawValue();
      if (updatedTask.dueDate == "") {
        updatedTask.dueDate = null;
      }
      this.service.updateTaskById(id, updatedTask).subscribe({

        next: (res) => {
          this.snackBar.open('Task updated successfully', '!!', {
            duration: 10000,
            horizontalPosition: 'right',
            verticalPosition: 'top',
            panelClass: ['custom-success-snackbar']
          });
          this.router.navigate(['']);
        },
        error: (err) => {
          this.snackBar.open(err.error.detail || 'An error occurred', '!!', {
            duration: 10000,
            horizontalPosition: 'right',
            verticalPosition: 'top',
            panelClass: ['custom-error-snackbar']
          });
        }
      });
    }
  }


}
