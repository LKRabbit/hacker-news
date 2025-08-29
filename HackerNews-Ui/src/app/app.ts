import { Component } from '@angular/core';
import { MatToolbarModule } from '@angular/material/toolbar';
import { StoryListComponent } from './components/story-list-component/story-list-component';

@Component({
  selector: 'app-root',
  imports: [StoryListComponent, MatToolbarModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
}
