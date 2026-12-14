/* Rule file as returned by the backend (backend/models/AiModelRuleFile.cs) */
export interface RuleFile {
  fileId: string;
  modelId: string;
  path: string;
  classification: string;
  category: string;
  purpose: string;
}
