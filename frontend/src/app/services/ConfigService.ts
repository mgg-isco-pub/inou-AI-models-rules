import { Injectable } from "@angular/core";

@Injectable({
    providedIn: 'root'
})
export class ConfigService {

    /* true: use InMemoryService instead of calling the backend */
    readonly useMockData: boolean = false;

    readonly backendURL: string = "http://localhost:5000";

    /* GET /api/files */
    allFilesUrl(): string {
        return `${this.backendURL}/api/files`;
    }

    /* GET / POST /api/models/{modelId}/files */
    modelFilesUrl(modelId: string): string {
        return `${this.backendURL}/api/models/${encodeURIComponent(modelId)}/files`;
    }

    /* PUT /api/models/{modelId}/files/{fileId} */
    modelFileUrl(modelId: string, fileId: string): string {
        return `${this.modelFilesUrl(modelId)}/${encodeURIComponent(fileId)}`;
    }
}