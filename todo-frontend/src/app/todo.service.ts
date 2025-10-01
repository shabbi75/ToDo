import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { TodoItem } from './todo.model';

@Injectable({ providedIn: 'root' })
export class TodoService {
  private api = 'https://localhost:5000/api/Todos'; // adjust port if needed

  constructor(private http: HttpClient) {}

  getAll(): Observable<TodoItem[]> {
    return this.http.get<TodoItem[]>(this.api);
  }

  add(title: string) {
    return this.http.post<TodoItem>(this.api, { title });
  }

  delete(id: string) {
    return this.http.delete<void>(`${this.api}/${id}`);
  }
}