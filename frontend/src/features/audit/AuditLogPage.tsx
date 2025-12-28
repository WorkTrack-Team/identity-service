import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { Search, Download, Calendar, User, Activity } from 'lucide-react';
import { Button } from '@components/ui/Button';
import { Input } from '@components/ui/Input';
import { Select } from '@components/ui/Select';
import { auditApi, type GetAuditLogsParams } from '@app/api/rest';
import { DataTable } from '@components/tables/DataTable';
import { auditColumns } from './auditColumns';
import { EmptyState } from '@components/ui/EmptyState';
import { SkeletonTable } from '@components/ui/Skeleton';
import { format } from 'date-fns';

export function AuditLogPage() {
  const [search, setSearch] = useState('');
  const [filters, setFilters] = useState<GetAuditLogsParams>({});
  const [pagination, setPagination] = useState({ pageIndex: 0, pageSize: 20 });
  const [startDate, setStartDate] = useState('');
  const [endDate, setEndDate] = useState('');

  const { data: auditLogs, isLoading } = useQuery({
    queryKey: ['audit-logs', { search, filters, pagination, startDate, endDate }],
    queryFn: async () => {
      const response = await auditApi.getAuditLogs({
        pageNumber: pagination.pageIndex + 1, // Backend expects pageNumber starting from 1
        pageSize: pagination.pageSize,
        search: search || undefined,
        startDate: startDate || undefined,
        endDate: endDate || undefined,
        action: filters.action,
        resourceType: filters.resourceType,
        userId: filters.userId,
      });
      return response.data;
    },
    placeholderData: (previousData) => previousData,
  });

  const handleExport = async () => {
    try {
      const response = await auditApi.exportAuditLogs({
        ...filters,
        search,
        startDate: startDate || undefined,
        endDate: endDate || undefined,
      });
      const url = window.URL.createObjectURL(new Blob([response.data]));
      const link = document.createElement('a');
      link.href = url;
      link.setAttribute('download', `audit-logs-${format(new Date(), 'yyyy-MM-dd')}.csv`);
      document.body.appendChild(link);
      link.click();
      link.remove();
    } catch (error) {
      console.error('Export error:', error);
    }
  };

  const actionOptions = [
    { value: '', label: 'Все действия' },
    { value: 'Create', label: 'Создание' },
    { value: 'Update', label: 'Обновление' },
    { value: 'Delete', label: 'Удаление' },
    { value: 'Login', label: 'Вход' },
    { value: 'Logout', label: 'Выход' },
  ];

  const resourceTypeOptions = [
    { value: '', label: 'Все ресурсы' },
    { value: 'User', label: 'Пользователь' },
    { value: 'Role', label: 'Роль' },
    { value: 'Permission', label: 'Разрешение' },
    { value: 'Tenant', label: 'Арендатор' },
  ];

  return (
    <div className="space-y-6">
      {/* Page Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold text-gray-900">Журнал аудита</h1>
          <p className="text-gray-600 mt-2">История всех действий в системе</p>
        </div>
        <Button
          variant="outline"
          leftIcon={<Download className="w-5 h-5" />}
          onClick={handleExport}
        >
          Экспорт
        </Button>
      </div>

      {/* Filters */}
      <div className="bg-white rounded-lg border border-gray-200 p-6 space-y-4">
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
          <div className="relative">
            <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 w-5 h-5 text-gray-400" />
            <input
              type="text"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              placeholder="Поиск..."
              className="w-full pl-10 pr-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-azure focus:border-azure outline-none"
            />
          </div>
          <Select
            options={actionOptions}
            value={filters.action || ''}
            onValueChange={(value) =>
              setFilters({ ...filters, action: value || undefined })
            }
            placeholder="Действие"
          />
          <Select
            options={resourceTypeOptions}
            value={filters.resourceType || ''}
            onValueChange={(value) =>
              setFilters({ ...filters, resourceType: value || undefined })
            }
            placeholder="Тип ресурса"
          />
          <Input
            type="text"
            placeholder="User ID"
            value={filters.userId || ''}
            onChange={(e) =>
              setFilters({ ...filters, userId: e.target.value || undefined })
            }
            leftIcon={<User className="w-4 h-4" />}
          />
        </div>
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <Input
            type="date"
            label="Дата начала"
            value={startDate}
            onChange={(e) => setStartDate(e.target.value)}
            leftIcon={<Calendar className="w-4 h-4" />}
          />
          <Input
            type="date"
            label="Дата окончания"
            value={endDate}
            onChange={(e) => setEndDate(e.target.value)}
            leftIcon={<Calendar className="w-4 h-4" />}
          />
        </div>
      </div>

      {/* Table */}
      <div className="bg-white rounded-lg border border-gray-200">
        {isLoading ? (
          <div className="p-6">
            <SkeletonTable rows={5} />
          </div>
        ) : !auditLogs?.items.length ? (
          <EmptyState
            icon={Activity}
            title="Нет записей"
            description="Записи журнала аудита появятся здесь"
          />
        ) : (
          <DataTable
            columns={auditColumns}
            data={auditLogs.items}
            isLoading={isLoading}
            pagination={pagination}
            onPaginationChange={setPagination}
            totalPages={auditLogs.totalPages}
          />
        )}
      </div>
    </div>
  );
}
