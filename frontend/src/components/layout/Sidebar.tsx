import { NavLink } from 'react-router-dom';
import { 
  LayoutDashboard, 
  Users, 
  Shield, 
  Key, 
  Building2, 
  FileText,
  Menu,
  X 
} from 'lucide-react';
import { useState } from 'react';
import { cn } from '@utils/cn';
import { Icon } from '@components/ui/Icon';

const navItems = [
  { path: '/', label: 'Дашборд', icon: LayoutDashboard, color: 'azure' as const },
  { path: '/users', label: 'Пользователи', icon: Users, color: 'celestial' as const },
  { path: '/roles', label: 'Роли', icon: Shield, color: 'midnight' as const },
  { path: '/permissions', label: 'Разрешения', icon: Key, color: 'mint' as const },
  { path: '/tenants', label: 'Арендаторы', icon: Building2, color: 'coral' as const },
  { path: '/audit', label: 'Аудит', icon: FileText, color: 'celestial' as const },
];

export function Sidebar() {
  const [isMobileOpen, setIsMobileOpen] = useState(false);

  return (
    <>
      {/* Mobile menu button */}
      <button
        className="lg:hidden fixed top-4 left-4 z-50 p-2 rounded-lg bg-white shadow-md"
        onClick={() => setIsMobileOpen(!isMobileOpen)}
      >
        {isMobileOpen ? <X className="w-6 h-6" /> : <Menu className="w-6 h-6" />}
      </button>

      {/* Sidebar */}
      <aside
        className={cn(
          'fixed lg:static inset-y-0 left-0 z-40 w-64 bg-white border-r border-gray-200 transform transition-transform duration-300 ease-in-out lg:translate-x-0',
          isMobileOpen ? 'translate-x-0' : '-translate-x-full'
        )}
      >
        <div className="flex flex-col h-full">
          {/* Logo */}
          <div className="flex items-center gap-3 px-6 py-6 border-b border-gray-200">
            <div className="w-10 h-10 rounded-lg bg-gradient-to-r from-midnight to-celestial flex items-center justify-center text-white font-bold text-lg">
              WT
            </div>
            <div>
              <h1 className="text-lg font-bold gradient-text">WorkTrack</h1>
              <p className="text-xs text-gray-500">Identity Service</p>
            </div>
          </div>


          {/* Navigation */}
          <nav className="flex-1 px-4 py-4 space-y-1 overflow-y-auto custom-scrollbar">
            {navItems.map((item) => {
              return (
                <NavLink
                  key={item.path}
                  to={item.path}
                  end={item.path === '/'}
                  className={({ isActive }) =>
                    cn(
                      'flex items-center gap-3 px-4 py-3 rounded-lg text-sm font-medium transition-all',
                      isActive
                        ? `bg-gradient-to-r from-${item.color}-50 to-${item.color}-100/50 text-${item.color}-700 border-l-4 border-${item.color}-600`
                        : 'text-gray-700 hover:bg-gray-100'
                    )
                  }
                  onClick={() => setIsMobileOpen(false)}
                >
                  <Icon icon={item.icon} size="md" color={item.color} />
                  <span>{item.label}</span>
                </NavLink>
              );
            })}
          </nav>

          {/* User info */}
          <div className="px-6 py-4 border-t border-gray-200">
            <div className="flex items-center gap-3">
              <div className="w-10 h-10 rounded-full bg-gradient-to-r from-azure to-mint flex items-center justify-center text-white font-semibold">
                U
              </div>
              <div className="flex-1 min-w-0">
                <p className="text-sm font-medium text-gray-900 truncate">
                  Пользователь
                </p>
                <p className="text-xs text-gray-500 truncate">
                  user@example.com
                </p>
              </div>
            </div>
          </div>
        </div>
      </aside>

      {/* Mobile overlay */}
      {isMobileOpen && (
        <div
          className="lg:hidden fixed inset-0 bg-black/50 z-30"
          onClick={() => setIsMobileOpen(false)}
        />
      )}
    </>
  );
}
