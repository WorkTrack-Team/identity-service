# Ответственность сервисов WorkTrack

**Дата:** 2025-12-XX  
**Версия:** 1.0

---

## 📋 Identity Service - За что отвечает?

### ✅ Основная ответственность

Identity Service отвечает за **управление идентичностью и проверку прав доступа (Authorization)**.

#### 1. Управление данными (Identity Management)
- ✅ **Пользователи (Users):**
  - CRUD операции (создание, чтение, обновление, удаление)
  - Хранение атрибутов пользователей (email, имя, фамилия)
  - Управление статусом активности пользователей
  - Синхронизация с Keycloak (provisioning)

- ✅ **Роли (Roles):**
  - CRUD операции
  - Системные роли (Admin, User, Viewer)
  - Кастомные роли для арендаторов
  - Иерархия ролей

- ✅ **Разрешения (Permissions):**
  - CRUD операции
  - Матрица разрешений (Resource.Action)
  - Полевые разрешения (Field-Level ACL)
  - Группировка разрешений

- ✅ **Арендаторы (Tenants):**
  - CRUD операции
  - Управление мультитенантностью
  - Настройки арендаторов

#### 2. Проверка прав доступа (Authorization)
- ✅ **RBAC проверки:**
  - Проверка одного разрешения (`HasPermission`)
  - Проверка любого из разрешений (`HasAnyPermission`)
  - Проверка всех разрешений (`HasAllPermissions`)
  - Получение всех разрешений пользователя (`GetUserPermissions`)

- ✅ **Permission Matrix Simulator:**
  - Симуляция прав для тестирования
  - "View as user" - посмотреть права другого пользователя
  - Детальные объяснения почему есть/нет прав

#### 3. Интеграции и события
- ✅ **Keycloak:**
  - Синхронизация пользователей (provisioning)
  - НЕ аутентификация (это делает Authorization Service)

- ✅ **Kafka события:**
  - `identity.user.created` - Создание пользователя
  - `identity.user.lifecycle` - Изменение статуса
  - `identity.user.role-changed` - Изменение ролей
  - `identity.role.created` - Создание роли
  - `identity.role.permission-changed` - Изменение разрешений
  - `identity.permission.created` - Создание разрешения
  - `identity.tenant.created` - Создание арендатора

---

### ❌ Identity Service НЕ отвечает за:

- ❌ **Аутентификацию (Authentication):**
  - Login/Register пользователей
  - Проверка паролей
  - Восстановление пароля

- ❌ **Управление токенами:**
  - Выдача JWT токенов
  - Валидация JWT токенов
  - Refresh tokens

- ❌ **Управление сессиями:**
  - Активные сессии пользователей
  - Принудительный выход

- ❌ **Единый вход (SSO):**
  - Single Sign-On для всех сервисов
  - Интеграция с внешними SSO провайдерами

---

## 🔐 Authorization Service - За что отвечает?

### ✅ Основная ответственность

Authorization Service отвечает за **аутентификацию и единый вход (SSO) для всех сервисов WorkTrack**.

#### 1. Аутентификация (Authentication)
- ✅ **Login/Register:**
  - Проверка credentials (email/password)
  - Регистрация новых пользователей
  - Интеграция с Keycloak для проверки паролей
  - Восстановление пароля

#### 2. Управление токенами
- ✅ **JWT токены:**
  - Выдача access token и refresh token
  - Валидация токенов для **всех сервисов** WorkTrack
  - Обновление токенов (refresh token flow)
  - Отзыв токенов (logout, revocation)

#### 3. Управление сессиями
- ✅ **Активные сессии:**
  - Отслеживание активных сессий пользователей
  - Управление жизненным циклом сессий
  - Принудительный выход из всех устройств
  - Ограничение количества одновременных сессий

#### 4. Единый вход (SSO - Single Sign-On)
- ✅ **Централизованная аутентификация:**
  - Пользователь логинится **один раз** → получает доступ ко **всем сервисам**
  - Единая точка входа для:
    - Core Service
    - Integration Service
    - Realtime Service
    - Analytics Service
    - И других сервисов WorkTrack

- ✅ **Интеграция с внешними SSO провайдерами:**
  - SAML 2.0
  - OAuth2 / OpenID Connect
  - LDAP / Active Directory
  - Google Workspace / Microsoft 365

---

## 🔄 Взаимодействие сервисов

### Пример: Пользователь работает с Core Service

```
1. Аутентификация (один раз):
   Frontend → Authorization Service (login)
              ↓
         Проверка через Keycloak
              ↓
         Выдача JWT токена
              ↓
         Frontend сохраняет токен

2. Запрос к Core Service:
   Frontend → Core Service (с JWT токеном)
              ↓
         Core Service → Authorization Service (валидация токена)
              ↓
         ✅ Токен валиден

3. Проверка прав:
   Core Service → Identity Service gRPC (HasPermission)
              ↓
         ✅ Есть права → Выполнение операции
```

### Пример: Пользователь переходит в Integration Service

```
Frontend → Integration Service (с тем же JWT токеном)
              ↓
         Integration Service → Authorization Service (валидация)
              ↓
         ✅ Токен валиден (SSO работает!)
              ↓
         Integration Service → Identity Service gRPC (проверка прав)
              ↓
         ✅ Есть права → Доступ разрешен
```

**Ключевой момент:** Пользователь логинится **один раз**, и токен работает для **всех сервисов** (SSO).

---

## 📊 Сравнительная таблица

| Функция | Identity Service | Authorization Service |
|---------|-----------------|---------------------|
| **Управление пользователями** | ✅ CRUD | ❌ |
| **Управление ролями** | ✅ CRUD | ❌ |
| **Управление разрешениями** | ✅ CRUD | ❌ |
| **Проверка прав (RBAC)** | ✅ gRPC/REST | ❌ |
| **Permission Simulator** | ✅ | ❌ |
| **Login/Register** | ❌ | ✅ |
| **Выдача JWT токенов** | ❌ | ✅ |
| **Валидация токенов** | ❌ | ✅ (для всех сервисов) |
| **Управление сессиями** | ❌ | ✅ |
| **SSO (единый вход)** | ❌ | ✅ (для всех сервисов) |
| **Интеграция с Keycloak** | ✅ Provisioning | ✅ Authentication |

---

## ✅ Итог

### Identity Service
**Отвечает за:** Управление данными (пользователи, роли, разрешения) и проверку прав доступа (Authorization).

**API:**
- REST: `/api/v1/users/*`, `/api/v1/roles/*`, `/api/v1/permissions/*`, `/api/v2/rbac/simulate`
- gRPC: `AuthorizationFacade.HasPermission`, `GetUserPermissions` и т.д.

### Authorization Service
**Отвечает за:** Аутентификацию и единый вход (SSO) для всех сервисов WorkTrack.

**API (планируется):**
- REST: `/api/v1/auth/login`, `/api/v1/auth/register`, `/api/v1/auth/validate`, `/api/v1/auth/refresh`

**Использование:** Все сервисы WorkTrack будут использовать Authorization Service для аутентификации и валидации токенов.

---

**Последнее обновление:** 2025-12-XX  
**Версия:** 1.0

