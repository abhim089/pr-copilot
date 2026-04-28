import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AnalysisRequest, AnalysisResponse } from '../models';

@Injectable({ providedIn: 'root' })
export class PrReviewService {
  private readonly url = '/api/pr';
  constructor(private http: HttpClient) {}

  analyze(request: AnalysisRequest): Observable<AnalysisResponse> {
    return this.http.post<AnalysisResponse>(this.url, request);
  }
}
