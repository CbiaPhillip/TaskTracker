import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Task } from '../Interface/Tasks';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class TasktrackerService {

  private baseUrl = environment.apiBaseUrl + environment.endpoints.tasks;

  constructor(private http: HttpClient) { }

  getTasks(query?: string, sort?: string): Observable<Task[]> {
    let params = new HttpParams();
    if (query) params = params.set('q', query);
    if (sort) params = params.set('sort', sort);
    return this.http.get<Task[]>(this.baseUrl, { params });
  }

  getTasksById(id: number) {
    return this.http.get<Task>(`${this.baseUrl}/${id}`);
  }

  updateTaskById(id: number, data: any) {
    return this.http.put(`${this.baseUrl}/${id}`, data);
  }



  addTask(task: any) {
    return this.http.post(this.baseUrl, task);
  }

  deleteTask(id: number) {
    return this.http.delete(`${this.baseUrl}/${id}`);
  }
}
