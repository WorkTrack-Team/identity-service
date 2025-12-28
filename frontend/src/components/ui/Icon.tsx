import { LucideIcon } from 'lucide-react';
import { cn } from '@utils/cn';

export type IconColor = 'midnight' | 'celestial' | 'azure' | 'coral' | 'mint' | 'gray';

interface IconProps {
  icon: LucideIcon;
  size?: 'xs' | 'sm' | 'md' | 'lg' | 'xl';
  color?: IconColor;
  className?: string;
}

const sizeClasses = {
  xs: 'w-3 h-3',
  sm: 'w-4 h-4',
  md: 'w-5 h-5',
  lg: 'w-6 h-6',
  xl: 'w-8 h-8',
};

const colorClasses: Record<IconColor, string> = {
  midnight: 'text-midnight',
  celestial: 'text-celestial',
  azure: 'text-azure',
  coral: 'text-coral',
  mint: 'text-mint',
  gray: 'text-gray-500',
};

export function Icon({ icon: IconComponent, size = 'md', color = 'azure', className }: IconProps) {
  return (
    <IconComponent
      className={cn(sizeClasses[size], colorClasses[color], className)}
    />
  );
}

// Градиентные иконки для особых случаев
interface GradientIconProps {
  icon: LucideIcon;
  size?: 'xs' | 'sm' | 'md' | 'lg' | 'xl';
  gradient?: 'midnight-celestial' | 'celestial-azure' | 'azure-mint' | 'coral-mint' | 'full';
  className?: string;
}

const gradientClasses: Record<string, string> = {
  'midnight-celestial': 'bg-gradient-to-r from-midnight to-celestial bg-clip-text text-transparent',
  'celestial-azure': 'bg-gradient-to-r from-celestial to-azure bg-clip-text text-transparent',
  'azure-mint': 'bg-gradient-to-r from-azure to-mint bg-clip-text text-transparent',
  'coral-mint': 'bg-gradient-to-r from-coral to-mint bg-clip-text text-transparent',
  'full': 'bg-gradient-to-r from-midnight via-celestial via-azure to-mint bg-clip-text text-transparent',
};

export function GradientIcon({ 
  icon: IconComponent, 
  size = 'md', 
  gradient = 'azure-mint',
  className 
}: GradientIconProps) {
  return (
    <IconComponent
      className={cn(sizeClasses[size], gradientClasses[gradient], className)}
    />
  );
}

// Иконка с фоном в корпоративных цветах
interface IconWithBackgroundProps {
  icon: LucideIcon;
  size?: 'xs' | 'sm' | 'md' | 'lg' | 'xl';
  bgColor?: 'midnight' | 'celestial' | 'azure' | 'coral' | 'mint';
  iconColor?: 'white' | 'midnight' | 'celestial' | 'azure' | 'coral' | 'mint';
  className?: string;
}

const bgColorClasses: Record<string, string> = {
  midnight: 'bg-midnight',
  celestial: 'bg-celestial',
  azure: 'bg-azure',
  coral: 'bg-coral',
  mint: 'bg-mint',
};

const iconColorClasses: Record<string, string> = {
  white: 'text-white',
  midnight: 'text-midnight',
  celestial: 'text-celestial',
  azure: 'text-azure',
  coral: 'text-coral',
  mint: 'text-mint',
};

export function IconWithBackground({ 
  icon: IconComponent, 
  size = 'md', 
  bgColor = 'azure',
  iconColor = 'white',
  className 
}: IconWithBackgroundProps) {
  return (
    <div className={cn(
      'rounded-lg p-2 flex items-center justify-center',
      bgColorClasses[bgColor],
      className
    )}>
      <IconComponent className={cn(sizeClasses[size], iconColorClasses[iconColor])} />
    </div>
  );
}

