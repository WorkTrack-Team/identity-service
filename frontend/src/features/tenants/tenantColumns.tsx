import { ColumnDef } from '@tanstack/react-table';
import { MoreHorizontal, Edit, Trash2, Building2 } from 'lucide-react';
import { Button } from '@components/ui/Button';
import { type TenantDto } from '@app/api/rest';
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from '@components/ui/DropdownMenu';

export const tenantColumns = (
  navigate: ReturnType<typeof import('react-router-dom').useNavigate>
): ColumnDef<TenantDto>[] => [
  {
    accessorKey: 'name',
    header: 'Арендатор',
    cell: ({ row }) => {
      const tenant = row.original;
      return (
        <div className="flex items-center gap-3">
          <div className="w-10 h-10 rounded-lg bg-azure-100 flex items-center justify-center">
            <Building2 className="w-5 h-5 text-azure-600" />
          </div>
          <div>
            <div className="font-medium">{tenant.name}</div>
            {tenant.domain && (
              <div className="text-sm text-gray-500">{tenant.domain}</div>
            )}
          </div>
        </div>
      );
    },
  },
  {
    accessorKey: 'slug',
    header: 'Slug',
  },
  {
    accessorKey: 'contactEmail',
    header: 'Email',
  },
  {
    accessorKey: 'isActive',
    header: 'Статус',
    cell: ({ row }) => {
      const isActive = row.original.isActive;
      return (
        <span
          className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${
            isActive
              ? 'bg-mint-100 text-mint-800'
              : 'bg-gray-100 text-gray-800'
          }`}
        >
          {isActive ? 'Активен' : 'Неактивен'}
        </span>
      );
    },
  },
  {
    accessorKey: 'createdAt',
    header: 'Дата создания',
    cell: ({ row }) => {
      return new Date(row.original.createdAt).toLocaleDateString('ru-RU');
    },
  },
  {
    id: 'actions',
    cell: ({ row }) => {
      const tenant = row.original;
      return (
        <DropdownMenu>
          <DropdownMenuTrigger asChild>
            <Button variant="ghost" size="icon">
              <MoreHorizontal className="w-4 h-4" />
            </Button>
          </DropdownMenuTrigger>
          <DropdownMenuContent align="end">
            <DropdownMenuItem onClick={() => navigate(`/tenants/${tenant.id}`)}>
              <Edit className="mr-2 h-4 w-4" />
              <span>Редактировать</span>
            </DropdownMenuItem>
            <DropdownMenuItem
              className="text-coral"
              onClick={() => console.log('Delete tenant', tenant.id)}
            >
              <Trash2 className="mr-2 h-4 w-4" />
              <span>Удалить</span>
            </DropdownMenuItem>
          </DropdownMenuContent>
        </DropdownMenu>
      );
    },
  },
];
