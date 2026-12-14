import { Observable } from "rxjs";
import { ModelFileDetails } from "./ModelFileDetails";

export interface ModelRulesService {

  /* GET /api/files: files of every model (specific + transversal) */
  getAllAiModelRules(): Observable<ModelFileDetails[]>;

  /* GET /api/models/{modelId}/files */
  getModelFiles(modelId: string): Observable<ModelFileDetails[]>;

  /* POST /api/models/{modelId}/files */
  addModelFile(modelId: string, file: ModelFileDetails): Observable<ModelFileDetails>;

  /* PUT /api/models/{modelId}/files/{fileId} */
  updateModelFile(modelId: string, fileId: string, file: ModelFileDetails): Observable<ModelFileDetails>;
}