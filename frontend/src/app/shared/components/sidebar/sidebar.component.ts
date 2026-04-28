import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  template: `
    <aside class="sidebar">
      <div class="sidebar-header">
        <div class="logo">
          <svg width="28" height="28" viewBox="0 0 28 28" fill="none">
            <circle cx="14" cy="14" r="13" stroke="url(#lg)" stroke-width="2"/>
            <path d="M8 14l4 4 8-8" stroke="url(#lg)" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"/>
            <defs>
              <linearGradient id="lg" x1="0" y1="0" x2="28" y2="28" gradientUnits="userSpaceOnUse">
                <stop stop-color="#6366f1"/><stop offset="1" stop-color="#8b5cf6"/>
              </linearGradient>
            </defs>
          </svg>
          <span class="logo-text">PR Copilot</span>
        </div>
        <span class="logo-badge">AI</span>
      </div>

      <div class="nav-section-label">Actions</div>
      <nav class="sidebar-nav">
        <a routerLink="/triage" routerLinkActive="active" id="nav-triage" class="nav-item">
          <svg width="16" height="16" viewBox="0 0 16 16" fill="none"><circle cx="8" cy="8" r="6.5" stroke="currentColor" stroke-width="1.3"/><path d="M5.5 8.5l2 2 3-4" stroke="currentColor" stroke-width="1.3" stroke-linecap="round" stroke-linejoin="round"/></svg>
          Issue Triage
        </a>
        <a routerLink="/bug" routerLinkActive="active" id="nav-bug" class="nav-item">
          <svg width="16" height="16" viewBox="0 0 16 16" fill="none"><circle cx="8" cy="9" r="4" stroke="currentColor" stroke-width="1.2"/><path d="M8 5V2M5 3.5L3 2M11 3.5L13 2M4 7H2M14 7h-2M4 11H2M14 11h-2" stroke="currentColor" stroke-width="1.2" stroke-linecap="round"/></svg>
          Bug Reproduction
        </a>
        <a routerLink="/codebase" routerLinkActive="active" id="nav-codebase" class="nav-item">
          <svg width="16" height="16" viewBox="0 0 16 16" fill="none"><rect x="1" y="3" width="14" height="10" rx="1" stroke="currentColor" stroke-width="1.2"/><path d="M5 7l-2 2 2 2M11 7l2 2-2 2M8.5 6l-1 5" stroke="currentColor" stroke-width="1.2" stroke-linecap="round"/></svg>
          Codebase Grounding
        </a>
        <a routerLink="/pr" routerLinkActive="active" id="nav-pr" class="nav-item">
          <svg width="16" height="16" viewBox="0 0 16 16" fill="none"><circle cx="4" cy="4" r="1.8" stroke="currentColor" stroke-width="1.2"/><circle cx="4" cy="12" r="1.8" stroke="currentColor" stroke-width="1.2"/><circle cx="12" cy="4" r="1.8" stroke="currentColor" stroke-width="1.2"/><path d="M4 5.8v4.4M5.8 4h2.5a2 2 0 012 2v2" stroke="currentColor" stroke-width="1.2" stroke-linecap="round"/></svg>
          PR Review
        </a>
        <a routerLink="/contributor" routerLinkActive="active" id="nav-contributor" class="nav-item">
          <svg width="16" height="16" viewBox="0 0 16 16" fill="none"><circle cx="6" cy="5" r="2.5" stroke="currentColor" stroke-width="1.2"/><path d="M2 13c0-2.21 1.79-4 4-4s4 1.79 4 4" stroke="currentColor" stroke-width="1.2" stroke-linecap="round"/><path d="M11 7l1.5 1.5L15 6" stroke="currentColor" stroke-width="1.2" stroke-linecap="round" stroke-linejoin="round"/></svg>
          Contributor Guide
        </a>
      </nav>

      <div class="nav-section-label" style="margin-top:12px">Automate</div>
      <nav class="sidebar-nav">
        <a routerLink="/release-notes" routerLinkActive="active" id="nav-release-notes" class="nav-item">
          <svg width="16" height="16" viewBox="0 0 16 16" fill="none"><rect x="2" y="2" width="12" height="12" rx="1.5" stroke="currentColor" stroke-width="1.2"/><path d="M5 6h6M5 8.5h4M5 11h3" stroke="currentColor" stroke-width="1.2" stroke-linecap="round"/></svg>
          Release Notes
        </a>
        <a routerLink="/onboarding" routerLinkActive="active" id="nav-onboarding" class="nav-item">
          <svg width="16" height="16" viewBox="0 0 16 16" fill="none"><path d="M8 2l1.5 3 3.5.5-2.5 2.5.5 3.5L8 10l-3 1.5.5-3.5L3 5.5 6.5 5z" stroke="currentColor" stroke-width="1.2" stroke-linejoin="round"/></svg>
          Onboarding
        </a>
      </nav>

      <div class="sidebar-footer">
        <div class="footer-info">
          <span class="footer-dot"></span>
          <span class="footer-text">Powered by Nemotron-Super</span>
        </div>
      </div>
    </aside>
  `,
  styles: [`
    .sidebar {
      width: 220px;
      min-width: 220px;
      background: var(--bg-secondary);
      border-right: 1px solid var(--border-subtle);
      display: flex;
      flex-direction: column;
      height: 100vh;
      overflow-y: auto;
    }
    .sidebar-header {
      padding: 20px 16px 16px;
      border-bottom: 1px solid var(--border-subtle);
      display: flex;
      align-items: center;
      justify-content: space-between;
    }
    .logo { display: flex; align-items: center; gap: 10px; }
    .logo-text { font-size: 0.95rem; font-weight: 700; color: var(--text-primary); }
    .logo-badge {
      font-size: 0.6rem; font-weight: 800; letter-spacing: 0.08em;
      background: var(--brand-gradient); color: #fff;
      padding: 2px 6px; border-radius: var(--radius-full);
    }
    .nav-section-label {
      font-size: 0.68rem; font-weight: 700; text-transform: uppercase;
      letter-spacing: 0.1em; color: var(--text-muted);
      padding: 20px 16px 6px;
    }
    .sidebar-nav { display: flex; flex-direction: column; gap: 2px; padding: 0 8px; }
    .nav-item {
      display: flex; align-items: center; gap: 10px;
      padding: 9px 10px; border-radius: var(--radius-md);
      font-size: 0.85rem; font-weight: 500; color: var(--text-secondary);
      text-decoration: none; transition: all var(--transition-fast);
      cursor: pointer;
    }
    .nav-item:hover { background: var(--bg-glass); color: var(--text-primary); text-decoration: none; }
    .nav-item svg { flex-shrink: 0; opacity: 0.7; }
    .nav-item.active {
      background: var(--brand-gradient-subtle);
      color: var(--brand-primary);
      border: 1px solid var(--border-emphasis);
    }
    .nav-item.active svg { opacity: 1; }
    .sidebar-footer {
      margin-top: auto;
      padding: 16px;
      border-top: 1px solid var(--border-subtle);
    }
    .footer-info { display: flex; align-items: center; gap: 8px; }
    .footer-dot { width: 6px; height: 6px; border-radius: 50%; background: #34d399; flex-shrink: 0; }
    .footer-text { font-size: 0.72rem; color: var(--text-muted); }
  `],
})
export class SidebarComponent {}
