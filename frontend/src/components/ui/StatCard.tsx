import { LucideIcon, TrendingUp, TrendingDown, Minus } from 'lucide-react';
import { cn } from '@utils/cn';

interface StatCardProps {
  title: string;
  value: number | string;
  change?: string;
  trend?: 'up' | 'down' | 'neutral';
  icon: LucideIcon;
  iconColor?: string;
  iconBg?: string;
}

export function StatCard({
  title,
  value,
  change,
  trend = 'neutral',
  icon: Icon,
  iconColor = 'text-azure',
  iconBg = 'bg-azure-50',
}: StatCardProps) {
  return (
    <div className="bg-white rounded-lg border border-gray-200 p-6 hover:shadow-md transition-shadow">
      <div className="flex items-center justify-between mb-4">
        <div className={cn('w-12 h-12 rounded-lg flex items-center justify-center', iconBg)}>
          <Icon className={cn('w-6 h-6', iconColor)} />
        </div>
      </div>
      <div>
        <p className="text-sm text-gray-600 mb-1">{title}</p>
        <p className="text-3xl font-bold text-gray-900 mb-2">{value}</p>
        {change && (
          <div className="flex items-center gap-1 text-sm">
            {trend === 'up' && <TrendingUp className="w-4 h-4 text-mint" />}
            {trend === 'down' && <TrendingDown className="w-4 h-4 text-coral" />}
            {trend === 'neutral' && <Minus className="w-4 h-4 text-gray-400" />}
            <span
              className={cn(
                trend === 'up' && 'text-mint',
                trend === 'down' && 'text-coral',
                trend === 'neutral' && 'text-gray-500'
              )}
            >
              {change}
            </span>
          </div>
        )}
      </div>
    </div>
  );
}
