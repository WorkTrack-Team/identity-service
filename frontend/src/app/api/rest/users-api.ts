import { apiClient } from './client';
import type { BackendPaginatedResponse } from './types';
import { adaptPaginatedResponse } from './types';

export interface UserDto {
  id: string;
  tenantId: string;
  email: string;
  firstName: string;
  lastName: string;
  keycloakUserId?: string;
  isActive: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface CreateUserRequest {
  tenantId: string;
  email: string;
  firstName: string;
  lastName: string;
  keycloakUserId?: string;
}

export interface UpdateUserRequest {
  email?: string;
  firstName?: string;
  lastName?: string;
  isActive?: boolean;
}

export interface GetUsersParams {
  pageNumber?: number; // Backend expects pageNumber (starts from 1)
  pageSize?: number;
  // Note: search, roleId, isActive are not supported by backend yet
  // tenantId is sent via X-Tenant-Id header
}

export const usersApi = {
  getUsers: async (params?: GetUsersParams) => {
    const response = await apiClient.get<BackendPaginatedResponse<UserDto>>('/api/v1/users', {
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

  getUser: (userId: string) =>
    apiClient.get<UserDto>(`/api/v1/users/${userId}`),

  createUser: (data: CreateUserRequest) =>
    apiClient.post<UserDto>('/api/v1/users', data),

  updateUser: (userId: string, data: UpdateUserRequest) =>
    apiClient.put<UserDto>(`/api/v1/users/${userId}`, data),

  deleteUser: (userId: string) =>
    apiClient.delete(`/api/v1/users/${userId}`),

  assignRole: (userId: string, roleId: string) =>
    apiClient.post(`/api/v1/users/${userId}/roles/${roleId}`),

  removeRole: (userId: string, roleId: string) =>
    apiClient.delete(`/api/v1/users/${userId}/roles/${roleId}`),

  getUserRoles: (userId: string) =>
    apiClient.get(`/api/v1/users/${userId}/roles`),

  getUserPermissions: (userId: string) =>
    apiClient.get(`/api/v1/users/${userId}/permissions`),
};
