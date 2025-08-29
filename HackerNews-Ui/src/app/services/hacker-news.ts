import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Story, PagedResult } from '../models/story.model';

@Injectable({
  providedIn: 'root'
})
export class HackerNewsService {
  private readonly baseUrl = 'https://localhost:7024/api/stories';

  constructor(private http: HttpClient) { }

  getNewStories(page: number = 1, pageSize: number = 20, search?: string): Observable<PagedResult<Story>> {
    let params = new HttpParams()
      .set('page', page.toString())
      .set('pageSize', pageSize.toString());

    if (search) {
      params = params.set('search', search);
    }

    return this.http.get<PagedResult<Story>>(`${this.baseUrl}/new`, { params });
  }

  getStory(id: number): Observable<Story> {
    return this.http.get<Story>(`${this.baseUrl}/${id}`);
  }
}
