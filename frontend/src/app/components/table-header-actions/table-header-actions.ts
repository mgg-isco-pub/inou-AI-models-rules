import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ModelFileDetails } from '../../interfaces/ModelFileDetails';
import { ModelRulesServiceToken } from '../../services/ModelRulesServiceToken';
import { UtilService } from '../../services/util.service';

@Component({
  standalone: true,
  imports: [FormsModule],
  selector: 'app-table-header-actions',
  styleUrl: './table-header-actions.css',
  templateUrl: './table-header-actions.html',
})
export class TableHeaderActions {
  private readonly rulesService = inject(ModelRulesServiceToken);
  private readonly utilService: UtilService = inject(UtilService);

  readonly addRule = output<void>();
  readonly filterChange = output<string>();
  readonly clearFilter = output<void>();

  readonly errorMessage = signal<string | null>(null);

  readonly isAddRuleFormVisible = signal<boolean>(false);
  readonly filterModel = signal<string>('All Models');
  readonly model = signal<string>('Claude');
  readonly filePath = signal<string>('');
  readonly purpose = signal<string>('');

  onAddRule(): void {
    this.errorMessage.set(null);
    this.isAddRuleFormVisible.set(true);
  }

  onFilterModelChange(selectedModel: string): void {
    console.log(`Model filter changed to: ${selectedModel}`);
    this.filterModel.set(selectedModel);
    this.filterChange.emit(selectedModel);
  }

  onClearFilters(): void {
    this.filterModel.set('All Models');
    this.clearFilter.emit();
  }

  submitRule(): void {
    this.errorMessage.set(null);

    const filePath = this.filePath().trim();
    const purpose = this.purpose().trim();

    if (!filePath) {
      this.errorMessage.set('FilePath is required.');
      return;
    }

    if (!this.utilService.isValidFilePath(filePath)) {
      this.errorMessage.set('FilePath must be a valid file path containing "/" or "\\".');
      return;
    }

    if (!this.utilService.isValidPurpose(purpose)) {
      this.errorMessage.set('Purpose must be at least 10 characters long.');
      return;
    }

    const selectedModel = this.model();
    const isTransversal = selectedModel === 'All Models';
    const modelId = isTransversal ? 'all' : selectedModel.toLowerCase();

    const ruleFile: ModelFileDetails = {
      modelName: selectedModel,
      filePath,
      classification: isTransversal ? 'Transversal' : 'Específico',
      purpose,
      actions: [],
    };

    this.rulesService.addModelFile(modelId, ruleFile).subscribe({
      next: (response) => {
        console.log('Model file added successfully:', response);
        this.model.set('Claude');
        this.filePath.set('');
        this.purpose.set('');
        this.isAddRuleFormVisible.set(false);
        this.addRule.emit();
      },
      error: (error) => {
        if (!(error instanceof HttpErrorResponse && error.status === 409)) {
          console.error('Error adding model file:', error);
        }
        this.errorMessage.set(toErrorMessage(error));
      },
    });
  }
}

/* the backend sends an ApiResponse with a message (e.g. 409 duplicate path); the in-memory mock throws an Error */
function toErrorMessage(error: unknown): string {
  let err: string = '';

  if (error instanceof HttpErrorResponse) {
    err = error.error?.message ?? error.message;
  } else if (error instanceof Error) {
    err = error.message;
  } else {
    err = 'Unexpected error adding the rule.';
  }

  return err;
}