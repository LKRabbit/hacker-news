import { ComponentFixture, TestBed } from '@angular/core/testing';
import { StoryListComponent } from './story-list-component';
import { HackerNewsService } from '../../services/hacker-news';
import { Story, PagedResult } from '../../models/story.model';
import { of } from 'rxjs';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

describe('StoryListComponent', () => {
  let component: StoryListComponent;
  let fixture: ComponentFixture<StoryListComponent>;
  let hackerNewsServiceSpy: jasmine.SpyObj<HackerNewsService>;

  const mockStories: PagedResult<Story> = {
    items: [
      {
        id: 1,
        title: 'First story',
        by: 'Alice',
        score: 123,
        descendants: 10,
        hasUrl: true,
        url: 'http://test.com',
        time: Date.now(),
        createdAt: new Date(),
      },
      {
        id: 2,
        title: 'Second story',
        by: 'Bob',
        score: 55,
        descendants: 3,
        hasUrl: false,
        url: '',
        time: Date.now(),
        createdAt: new Date(),
      },
    ],
    page: 1,
    pageSize: 10,
    totalCount: 2,
    totalPages: 1,
    hasNextPage: false,
    hasPreviousPage: false,
  };

  beforeEach(async () => {
    hackerNewsServiceSpy = jasmine.createSpyObj('HackerNewsService', ['getNewStories']);

    hackerNewsServiceSpy.getNewStories.and.callFake((page: number, pageSize: number, search: string) => {
      return of({
        items: mockStories.items,
        page,
        pageSize,
        totalCount: 2,
        totalPages: 1,
        hasNextPage: false,
        hasPreviousPage: false
      } as PagedResult<Story>);
    });

    await TestBed.configureTestingModule({
      imports: [
        StoryListComponent,
        CommonModule,
        FormsModule,
        MatPaginatorModule,
        MatCardModule,
        MatFormFieldModule,
        MatInputModule,
        MatButtonModule,
        MatProgressSpinnerModule,
        NoopAnimationsModule,
      ],
      providers: [{ provide: HackerNewsService, useValue: hackerNewsServiceSpy }],
    }).compileComponents();

    fixture = TestBed.createComponent(StoryListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });


  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load stories on init', () => {
    expect(hackerNewsServiceSpy.getNewStories).toHaveBeenCalledWith(1, 10, '');
    expect(component.stories().length).toBe(2);
  });

  it('should clear search text and reload stories', () => {
    component.searchText = 'Angular';
    component.clearSearch();

    expect(component.searchText).toBe('');
    expect(hackerNewsServiceSpy.getNewStories).toHaveBeenCalled();
  });

  it('should update pagination and reload stories', () => {
    const event = { pageIndex: 1, pageSize: 20, length: 2 } as any;

    component.onPageChange(event);
    fixture.detectChanges();

    expect(component.page()).toBe(2);
    expect(component.pageSize()).toBe(20);
    expect(hackerNewsServiceSpy.getNewStories).toHaveBeenCalledWith(2, 20, '');
  });

  it('should update stories when search is entered', () => {
    component.searchText = 'Angular';
    component.loadStories();
    fixture.detectChanges();

    expect(hackerNewsServiceSpy.getNewStories).toHaveBeenCalledWith(1, 10, 'Angular');
    expect(component.stories().length).toBe(2);
  });

  it('should show and hide loading signal correctly', () => {
    component.loading.set(true);
    expect(component.loading()).toBeTrue();

    component.loading.set(false);
    expect(component.loading()).toBeFalse();
  });
});