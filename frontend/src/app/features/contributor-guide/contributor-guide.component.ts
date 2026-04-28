import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ContributorService } from '../../core/services/contributor.service';
import { ResponsePanelComponent } from '../../shared/components/response-panel/response-panel.component';
import { AnalysisResponse } from '../../core/models';

@Component({
  selector: 'app-contributor-guide',
  standalone: true,
  imports: [CommonModule, FormsModule, ResponsePanelComponent],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Contributor Guide</h1>
        <p>Explain your repo structure, tag beginner-friendly issues, and generate step-by-step contribution guides.</p>
      </div>

      <div class="card card-focus">
        <div class="repo-bar">
          <svg width="14" height="14" viewBox="0 0 14 14" fill="currentColor"><path d="M7 1C3.69 1 1 3.69 1 7c0 2.65 1.72 4.9 4.1 5.69.3.06.41-.13.41-.28v-1c-1.67.36-2.02-.81-2.02-.81-.27-.69-.67-.87-.67-.87-.55-.38.04-.37.04-.37.61.04.93.63.93.63.54.92 1.41.66 1.76.5.06-.39.21-.66.38-.81-1.33-.15-2.73-.67-2.73-2.97 0-.65.23-1.19.62-1.6-.06-.15-.27-.77.06-1.6 0 0 .51-.16 1.67.62A5.8 5.8 0 017 4.77c.52 0 1.04.07 1.53.21 1.16-.78 1.67-.62 1.67-.62.33.83.12 1.45.06 1.6.38.41.62.95.62 1.6 0 2.31-1.4 2.82-2.74 2.97.22.19.41.56.41 1.13v1.67c0 .16.11.35.41.28C11.28 11.9 13 9.65 13 7c0-3.31-2.69-6-6-6z"/></svg>
          <input id="contributor-repo-url" type="text" [(ngModel)]="repoUrl" placeholder="github.com/owner/repo (optional)" />
        </div>

        <div class="form-group">
          <label class="form-label" for="contributor-input">Repo Context / README / Issue</label>
          <textarea id="contributor-input" class="form-textarea" [(ngModel)]="contextText"
            placeholder="Paste your README, repo description, or a specific issue you want a contribution guide for..."
            rows="8"></textarea>
        </div>

        <div class="action-row">
          <button id="contributor-submit-btn" class="btn btn-primary" (click)="analyze()" [disabled]="loading || !contextText.trim()">
            <span class="spinner" *ngIf="loading"></span>
            {{ loading ? 'Generating…' : 'Generate Guide' }}
          </button>
          <button id="contributor-clear-btn" class="btn btn-secondary" (click)="clear()" *ngIf="response || contextText">Clear</button>
        </div>
      </div>

      <div class="response-section" *ngIf="response || loading">
        <app-response-panel [response]="response" [loading]="loading"
          emptyTitle="Contribution guide will appear here"
          emptySubtitle="Paste repo context above and click Generate Guide." />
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
export class ContributorGuideComponent {
  contextText = '';
  repoUrl = '';
  response: AnalysisResponse | null = null;
  loading = false;

  constructor(private contributorService: ContributorService) {}

  analyze() {
    if (!this.contextText.trim()) return;
    this.loading = true;
    this.response = null;
    this.contributorService.analyze({ text: this.contextText, repoUrl: this.repoUrl }).subscribe({
      next: (res) => { this.response = res; this.loading = false; },
      error: () => { this.loading = false; },
    });
  }

  clear() { this.contextText = ''; this.response = null; this.repoUrl = ''; }
}
