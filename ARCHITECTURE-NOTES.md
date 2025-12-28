# Архитектурные заметки Identity Service

**Дата:** 2025-12-XX  
**Версия:** 1.0

---

## 🏗️ Архитектура сервисов WorkTrack

### Разделение ответственности

#### Identity Service (текущий сервис)
**Ответственность:**
- ✅ **Управление данными:**
  - Управление пользователями (CRUD)
  - Управление ролями (CRUD)
  - Управление разрешениями (CRUD)
  - Управление арендаторами (CRUD)
  - Назначение ролей пользователям
  - Назначение разрешений ролям

- ✅ **Проверка прав доступа (Authorization):**
  - RBAC проверки через gRPC API (`HasPermission`, `HasAnyPermission`, `HasAllPermissions`)
  - Получение всех разрешений пользователя
  - Permission Matrix Simulator (симуляция прав для тестирования)

- ✅ **Интеграции:**
  - Синхронизация пользователей с Keycloak (provisioning)
  - Публикация доменных событий (Kafka): `identity.user.created`, `identity.role.changed` и т.д.

**НЕ отвечает за:**
- ❌ **Аутентификацию (Authentication)** - login, register, проверка паролей
- ❌ **Выдачу JWT токенов** - генерация и валидация токенов
- ❌ **Управление сессиями** - активные сессии пользователей
- ❌ **Refresh tokens** - обновление токенов
- ❌ **Единый вход (SSO)** - Single Sign-On для всех сервисов

---

#### Authorization Service (будущий сервис)
**Ответственность:**
- ✅ **Аутентификация (Authentication):**
  - Login пользователей (проверка email/password)
  - Register новых пользователей
  - Проверка credentials через Keycloak
  - Восстановление пароля

- ✅ **Управление токенами:**
  - Выдача JWT токенов (access token, refresh token)
  - Валидация JWT токенов для **всех сервисов** WorkTrack
  - Обновление токенов (refresh token flow)
  - Отзыв токенов (logout, token revocation)

- ✅ **Управление сессиями:**
  - Активные сессии пользователей
  - Управление жизненным циклом сессий
  - Принудительный выход из всех устройств

- ✅ **Единый вход (SSO - Single Sign-On):**
  - **Централизованная аутентификация для всех сервисов**
  - Пользователь логинится один раз → получает доступ ко всем сервисам
  - Интеграция с внешними SSO провайдерами (SAML, OAuth2, OpenID Connect)
  - Единая точка входа для Core Service, Integration Service, Realtime Service и других

**Использование:**
- Будет использоваться **всеми сервисами** WorkTrack для:
  - Аутентификации пользователей
  - Валидации JWT токенов
  - Проверки активных сессий
- Core Service, Integration Service, Realtime Service и другие будут обращаться к Authorization Service для проверки токенов

---

## 🔄 Взаимодействие сервисов

### Текущая архитектура (MVP)

```
┌─────────────┐
│   Frontend  │
└──────┬──────┘
       │
       ├─────────────────┐
       │                 │
       ▼                 ▼
┌──────────────┐  ┌──────────────┐
│ Authorization│  │   Identity   │
│   Service    │  │   Service    │
│  (будущий)   │  │  (текущий)   │
└──────────────┘  └──────┬───────┘
                         │
                         │ gRPC/REST
                         │ RBAC checks
                         ▼
                  ┌──────────────┐
                  │ Core Service │
                  │  (будущий)   │
                  └──────────────┘
```

### Поток аутентификации и авторизации (будущий)

#### 1. Единый вход (SSO) - Пользователь логинится один раз
```
Пользователь → Frontend → Authorization Service (login)
                              ↓
                         Проверка через Keycloak
                              ↓
                         Выдача JWT токена
                              ↓
                         Frontend сохраняет токен
```

#### 2. Доступ к любому сервису (SSO работает автоматически)
```
Пользователь → Frontend → Core Service (с JWT токеном)
                              ↓
                         Core Service → Authorization Service (валидация токена)
                              ↓
                         ✅ Токен валиден → Проверка прав
                              ↓
                         Core Service → Identity Service gRPC (HasPermission)
                              ↓
                         ✅ Есть права → Возврат результата
```

#### 3. Доступ к другому сервису (тот же токен)
```
Пользователь → Frontend → Integration Service (с тем же JWT токеном)
                              ↓
                         Integration Service → Authorization Service (валидация)
                              ↓
                         ✅ Токен валиден → Проверка прав
                              ↓
                         Integration Service → Identity Service gRPC
                              ↓
                         ✅ Есть права → Возврат результата
```

**Ключевой момент:** Пользователь логинится **один раз** через Authorization Service, получает JWT токен, и этот токен работает для **всех сервисов** WorkTrack (SSO).

---

## 📋 API Endpoints

### Identity Service (текущий)

**REST API:**
- `/api/v1/tenants/*` - Управление арендаторами
- `/api/v1/users/*` - Управление пользователями
- `/api/v1/roles/*` - Управление ролями
- `/api/v1/permissions/*` - Управление разрешениями
- `/api/v2/rbac/simulate` - Permission Matrix Simulator

**gRPC API:**
- `AuthorizationFacade.HasPermission` - Проверка одного разрешения
- `AuthorizationFacade.HasAnyPermission` - Проверка любого из разрешений
- `AuthorizationFacade.HasAllPermissions` - Проверка всех разрешений
- `AuthorizationFacade.GetUserPermissions` - Получение всех разрешений

---

### Authorization Service (будущий)

**REST API (планируется):**
- `POST /api/v1/auth/login` - Вход пользователя
- `POST /api/v1/auth/register` - Регистрация пользователя
- `POST /api/v1/auth/refresh` - Обновление токена
- `POST /api/v1/auth/logout` - Выход пользователя
- `GET /api/v1/auth/validate` - Валидация токена (для других сервисов)

**Интеграции:**
- Keycloak - для аутентификации пользователей
- Identity Service - для получения информации о пользователе (опционально)

---

## 🔐 Безопасность

### JWT токены
- Выдаются Authorization Service
- Содержат информацию о пользователе (userId, tenantId, email)
- Валидируются Authorization Service для всех сервисов
- Используются для аутентификации во всех сервисах WorkTrack

### RBAC проверки
- Выполняются через Identity Service gRPC API
- Все сервисы обращаются к Identity Service для проверки прав
- Identity Service возвращает результат проверки разрешений

---

## 📊 Kafka Events

### Identity Service публикует:
- `identity.tenant.created`
- `identity.user.created`
- `identity.user.lifecycle`
- `identity.user.role-changed`
- `identity.role.created`
- `identity.role.permission-changed`
- `identity.permission.created`
- `identity.permission.changed`

### Authorization Service (будущий) может публиковать:
- `auth.user.logged-in`
- `auth.user.logged-out`
- `auth.token.refreshed`
- `auth.session.expired`

---

## ✅ Преимущества такой архитектуры

1. **Разделение ответственности:**
   - Identity Service - управление данными и проверка прав
   - Authorization Service - аутентификация и управление сессиями

2. **Масштабируемость:**
   - Каждый сервис может масштабироваться независимо
   - Authorization Service может обрабатывать аутентификацию для всех сервисов

3. **Безопасность:**
   - Централизованная валидация токенов
   - Единая точка управления сессиями

4. **Гибкость:**
   - Легко добавить новые методы аутентификации
   - Легко изменить логику проверки прав без влияния на аутентификацию

---

**Последнее обновление:** 2025-12-XX  
**Версия:** 1.0

