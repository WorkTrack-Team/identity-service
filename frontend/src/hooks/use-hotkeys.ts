import { useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { useCommandPaletteStore } from './use-command-palette';

export function useHotkeys() {
  const navigate = useNavigate();
  const { open, close } = useCommandPaletteStore();

  useEffect(() => {
    const handleKeyDown = (e: KeyboardEvent) => {
      // Command Palette (Ctrl/Cmd + K)
      if ((e.metaKey || e.ctrlKey) && e.key === 'k') {
        e.preventDefault();
        open();
        return;
      }

      // ESC - закрыть модалки
      if (e.key === 'Escape') {
        close();
        return;
      }

      // Навигация (G + буква)
      if (e.key === 'g' || e.key === 'G') {
        const gPressed = true;
        const timeout = setTimeout(() => {
          // Сбрасываем через 1 секунду
        }, 1000);

        const handleSecondKey = (e2: KeyboardEvent) => {
          clearTimeout(timeout);
          if (!gPressed) return;

          e2.preventDefault();
          switch (e2.key.toLowerCase()) {
            case 'd':
              navigate('/');
              break;
            case 'u':
              navigate('/users');
              break;
            case 'r':
              navigate('/roles');
              break;
            case 's':
              navigate('/permissions/simulate');
              break;
            case 't':
              navigate('/tenants');
              break;
            case 'a':
              navigate('/audit');
              break;
          }
          document.removeEventListener('keydown', handleSecondKey);
        };

        document.addEventListener('keydown', handleSecondKey, { once: true });
        return;
      }

      // Быстрые действия
      if (!e.metaKey && !e.ctrlKey && !e.altKey) {
        switch (e.key.toLowerCase()) {
          case 'n':
            if (window.location.pathname.includes('/users')) {
              navigate('/users/new');
            }
            break;
        }
      }
    };

    document.addEventListener('keydown', handleKeyDown);
    return () => {
      document.removeEventListener('keydown', handleKeyDown);
    };
  }, [navigate, open, close]);
}
