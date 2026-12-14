import { HttpClient } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";
import { Observable, map } from "rxjs";
import { ApiResponse } from "../interfaces/ApiResponse";
import { RuleFile } from "../interfaces/RuleFile";
import { RuleFileRequest } from "../interfaces/RuleFileRequest";
import { ModelFileDetails } from "../interfaces/ModelFileDetails";
import { ModelRulesService } from "../interfaces/ModelRulesService";
import { ConfigService } from "./ConfigService";

@Injectable({
    providedIn: 'root'
})
export class HttpModelRulesService implements ModelRulesService {

    private http = inject(HttpClient);
    private config = inject(ConfigService);

    getAllAiModelRules(): Observable<ModelFileDetails[]> {
        return this.http.get<ApiResponse<RuleFile[]>>(this.config.allFilesUrl())
            .pipe(map(response => (response.data ?? []).map(toDetails)));
    }

    getModelFiles(modelId: string): Observable<ModelFileDetails[]> {
        return this.http.get<ApiResponse<RuleFile[]>>(this.config.modelFilesUrl(modelId))
            .pipe(map(response => (response.data ?? []).map(toDetails)));
    }

    addModelFile(modelId: string, file: ModelFileDetails): Observable<ModelFileDetails> {
        return this.http.post<ApiResponse<RuleFile>>(this.config.modelFilesUrl(modelId), toRequest(file))
            .pipe(map(response => toDetails(response.data!)));
    }

    updateModelFile(modelId: string, fileId: string, file: ModelFileDetails): Observable<ModelFileDetails> {
        return this.http.put<ApiResponse<RuleFile>>(this.config.modelFileUrl(modelId, fileId), toRequest(file))
            .pipe(map(response => toDetails(response.data!)));
    }
}

function toDetails(file: RuleFile): ModelFileDetails {
    return {
        id: file.fileId,
        modelName: file.modelId,
        filePath: file.path,
        classification: file.classification,
        purpose: file.purpose,
        actions: []
    };
}

function toRequest(file: ModelFileDetails): RuleFileRequest {
    return {
        path: file.filePath,
        classification: file.classification,
        category: '',
        purpose: file.purpose
    };
}
