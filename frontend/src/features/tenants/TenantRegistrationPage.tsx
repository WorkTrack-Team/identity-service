import { useState } from 'react';
import { useMutation } from '@tanstack/react-query';
import { useNavigate } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { ArrowLeft, Building2, User, Settings, CheckCircle } from 'lucide-react';
import { Button } from '@components/ui/Button';
import { FormInput, FormCheckbox } from '@components/forms/FormField';
import { FormProvider } from 'react-hook-form';
import { tenantsApi } from '@app/api/rest';
import { toast } from 'sonner';

const registrationSchema = z
  .object({
    // Tenant info
    name: z.string().min(2, 'Название слишком короткое'),
    slug: z.string().min(2, 'Slug слишком короткий').regex(/^[a-z0-9-]+$/, 'Slug может содержать только строчные буквы, цифры и дефисы'),
    domain: z.string().optional(),
    contactEmail: z.string().email('Некорректный email'),
    // Admin user
    adminEmail: z.string().email('Некорректный email'),
    adminFirstName: z.string().min(2, 'Имя слишком короткое'),
    adminLastName: z.string().min(2, 'Фамилия слишком короткая'),
    adminPassword: z.string().min(8, 'Пароль должен содержать минимум 8 символов'),
    adminPasswordConfirm: z.string(),
    // Settings
    enableDemoData: z.boolean().default(false),
    enableAutomation: z.boolean().default(true),
    enableNotifications: z.boolean().default(true),
  })
  .refine((data) => data.adminPassword === data.adminPasswordConfirm, {
    message: 'Пароли не совпадают',
    path: ['adminPasswordConfirm'],
  });

type RegistrationFormData = z.infer<typeof registrationSchema>;

const steps = [
  { id: 1, title: 'Информация об арендаторе', icon: Building2 },
  { id: 2, title: 'Администратор', icon: User },
  { id: 3, title: 'Настройки', icon: Settings },
];

