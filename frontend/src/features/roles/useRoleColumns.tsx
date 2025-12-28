import { useNavigate } from 'react-router-dom';
import { ColumnDef } from '@tanstack/react-table';
import { MoreHorizontal, Edit, Trash2, Copy, Shield } from 'lucide-react';
import { Button } from '@components/ui/Button';
import { type RoleDto } from '@app/api/rest';
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from '@components/ui/DropdownMenu';

export function useRoleColumns(): ColumnDef<RoleDto>[] {
  const navigate = useNavigate();

  return [
    {
      accessorKey: 'name',
      header: 'Роль',
      cell: ({ row }) => {
        const role = row.original;
        return (
          <div className="flex items-center gap-3">
            <div className="w-10 h-10 rounded-lg bg-purple-100 flex items-center justify-center">
              <Shield className="w-5 h-5 text-purple-600" />
            </div>
            <div>
              <div className="font-medium">{role.name}</div>
              {role.description && (
                <div className="text-sm text-gray-500">{role.description}</div>
              )}
            </div>
          </div>
        );
      },
    },
    {
      accessorKey: 'isSystem',
      header: 'Тип',
      cell: ({ row }) => {
        const isSystem = row.original.isSystem;
        return (
          <span
            className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${
              isSystem
                ? 'bg-blue-100 text-blue-800'
                : 'bg-gray-100 text-gray-800'
            }`}
          >
            {isSystem ? 'Системная' : 'Пользовательская'}
          </span>
        );
      },
    },
    {
      accessorKey: 'permissionIds',
      header: 'Разрешений',
      cell: ({ row }) => {
        return (
          <span className="text-sm text-gray-600">
            {row.original.permissionIds?.length || 0}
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
        const role = row.original;
        return (
          <DropdownMenu>
            <DropdownMenuTrigger asChild>
              <Button variant="ghost" size="icon">
                <MoreHorizontal className="w-4 h-4" />
              </Button>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="end">
              <DropdownMenuItem onClick={() => navigate(`/roles/${role.id}`)}>
                <Edit className="mr-2 h-4 w-4" />
                <span>Редактировать</span>
              </DropdownMenuItem>
              <DropdownMenuItem onClick={() => console.log('Copy role', role.id)}>
                <Copy className="mr-2 h-4 w-4" />
                <span>Копировать</span>
              </DropdownMenuItem>
              {!role.isSystem && (
                <DropdownMenuItem
                  className="text-coral"
                  onClick={() => console.log('Delete role', role.id)}
                >
                  <Trash2 className="mr-2 h-4 w-4" />
                  <span>Удалить</span>
                </DropdownMenuItem>
              )}
            </DropdownMenuContent>
          </DropdownMenu>
        );
      },
    },
  ];
}
