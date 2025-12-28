import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { Plus, Search, Filter, Download } from 'lucide-react';
import { Button } from '@components/ui/Button';
import { usersApi, type GetUsersParams } from '@app/api/rest';
import { DataTable } from '@components/tables/DataTable';
import { userColumns } from './userColumns';

export function UsersListPage() {
  const [search, setSearch] = useState('');
  const [filters] = useState<GetUsersParams>({});
  const [pagination, setPagination] = useState({ pageIndex: 0, pageSize: 20 });

  const { data: users, isLoading } = useQuery({
    queryKey: ['users', { search, filters, pagination }],
    queryFn: async () => {
      const response = await usersApi.getUsers({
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
          <h1 className="text-3xl font-bold text-gray-900">Пользователи</h1>
          <p className="text-gray-600 mt-2">Управление пользователями системы</p>
        </div>
        <Button variant="primary" leftIcon={<Plus className="w-5 h-5" />}>
          Добавить пользователя
        </Button>
      </div>

      {/* Search and Filters */}
      <div className="flex flex-col sm:flex-row gap-4">
        <div className="flex-1 relative">
          <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 w-5 h-5 text-gray-400" />
          <input
            type="text"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="Поиск пользователей..."
            className="w-full pl-10 pr-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-azure focus:border-azure outline-none"
          />
        </div>
        <Button variant="outline" leftIcon={<Filter className="w-5 h-5" />}>
          Фильтры
        </Button>
        <Button variant="outline" leftIcon={<Download className="w-5 h-5" />}>
          Экспорт
        </Button>
      </div>

      {/* Table */}
      <div className="bg-white rounded-lg border border-gray-200">
        <DataTable
          columns={userColumns}
          data={users?.items || []}
          isLoading={isLoading}
          pagination={pagination}
          onPaginationChange={setPagination}
          totalPages={users?.totalPages || 0}
        />
      </div>
    </div>
  );
}
