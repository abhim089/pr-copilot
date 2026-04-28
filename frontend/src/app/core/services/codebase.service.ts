import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AnalysisRequest, AnalysisResponse } from '../models';

@Injectable({ providedIn: 'root' })
export class CodebaseService {
  private readonly url = '/api/codebase';
  constructor(private http: HttpClient) {}

  analyze(request: AnalysisRequest): Observable<AnalysisResponse> {
    return this.http.post<AnalysisResponse>(this.url, request);
  }
}
