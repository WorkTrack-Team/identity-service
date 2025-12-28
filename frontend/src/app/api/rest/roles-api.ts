import { apiClient } from './client';
import type { BackendPaginatedResponse } from './types';
import { adaptPaginatedResponse } from './types';

export interface RoleDto {
  id: string;
  tenantId: string;
  name: string;
  description?: string;
  isSystem: boolean;
  permissionIds: string[];
  createdAt: string;
  updatedAt: string;
}

export interface CreateRoleRequest {
  tenantId: string;
  name: string;
  description?: string;
  isSystem?: boolean;
  permissionIds: string[];
}

export interface UpdateRoleRequest {
  name?: string;
  description?: string;
  permissionIds?: string[];
}

export interface GetRolesParams {
  pageNumber?: number; // Backend expects pageNumber (starts from 1)
  pageSize?: number;
  // Note: search, isSystem are not supported by backend yet
  // tenantId is sent via X-Tenant-Id header
}

export const rolesApi = {
  getRoles: async (params?: GetRolesParams) => {
    const response = await apiClient.get<BackendPaginatedResponse<RoleDto>>('/api/v1/roles', {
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

  getRole: (roleId: string) =>
    apiClient.get<RoleDto>(`/api/v1/roles/${roleId}`),

  createRole: (data: CreateRoleRequest) =>
    apiClient.post<RoleDto>('/api/v1/roles', data),

  updateRole: (roleId: string, data: UpdateRoleRequest) =>
    apiClient.put<RoleDto>(`/api/v1/roles/${roleId}`, data),

  deleteRole: (roleId: string) =>
    apiClient.delete(`/api/v1/roles/${roleId}`),

  getRolePermissions: (roleId: string) =>
    apiClient.get<string[]>(`/api/v1/roles/${roleId}/permissions`),

  addPermission: (roleId: string, permissionId: string) =>
    apiClient.post<RoleDto>(`/api/v1/roles/${roleId}/permissions/${permissionId}`),

  removePermission: (roleId: string, permissionId: string) =>
    apiClient.delete<RoleDto>(`/api/v1/roles/${roleId}/permissions/${permissionId}`),
};
