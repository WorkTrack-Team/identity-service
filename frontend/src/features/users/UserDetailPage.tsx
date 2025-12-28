import { useParams, useNavigate } from 'react-router-dom';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { ArrowLeft, Save, Trash2 } from 'lucide-react';
import { Button } from '@components/ui/Button';
import { FormInput, FormSelect, FormCheckbox } from '@components/forms/FormField';
import { FormProvider } from 'react-hook-form';
import { usersApi, rolesApi } from '@app/api/rest';
import { useAuthStore } from '@stores/auth-store';
import { toast } from 'sonner';
import { Skeleton } from '@components/ui/Skeleton';

const userSchema = z.object({
  email: z.string().email('Некорректный email'),
  firstName: z.string().min(2, 'Имя слишком короткое'),
  lastName: z.string().min(2, 'Фамилия слишком короткая'),
  isActive: z.boolean().default(true),
  roleIds: z.array(z.string()).optional(),
});

type UserFormData = z.infer<typeof userSchema>;

export function UserDetailPage() {
  const { userId } = useParams<{ userId: string }>();
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const isNew = userId === 'new';

  // Fetch user data
  const { data: user, isLoading: isLoadingUser } = useQuery({
    queryKey: ['user', userId],
    queryFn: () => usersApi.getUser(userId!).then((res) => res.data),
    enabled: !isNew && !!userId,
  });

  // Fetch roles for selection
  const { data: rolesData } = useQuery({
    queryKey: ['roles'],
    queryFn: () => rolesApi.getRoles().then((res) => res.data),
  });

  // Fetch user roles
  const { data: userRoles } = useQuery({
    queryKey: ['user-roles', userId],
    queryFn: () => usersApi.getUserRoles(userId!).then((res) => res.data),
    enabled: !isNew && !!userId,
  });

  const form = useForm<UserFormData>({
    resolver: zodResolver(userSchema),
    defaultValues: {
      email: user?.email || '',
      firstName: user?.firstName || '',
      lastName: user?.lastName || '',
      isActive: user?.isActive ?? true,
      roleIds: userRoles || [],
    },
    values: user
      ? {
          email: user.email,
          firstName: user.firstName,
          lastName: user.lastName,
          isActive: user.isActive,
          roleIds: userRoles || [],
        }
      : undefined,
  });

  const { tenant } = useAuthStore();

  const createMutation = useMutation({
    mutationFn: (data: UserFormData) => {
      const { roleIds, ...userData } = data;
      return usersApi.createUser({
        tenantId: tenant?.id || '',
        ...userData,
      });
    },
    onSuccess: () => {
      toast.success('Пользователь успешно создан');
      queryClient.invalidateQueries({ queryKey: ['users'] });
      navigate('/users');
    },
    onError: (error: any) => {
      toast.error(error?.response?.data?.message || 'Ошибка при создании пользователя');
    },
  });

  const updateMutation = useMutation({
    mutationFn: (data: UserFormData) => {
      const { roleIds, ...userData } = data;
      return usersApi.updateUser(userId!, userData);
    },
    onSuccess: () => {
      toast.success('Пользователь успешно обновлен');
      queryClient.invalidateQueries({ queryKey: ['user', userId] });
      queryClient.invalidateQueries({ queryKey: ['users'] });
    },
    onError: (error: any) => {
      toast.error(error?.response?.data?.message || 'Ошибка при обновлении пользователя');
    },
  });

  const deleteMutation = useMutation({
    mutationFn: () => usersApi.deleteUser(userId!),
    onSuccess: () => {
      toast.success('Пользователь удален');
      queryClient.invalidateQueries({ queryKey: ['users'] });
      navigate('/users');
    },
    onError: (error: any) => {
      toast.error(error?.response?.data?.message || 'Ошибка при удалении пользователя');
    },
  });

  const onSubmit = (data: UserFormData) => {
    if (isNew) {
      createMutation.mutate(data);
    } else {
      updateMutation.mutate(data);
    }
  };

  const handleDelete = () => {
    if (confirm('Вы уверены, что хотите удалить этого пользователя?')) {
      deleteMutation.mutate();
    }
  };

  if (isLoadingUser && !isNew) {
    return (
      <div className="space-y-6">
        <Skeleton variant="rectangular" className="h-12 w-64" />
        <Skeleton variant="rectangular" className="h-96 w-full" />
      </div>
    );
  }

  const roleOptions =
    rolesData?.items.map((role) => ({
      value: role.id,
      label: role.name,
    })) || [];

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-4">
          <Button
            variant="ghost"
            size="icon"
            onClick={() => navigate('/users')}
          >
            <ArrowLeft className="w-5 h-5" />
          </Button>
          <div>
            <h1 className="text-3xl font-bold text-gray-900">
              {isNew ? 'Создание пользователя' : 'Редактирование пользователя'}
            </h1>
            <p className="text-gray-600 mt-1">
              {isNew
                ? 'Заполните форму для создания нового пользователя'
                : `Редактирование пользователя: ${user?.email}`}
            </p>
          </div>
        </div>
        {!isNew && (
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
                name="firstName"
                label="Имя"
                placeholder="Введите имя"
                required
              />
              <FormInput
                name="lastName"
                label="Фамилия"
                placeholder="Введите фамилию"
                required
              />
            </div>

            <FormInput
              name="email"
              label="Email"
              type="email"
              placeholder="user@example.com"
              required
            />

            <FormSelect
              name="roleIds"
              label="Роли"
              options={roleOptions}
              description="Выберите роли для пользователя"
            />

            <FormCheckbox
              name="isActive"
              label="Активен"
              description="Пользователь может войти в систему"
            />

            <div className="flex justify-end gap-4 pt-4 border-t border-gray-200">
              <Button
                type="button"
                variant="outline"
                onClick={() => navigate('/users')}
              >
                Отмена
              </Button>
              <Button
                type="submit"
                variant="primary"
                leftIcon={<Save className="w-5 h-5" />}
                isLoading={createMutation.isPending || updateMutation.isPending}
              >
                {isNew ? 'Создать пользователя' : 'Сохранить изменения'}
              </Button>
            </div>
          </form>
        </FormProvider>
      </div>
    </div>
  );
}
