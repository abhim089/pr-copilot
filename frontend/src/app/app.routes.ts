import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'triage',
    pathMatch: 'full',
  },
  {
    path: 'triage',
    loadComponent: () =>
      import('./features/issue-triage/issue-triage.component').then(
        (m) => m.IssueTriageComponent
      ),
  },
  {
    path: 'bug',
    loadComponent: () =>
      import('./features/bug-reproduction/bug-reproduction.component').then(
        (m) => m.BugReproductionComponent
      ),
  },
  {
    path: 'codebase',
    loadComponent: () =>
      import('./features/codebase-grounding/codebase-grounding.component').then(
        (m) => m.CodebaseGroundingComponent
      ),
  },
  {
    path: 'pr',
    loadComponent: () =>
      import('./features/pr-review/pr-review.component').then(
        (m) => m.PrReviewComponent
      ),
  },
  {
    path: 'contributor',
    loadComponent: () =>
      import('./features/contributor-guide/contributor-guide.component').then(
        (m) => m.ContributorGuideComponent
      ),
  },
  {
    path: 'release-notes',
    loadComponent: () =>
      import('./features/release-notes/release-notes.component').then(
        (m) => m.ReleaseNotesComponent
      ),
  },
  {
    path: 'onboarding',
    loadComponent: () =>
      import('./features/onboarding/onboarding.component').then(
        (m) => m.OnboardingComponent
      ),
  },
  { path: '**', redirectTo: 'triage' },
];
