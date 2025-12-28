import { ColumnDef } from '@tanstack/react-table';
import { MoreHorizontal, Edit, Trash2, Eye } from 'lucide-react';
import { Button } from '@components/ui/Button';
import { type UserDto } from '@app/api/rest';
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from '@components/ui/DropdownMenu';

export const userColumns: ColumnDef<UserDto>[] = [
  {
    accessorKey: 'firstName',
    header: 'Пользователь',
    cell: ({ row }) => {
      const user = row.original;
      const initials = `${user.firstName[0]}${user.lastName[0]}`;
      return (
        <div className="flex items-center gap-3">
          <div className="w-10 h-10 rounded-full bg-gradient-to-r from-azure to-mint flex items-center justify-center text-white font-semibold text-sm">
            {initials}
          </div>
          <div>
            <div className="font-medium">
              {user.firstName} {user.lastName}
            </div>
            <div className="text-sm text-gray-500">{user.email}</div>
          </div>
        </div>
      );
    },
  },
  {
    accessorKey: 'email',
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
      const user = row.original;
      return (
        <DropdownMenu>
          <DropdownMenuTrigger asChild>
            <Button variant="ghost" size="icon">
              <MoreHorizontal className="w-4 h-4" />
            </Button>
          </DropdownMenuTrigger>
          <DropdownMenuContent align="end">
            <DropdownMenuItem onClick={() => console.log('View user', user.id)}>
              <Eye className="mr-2 h-4 w-4" />
              <span>Просмотр</span>
            </DropdownMenuItem>
            <DropdownMenuItem onClick={() => console.log('Edit user', user.id)}>
              <Edit className="mr-2 h-4 w-4" />
              <span>Редактировать</span>
            </DropdownMenuItem>
            <DropdownMenuItem 
              className="text-coral"
              onClick={() => console.log('Delete user', user.id)}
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
