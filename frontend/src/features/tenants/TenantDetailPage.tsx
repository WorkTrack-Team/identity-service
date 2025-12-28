import { useParams, useNavigate } from 'react-router-dom';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { ArrowLeft, Save, Trash2 } from 'lucide-react';
import { Button } from '@components/ui/Button';
import { FormInput, FormCheckbox } from '@components/forms/FormField';
import { FormProvider } from 'react-hook-form';
import { tenantsApi } from '@app/api/rest';
import { toast } from 'sonner';
import { Skeleton } from '@components/ui/Skeleton';

const tenantSchema = z.object({
  name: z.string().min(2, 'Название слишком короткое'),
  slug: z.string().min(2, 'Slug слишком короткий').regex(/^[a-z0-9-]+$/, 'Slug может содержать только строчные буквы, цифры и дефисы'),
  domain: z.string().optional(),
  contactEmail: z.string().email('Некорректный email').optional().or(z.literal('')),
  isActive: z.boolean().default(true),
});

type TenantFormData = z.infer<typeof tenantSchema>;

export function TenantDetailPage() {
  const { tenantId } = useParams<{ tenantId: string }>();
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const isNew = tenantId === 'new';

  // Fetch tenant data
  const { data: tenant, isLoading: isLoadingTenant } = useQuery({
    queryKey: ['tenant', tenantId],
    queryFn: () => tenantsApi.getTenant(tenantId!).then((res) => res.data),
    enabled: !isNew && !!tenantId,
  });

  const form = useForm<TenantFormData>({
    resolver: zodResolver(tenantSchema),
    defaultValues: {
      name: tenant?.name || '',
      slug: tenant?.slug || '',
      domain: tenant?.domain || '',
      contactEmail: tenant?.contactEmail || '',
      isActive: tenant?.isActive ?? true,
    },
    values: tenant
      ? {
          name: tenant.name,
          slug: tenant.slug,
          domain: tenant.domain || '',
          contactEmail: tenant.contactEmail || '',
          isActive: tenant.isActive,
        }
      : undefined,
  });

  const createMutation = useMutation({
    mutationFn: (data: TenantFormData) => tenantsApi.createTenant(data),
    onSuccess: () => {
      toast.success('Арендатор успешно создан');
      queryClient.invalidateQueries({ queryKey: ['tenants'] });
      navigate('/tenants');
    },
    onError: (error: any) => {
      toast.error(error?.response?.data?.message || 'Ошибка при создании арендатора');
    },
  });

  const updateMutation = useMutation({
    mutationFn: (data: TenantFormData) => tenantsApi.updateTenant(tenantId!, data),
    onSuccess: () => {
      toast.success('Арендатор успешно обновлен');
      queryClient.invalidateQueries({ queryKey: ['tenant', tenantId] });
      queryClient.invalidateQueries({ queryKey: ['tenants'] });
    },
    onError: (error: any) => {
      toast.error(error?.response?.data?.message || 'Ошибка при обновлении арендатора');
    },
  });

  const deleteMutation = useMutation({
    mutationFn: () => tenantsApi.deleteTenant(tenantId!),
    onSuccess: () => {
      toast.success('Арендатор удален');
      queryClient.invalidateQueries({ queryKey: ['tenants'] });
      navigate('/tenants');
    },
    onError: (error: any) => {
      toast.error(error?.response?.data?.message || 'Ошибка при удалении арендатора');
    },
  });

  const onSubmit = (data: TenantFormData) => {
    if (isNew) {
      createMutation.mutate(data);
    } else {
      updateMutation.mutate(data);
    }
  };

  const handleDelete = () => {
    if (confirm('Вы уверены, что хотите удалить этого арендатора?')) {
      deleteMutation.mutate();
    }
  };

  if (isLoadingTenant && !isNew) {
    return (
      <div className="space-y-6">
        <Skeleton variant="rectangular" className="h-12 w-64" />
        <Skeleton variant="rectangular" className="h-96 w-full" />
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-4">
          <Button variant="ghost" size="icon" onClick={() => navigate('/tenants')}>
            <ArrowLeft className="w-5 h-5" />
          </Button>
          <div>
            <h1 className="text-3xl font-bold text-gray-900">
              {isNew ? 'Создание арендатора' : 'Редактирование арендатора'}
            </h1>
            <p className="text-gray-600 mt-1">
              {isNew
                ? 'Заполните форму для создания нового арендатора'
                : `Редактирование арендатора: ${tenant?.name}`}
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
                name="name"
                label="Название"
                placeholder="Название компании"
                required
              />
              <FormInput
                name="slug"
                label="Slug"
                placeholder="company-slug"
                required
                description="Уникальный идентификатор (только строчные буквы, цифры и дефисы)"
              />
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
              <FormInput
                name="domain"
                label="Домен"
                placeholder="example.com"
                description="Основной домен арендатора"
              />
              <FormInput
                name="contactEmail"
                label="Контактный email"
                type="email"
                placeholder="contact@example.com"
              />
            </div>

            <FormCheckbox
              name="isActive"
              label="Активен"
              description="Арендатор может использовать систему"
            />

            <div className="flex justify-end gap-4 pt-4 border-t border-gray-200">
              <Button
                type="button"
                variant="outline"
                onClick={() => navigate('/tenants')}
              >
                Отмена
              </Button>
              <Button
                type="submit"
                variant="primary"
                leftIcon={<Save className="w-5 h-5" />}
                isLoading={createMutation.isPending || updateMutation.isPending}
              >
                {isNew ? 'Создать арендатора' : 'Сохранить изменения'}
              </Button>
            </div>
          </form>
        </FormProvider>
      </div>
    </div>
  );
}
