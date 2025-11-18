import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators, FormControl } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { TasktrackerService } from '../service/tasktracker.service';
import { Router } from '@angular/router';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MaterialModule } from '../material.module';

@Component({
  selector: 'app-create-task',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MaterialModule
  ],
  templateUrl: './create-task.component.html',
  styleUrls: ['./create-task.component.scss']
})
export class CreateTaskComponent implements OnInit {

  taskForm!: FormGroup;
  constructor(
    private service: TasktrackerService, private router: Router, private fb: FormBuilder, private snackBar: MatSnackBar
  ) { }

  preventTyping(event: KeyboardEvent) {
    event.preventDefault();
  }

  ngOnInit() {
    const formattedCreatedAt = new Date().toISOString().substring(0, 10);
    this.taskForm = this.fb.group({
      title: [''],
      description: [''],
      priority: ['Low', Validators.required],
      status: ['New', Validators.required],
      createdAt: [formattedCreatedAt, Validators.required],
      dueDate: [null]
    });
  }

  goBack() {
    this.router.navigate(['']);
  }
  saveTask() {
    if (this.taskForm.valid) {
      const newTask = this.taskForm.getRawValue();
      this.service.addTask(newTask).subscribe({
        next: (res) => {
          this.snackBar.open('Task created successfully', '!!', {
            duration: 10000,
            horizontalPosition: 'right',
            verticalPosition: 'top',
            panelClass: ['custom-success-snackbar']
          });
          this.router.navigate(['']);
        },
        error: (err) => {
          this.snackBar.open(err.error.detail, '!!', {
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
