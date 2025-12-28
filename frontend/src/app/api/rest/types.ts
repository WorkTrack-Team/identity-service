// Backend response structure (camelCase from JSON)
export interface BackendPaginatedResponse<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage?: boolean;
  hasNextPage?: boolean;
}

// Frontend normalized structure
export interface PaginatedResponse<T> {
  items: T[];
  total: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

// Adapter function to convert backend response to frontend format
export function adaptPaginatedResponse<T>(
  backendResponse: BackendPaginatedResponse<T>
): PaginatedResponse<T> {
  return {
    items: backendResponse.items,
    total: backendResponse.totalCount,
    page: backendResponse.pageNumber,
    pageSize: backendResponse.pageSize,
    totalPages: backendResponse.totalPages,
  };
}
