import { apiClient } from './client';
import type { BackendPaginatedResponse } from './types';
import { adaptPaginatedResponse } from './types';

export interface AuditLogDto {
  id: string;
  tenantId: string;
  userId?: string;
  userName?: string;
  action: string;
  resourceType: string;
  resourceId?: string;
  changes?: Record<string, any>;
  ipAddress?: string;
  userAgent?: string;
  timestamp: string;
}

export interface GetAuditLogsParams {
  pageNumber?: number; // Backend expects pageNumber (starts from 1)
  pageSize?: number;
  search?: string;
  userId?: string;
  action?: string;
  resourceType?: string;
  startDate?: string;
  endDate?: string;
  // Note: tenantId is sent via X-Tenant-Id header
}

export const auditApi = {
  getAuditLogs: async (params?: GetAuditLogsParams) => {
    const response = await apiClient.get<BackendPaginatedResponse<AuditLogDto>>('/api/v1/audit', {
      params: {
        pageNumber: params?.pageNumber || 1,
        pageSize: params?.pageSize || 20,
      },
    });
    return {
      ...response,
      data: adaptPaginatedResponse(response.data),
    };
  },

  getAuditLog: (logId: string) =>
    apiClient.get<AuditLogDto>(`/api/v1/audit/${logId}`),

  exportAuditLogs: (params?: GetAuditLogsParams) =>
    apiClient.get<Blob>('/api/v1/audit/export', {
      params,
      responseType: 'blob',
    }),
};
