import { apiClient } from './client';
import type { BackendPaginatedResponse } from './types';
import { adaptPaginatedResponse } from './types';

export interface PermissionDto {
  id: string;
  tenantId: string;
  resource: string;
  action: string;
  field?: string;
  description?: string;
  createdAt: string;
  updatedAt: string;
}

export interface CreatePermissionRequest {
  tenantId: string;
  resource: string;
  action: string;
  field?: string;
  description?: string;
}

export interface UpdatePermissionRequest {
  resource?: string;
  action?: string;
  field?: string;
  description?: string;
}

export interface PermissionMatrixRequest {
  userId?: string;
  roleIds?: string[];
  includeFieldPermissions?: boolean;
}

export interface PermissionMatrixResponse {
  permissions: Array<{
    resource: string;
    action: string;
    field?: string;
    allowed: boolean;
    reason?: string;
  }>;
}

export interface SimulateAccessRequest {
  tenantId: string;
  userId?: string;
  roleIds?: string[];
  resource: string;
  action: string;
  field?: string;
}

export interface SimulateAccessResponse {
  isAllowed: boolean;
  reason?: string;
  effectivePermissions: string[];
}

export interface GetPermissionsParams {
  pageNumber?: number; // Backend expects pageNumber (starts from 1)
  pageSize?: number;
  // Note: search, resource, action are not supported by backend yet
  // tenantId is sent via X-Tenant-Id header
}

export const permissionsApi = {
  getPermissions: async (params?: GetPermissionsParams) => {
    const response = await apiClient.get<BackendPaginatedResponse<PermissionDto>>('/api/v1/permissions', {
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

  getPermission: (permissionId: string) =>
    apiClient.get<PermissionDto>(`/api/v1/permissions/${permissionId}`),

  createPermission: (data: CreatePermissionRequest) =>
    apiClient.post<PermissionDto>('/api/v1/permissions', data),

  updatePermission: (permissionId: string, data: UpdatePermissionRequest) =>
    apiClient.put<PermissionDto>(`/api/v1/permissions/${permissionId}`, data),

  deletePermission: (permissionId: string) =>
    apiClient.delete(`/api/v1/permissions/${permissionId}`),

  getPermissionMatrix: (data: PermissionMatrixRequest) =>
    apiClient.post<PermissionMatrixResponse>('/api/v1/permissions/matrix', data),

  simulateAccess: (data: SimulateAccessRequest) =>
    apiClient.post<SimulateAccessResponse>('/api/v2/rbac/simulate', data),
};
