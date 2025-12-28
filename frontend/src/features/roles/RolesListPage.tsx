import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { useNavigate } from 'react-router-dom';
import { Plus, Search, Shield } from 'lucide-react';
import { Button } from '@components/ui/Button';
import { rolesApi, type GetRolesParams } from '@app/api/rest';
import { DataTable } from '@components/tables/DataTable';
import { useRoleColumns } from './useRoleColumns';
import { EmptyState } from '@components/ui/EmptyState';
import { SkeletonTable } from '@components/ui/Skeleton';

export function RolesListPage() {
  const navigate = useNavigate();
  const [search, setSearch] = useState('');
  const [filters] = useState<GetRolesParams>({});
  const [pagination, setPagination] = useState({ pageIndex: 0, pageSize: 20 });
  const roleColumns = useRoleColumns();

  const { data: roles, isLoading } = useQuery({
    queryKey: ['roles', { search, filters, pagination }],
    queryFn: async () => {
      const response = await rolesApi.getRoles({
        pageNumber: pagination.pageIndex + 1, // Backend expects pageNumber starting from 1
        pageSize: pagination.pageSize,
        // Note: search is not supported by backend yet
      });
      return response.data;
    },
    placeholderData: (previousData) => previousData,
  });

  return (
    <div className="space-y-6">
      {/* Page Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold text-gray-900">Роли</h1>
          <p className="text-gray-600 mt-2">Управление ролями и разрешениями</p>
        </div>
        <Button
          variant="primary"
          leftIcon={<Plus className="w-5 h-5" />}
          onClick={() => navigate('/roles/new')}
        >
          Создать роль
        </Button>
      </div>

      {/* Search */}
      <div className="flex gap-4">
        <div className="flex-1 relative">
          <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 w-5 h-5 text-gray-400" />
          <input
            type="text"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="Поиск ролей..."
            className="w-full pl-10 pr-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-azure focus:border-azure outline-none"
          />
        </div>
      </div>

      {/* Table */}
      <div className="bg-white rounded-lg border border-gray-200">
        {isLoading ? (
          <div className="p-6">
            <SkeletonTable rows={5} />
          </div>
        ) : !roles?.items.length ? (
          <EmptyState
            icon={Shield}
            title="Нет ролей"
            description="Начните с создания первой роли в системе"
            action={{
              label: 'Создать роль',
              onClick: () => navigate('/roles/new'),
            }}
          />
        ) : (
          <DataTable
            columns={roleColumns}
            data={roles.items}
            isLoading={isLoading}
            pagination={pagination}
            onPaginationChange={setPagination}
            totalPages={roles.totalPages}
          />
        )}
      </div>
    </div>
  );
}
