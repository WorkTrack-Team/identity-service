import { Users, Shield, Key, Building2 } from 'lucide-react';
import { StatCard } from '@components/ui/StatCard';
import { Icon } from '@components/ui/Icon';

// Mock data - в реальном приложении будет API вызов
const mockStats = {
  usersCount: 47,
  rolesCount: 8,
  permissionsCount: 128,
  tenantsCount: 3,
};

export function DashboardPage() {
  // В реальном приложении:
  // const { data: stats } = useQuery({
  //   queryKey: ['dashboard-stats'],
  //   queryFn: fetchDashboardStats,
  // });

  return (
    <div className="space-y-6">
      {/* Page Header */}
      <div>
        <h1 className="text-3xl font-bold text-gray-900">Панель управления</h1>
        <p className="text-gray-600 mt-2">Обзор системы управления доступом</p>
      </div>

      {/* Stats Cards */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        <StatCard
          title="Пользователи"
          value={mockStats.usersCount}
          change="+12 за неделю"
          trend="up"
          icon={Users}
          iconColor="text-azure"
          iconBg="bg-azure-50"
        />
        <StatCard
          title="Активные роли"
          value={mockStats.rolesCount}
          change="+2 за неделю"
          trend="up"
          icon={Shield}
          iconColor="text-midnight"
          iconBg="bg-midnight-50"
        />
        <StatCard
          title="Разрешения"
          value={mockStats.permissionsCount}
          change="Стабильно"
          trend="neutral"
          icon={Key}
          iconColor="text-mint"
          iconBg="bg-mint-50"
        />
        <StatCard
          title="Арендаторы"
          value={mockStats.tenantsCount}
          change="+1 новый"
          trend="up"
          icon={Building2}
          iconColor="text-coral"
          iconBg="bg-coral-50"
        />
      </div>

      {/* Recent Activity */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2 bg-white rounded-lg border border-gray-200 p-6">
          <h2 className="text-xl font-semibold mb-4">Последняя активность</h2>
          <div className="space-y-4">
            <div className="flex items-center gap-4 p-4 bg-gray-50 rounded-lg">
              <div className="w-10 h-10 rounded-full bg-azure-100 flex items-center justify-center">
                <Icon icon={Users} size="md" color="azure" />
              </div>
              <div className="flex-1">
                <p className="text-sm font-medium">Новый пользователь создан</p>
                <p className="text-xs text-gray-500">2 часа назад</p>
              </div>
            </div>
            <div className="flex items-center gap-4 p-4 bg-gray-50 rounded-lg">
              <div className="w-10 h-10 rounded-full bg-midnight-50 flex items-center justify-center">
                <Icon icon={Shield} size="md" color="midnight" />
              </div>
              <div className="flex-1">
                <p className="text-sm font-medium">Роль обновлена</p>
                <p className="text-xs text-gray-500">5 часов назад</p>
              </div>
            </div>
          </div>
        </div>

        <div className="bg-white rounded-lg border border-gray-200 p-6">
          <h2 className="text-xl font-semibold mb-4">Быстрые действия</h2>
          <div className="space-y-3">
            <button className="w-full text-left p-3 rounded-lg hover:bg-gray-50 transition-colors border border-gray-200">
              <div className="font-medium text-sm">Создать пользователя</div>
              <div className="text-xs text-gray-500 mt-1">Добавить нового пользователя в систему</div>
            </button>
            <button className="w-full text-left p-3 rounded-lg hover:bg-gray-50 transition-colors border border-gray-200">
              <div className="font-medium text-sm">Создать роль</div>
              <div className="text-xs text-gray-500 mt-1">Определить новую роль с разрешениями</div>
            </button>
            <button className="w-full text-left p-3 rounded-lg hover:bg-gray-50 transition-colors border border-gray-200">
              <div className="font-medium text-sm">Запустить симулятор</div>
              <div className="text-xs text-gray-500 mt-1">Проверить настройки доступа</div>
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}
