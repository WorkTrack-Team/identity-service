/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./index.html",
    "./src/**/*.{js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {
      colors: {
        // WorkTrack Brand Colors
        primary: {
          50: '#eff6ff',
          100: '#dbeafe',
          200: '#bfdbfe',
          300: '#93c5fd',
          400: '#60a5fa',
          500: '#3b82f6',
          600: '#2563eb',
          700: '#1d4ed8',
          800: '#1e40af',
          900: '#1e3a8a',
          950: '#172554',
        },
        // Midnight Navy
        midnight: {
          DEFAULT: '#0A1A3A',
          50: '#E8ECF1',
          100: '#D1D9E3',
          200: '#A3B3C7',
          300: '#758DAB',
          400: '#47678F',
          500: '#0A1A3A',
          600: '#08142E',
          700: '#060E22',
          800: '#040816',
          900: '#02020A',
        },
        // Celestial Blue
        celestial: {
          DEFAULT: '#2A4B8C',
          50: '#E8ECF1',
          100: '#D1D9E3',
          200: '#A3B3C7',
          300: '#758DAB',
          400: '#4F6B8F',
          500: '#2A4B8C',
          600: '#1F3A6B',
          700: '#15294A',
          800: '#0A1829',
          900: '#050708',
        },
        // Azure Mist
        azure: {
          DEFAULT: '#5A8FDB',
          50: '#EFF6FF',
          100: '#DFEDFF',
          200: '#BFDBFF',
          300: '#9FC9FF',
          400: '#7FB7FF',
          500: '#5A8FDB',
          600: '#4A7FCB',
          700: '#3A6FBB',
          800: '#2A5FAB',
          900: '#1A4F9B',
        },
        // Coral Glow
        coral: {
          DEFAULT: '#FF7A67',
          50: '#FFF5F3',
          100: '#FFEBE7',
          200: '#FFD7CF',
          300: '#FFC3B7',
          400: '#FFAF9F',
          500: '#FF7A67',
          600: '#FF6A57',
          700: '#FF5A47',
          800: '#FF4A37',
          900: '#FF3A27',
        },
        // Mint Frost
        mint: {
          DEFAULT: '#4CD9B1',
          50: '#F0FDFA',
          100: '#E1FBF5',
          200: '#C3F7EB',
          300: '#A5F3E1',
          400: '#87EFD7',
          500: '#4CD9B1',
          600: '#3DC9A1',
          700: '#2EB991',
          800: '#1FA981',
          900: '#109971',
        },
        // Semantic colors
        semantic: {
          success: '#10b981',
          warning: '#f59e0b',
          error: '#ef4444',
          info: '#3b82f6',
        },
        // Gray scale
        gray: {
          50: '#f9fafb',
          100: '#f3f4f6',
          200: '#e5e7eb',
          300: '#d1d5db',
          400: '#9ca3af',
          500: '#6b7280',
          600: '#4b5563',
          700: '#374151',
          800: '#1f2937',
          900: '#111827',
          950: '#030712',
        },
      },
      fontFamily: {
        sans: ['Inter', 'system-ui', 'sans-serif'],
        mono: ['JetBrains Mono', 'monospace'],
      },
      fontSize: {
        xs: ['0.75rem', { lineHeight: '1rem' }],
        sm: ['0.875rem', { lineHeight: '1.25rem' }],
        base: ['1rem', { lineHeight: '1.5rem' }],
        lg: ['1.125rem', { lineHeight: '1.75rem' }],
        xl: ['1.25rem', { lineHeight: '1.75rem' }],
        '2xl': ['1.5rem', { lineHeight: '2rem' }],
        '3xl': ['1.875rem', { lineHeight: '2.25rem' }],
        '4xl': ['2.25rem', { lineHeight: '2.5rem' }],
      },
      spacing: {
        px: '1px',
        0.5: '0.125rem',
        1.5: '0.375rem',
        2.5: '0.625rem',
        3.5: '0.875rem',
      },
      borderRadius: {
        sm: '8px',
        md: '12px',
        lg: '20px',
        full: '9999px',
      },
      boxShadow: {
        sm: '0 2px 4px rgba(0, 0, 0, 0.05)',
        md: '0 4px 16px rgba(0, 0, 0, 0.1)',
        lg: '0 10px 40px rgba(0, 0, 0, 0.15)',
        glass: '0 8px 32px rgba(31, 38, 135, 0.2)',
      },
      backdropBlur: {
        xs: '2px',
      },
      animation: {
        'slide-in': 'slideIn 0.3s cubic-bezier(0.4, 0, 0.2, 1)',
        'fade-in': 'fadeIn 0.2s ease',
        'gentle-pulse': 'gentlePulse 2s ease-in-out infinite',
      },
      keyframes: {
        slideIn: {
          from: { opacity: '0', transform: 'translateY(10px)' },
          to: { opacity: '1', transform: 'translateY(0)' },
        },
        fadeIn: {
          from: { opacity: '0' },
          to: { opacity: '1' },
        },
        gentlePulse: {
          '0%, 100%': { opacity: '1' },
          '50%': { opacity: '0.8' },
        },
      },
    },
  },
  plugins: [],
}
