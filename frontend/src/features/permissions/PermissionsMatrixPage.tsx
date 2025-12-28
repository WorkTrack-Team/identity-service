import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { Play } from 'lucide-react';
import { Button } from '@components/ui/Button';
import { Select } from '@components/ui/Select';
import { permissionsApi, usersApi, rolesApi } from '@app/api/rest';
import { useNavigate } from 'react-router-dom';
import { Check, X } from 'lucide-react';

export function PermissionsMatrixPage() {
  const navigate = useNavigate();
  const [selectedUser, setSelectedUser] = useState<string>('');
  const [selectedRoles, setSelectedRoles] = useState<string[]>([]);
  const [includeFields, setIncludeFields] = useState(true);

  // Fetch users for selection
  const { data: usersData } = useQuery({
    queryKey: ['users'],
    queryFn: () => usersApi.getUsers().then((res) => res.data),
  });

  // Fetch roles for selection
  const { data: rolesData } = useQuery({
    queryKey: ['roles'],
    queryFn: () => rolesApi.getRoles().then((res) => res.data),
  });

  // Fetch permissions matrix
  const { data: matrix, isLoading } = useQuery({
    queryKey: ['permission-matrix', selectedUser, selectedRoles, includeFields],
    queryFn: () =>
      permissionsApi
        .getPermissionMatrix({
          userId: selectedUser || undefined,
          roleIds: selectedRoles.length > 0 ? selectedRoles : undefined,
          includeFieldPermissions: includeFields,
        })
        .then((res) => res.data),
    enabled: !!selectedUser || selectedRoles.length > 0,
  });

  const userOptions =
    usersData?.items.map((user) => ({
      value: user.id,
      label: `${user.firstName} ${user.lastName} (${user.email})`,
    })) || [];

  const roleOptions =
    rolesData?.items.map((role) => ({
      value: role.id,
      label: role.name,
    })) || [];

  // Group permissions by resource
  const permissionsByResource = matrix?.permissions.reduce((acc, perm) => {
    const resource = perm.resource;
    if (!acc[resource]) {
      acc[resource] = [];
    }
    acc[resource].push(perm);
    return acc;
  }, {} as Record<string, typeof matrix.permissions>) || {};

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold text-gray-900">Матрица разрешений</h1>
          <p className="text-gray-600 mt-2">Визуализация и управление доступом</p>
        </div>
        <Button
          variant="outline"
          leftIcon={<Play className="w-5 h-5" />}
          onClick={() => navigate('/permissions/simulate')}
        >
          Симулятор доступа
        </Button>
      </div>

      {/* Filters */}
      <div className="bg-white rounded-lg border border-gray-200 p-6 space-y-4">
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
          <Select
            label="Пользователь"
            placeholder="Выберите пользователя..."
            options={userOptions}
            value={selectedUser}
            onValueChange={(value) => {
              setSelectedUser(value);
              setSelectedRoles([]);
            }}
          />
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-2">
              Или выберите роли
            </label>
            <div className="space-y-2">
              {roleOptions.map((role) => (
                <label key={role.value} className="flex items-center gap-2 cursor-pointer">
                  <input
                    type="checkbox"
                    checked={selectedRoles.includes(role.value)}
                    onChange={(e) => {
                      if (e.target.checked) {
                        setSelectedRoles([...selectedRoles, role.value]);
                        setSelectedUser('');
                      } else {
                        setSelectedRoles(selectedRoles.filter((id) => id !== role.value));
                      }
                    }}
                    className="w-4 h-4 text-azure border-gray-300 rounded focus:ring-azure"
                  />
                  <span className="text-sm text-gray-700">{role.label}</span>
                </label>
              ))}
            </div>
          </div>
        </div>

        <div className="flex items-center gap-2">
          <input
            type="checkbox"
            id="include-fields"
            checked={includeFields}
            onChange={(e) => setIncludeFields(e.target.checked)}
            className="w-4 h-4 text-azure border-gray-300 rounded focus:ring-azure"
          />
          <label htmlFor="include-fields" className="text-sm text-gray-700 cursor-pointer">
            Включать field-level разрешения
          </label>
        </div>
      </div>

      {/* Matrix Table */}
      <div className="bg-white rounded-lg border border-gray-200 p-6">
        {isLoading ? (
          <div className="flex items-center justify-center h-64">
            <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-azure-600"></div>
          </div>
        ) : !matrix || Object.keys(permissionsByResource).length === 0 ? (
          <div className="text-center py-12">
            <p className="text-gray-500">Выберите пользователя или роли для просмотра матрицы</p>
          </div>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead>
                <tr className="border-b border-gray-200">
                  <th className="text-left py-3 px-4 font-semibold text-gray-700">Ресурс</th>
                  <th className="text-left py-3 px-4 font-semibold text-gray-700">Действие</th>
                  <th className="text-center py-3 px-4 font-semibold text-gray-700">Доступ</th>
                  <th className="text-left py-3 px-4 font-semibold text-gray-700">Причина</th>
                </tr>
              </thead>
              <tbody>
                {Object.entries(permissionsByResource).map(([resource, perms]) =>
                  perms.map((perm, idx) => (
                    <tr
                      key={`${resource}-${perm.action}-${idx}`}
                      className="border-b border-gray-100 hover:bg-gray-50"
                    >
                      <td className="py-3 px-4">
                        {idx === 0 && <span className="font-medium">{resource}</span>}
                      </td>
                      <td className="py-3 px-4">
                        {perm.action}
                        {perm.field && (
                          <span className="text-xs text-gray-500 ml-2">({perm.field})</span>
                        )}
                      </td>
                      <td className="py-3 px-4 text-center">
                        {perm.allowed ? (
                          <span className="inline-flex items-center gap-1 text-mint">
                            <Check className="w-5 h-5" />
                            <span>Разрешено</span>
                          </span>
                        ) : (
                          <span className="inline-flex items-center gap-1 text-coral">
                            <X className="w-5 h-5" />
                            <span>Запрещено</span>
                          </span>
                        )}
                      </td>
                      <td className="py-3 px-4 text-sm text-gray-500">
                        {perm.reason || '-'}
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </div>
  );
}
