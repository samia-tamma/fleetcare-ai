import { HttpClient } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-root',
  imports: [FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  private http = inject(HttpClient);

  plate = '';
  description = '';
  category = '';
  priority = 'Medium';
  labels: Record<string, string> = { Low: 'Basse', Medium: 'Moyenne', High: 'Haute' };
  summary = signal('');
  loading = signal(false);
  error = signal('');
  incidents = signal<any[]>([]);

  constructor() { this.load(); }

  load() {
    this.http.get<any[]>('/api/incidents')
      .subscribe(data => this.incidents.set(data));
  }

  suggest() {
    this.loading.set(true);
    this.error.set('');
    this.http.post<any>('/api/suggestions', { description: this.description })
      .subscribe({
        next: s => {
          this.category = s.category;
          this.priority = s.priority;
          this.summary.set(s.summary);
          this.loading.set(false);
        },
        error: () => {
          this.error.set("L'IA ne répond pas.");
          this.loading.set(false);
        }
      });
  }

  save() {
    this.http.post('/api/incidents', {
      vehiclePlate: this.plate,
      description: this.description,
      category: this.category || null,
      priority: this.priority
    }).subscribe({
      next: () => {
        this.plate = this.description = this.category = '';
        this.priority = 'Medium';
        this.summary.set('');
        this.error.set('');
        this.load();
      },
      error: () => this.error.set("Échec de l'enregistrement.")
    });
  }
}