import { Link } from 'react-router-dom';
import { Home, ArrowLeft } from 'lucide-react';
import { Button } from '@components/ui/Button';

export function NotFoundPage() {
  return (
    <div className="flex items-center justify-center min-h-screen bg-gradient-to-br from-gray-50 to-gray-100">
      <div className="text-center space-y-6 px-4">
        <div className="space-y-2">
          <h1 className="text-9xl font-bold gradient-text">404</h1>
          <h2 className="text-3xl font-semibold text-gray-800">Страница не найдена</h2>
          <p className="text-gray-600 max-w-md mx-auto">
            К сожалению, запрашиваемая страница не существует или была перемещена.
          </p>
        </div>
        
        <div className="flex gap-4 justify-center">
          <Button asChild variant="primary" size="lg">
            <Link to="/">
              <Home className="w-5 h-5 mr-2" />
              На главную
            </Link>
          </Button>
          <Button asChild variant="outline" size="lg" onClick={() => window.history.back()}>
            <Link to="#">
              <ArrowLeft className="w-5 h-5 mr-2" />
              Назад
            </Link>
          </Button>
        </div>
      </div>
    </div>
  );
}
