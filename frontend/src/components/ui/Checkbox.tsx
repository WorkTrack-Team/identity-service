import React from 'react';
import * as CheckboxPrimitive from '@radix-ui/react-checkbox';
import { Check } from 'lucide-react';
import { cn } from '@utils/cn';

export interface CheckboxProps
  extends React.ComponentPropsWithoutRef<typeof CheckboxPrimitive.Root> {
  label?: string;
  description?: string;
  error?: string;
}

export const Checkbox = React.forwardRef<
  React.ElementRef<typeof CheckboxPrimitive.Root>,
  CheckboxProps
>(({ className, label, description, error, ...props }, ref) => {
  return (
    <div className="space-y-2">
      <div className="flex items-start gap-3">
        <CheckboxPrimitive.Root
          ref={ref}
          className={cn(
            'peer h-5 w-5 shrink-0 rounded border-2 border-gray-300',
            'focus:outline-none focus:ring-2 focus:ring-azure focus:ring-offset-2',
            'disabled:cursor-not-allowed disabled:opacity-50',
            'data-[state=checked]:bg-azure data-[state=checked]:border-azure',
            'data-[state=checked]:text-white',
            error && 'border-coral',
            className
          )}
          {...props}
        >
          <CheckboxPrimitive.Indicator
            className={cn('flex items-center justify-center text-current')}
          >
            <Check className="h-4 w-4" />
          </CheckboxPrimitive.Indicator>
        </CheckboxPrimitive.Root>
        {(label || description) && (
          <div className="space-y-1">
            {label && (
              <label
                htmlFor={props.id}
                className="text-sm font-medium text-gray-700 cursor-pointer peer-disabled:cursor-not-allowed peer-disabled:opacity-50"
              >
                {label}
                {props.required && <span className="text-coral ml-1">*</span>}
              </label>
            )}
            {description && (
              <p className="text-xs text-gray-500">{description}</p>
            )}
          </div>
        )}
      </div>
      {error && <p className="text-sm text-coral">{error}</p>}
    </div>
  );
});

Checkbox.displayName = 'Checkbox';
