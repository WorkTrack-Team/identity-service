import { useState } from 'react';
import { useMutation, useQuery } from '@tanstack/react-query';
import { ArrowLeft, Play, CheckCircle, XCircle } from 'lucide-react';
import { Button } from '@components/ui/Button';
import { Input } from '@components/ui/Input';
import { Select } from '@components/ui/Select';
import { permissionsApi, usersApi, rolesApi } from '@app/api/rest';
import { useAuthStore } from '@stores/auth-store';
import { useNavigate } from 'react-router-dom';
import { toast } from 'sonner';

export function PermissionSimulatorPage() {
  const navigate = useNavigate();
  const { tenant } = useAuthStore();
  const [userId, setUserId] = useState('');
  const [roleIds, setRoleIds] = useState<string[]>([]);
  const [resource, setResource] = useState('');
  const [action, setAction] = useState('');
  const [field, setField] = useState('');

  // Fetch users and roles
  const { data: usersData } = useQuery<any>({
    queryKey: ['users'],
    queryFn: () => usersApi.getUsers().then((res) => res.data),
  });

  const { data: rolesData } = useQuery({
    queryKey: ['roles'],
    queryFn: () => rolesApi.getRoles().then((res) => res.data),
  });

  const simulateMutation = useMutation({
    mutationFn: async () => {
      const response = await permissionsApi.simulateAccess({
        tenantId: tenant?.id || '',
        userId: userId || undefined,
        roleIds: roleIds.length > 0 ? roleIds : undefined,
        resource,
        action,
        field: field || undefined,
      });
      return response.data;
    },
    onSuccess: (data) => {
      toast.success(
        data.isAllowed
          ? 'Доступ разрешен'
          : `Доступ запрещен: ${data.reason || 'Неизвестная причина'}`
      );
    },
    onError: (error: any) => {
      toast.error(error?.response?.data?.message || 'Ошибка при симуляции');
    },
  });

  const handleSimulate = () => {
    if (!resource || !action) {
      toast.error('Заполните ресурс и действие');
      return;
    }
    if (!userId && roleIds.length === 0) {
      toast.error('Выберите пользователя или роли');
      return;
    }
    simulateMutation.mutate();
  };

  const userOptions =
    usersData?.items.map((user: any) => ({
      value: user.id,
      label: `${user.firstName} ${user.lastName} (${user.email})`,
    })) || [];

  const roleOptions =
    rolesData?.items.map((role: any) => ({
      value: role.id,
      label: role.name,
    })) || [];

  const result = simulateMutation.data;

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center gap-4">
        <Button variant="ghost" size="icon" onClick={() => navigate('/permissions')}>
          <ArrowLeft className="w-5 h-5" />
        </Button>
        <div>
          <h1 className="text-3xl font-bold text-gray-900">Симулятор доступа</h1>
          <p className="text-gray-600 mt-2">
            Проверьте доступ пользователя или ролей к ресурсам
          </p>
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Input Panel */}
        <div className="lg:col-span-2 space-y-6">
          <div className="bg-white rounded-lg border border-gray-200 p-6 space-y-6">
            <h2 className="text-xl font-semibold">Параметры симуляции</h2>

            <Select
              label="Пользователь"
              placeholder="Выберите пользователя (опционально)"
              options={userOptions}
              value={userId}
              onValueChange={(value) => {
                setUserId(value);
                setRoleIds([]);
              }}
            />

            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                Или выберите роли
              </label>
              <div className="space-y-2 max-h-48 overflow-y-auto border border-gray-200 rounded-lg p-3">
                {roleOptions.map((roleOption: { value: string; label: string }) => (
                  <label key={roleOption.value} className="flex items-center gap-2 cursor-pointer">
                    <input
                      type="checkbox"
                      checked={roleIds.includes(roleOption.value)}
                      onChange={(e) => {
                        if (e.target.checked) {
                          setRoleIds([...roleIds, roleOption.value]);
                          setUserId('');
                        } else {
                          setRoleIds(roleIds.filter((id) => id !== roleOption.value));
                        }
                      }}
                      className="w-4 h-4 text-azure border-gray-300 rounded focus:ring-azure"
                    />
                    <span className="text-sm text-gray-700">{roleOption.label}</span>
                  </label>
                ))}
              </div>
            </div>

            <Input
              label="Ресурс"
              placeholder="Например: Project"
              value={resource}
              onChange={(e) => setResource(e.target.value)}
              required
            />

            <Input
              label="Действие"
              placeholder="Например: Read, Write, Delete"
              value={action}
              onChange={(e) => setAction(e.target.value)}
              required
            />

            <Input
              label="Поле (опционально)"
              placeholder="Например: budget"
              value={field}
              onChange={(e) => setField(e.target.value)}
            />

            <Button
              variant="primary"
              size="lg"
              fullWidth
              leftIcon={<Play className="w-5 h-5" />}
              onClick={handleSimulate}
              isLoading={simulateMutation.isPending}
            >
              Запустить симуляцию
            </Button>
          </div>
        </div>

        {/* Results Panel */}
        <div className="space-y-6">
          <div className="bg-white rounded-lg border border-gray-200 p-6">
            <h2 className="text-xl font-semibold mb-4">Результат</h2>
            {result ? (
              <div className="space-y-4">
                <div
                  className={`p-4 rounded-lg ${
                    result.isAllowed
                      ? 'bg-mint-50 border border-mint-200'
                      : 'bg-coral-50 border border-coral-200'
                  }`}
                >
                  <div className="flex items-center gap-3 mb-2">
                    {result.isAllowed ? (
                      <CheckCircle className="w-6 h-6 text-mint" />
                    ) : (
                      <XCircle className="w-6 h-6 text-coral" />
                    )}
                    <span className="font-semibold text-lg">
                      {result.isAllowed ? 'Доступ разрешен' : 'Доступ запрещен'}
                    </span>
                  </div>
                  {result.reason && (
                    <p className="text-sm text-gray-600 mt-2">{result.reason}</p>
                  )}
                </div>

                {result.effectivePermissions && result.effectivePermissions.length > 0 && (
                  <div>
                    <h3 className="font-medium text-gray-900 mb-2">Эффективные разрешения:</h3>
                    <div className="space-y-1">
                      {result.effectivePermissions.map((perm, idx) => (
                        <div
                          key={idx}
                          className="text-sm text-gray-600 bg-gray-50 px-3 py-2 rounded"
                        >
                          {perm}
                        </div>
                      ))}
                    </div>
                  </div>
                )}
              </div>
            ) : (
              <p className="text-gray-500 text-sm">
                Заполните параметры и запустите симуляцию для просмотра результатов
              </p>
            )}
          </div>

          {/* Quick Actions */}
          <div className="bg-white rounded-lg border border-gray-200 p-6">
            <h3 className="font-semibold mb-4">Быстрые примеры</h3>
            <div className="space-y-2">
              <Button
                variant="outline"
                size="sm"
                fullWidth
                onClick={() => {
                  setResource('Project');
                  setAction('Read');
                  setField('');
                }}
              >
                Project → Read
              </Button>
              <Button
                variant="outline"
                size="sm"
                fullWidth
                onClick={() => {
                  setResource('User');
                  setAction('Write');
                  setField('');
                }}
              >
                User → Write
              </Button>
              <Button
                variant="outline"
                size="sm"
                fullWidth
                onClick={() => {
                  setResource('Project');
                  setAction('Read');
                  setField('budget');
                }}
              >
                Project → Read (budget)
              </Button>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
