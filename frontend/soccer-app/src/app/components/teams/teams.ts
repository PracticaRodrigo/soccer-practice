import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-teams',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './teams.html'
})
export class Teams implements OnInit {
  private http = inject(HttpClient);
  private cdr = inject(ChangeDetectorRef);
  private url = 'http://localhost:5012/api/teams';

  list: any[] = [];
  editId: number | null = null;
  msg = '';
  form: any = { name: '', country: '', playersQuantity: 11, enabled: true, leagueIds: [] };

  ngOnInit() { this.load(); }

  load() {
    this.http.get<any[]>(this.url).subscribe({
      next: d => {
        this.list = d;
        this.cdr.detectChanges();
      },
      error: () => {
        this.msg = 'No cargo /api/teams (revisa API o CORS).';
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
    if (this.form.playersQuantity < 11 || this.form.playersQuantity > 22) {
      this.msg = 'Jugadores entre 11 y 22.';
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

  edit(t: any) {
    this.editId = t.id;
    this.form = {
      name: t.name,
      country: t.country,
      playersQuantity: t.playersQuantity,
      enabled: t.enabled,
      leagueIds: t.leagueIds || []
    };
    this.cdr.detectChanges();
  }

  remove(id: number) {
    this.http.delete(`${this.url}/${id}`).subscribe(() => this.load());
  }

  clear() {
    this.editId = null;
    this.msg = '';
    this.form = { name: '', country: '', playersQuantity: 11, enabled: true, leagueIds: [] };
    this.cdr.detectChanges();
  }
}