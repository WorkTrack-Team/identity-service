import { useParams, useNavigate } from 'react-router-dom';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { ArrowLeft, Save, Trash2 } from 'lucide-react';
import { Button } from '@components/ui/Button';
import { FormInput, FormCheckbox } from '@components/forms/FormField';
import { FormProvider } from 'react-hook-form';
import { rolesApi, permissionsApi, type PermissionDto } from '@app/api/rest';
import { useAuthStore } from '@stores/auth-store';
import { toast } from 'sonner';
import { Skeleton } from '@components/ui/Skeleton';
import { Checkbox } from '@components/ui/Checkbox';

const roleSchema = z.object({
  name: z.string().min(2, 'Название слишком короткое'),
  description: z.string().optional(),
  isSystem: z.boolean().default(false),
  permissionIds: z.array(z.string()).min(1, 'Выберите хотя бы одно разрешение'),
});

type RoleFormData = z.infer<typeof roleSchema>;

export function RoleDetailPage() {
  const { roleId } = useParams<{ roleId: string }>();
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const { tenant } = useAuthStore();
  const isNew = roleId === 'new';

  // Fetch role data
  const { data: role, isLoading: isLoadingRole } = useQuery({
    queryKey: ['role', roleId],
    queryFn: () => rolesApi.getRole(roleId!).then((res) => res.data),
    enabled: !isNew && !!roleId,
  });

  // Fetch all permissions
  const { data: permissionsData } = useQuery({
    queryKey: ['permissions'],
    queryFn: async () => {
      const response = await permissionsApi.getPermissions({
        pageNumber: 1,
        pageSize: 1000, // Get all permissions
      });
      return response.data;
    },
  });

  // Fetch role permissions
  const { data: rolePermissions } = useQuery({
    queryKey: ['role-permissions', roleId],
    queryFn: () => rolesApi.getRolePermissions(roleId!).then((res) => res.data),
    enabled: !isNew && !!roleId,
  });

  const form = useForm<RoleFormData>({
    resolver: zodResolver(roleSchema),
    defaultValues: {
      name: role?.name || '',
      description: role?.description || '',
      isSystem: role?.isSystem || false,
      permissionIds: rolePermissions || [],
    },
    values: role
      ? {
          name: role.name,
          description: role.description || '',
          isSystem: role.isSystem,
          permissionIds: rolePermissions || [],
        }
      : undefined,
  });

  const createMutation = useMutation({
    mutationFn: (data: RoleFormData) => {
      return rolesApi.createRole({
        tenantId: tenant?.id || '',
        ...data,
      });
    },
    onSuccess: () => {
      toast.success('Роль успешно создана');
      queryClient.invalidateQueries({ queryKey: ['roles'] });
      navigate('/roles');
    },
    onError: (error: any) => {
      toast.error(error?.response?.data?.message || 'Ошибка при создании роли');
    },
  });

  const updateMutation = useMutation({
    mutationFn: (data: RoleFormData) => {
      return rolesApi.updateRole(roleId!, data);
    },
    onSuccess: () => {
      toast.success('Роль успешно обновлена');
      queryClient.invalidateQueries({ queryKey: ['role', roleId] });
      queryClient.invalidateQueries({ queryKey: ['roles'] });
    },
    onError: (error: any) => {
      toast.error(error?.response?.data?.message || 'Ошибка при обновлении роли');
    },
  });

  const deleteMutation = useMutation({
    mutationFn: () => rolesApi.deleteRole(roleId!),
    onSuccess: () => {
      toast.success('Роль удалена');
      queryClient.invalidateQueries({ queryKey: ['roles'] });
      navigate('/roles');
    },
    onError: (error: any) => {
      toast.error(error?.response?.data?.message || 'Ошибка при удалении роли');
    },
  });

  const onSubmit = (data: RoleFormData) => {
    if (isNew) {
      createMutation.mutate(data);
    } else {
      updateMutation.mutate(data);
    }
  };

  const handleDelete = () => {
    if (confirm('Вы уверены, что хотите удалить эту роль?')) {
      deleteMutation.mutate();
    }
  };

  if (isLoadingRole && !isNew) {
    return (
      <div className="space-y-6">
        <Skeleton variant="rectangular" className="h-12 w-64" />
        <Skeleton variant="rectangular" className="h-96 w-full" />
      </div>
    );
  }

  const permissions = permissionsData?.items || [];
  const selectedPermissionIds = form.watch('permissionIds') || [];

  // Group permissions by resource
  const permissionsByResource = permissions.reduce((acc: Record<string, PermissionDto[]>, perm: PermissionDto) => {
    const resource = perm.resource;
    if (!acc[resource]) {
      acc[resource] = [];
    }
    acc[resource].push(perm);
    return acc;
  }, {} as Record<string, typeof permissions>);

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-4">
          <Button variant="ghost" size="icon" onClick={() => navigate('/roles')}>
            <ArrowLeft className="w-5 h-5" />
          </Button>
          <div>
            <h1 className="text-3xl font-bold text-gray-900">
              {isNew ? 'Создание роли' : 'Редактирование роли'}
            </h1>
            <p className="text-gray-600 mt-1">
              {isNew
                ? 'Создайте новую роль с набором разрешений'
                : `Редактирование роли: ${role?.name}`}
            </p>
          </div>
        </div>
        {!isNew && !role?.isSystem && (
          <Button
            variant="danger"
            leftIcon={<Trash2 className="w-5 h-5" />}
            onClick={handleDelete}
            isLoading={deleteMutation.isPending}
          >
            Удалить
          </Button>
        )}
      </div>

      {/* Form */}
      <div className="bg-white rounded-lg border border-gray-200 p-6">
        <FormProvider {...form}>
          <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-6">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
              <FormInput
                name="name"
                label="Название роли"
                placeholder="Например: HR Manager"
                required
              />
              <FormInput
                name="description"
                label="Описание"
                placeholder="Описание назначения роли"
              />
            </div>

            <FormCheckbox
              name="isSystem"
              label="Системная роль"
              description="Системные роли нельзя удалить"
              disabled={!isNew && role?.isSystem}
            />

            {/* Permissions */}
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-4">
                Разрешения
                <span className="text-coral ml-1">*</span>
              </label>
              <div className="max-h-96 overflow-y-auto border border-gray-200 rounded-lg p-4 space-y-4 custom-scrollbar">
                {Object.entries(permissionsByResource).map(([resource, perms]) => (
                  <div key={resource} className="space-y-2">
                    <h4 className="font-semibold text-gray-900">{resource}</h4>
                    <div className="grid grid-cols-2 md:grid-cols-3 gap-3">
                      {perms.map((perm: PermissionDto) => (
                        <Checkbox
                          key={perm.id}
                          checked={selectedPermissionIds.includes(perm.id)}
                          onCheckedChange={(checked) => {
                            const current = form.getValues('permissionIds') || [];
                            if (checked) {
                              form.setValue('permissionIds', [...current, perm.id]);
                            } else {
                              form.setValue(
                                'permissionIds',
                                current.filter((id) => id !== perm.id)
                              );
                            }
                          }}
                          label={`${perm.action}${perm.field ? ` (${perm.field})` : ''}`}
                        />
                      ))}
                    </div>
                  </div>
                ))}
              </div>
              {form.formState.errors.permissionIds && (
                <p className="text-sm text-coral mt-2">
                  {form.formState.errors.permissionIds.message}
                </p>
              )}
            </div>

            <div className="flex justify-end gap-4 pt-4 border-t border-gray-200">
              <Button
                type="button"
                variant="outline"
                onClick={() => navigate('/roles')}
              >
                Отмена
              </Button>
              <Button
                type="submit"
                variant="primary"
                leftIcon={<Save className="w-5 h-5" />}
                isLoading={createMutation.isPending || updateMutation.isPending}
              >
                {isNew ? 'Создать роль' : 'Сохранить изменения'}
              </Button>
            </div>
          </form>
        </FormProvider>
      </div>
    </div>
  );
}
