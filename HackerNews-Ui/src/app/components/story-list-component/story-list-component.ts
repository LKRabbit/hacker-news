import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatButtonModule } from '@angular/material/button';
import { FormsModule } from '@angular/forms';
import { HackerNewsService } from '../../services/hacker-news';
import { Story, PagedResult } from '../../models/story.model';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

@Component({
  selector: 'app-story-list',
  imports: [
    CommonModule,
    MatCardModule,
    MatPaginatorModule,
    MatInputModule,
    MatFormFieldModule,
    MatButtonModule,
    MatProgressSpinnerModule,
    FormsModule,
  ],
  templateUrl: './story-list-component.html',
  styleUrl: './story-list-component.css',
})
export class StoryListComponent {
  private newsService = inject(HackerNewsService);

  stories = signal<Story[]>([]);
  loading = signal<boolean>(false);
  page = signal<number>(1);
  pageSize = signal<number>(10);
  totalCount = signal<number>(0);
  searchText = '';

  ngOnInit() {
    this.loadStories();
  }

  loadStories() {
    this.loading.set(true);
    this.newsService.getNewStories(this.page(), this.pageSize(), this.searchText).subscribe(
      (result: PagedResult<Story>) => {
        this.stories.set(result.items);
        this.totalCount.set(result.totalCount);
        this.page.set(result.page);
        this.pageSize.set(result.pageSize);
        this.loading.set(false);
      },
      () => {
        this.loading.set(false);
      }
    );
  }

  onPageChange(event: PageEvent) {
    this.page.set(event.pageIndex + 1);
    this.pageSize.set(event.pageSize);
    this.loadStories();
  }

  clearSearch() {
    this.searchText = '';
    this.page.set(1);
    this.loadStories();
  }
}
