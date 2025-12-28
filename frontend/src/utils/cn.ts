import { type ClassValue, clsx } from 'clsx';
import { twMerge } from 'tailwind-merge';

/**
 * Утилита для объединения классов Tailwind с поддержкой условных классов
 */
export function cn(...inputs: ClassValue[]) {
  return twMerge(clsx(inputs));
}
