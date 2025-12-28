import { apiClient } from './client';
import type { BackendPaginatedResponse } from './types';
import { adaptPaginatedResponse } from './types';

export interface TenantDto {
  id: string;
  name: string;
  slug: string;
  domain?: string;
  contactEmail?: string;
  isActive: boolean;
  settings?: Record<string, any>;
  createdAt: string;
  updatedAt: string;
}

export interface CreateTenantRequest {
  name: string;
  slug: string;
  domain?: string;
  contactEmail?: string;
  settings?: Record<string, any>;
}

export interface UpdateTenantRequest {
  name?: string;
  domain?: string;
  contactEmail?: string;
  isActive?: boolean;
  settings?: Record<string, any>;
}

export interface RegisterTenantRequest {
  name: string;
  slug: string;
  domain?: string;
  contactEmail: string;
  adminUser: {
    email: string;
    firstName: string;
    lastName: string;
    password: string;
  };
  settings?: {
    enableDemoData?: boolean;
    enableAutomation?: boolean;
    enableNotifications?: boolean;
  };
}

export interface GetTenantsParams {
  pageNumber?: number; // Backend expects pageNumber (starts from 1)
  pageSize?: number;
  // Note: search, isActive are not supported by backend yet
}

export const tenantsApi = {
  getTenants: async (params?: GetTenantsParams) => {
    const response = await apiClient.get<BackendPaginatedResponse<TenantDto>>('/api/v1/tenants', {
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

  getTenant: (tenantId: string) =>
    apiClient.get<TenantDto>(`/api/v1/tenants/${tenantId}`),

  createTenant: (data: CreateTenantRequest) =>
    apiClient.post<TenantDto>('/api/v1/tenants', data),

  updateTenant: (tenantId: string, data: UpdateTenantRequest) =>
    apiClient.put<TenantDto>(`/api/v1/tenants/${tenantId}`, data),

  deleteTenant: (tenantId: string) =>
    apiClient.delete(`/api/v1/tenants/${tenantId}`),

  registerTenant: (data: RegisterTenantRequest) =>
    apiClient.post<TenantDto>('/api/v1/tenants/register', data),
};
