import { Component, input } from '@angular/core';
import { ModelFileDetails } from '../../interfaces/ModelFileDetails';

@Component({
  imports: [],
  selector: 'app-model-file-row',
  styleUrl: './model-file-row.css',
  templateUrl: './model-file-row.html',
})
export class ModelFileRow {
  file = input.required<ModelFileDetails>();
}
