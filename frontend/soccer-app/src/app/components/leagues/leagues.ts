import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-leagues',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './leagues.html'
})
export class Leagues implements OnInit {
  private http = inject(HttpClient);
  private cdr = inject(ChangeDetectorRef);
  private url = 'http://localhost:5012/api/leagues';

  list: any[] = [];
  editId: number | null = null;
  msg = '';
  form: any = { name: '', country: '', startDate: '', endDate: '', enabled: true, teamIds: [] };

  ngOnInit() { this.load(); }

  load() {
    this.http.get<any[]>(this.url).subscribe({
      next: d => {
        this.list = d;
        this.cdr.detectChanges();
      },
      error: () => {
        this.msg = 'No cargo /api/leagues (revisa API o CORS).';
        this.cdr.detectChanges();
      }
    });
  }

  save() {
    this.msg = '';
    if (this.form.name.trim().length < 2 || this.form.country.trim().length < 2) {
      this.msg = 'Minimo 2 letras.';
      this.cdr.detectChanges();
      return;
    }
    if (!this.form.startDate || !this.form.endDate || this.form.startDate > this.form.endDate) {
      this.msg = 'Fecha fin menor a inicio.';
      this.cdr.detectChanges();
      return;
    }
    const req = this.editId
      ? this.http.put(`${this.url}/${this.editId}`, this.form)
      : this.http.post(this.url, this.form);

    req.subscribe({
      next: () => { this.clear(); this.load(); },
      error: e => {
        this.msg = e?.error?.title || e?.error || 'Error al guardar.';
        this.cdr.detectChanges();
      }
    });
  }

  edit(l: any) {
    this.editId = l.id;
    this.form = {
      name: l.name,
      country: l.country,
      startDate: l.startDate?.slice(0, 10),
      endDate: l.endDate?.slice(0, 10),
      enabled: l.enabled,
      teamIds: l.teamIds || []
    };
    this.cdr.detectChanges();
  }

  remove(id: number) {
    this.http.delete(`${this.url}/${id}`).subscribe(() => this.load());
  }

  clear() {
    this.editId = null;
    this.msg = '';
    this.form = { name: '', country: '', startDate: '', endDate: '', enabled: true, teamIds: [] };
    this.cdr.detectChanges();
  }
}