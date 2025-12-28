import { Outlet } from 'react-router-dom';
import { Sidebar } from './Sidebar';
import { Header } from './Header';
import { CommandPalette } from './CommandPalette';
import { useCommandPaletteStore } from '@hooks/use-command-palette';

export function DashboardLayout() {
  const { isOpen, close } = useCommandPaletteStore();

  return (
    <div className="flex h-screen bg-gray-50">
      <Sidebar />
      <div className="flex-1 flex flex-col overflow-hidden">
        <Header />
        <main className="flex-1 overflow-y-auto custom-scrollbar p-6">
          <Outlet />
        </main>
      </div>
      <CommandPalette isOpen={isOpen} onClose={close} />
    </div>
  );
}
