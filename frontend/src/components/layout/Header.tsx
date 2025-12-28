import { Search, Bell, Settings, User } from 'lucide-react';
import { Button } from '@components/ui/Button';
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@components/ui/DropdownMenu';
import { useCommandPaletteStore } from '@hooks/use-command-palette';
import { Icon } from '@components/ui/Icon';

export function Header() {
  const { open } = useCommandPaletteStore();

  return (
    <header className="h-16 bg-white border-b border-gray-200 flex items-center justify-between px-6 sticky top-0 z-20">
      {/* Search */}
      <button
        onClick={open}
        className="flex-1 max-w-xl flex items-center gap-3 px-4 py-2 bg-gray-50 rounded-lg text-gray-500 hover:bg-gray-100 transition-colors text-left"
      >
        <Icon icon={Search} size="md" color="azure" />
        <span className="text-sm">Поиск или команда...</span>
        <kbd className="ml-auto hidden sm:inline-flex h-5 select-none items-center gap-1 rounded border border-gray-200 bg-white px-1.5 font-mono text-[10px] font-medium text-gray-500">
          <span className="text-xs">⌘</span>K
        </kbd>
      </button>

      {/* Right side */}
      <div className="flex items-center gap-2">
        {/* Notifications */}
        <Button variant="ghost" size="icon" className="relative">
          <Icon icon={Bell} size="md" color="coral" />
          <span className="absolute top-1 right-1 w-2 h-2 bg-coral rounded-full"></span>
        </Button>

        {/* Settings */}
        <Button variant="ghost" size="icon">
          <Icon icon={Settings} size="md" color="celestial" />
        </Button>

        {/* User menu */}
        <DropdownMenu>
          <DropdownMenuTrigger asChild>
            <Button variant="ghost" className="flex items-center gap-2">
              <div className="w-8 h-8 rounded-full bg-gradient-to-r from-azure to-mint flex items-center justify-center text-white text-sm font-semibold">
                U
              </div>
              <span className="hidden md:block text-sm font-medium">
                Пользователь
              </span>
            </Button>
          </DropdownMenuTrigger>
          <DropdownMenuContent align="end" className="w-56">
            <DropdownMenuLabel>
              <div className="flex flex-col space-y-1">
                <p className="text-sm font-medium">Пользователь</p>
                <p className="text-xs text-gray-500">user@example.com</p>
              </div>
            </DropdownMenuLabel>
            <DropdownMenuSeparator />
            <DropdownMenuItem>
              <Icon icon={User} size="sm" color="azure" className="mr-2" />
              <span>Профиль</span>
            </DropdownMenuItem>
            <DropdownMenuItem>
              <Icon icon={Settings} size="sm" color="celestial" className="mr-2" />
              <span>Настройки</span>
            </DropdownMenuItem>
          </DropdownMenuContent>
        </DropdownMenu>
      </div>
    </header>
  );
}
