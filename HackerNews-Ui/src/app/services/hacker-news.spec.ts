import { TestBed } from '@angular/core/testing';
import 'zone.js';
import 'zone.js/testing';
import { HackerNewsService } from './hacker-news';
import { HttpClientTestingModule } from '@angular/common/http/testing';

describe('HackerNews', () => {
  let service: HackerNewsService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
    });
    service = TestBed.inject(HackerNewsService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
