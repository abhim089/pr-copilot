import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TriageService } from '../../core/services/triage.service';
import { ResponsePanelComponent } from '../../shared/components/response-panel/response-panel.component';
import { AnalysisResponse } from '../../core/models';

@Component({
  selector: 'app-issue-triage',
  standalone: true,
  imports: [CommonModule, FormsModule, ResponsePanelComponent],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Issue Triage</h1>
        <p>Classify issues, assign priority, detect duplicates, and suggest labels — grounded in your codebase.</p>
      </div>

      <div class="card card-focus">
        <div class="repo-bar">
          <svg width="14" height="14" viewBox="0 0 14 14" fill="currentColor"><path d="M7 1C3.69 1 1 3.69 1 7c0 2.65 1.72 4.9 4.1 5.69.3.06.41-.13.41-.28v-1c-1.67.36-2.02-.81-2.02-.81-.27-.69-.67-.87-.67-.87-.55-.38.04-.37.04-.37.61.04.93.63.93.63.54.92 1.41.66 1.76.5.06-.39.21-.66.38-.81-1.33-.15-2.73-.67-2.73-2.97 0-.65.23-1.19.62-1.6-.06-.15-.27-.77.06-1.6 0 0 .51-.16 1.67.62A5.8 5.8 0 017 4.77c.52 0 1.04.07 1.53.21 1.16-.78 1.67-.62 1.67-.62.33.83.12 1.45.06 1.6.38.41.62.95.62 1.6 0 2.31-1.4 2.82-2.74 2.97.22.19.41.56.41 1.13v1.67c0 .16.11.35.41.28C11.28 11.9 13 9.65 13 7c0-3.31-2.69-6-6-6z"/></svg>
          <input id="triage-repo-url" type="text" [(ngModel)]="repoUrl" placeholder="github.com/owner/repo (optional)" />
        </div>

        <div class="form-group">
          <label class="form-label" for="triage-input">Issue Title &amp; Description</label>
          <textarea id="triage-input" class="form-textarea" [(ngModel)]="issueText"
            placeholder="Paste the full GitHub issue here — title, description, and any relevant context..."
            rows="8"></textarea>
        </div>

        <div class="action-row">
          <button id="triage-submit-btn" class="btn btn-primary" (click)="analyze()" [disabled]="loading || !issueText.trim()">
            <svg width="14" height="14" viewBox="0 0 14 14" fill="none" *ngIf="!loading"><circle cx="7" cy="7" r="6" stroke="currentColor" stroke-width="1.3"/><path d="M4.5 7l2 2 3-3.5" stroke="currentColor" stroke-width="1.3" stroke-linecap="round" stroke-linejoin="round"/></svg>
            <span class="spinner" *ngIf="loading"></span>
            {{ loading ? 'Analyzing…' : 'Triage Issue' }}
          </button>
          <button id="triage-clear-btn" class="btn btn-secondary" (click)="clear()" *ngIf="response || issueText">Clear</button>
        </div>
      </div>

      <div class="response-section" *ngIf="response || loading">
        <app-response-panel [response]="response" [loading]="loading"
          emptyTitle="Triage result will appear here"
          emptySubtitle="Paste an issue above and click Triage Issue." />
      </div>
    </div>
  `,
  styles: [`
    .action-row { display: flex; gap: 10px; align-items: center; margin-top: 4px; }
    .spinner { width: 14px; height: 14px; border: 2px solid rgba(255,255,255,0.3); border-top-color: #fff; border-radius: 50%; animation: spin 0.7s linear infinite; }
    @keyframes spin { to { transform: rotate(360deg); } }
    .response-section { margin-top: 24px; }
  `],
})
export class IssueTriageComponent {
  issueText = '';
  repoUrl = '';
  response: AnalysisResponse | null = null;
  loading = false;

  constructor(private triageService: TriageService) {}

  analyze() {
    if (!this.issueText.trim()) return;
    this.loading = true;
    this.response = null;
    this.triageService.analyze({ text: this.issueText, repoUrl: this.repoUrl }).subscribe({
      next: (res) => { this.response = res; this.loading = false; },
      error: () => { this.loading = false; },
    });
  }

  clear() { this.issueText = ''; this.response = null; this.repoUrl = ''; }
}
