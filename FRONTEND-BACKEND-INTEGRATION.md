# Интеграция Frontend и Backend для Identity Service

## ✅ Что было исправлено

### 1. Подключение реальных API вызовов
**Проблема:** Frontend использовал mock данные вместо реальных API вызовов.

**Решение:**
- ✅ Исправлен `auth-store.ts` - подключены реальные API вызовы
- ✅ Добавлена поддержка `refreshToken` в state
- ✅ Реализован метод `refreshAccessToken()` для обновления токенов
- ✅ Добавлен метод `register()` для регистрации пользователей

### 2. Интеграция с бэкенд endpoints
**Соответствие:**

| Frontend API | Backend Endpoint | Статус |
|--------------|------------------|--------|
| `POST /api/v1/auth/login` | `POST /api/v1/auth/login` | ✅ Полное соответствие |
| `POST /api/v1/auth/register` | `POST /api/v1/auth/register` | ✅ Полное соответствие |
| `POST /api/v1/auth/refresh` | `POST /api/v1/auth/refresh` | ✅ Полное соответствие |
| `POST /api/v1/auth/logout` | `POST /api/v1/auth/logout` | ✅ Полное соответствие |

### 3. Структуры данных
**Login Response:**
```typescript
// Frontend ожидает:
{
  accessToken: string;
  refreshToken?: string;
  expiresIn: number;
  tokenType: string;
  user: {
    id: string;
    email: string;
    firstName: string;
    lastName: string;
    tenantId?: string;
  };
}

// Backend возвращает:
{
  AccessToken: string;
  RefreshToken?: string;
  ExpiresIn: number;
  TokenType: string;
  User: {
    Id: string;
    Email: string;
    FirstName: string;
    LastName: string;
    TenantId?: string;
  };
}
```
✅ **Полное соответствие** (FastEndpoints автоматически преобразует в camelCase)

**Register Response:**
```typescript
// Frontend ожидает:
{
  userId: string;
  email: string;
  firstName: string;
  lastName: string;
  message: string;
}

// Backend возвращает:
{
  UserId: string;
  Email: string;
  FirstName: string;
  LastName: string;
  Message: string;
}
```
✅ **Полное соответствие**

### 4. Refresh Token логика
- ✅ Автоматическое обновление токена при 401 ошибке
- ✅ Сохранение refresh token в localStorage
- ✅ Автоматический logout при неудачном refresh

### 5. CORS настройка
- ✅ CORS настроен для Development окружения
- ✅ Разрешены все origins, methods и headers (для разработки)
- ✅ В production нужно настроить конкретные origins

## 🔧 Конфигурация

### Frontend (Vite)
```typescript
// vite.config.ts
server: {
  port: 3000,
  proxy: {
    '/api': {
      target: 'http://localhost:5002',  // Backend порт
      changeOrigin: true,
    },
  },
}
```

### Backend (Identity API)
- Порт по умолчанию: **5002** (HTTP) или **5001** (HTTPS)
- CORS включен только в Development
- Endpoints доступны по пути `/api/v1/auth/*`

## 🚀 Как запустить

### 1. Запуск Backend
```bash
cd WorkTrack.Identity.New/src/Identity.Api
dotnet run
# Backend будет доступен на http://localhost:5002
```

### 2. Запуск Frontend
```bash
cd WorkTrack.Identity.New/frontend
npm install
npm run dev
# Frontend будет доступен на http://localhost:3000
# API запросы автоматически проксируются на http://localhost:5002
```

### 3. Проверка интеграции
1. Откройте http://localhost:3000/login
2. Введите email и пароль
3. Проверьте, что происходит реальный API вызов к бэкенду
4. Проверьте Network tab в DevTools - должен быть запрос к `/api/v1/auth/login`

## 📋 Чеклист интеграции

- [x] Frontend использует реальные API вызовы
- [x] Endpoints соответствуют между frontend и backend
- [x] Структуры данных совпадают
- [x] Refresh token логика реализована
- [x] CORS настроен для разработки
- [x] Vite proxy настроен правильно
- [ ] Создать страницу регистрации (опционально)
- [ ] Добавить обработку ошибок с локализацией
- [ ] Добавить loading states для всех операций

## ⚠️ Важные замечания

1. **CORS в Production:**
   - Текущая настройка CORS разрешает все origins (только для Development)
   - В production нужно настроить конкретные allowed origins в `ApiServiceInstaller.cs`

2. **API URL:**
   - В development: используется Vite proxy (`/api` → `http://localhost:5002`)
   - В production: нужно настроить `VITE_API_URL` environment variable

3. **Refresh Token:**
   - Refresh token автоматически обновляется при 401 ошибке
   - Токены сохраняются в localStorage через zustand persist

4. **Обработка ошибок:**
   - Ошибки валидации приходят с бэкенда
   - Нужно добавить обработку специфичных ошибок (например, "Пользователь не найден")

## 🔍 Отладка

### Проверка API вызовов
1. Откройте DevTools → Network
2. Фильтр: XHR/Fetch
3. Проверьте запросы к `/api/v1/auth/*`
4. Проверьте статус ответов и данные

### Проверка CORS
Если видите CORS ошибки:
1. Убедитесь, что backend запущен
2. Проверьте, что `ASPNETCORE_ENVIRONMENT=Development`
3. Проверьте настройки CORS в `ApiServiceInstaller.cs`

### Проверка токенов
1. DevTools → Application → Local Storage
2. Найдите ключ `auth-storage`
3. Проверьте наличие `token` и `refreshToken`

## 📝 Следующие шаги

1. **Создать страницу регистрации** (если нужна)
2. **Добавить обработку специфичных ошибок** с локализацией
3. **Добавить loading states** для всех операций
4. **Настроить CORS для production** с конкретными origins
5. **Добавить тесты** для интеграции frontend-backend

