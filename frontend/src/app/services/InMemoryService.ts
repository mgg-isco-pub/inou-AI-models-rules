import { Injectable } from "@angular/core";
import { Observable, delay, of, throwError } from "rxjs";
import { ModelFileDetails } from "../interfaces/ModelFileDetails";
import { ModelRulesService } from "../interfaces/ModelRulesService";

const TRANSVERSAL_MODEL_NAME = 'All Agents';
const TRANSVERSAL_CLASSIFICATION = 'Transversal';

/* Mock of ModelRulesService: keeps data in memory, no HTTP calls */
@Injectable({
    providedIn: 'root'
})
export class InMemoryService implements ModelRulesService {

    private readonly latencyMs = 300;
    private nextId = 1;

    /* files per modelId; transversal files apply to every model */
    private modelFiles = new Map<string, ModelFileDetails[]>();
    private transversalFiles: ModelFileDetails[] = [];

    /* TODO MGG - this files look very artificial, consider adding more realistic mock data */
    constructor() {
        this.transversalFiles.push(this.withId({
            modelName: TRANSVERSAL_MODEL_NAME,
            filePath: 'AGENTS.md',
            classification: TRANSVERSAL_CLASSIFICATION,
            purpose: 'Instrucciones globales y estándares transversales para múltiples agentes.',
            actions: []
        }));
        this.modelFiles.set('gemini', [this.withId({
            modelName: 'Gemini',
            filePath: 'GEMINI.md',
            classification: 'Específico',
            purpose: 'Instrucciones del sistema y restricciones de desarrollo para modelos de la familia Gemini.',
            actions: []
        })]);
    }

    getAllAiModelRules(): Observable<ModelFileDetails[]> {
        return of(structuredClone(this.allFiles())).pipe(delay(this.latencyMs));
    }

    getModelFiles(modelId: string): Observable<ModelFileDetails[]> {
        const files = [...(this.modelFiles.get(modelId) ?? []), ...this.transversalFiles];
        return of(structuredClone(files)).pipe(delay(this.latencyMs));
    }

    /* same rules as the backend: a path is unique, and a path used by another model becomes transversal */
    addModelFile(modelId: string, file: ModelFileDetails): Observable<ModelFileDetails> {
        const transversal = this.transversalFiles.find(f => isSamePath(f.filePath, file.filePath));
        if (transversal) {
            return duplicatePathError(transversal);
        }

        for (const [ownerId, ownerFiles] of this.modelFiles) {
            const existing = ownerFiles.find(f => isSamePath(f.filePath, file.filePath));
            if (!existing) {
                continue;
            }
            if (ownerId === modelId) {
                return duplicatePathError(existing);
            }
            ownerFiles.splice(ownerFiles.indexOf(existing), 1);
            Object.assign(existing, { modelName: TRANSVERSAL_MODEL_NAME, classification: TRANSVERSAL_CLASSIFICATION });
            this.transversalFiles.push(existing);
            return of(structuredClone(existing)).pipe(delay(this.latencyMs));
        }

        const created = this.withId({ ...file });
        const files = this.modelFiles.get(modelId) ?? [];
        files.push(created);
        this.modelFiles.set(modelId, files);
        return of(structuredClone(created)).pipe(delay(this.latencyMs));
    }

    updateModelFile(modelId: string, fileId: string, file: ModelFileDetails): Observable<ModelFileDetails> {
        const files = [...(this.modelFiles.get(modelId) ?? []), ...this.transversalFiles];
        const existing = files.find(f => f.id === fileId);
        if (!existing) {
            return throwError(() => new Error(`File ${fileId} not found for model ${modelId}`));
        }
        const duplicate = this.allFiles().find(f => f.id !== fileId && isSamePath(f.filePath, file.filePath));
        if (duplicate) {
            return duplicatePathError(duplicate);
        }
        Object.assign(existing, file, { id: fileId });
        return of(structuredClone(existing)).pipe(delay(this.latencyMs));
    }

    private allFiles(): ModelFileDetails[] {
        return [...[...this.modelFiles.values()].flat(), ...this.transversalFiles];
    }

    private withId(file: ModelFileDetails): ModelFileDetails {
        return { ...file, id: String(this.nextId++) };
    }
}

function isSamePath(left: string, right: string): boolean {
    return left.trim().toLowerCase() === right.trim().toLowerCase();
}

function duplicatePathError(existing: ModelFileDetails): Observable<never> {
    const message = existing.classification === TRANSVERSAL_CLASSIFICATION
        ? `${existing.filePath} is already shared by all agents.`
        : `${existing.filePath} already exists for ${existing.modelName}.`;
    return throwError(() => new Error(message));
}
