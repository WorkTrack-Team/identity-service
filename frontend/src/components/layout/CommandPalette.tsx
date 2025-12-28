import { useEffect } from 'react';
import { Command } from 'cmdk';
import { useNavigate } from 'react-router-dom';
import { 
  LayoutDashboard, 
  Users, 
  Shield, 
  Key, 
  Building2,
  UserPlus,
  FileText,
  Settings,
  Search
} from 'lucide-react';
import { cn } from '@utils/cn';

interface CommandPaletteProps {
  isOpen: boolean;
  onClose: () => void;
}

const commands = [
  {
    id: 'dashboard',
    label: 'Перейти на Dashboard',
    icon: LayoutDashboard,
    shortcut: 'G D',
    action: () => '/',
  },
  {
    id: 'users',
    label: 'Управление пользователями',
    icon: Users,
    shortcut: 'G U',
    action: () => '/users',
  },
  {
    id: 'roles',
    label: 'Управление ролями',
    icon: Shield,
    shortcut: 'G R',
    action: () => '/roles',
  },
  {
    id: 'permissions',
    label: 'Матрица разрешений',
    icon: Key,
    shortcut: 'G P',
    action: () => '/permissions',
  },
  {
    id: 'tenants',
    label: 'Управление арендаторами',
    icon: Building2,
    shortcut: 'G T',
    action: () => '/tenants',
  },
  {
    id: 'create-user',
    label: 'Создать нового пользователя',
    icon: UserPlus,
    shortcut: 'N',
    action: () => '/users/new',
  },
  {
    id: 'audit',
    label: 'Аудит и логи',
    icon: FileText,
    shortcut: 'G A',
    action: () => '/audit',
  },
  {
    id: 'settings',
    label: 'Настройки',
    icon: Settings,
    shortcut: 'Ctrl ,',
    action: () => '/settings',
  },
];

export function CommandPalette({ isOpen, onClose }: CommandPaletteProps) {
  const navigate = useNavigate();

  useEffect(() => {
    const handleKeyDown = (e: KeyboardEvent) => {
      if ((e.metaKey || e.ctrlKey) && e.key === 'k') {
        e.preventDefault();
        onClose();
      }
      if (e.key === 'Escape') {
        onClose();
      }
    };

    if (isOpen) {
      document.addEventListener('keydown', handleKeyDown);
      document.body.style.overflow = 'hidden';
    }

    return () => {
      document.removeEventListener('keydown', handleKeyDown);
      document.body.style.overflow = 'unset';
    };
  }, [isOpen, onClose]);

  if (!isOpen) return null;

  return (
    <div
      className="fixed inset-0 z-50 flex items-start justify-center pt-[20vh] bg-black/50 backdrop-blur-sm animate-fade-in"
      onClick={onClose}
    >
      <Command
        className={cn(
          'w-full max-w-2xl bg-white rounded-lg shadow-2xl border border-gray-200 overflow-hidden',
          'animate-slide-in'
        )}
        onClick={(e) => e.stopPropagation()}
      >
        <div className="flex items-center gap-3 px-4 py-3 border-b border-gray-200">
          <Search className="w-5 h-5 text-gray-400" />
          <Command.Input
            placeholder="Введите команду или действие..."
            className="flex-1 outline-none text-base"
            autoFocus
          />
          <kbd className="hidden sm:inline-flex h-5 select-none items-center gap-1 rounded border border-gray-200 bg-gray-50 px-1.5 font-mono text-[10px] font-medium text-gray-500">
            ESC
          </kbd>
        </div>
        <Command.List className="max-h-[400px] overflow-y-auto custom-scrollbar p-2">
          <Command.Empty className="py-6 text-center text-sm text-gray-500">
            Команда не найдена
          </Command.Empty>
          {commands.map((cmd) => {
            const Icon = cmd.icon;
            return (
              <Command.Item
                key={cmd.id}
                value={cmd.label}
                onSelect={() => {
                  navigate(cmd.action());
                  onClose();
                }}
                className="flex items-center gap-3 px-3 py-2 rounded-md cursor-pointer hover:bg-gray-100 aria-selected:bg-azure-50 aria-selected:text-azure-700"
              >
                <Icon className="w-5 h-5 text-gray-500" />
                <span className="flex-1">{cmd.label}</span>
                <kbd className="hidden sm:inline-flex h-5 select-none items-center gap-1 rounded border border-gray-200 bg-white px-1.5 font-mono text-[10px] font-medium text-gray-500">
                  {cmd.shortcut}
                </kbd>
              </Command.Item>
            );
          })}
        </Command.List>
      </Command>
    </div>
  );
}
