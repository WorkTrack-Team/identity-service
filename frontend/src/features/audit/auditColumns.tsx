import { ColumnDef } from '@tanstack/react-table';
import { type AuditLogDto } from '@app/api/rest';
import { format } from 'date-fns';
import { User, Activity, Globe } from 'lucide-react';

export const auditColumns: ColumnDef<AuditLogDto>[] = [
  {
    accessorKey: 'timestamp',
    header: 'Время',
    cell: ({ row }) => {
      return format(new Date(row.original.timestamp), 'dd.MM.yyyy HH:mm:ss');
    },
  },
  {
    accessorKey: 'userName',
    header: 'Пользователь',
    cell: ({ row }) => {
      const log = row.original;
      return (
        <div className="flex items-center gap-2">
          <div className="w-8 h-8 rounded-full bg-azure-100 flex items-center justify-center">
            <User className="w-4 h-4 text-azure-600" />
          </div>
          <div>
            <div className="font-medium">{log.userName || 'Система'}</div>
            {log.userId && (
              <div className="text-xs text-gray-500">{log.userId}</div>
            )}
          </div>
        </div>
      );
    },
  },
  {
    accessorKey: 'action',
    header: 'Действие',
    cell: ({ row }) => {
      const action = row.original.action;
      const actionColors: Record<string, string> = {
        Create: 'bg-mint-100 text-mint-800',
        Update: 'bg-azure-100 text-azure-800',
        Delete: 'bg-coral-100 text-coral-800',
        Login: 'bg-purple-100 text-purple-800',
        Logout: 'bg-gray-100 text-gray-800',
      };
      return (
        <span
          className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${
            actionColors[action] || 'bg-gray-100 text-gray-800'
          }`}
        >
          {action}
        </span>
      );
    },
  },
  {
    accessorKey: 'resourceType',
    header: 'Ресурс',
    cell: ({ row }) => {
      return (
        <div className="flex items-center gap-2">
          <Activity className="w-4 h-4 text-gray-400" />
          <span>{row.original.resourceType}</span>
          {row.original.resourceId && (
            <span className="text-xs text-gray-500">({row.original.resourceId})</span>
          )}
        </div>
      );
    },
  },
  {
    accessorKey: 'ipAddress',
    header: 'IP адрес',
    cell: ({ row }) => {
      return (
        <div className="flex items-center gap-2">
          <Globe className="w-4 h-4 text-gray-400" />
          <span className="text-sm font-mono">{row.original.ipAddress || '-'}</span>
        </div>
      );
    },
  },
  {
    accessorKey: 'changes',
    header: 'Изменения',
    cell: ({ row }) => {
      const changes = row.original.changes;
      if (!changes || Object.keys(changes).length === 0) {
        return <span className="text-gray-400">-</span>;
      }
      return (
        <div className="max-w-xs">
          <details className="cursor-pointer">
            <summary className="text-sm text-azure hover:text-azure-700">
              Показать изменения
            </summary>
            <pre className="mt-2 text-xs bg-gray-50 p-2 rounded overflow-auto">
              {JSON.stringify(changes, null, 2)}
            </pre>
          </details>
        </div>
      );
    },
  },
];
