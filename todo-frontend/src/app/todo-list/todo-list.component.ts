import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TodoService } from '../todo.service';
import { TodoItem } from '../todo.model';

@Component({
  selector: 'app-todo-list',
  standalone: true,                     
  imports: [CommonModule, FormsModule], 
  templateUrl: './todo-list.component.html',
  styleUrls: ['./todo-list.component.css']   // ✅ fixed: must be plural
})
export class TodoListComponent {
  todos: TodoItem[] = [];
  newTitle = '';

  // ✅ added for template binding
  loading = false;
  error: string | null = null;

  constructor(private svc: TodoService) {}

  ngOnInit() {
    this.load();
  }

  load() {
    this.loading = true;
    this.error = null;
    this.svc.getAll().subscribe({
      next: items => {
        this.todos = items;
        this.loading = false;
      },
      error: err => {
        this.error = 'Failed to load todos';
        this.loading = false;
      }
    });
  }

  add() {
    if (!this.newTitle.trim()) return;
    this.loading = true;
    this.svc.add(this.newTitle.trim()).subscribe({
      next: item => {
        this.todos.push(item);
        this.newTitle = '';
        this.loading = false;
      },
      error: err => {
        this.error = 'Failed to add todo';
        this.loading = false;
      }
    });
  }

  remove(id: string) {
    this.loading = true;
    this.svc.delete(id).subscribe({
      next: () => {
        this.todos = this.todos.filter(t => t.id !== id);
        this.loading = false;
      },
      error: err => {
        this.error = 'Failed to delete todo';
        this.loading = false;
      }
    });
  }
}