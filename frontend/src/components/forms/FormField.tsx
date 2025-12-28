import { useFormContext, Controller } from 'react-hook-form';
import { Input, type InputProps } from '@components/ui/Input';
import { Select, type SelectProps } from '@components/ui/Select';
import { Checkbox, type CheckboxProps } from '@components/ui/Checkbox';

interface FormFieldProps {
  name: string;
  label?: string;
  description?: string;
  className?: string;
}

export function FormInput({ name, label, description, className, ...props }: FormFieldProps & Omit<InputProps, 'name'>) {
  const {
    control,
    formState: { errors },
  } = useFormContext();

  return (
    <Controller
      name={name}
      control={control}
      render={({ field }) => (
        <Input
          {...field}
          {...props}
          label={label}
          description={description}
          error={errors[name]?.message as string}
          className={className}
        />
      )}
    />
  );
}

export function FormSelect({ name, label, description, className, ...props }: FormFieldProps & Omit<SelectProps, 'value' | 'onValueChange'>) {
  const {
    control,
    formState: { errors },
  } = useFormContext();

  return (
    <Controller
      name={name}
      control={control}
      render={({ field }) => (
        <Select
          {...props}
          value={field.value}
          onValueChange={field.onChange}
          label={label}
          description={description}
          error={errors[name]?.message as string}
          className={className}
        />
      )}
    />
  );
}

export function FormCheckbox({ name, label, description, className, ...props }: FormFieldProps & Omit<CheckboxProps, 'checked' | 'onCheckedChange'>) {
  const {
    control,
    formState: { errors },
  } = useFormContext();

  return (
    <Controller
      name={name}
      control={control}
      render={({ field }) => (
        <Checkbox
          {...props}
          checked={field.value}
          onCheckedChange={field.onChange}
          label={label}
          description={description}
          error={errors[name]?.message as string}
          className={className}
        />
      )}
    />
  );
}
