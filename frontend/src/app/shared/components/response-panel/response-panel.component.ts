import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AnalysisResponse, TriageResult } from '../../../core/models';

@Component({
  selector: 'app-response-panel',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="response-panel" *ngIf="response">
      <!-- Triage Card (if metadata present) -->
      <div class="triage-card" *ngIf="triageMeta">
        <div class="triage-row">
          <span class="triage-label">Type</span>
          <span class="badge" [ngClass]="'badge-' + triageMeta.type">{{ triageMeta.type }}</span>
        </div>
        <div class="triage-row">
          <span class="triage-label">Priority</span>
          <span class="badge" [ngClass]="'badge-' + triageMeta.priority">{{ triageMeta.priority }}</span>
        </div>
        <div class="triage-row" *ngIf="triageMeta.labels?.length">
          <span class="triage-label">Labels</span>
          <div class="label-list">
            <span class="tag" *ngFor="let label of triageMeta.labels">{{ label }}</span>
          </div>
        </div>
        <div class="triage-row" *ngIf="triageMeta.isDuplicate">
          <span class="triage-label">Duplicate</span>
          <span class="badge badge-bug">⚠ Possible Duplicate</span>
        </div>
        <div class="triage-row" *ngIf="triageMeta.relatedIssues?.length">
          <span class="triage-label">Related</span>
          <span class="related-issues">{{ triageMeta.relatedIssues.join(', ') }}</span>
        </div>
      </div>

      <!-- Summary -->
      <div class="response-section">
        <div class="response-section-title">Summary</div>
        <div class="response-body" [innerHTML]="renderMarkdown(response.summary)"></div>
      </div>

      <!-- Analysis -->
      <div class="response-section">
        <div class="response-section-title">Analysis</div>
        <div class="response-body" [innerHTML]="renderMarkdown(response.analysis)"></div>
      </div>

      <!-- Recommendations -->
      <div class="response-section">
        <div class="response-section-title">Recommendations</div>
        <div class="response-body" [innerHTML]="renderMarkdown(response.recommendations)"></div>
      </div>

      <!-- Confidence -->
      <div class="confidence-bar" [ngClass]="'confidence-' + response.confidence">
        <div class="confidence-dot"></div>
        <span class="confidence-level">Confidence: <strong>{{ response.confidence | titlecase }}</strong></span>
        <span class="confidence-reason">— {{ response.confidenceReason }}</span>
      </div>
    </div>

    <!-- Skeleton Loader -->
    <div class="skeleton-panel" *ngIf="loading">
      <div class="skeleton skeleton-line w-60"></div>
      <div class="skeleton skeleton-line w-full"></div>
      <div class="skeleton skeleton-line w-80"></div>
      <div class="skeleton skeleton-line w-full" style="margin-top:16px"></div>
      <div class="skeleton skeleton-line w-60"></div>
      <div class="skeleton skeleton-line w-80"></div>
    </div>

    <!-- Placeholder -->
    <div class="placeholder-state" *ngIf="!response && !loading">
      <div class="placeholder-icon">
        <svg width="48" height="48" viewBox="0 0 48 48" fill="none">
          <circle cx="24" cy="24" r="22" stroke="url(#ph)" stroke-width="1.5" stroke-dasharray="4 3"/>
          <path d="M16 24l6 6 10-12" stroke="url(#ph)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
          <defs><linearGradient id="ph" x1="0" y1="0" x2="48" y2="48" gradientUnits="userSpaceOnUse"><stop stop-color="#6366f1"/><stop offset="1" stop-color="#8b5cf6"/></linearGradient></defs>
        </svg>
      </div>
      <p class="placeholder-title">{{ emptyTitle }}</p>
      <p class="placeholder-sub">{{ emptySubtitle }}</p>
    </div>
  `,
  styles: [`
    .response-panel { display: flex; flex-direction: column; gap: 20px; animation: fadeInUp 0.35s ease both; }
    .triage-card {
      display: flex; flex-direction: column; gap: 10px;
      padding: 16px; background: var(--bg-glass);
      border: 1px solid var(--border-subtle); border-radius: var(--radius-md);
    }
    .triage-row { display: flex; align-items: center; gap: 12px; flex-wrap: wrap; }
    .triage-label { font-size: 0.75rem; font-weight: 700; text-transform: uppercase; letter-spacing: 0.06em; color: var(--text-muted); min-width: 72px; }
    .label-list { display: flex; gap: 6px; flex-wrap: wrap; }
    .tag { padding: 2px 8px; background: var(--bg-tertiary); border: 1px solid var(--border-subtle); border-radius: var(--radius-full); font-size: 0.72rem; color: var(--text-secondary); }
    .related-issues { font-family: var(--font-mono); font-size: 0.8rem; color: var(--text-link); }
    .skeleton-panel { display: flex; flex-direction: column; gap: 8px; }
    .confidence-level { font-size: 0.8rem; color: var(--text-secondary); }
    .confidence-reason { font-size: 0.78rem; color: var(--text-muted); }
  `],
})
export class ResponsePanelComponent {
  @Input() response: AnalysisResponse | null = null;
  @Input() loading = false;
  @Input() emptyTitle = 'Ready to assist';
  @Input() emptySubtitle = 'Paste content above and run an action.';

  get triageMeta(): TriageResult | null {
    if (this.response?.metadata && 'type' in this.response.metadata) {
      return this.response.metadata as TriageResult;
    }
    return null;
  }

  /** Lightweight markdown → HTML: bold, italic, headers, bullets, numbered lists, code. */
  renderMarkdown(text: string): string {
    if (!text) return '';
    return text
      // Code blocks
      .replace(/```[\s\S]*?```/g, m => `<pre><code>${m.slice(3, -3).replace(/^\w*\n/, '')}</code></pre>`)
      // Inline code
      .replace(/`([^`]+)`/g, '<code>$1</code>')
      // Bold
      .replace(/\*\*([^*]+)\*\*/g, '<strong>$1</strong>')
      // Italic
      .replace(/\*([^*]+)\*/g, '<em>$1</em>')
      // H2/H3 headers
      .replace(/^### (.+)$/gm, '<h3>$1</h3>')
      .replace(/^## (.+)$/gm, '<h2>$1</h2>')
      // Numbered list items
      .replace(/^(\d+)\. (.+)$/gm, '<li>$2</li>')
      // Bullet list items
      .replace(/^[•\-\*] (.+)$/gm, '<li>$1</li>')
      // Wrap consecutive <li> in <ul>
      .replace(/(<li>.*<\/li>\n?)+/g, m => `<ul>${m}</ul>`)
      // Line breaks
      .replace(/\n\n/g, '</p><p>')
      .replace(/\n/g, '<br>');
  }
}
