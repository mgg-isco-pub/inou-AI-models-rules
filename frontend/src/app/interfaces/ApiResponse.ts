/* Envelope returned by every backend endpoint (backend/models/ApiResponse.cs) */
export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data?: T;
}