export function TenantRegistrationPage() {
  const navigate = useNavigate();
  const [currentStep, setCurrentStep] = useState(1);

  const form = useForm<RegistrationFormData>({
    resolver: zodResolver(registrationSchema),
    defaultValues: {
      name: '',
      slug: '',
      domain: '',
      contactEmail: '',
      adminEmail: '',
      adminFirstName: '',
      adminLastName: '',
      adminPassword: '',
      adminPasswordConfirm: '',
      enableDemoData: false,
      enableAutomation: true,
      enableNotifications: true,
    },
    mode: 'onChange',
  });

  const registerMutation = useMutation({
    mutationFn: (data: RegistrationFormData) => {
      const {
        adminEmail,
        adminFirstName,
        adminLastName,
        adminPassword,
        enableDemoData,
        enableAutomation,
        enableNotifications,
        ...tenantData
      } = data;

      return tenantsApi.registerTenant({
        ...tenantData,
        adminUser: {
          email: adminEmail,
          firstName: adminFirstName,
          lastName: adminLastName,
          password: adminPassword,
        },
        settings: {
          enableDemoData,
          enableAutomation,
          enableNotifications,
        },
      });
    },
    onSuccess: () => {
      toast.success('Арендатор успешно зарегистрирован');
      navigate('/tenants');
    },
    onError: (error: any) => {
      toast.error(error?.response?.data?.message || 'Ошибка при регистрации арендатора');
    },
  });

  const onSubmit = (data: RegistrationFormData) => {
    if (currentStep < steps.length) {
      setCurrentStep(currentStep + 1);
    } else {
      registerMutation.mutate(data);
    }
  };

  const handleNext = async () => {
    const fieldsToValidate = getFieldsForStep(currentStep);
    const isValid = await form.trigger(fieldsToValidate as any);
    if (isValid) {
      setCurrentStep(currentStep + 1);
    }
  };

  const handleBack = () => {
    setCurrentStep(currentStep - 1);
  };

  const getFieldsForStep = (step: number): (keyof RegistrationFormData)[] => {
    switch (step) {
      case 1:
        return ['name', 'slug', 'contactEmail'];
      case 2:
        return ['adminEmail', 'adminFirstName', 'adminLastName', 'adminPassword', 'adminPasswordConfirm'];
      case 3:
        return [];
      default:
        return [];
    }
  };

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center gap-4">
        <Button variant="ghost" size="icon" onClick={() => navigate('/tenants')}>
          <ArrowLeft className="w-5 h-5" />
        </Button>
        <div>
          <h1 className="text-3xl font-bold text-gray-900">Регистрация арендатора</h1>
          <p className="text-gray-600 mt-2">Создайте нового арендатора с администратором</p>
        </div>
      </div>

      {/* Progress Steps */}
      <div className="bg-white rounded-lg border border-gray-200 p-6">
        <div className="flex items-center justify-between">
          {steps.map((step, index) => {
            const StepIcon = step.icon;
            const isActive = currentStep === step.id;
            const isCompleted = currentStep > step.id;

            return (
              <div key={step.id} className="flex items-center flex-1">
                <div className="flex items-center gap-3">
                  <div
                    className={`w-10 h-10 rounded-full flex items-center justify-center ${
                      isActive || isCompleted
                        ? 'bg-azure text-white'
                        : 'bg-gray-200 text-gray-500'
                    }`}
                  >
                    {isCompleted ? (
                      <CheckCircle className="w-6 h-6" />
                    ) : (
                      <StepIcon className="w-5 h-5" />
                    )}
                  </div>
                  <div>
                    <div className="text-sm font-medium text-gray-700">{step.title}</div>
                    <div className="text-xs text-gray-500">Шаг {step.id}</div>
                  </div>
                </div>
                {index < steps.length - 1 && (
                  <div
                    className={`flex-1 h-1 mx-4 ${
                      isCompleted ? 'bg-azure' : 'bg-gray-200'
                    }`}
                  />
                )}
              </div>
            );
          })}
        </div>
      </div>

      {/* Form */}
      <div className="bg-white rounded-lg border border-gray-200 p-6">
        <FormProvider {...form}>
          <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-6">
            {/* Step 1: Tenant Info */}
            {currentStep === 1 && (
              <div className="space-y-6">
                <h2 className="text-xl font-semibold flex items-center gap-2">
                  <Building2 className="w-5 h-5" />
                  Информация об арендаторе
                </h2>
                <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                  <FormInput
                    name="name"
                    label="Название компании"
                    placeholder="ООО Компания"
                    required
                  />
                  <FormInput
                    name="slug"
                    label="Slug"
                    placeholder="company-slug"
                    required
                    description="Уникальный идентификатор"
                  />
                </div>
                <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                  <FormInput
                    name="domain"
                    label="Домен (опционально)"
                    placeholder="example.com"
                  />
                  <FormInput
                    name="contactEmail"
                    label="Контактный email"
                    type="email"
                    placeholder="contact@example.com"
                    required
                  />
                </div>
              </div>
            )}

            {/* Step 2: Admin User */}
            {currentStep === 2 && (
              <div className="space-y-6">
                <h2 className="text-xl font-semibold flex items-center gap-2">
                  <User className="w-5 h-5" />
                  Администратор
                </h2>
                <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                  <FormInput
                    name="adminFirstName"
                    label="Имя"
                    placeholder="Иван"
                    required
                  />
                  <FormInput
                    name="adminLastName"
                    label="Фамилия"
                    placeholder="Иванов"
                    required
                  />
                </div>
                <FormInput
                  name="adminEmail"
                  label="Email"
                  type="email"
                  placeholder="admin@example.com"
                  required
                />
                <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                  <FormInput
                    name="adminPassword"
                    label="Пароль"
                    type="password"
                    placeholder="Минимум 8 символов"
                    required
                  />
                  <FormInput
                    name="adminPasswordConfirm"
                    label="Подтверждение пароля"
                    type="password"
                    placeholder="Повторите пароль"
                    required
                  />
                </div>
              </div>
            )}

            {/* Step 3: Settings */}
            {currentStep === 3 && (
              <div className="space-y-6">
                <h2 className="text-xl font-semibold flex items-center gap-2">
                  <Settings className="w-5 h-5" />
                  Настройки
                </h2>
                <div className="space-y-4">
                  <FormCheckbox
                    name="enableDemoData"
                    label="Включить демо-данные"
                    description="Создать примерные данные для тестирования"
                  />
                  <FormCheckbox
                    name="enableAutomation"
                    label="Включить автоматизацию"
                    description="Автоматические процессы и уведомления"
                  />
                  <FormCheckbox
                    name="enableNotifications"
                    label="Включить уведомления"
                    description="Email и push уведомления"
                  />
                </div>
              </div>
            )}

            {/* Navigation */}
            <div className="flex justify-between pt-4 border-t border-gray-200">
              <Button
                type="button"
                variant="outline"
                onClick={currentStep === 1 ? () => navigate('/tenants') : handleBack}
                disabled={currentStep === 1}
              >
                Назад
              </Button>
              {currentStep < steps.length ? (
                <Button
                  type="button"
                  variant="primary"
                  onClick={handleNext}
                >
                  Далее
                </Button>
              ) : (
                <Button
                  type="submit"
                  variant="primary"
                  isLoading={registerMutation.isPending}
                >
                  Зарегистрировать
                </Button>
              )}
            </div>
          </form>
        </FormProvider>
      </div>
    </div>
  );
}
