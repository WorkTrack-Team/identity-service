const getEnv = (key: string, defaultValue: string): string => {
  if (typeof import.meta !== 'undefined' && import.meta.env) {
    return (import.meta.env as Record<string, string>)[key] || defaultValue;
  }
  return defaultValue;
};

// В Docker окружении используем относительный путь /api (проксируется через nginx)
// В dev окружении используем полный URL или относительный путь (если используется vite proxy)
// Vite proxy настроен в vite.config.ts для dev окружения
const apiBaseUrl = getEnv('VITE_API_URL', '/api');

export const config = {
  api: {
    baseUrl: apiBaseUrl,
    wsUrl: getEnv('VITE_WS_URL', 'ws://localhost:5002'),
    grpcUrl: getEnv('VITE_GRPC_URL', 'http://localhost:5001'),
  },
  keycloak: {
    url: getEnv('VITE_KEYCLOAK_URL', 'http://localhost:8080'),
    realm: getEnv('VITE_KEYCLOAK_REALM', 'worktrack'),
    clientId: getEnv('VITE_KEYCLOAK_CLIENT_ID', 'worktrack-web'),
  },
  app: {
    name: getEnv('VITE_APP_NAME', 'WorkTrack Identity'),
    version: getEnv('VITE_APP_VERSION', '1.0.0'),
  },
  sentry: {
    dsn: getEnv('VITE_SENTRY_DSN', ''),
  },
} as const;
