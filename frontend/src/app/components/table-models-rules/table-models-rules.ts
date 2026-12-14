import { Component, inject, signal } from '@angular/core';
import { ModelFileRow } from '../model-file-row/model-file-row';
import { ModelRulesServiceToken } from '../../services/ModelRulesServiceToken';
import { ModelFileDetails } from '../../interfaces/ModelFileDetails';

@Component({
  imports: [ModelFileRow],
  selector: 'app-table-models-rules',
  styleUrl: './table-models-rules.css',
  templateUrl: './table-models-rules.html',
})
export class TableModelsRules {
  private rules = inject(ModelRulesServiceToken);

  readonly tableHeaders = ['Modelo AI', 'Archivo a Revisar', 'Clasificación', 'Propósito / Descripción', 'Acciones'];

  readonly files = signal<ModelFileDetails[]>([]);

  constructor() {
    this.reload();
  }

  reload(): void {
    this.rules.getAllAiModelRules().subscribe({
      next: files => this.files.set(files),
      error: error => console.error('Error loading model files:', error)
    });
  }
}
