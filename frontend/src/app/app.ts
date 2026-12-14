import { Component, signal } from '@angular/core';
import { TableModelsRules } from './components/table-models-rules/table-models-rules';
import { TableHeaderActions } from './components/table-header-actions/table-header-actions';

@Component({
  imports: [TableModelsRules, TableHeaderActions],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('frontend');
}
