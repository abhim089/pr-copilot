export interface AnalysisRequest {
  text: string;
  repoUrl?: string;
  fileTree?: string;
  issueNumber?: number;
  prNumber?: number;
  since?: string;  // ISO date string e.g. "2024-01-01" — for release notes
}

export interface TriageResult {
  type: 'bug' | 'feature' | 'question' | 'documentation' | 'enhancement';
  priority: 'low' | 'medium' | 'high' | 'critical';
  labels: string[];
  isDuplicate: boolean;
  relatedIssues: string[];
}

export interface AnalysisResponse {
  summary: string;
  analysis: string;
  recommendations: string;
  confidence: 'high' | 'medium' | 'low';
  confidenceReason: string;
  metadata?: TriageResult | Record<string, unknown>;
}
