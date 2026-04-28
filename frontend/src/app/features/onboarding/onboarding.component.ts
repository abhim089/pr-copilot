import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { OnboardingService } from '../../core/services/onboarding.service';
import { ResponsePanelComponent } from '../../shared/components/response-panel/response-panel.component';
import { AnalysisResponse } from '../../core/models';

@Component({
  selector: 'app-onboarding',
  standalone: true,
  imports: [CommonModule, FormsModule, ResponsePanelComponent],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>🚀 Newcomer Onboarding</h1>
        <p>Generate a beginner-friendly, step-by-step contribution guide for any issue. Perfect for student groups, nonprofits, and civic-tech first-timers.</p>
      </div>

      <div class="card card-focus">
        <div class="repo-bar">
          <svg width="14" height="14" viewBox="0 0 14 14" fill="currentColor"><path d="M7 1C3.69 1 1 3.69 1 7c0 2.65 1.72 4.9 4.1 5.69.3.06.41-.13.41-.28v-1c-1.67.36-2.02-.81-2.02-.81-.27-.69-.67-.87-.67-.87-.55-.38.04-.37.04-.37.61.04.93.63.93.63.54.92 1.41.66 1.76.5.06-.39.21-.66.38-.81-1.33-.15-2.73-.67-2.73-2.97 0-.65.23-1.19.62-1.6-.06-.15-.27-.77.06-1.6 0 0 .51-.16 1.67.62A5.8 5.8 0 017 4.77c.52 0 1.04.07 1.53.21 1.16-.78 1.67-.62 1.67-.62.33.83.12 1.45.06 1.6.38.41.62.95.62 1.6 0 2.31-1.4 2.82-2.74 2.97.22.19.41.56.41 1.13v1.67c0 .16.11.35.41.28C11.28 11.9 13 9.65 13 7c0-3.31-2.69-6-6-6z"/></svg>
          <input id="ob-repo-url" type="text" [(ngModel)]="repoUrl" placeholder="github.com/owner/repo (optional)" />
          <span class="issue-sep">#</span>
          <input id="ob-issue-number" type="number" class="issue-input" [(ngModel)]="issueNumber" placeholder="42" min="1" />
        </div>

        <div class="form-group">
          <label class="form-label" for="ob-text">Describe what you want to contribute</label>
          <textarea id="ob-text" class="form-textarea" [(ngModel)]="text" rows="7"
            placeholder="I want to fix the login redirect bug described in #42. I'm new to Angular and this is my first open-source contribution."></textarea>
        </div>

        <div class="action-row">
          <button id="ob-submit-btn" class="btn btn-primary" (click)="analyze()" [disabled]="loading || !text.trim()">
            <span class="spinner" *ngIf="loading"></span>
            {{ loading ? 'Generating guide…' : '🚀 Generate Onboarding Guide' }}
          </button>
          <button class="btn btn-secondary" (click)="clear()" *ngIf="response || text">Clear</button>
        </div>
      </div>

      <div class="response-section" *ngIf="response || loading">
        <app-response-panel [response]="response" [loading]="loading"
          emptyTitle="Your onboarding guide will appear here"
          emptySubtitle="Describe your contribution above and click Generate." />
      </div>

      <div class="error-banner" *ngIf="error">⚠ {{ error }}</div>
    </div>
  `,
  styles: [`
    .action-row { display: flex; gap: 10px; align-items: center; margin-top: 4px; }
    .spinner { width: 14px; height: 14px; border: 2px solid rgba(255,255,255,0.3); border-top-color: #fff; border-radius: 50%; animation: spin 0.7s linear infinite; flex-shrink: 0; }
    @keyframes spin { to { transform: rotate(360deg); } }
    .response-section { margin-top: 24px; }
    .error-banner { margin-top: 16px; padding: 12px 16px; background: rgba(248,113,113,0.1); border: 1px solid rgba(248,113,113,0.3); border-radius: 8px; color: #f87171; font-size: 0.85rem; }
    .issue-sep { color: var(--text-muted); font-weight: 700; padding: 0 2px; }
    .issue-input { background: none; border: none; outline: none; color: var(--text-primary); font-family: var(--font-sans); font-size: 0.875rem; width: 60px; }
    .issue-input::placeholder { color: var(--text-muted); }
  `]
})
export class OnboardingComponent {
  repoUrl = '';
  issueNumber: number | null = null;
  text = '';
  response: AnalysisResponse | null = null;
  loading = false;
  error = '';

  constructor(private service: OnboardingService) {}

  analyze(): void {
    if (!this.text.trim()) return;
    this.loading = true;
    this.error = '';
    this.response = null;

    this.service.analyze({
      text: this.text,
      repoUrl: this.repoUrl || undefined,
      issueNumber: this.issueNumber ?? undefined
    }).subscribe({
      next: res => { this.response = res; this.loading = false; },
      error: err => { this.error = err.message || 'Request failed.'; this.loading = false; }
    });
  }

  clear(): void { this.text = ''; this.repoUrl = ''; this.issueNumber = null; this.response = null; this.error = ''; }
}
