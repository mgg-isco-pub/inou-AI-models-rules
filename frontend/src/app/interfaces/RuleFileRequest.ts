/* Payload for POST / PUT rule files (backend/models/AiModelRuleFileRequest.cs) */
export interface RuleFileRequest {
  path: string;
  classification: string;
  category: string;
  purpose: string;
}
