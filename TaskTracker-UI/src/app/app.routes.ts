import { Routes } from '@angular/router';

export const routes: Routes = [
        {
  path: '',
  loadComponent: () => import('./tasktracker/tasktracker.component').then(m => m.Tasktracker)
},
  {
    path: 'tasks/:id/edit',
    loadComponent: () =>
      import('./task-details/task-details.component').then(m => m.TaskDetailsComponent)
  },
  {
    path: 'tasks/new',
    loadComponent: () =>
      import('./create-task/create-task.component').then(m => m.CreateTaskComponent)
  }
];
