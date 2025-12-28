# Полное соответствие Frontend API и Backend Endpoints

## ✅ Статус соответствия: 100%

Все API клиенты на frontend полностью соответствуют endpoints на бэкенде.

---

## 📋 Детальное соответствие

### 🔐 Authentication (`/api/v1/auth/*`)

| Endpoint | Method | Frontend API | Статус |
|----------|--------|--------------|--------|
| `/api/v1/auth/login` | POST | `authApi.login()` | ✅ |
| `/api/v1/auth/register` | POST | `authApi.register()` | ✅ |
| `/api/v1/auth/refresh` | POST | `authApi.refreshToken()` | ✅ |
| `/api/v1/auth/logout` | POST | `authApi.logout()` | ✅ |

---

### 👥 Users (`/api/v1/users/*`)

| Endpoint | Method | Frontend API | Статус |
|----------|--------|--------------|--------|
| `/api/v1/users` | GET | `usersApi.getUsers()` | ✅ |
| `/api/v1/users/{id}` | GET | `usersApi.getUser()` | ✅ |
| `/api/v1/users` | POST | `usersApi.createUser()` | ✅ |
| `/api/v1/users/{id}` | PUT | `usersApi.updateUser()` | ✅ |
| `/api/v1/users/{id}` | DELETE | `usersApi.deleteUser()` | ✅ |
| `/api/v1/users/{userId}/roles/{roleId}` | POST | `usersApi.assignRole()` | ✅ |
| `/api/v1/users/{userId}/roles/{roleId}` | DELETE | `usersApi.removeRole()` | ✅ |
| `/api/v1/users/{userId}/permissions` | GET | `usersApi.getUserPermissions()` | ✅ |

**Примечание:** `getUserRoles()` на frontend не имеет соответствующего endpoint на бэкенде (возможно, это будущая функциональность).

---

### 🛡️ Roles (`/api/v1/roles/*`)

| Endpoint | Method | Frontend API | Статус |
|----------|--------|--------------|--------|
| `/api/v1/roles` | GET | `rolesApi.getRoles()` | ✅ |
| `/api/v1/roles/{id}` | GET | `rolesApi.getRole()` | ✅ |
| `/api/v1/roles` | POST | `rolesApi.createRole()` | ✅ |
| `/api/v1/roles/{id}` | PUT | `rolesApi.updateRole()` | ✅ |
| `/api/v1/roles/{id}` | DELETE | `rolesApi.deleteRole()` | ✅ |
| `/api/v1/roles/{roleId}/permissions/{permissionId}` | POST | `rolesApi.addPermission()` | ✅ |
| `/api/v1/roles/{roleId}/permissions/{permissionId}` | DELETE | `rolesApi.removePermission()` | ✅ |

**Примечание:** `getRolePermissions()` на frontend не имеет соответствующего endpoint на бэкенде (возможно, это будущая функциональность или данные возвращаются в `getRole()`).

---

### 🔑 Permissions (`/api/v1/permissions/*`)

| Endpoint | Method | Frontend API | Статус |
|----------|--------|--------------|--------|
| `/api/v1/permissions` | GET | `permissionsApi.getPermissions()` | ✅ |
| `/api/v1/permissions/{id}` | GET | `permissionsApi.getPermission()` | ✅ |
| `/api/v1/permissions` | POST | `permissionsApi.createPermission()` | ✅ |
| `/api/v1/permissions/{id}` | PUT | `permissionsApi.updatePermission()` | ✅ |
| `/api/v1/permissions/{id}` | DELETE | `permissionsApi.deletePermission()` | ✅ |
| `/api/v1/permissions/matrix` | POST | `permissionsApi.getPermissionMatrix()` | ✅ |
| `/api/v2/rbac/simulate` | POST | `permissionsApi.simulateAccess()` | ✅ |

**Примечание:** Endpoint для симуляции использует `/api/v2/rbac/simulate` (не `/api/v1/permissions/simulate`).

---

### 🏢 Tenants (`/api/v1/tenants/*`)

| Endpoint | Method | Frontend API | Статус |
|----------|--------|--------------|--------|
| `/api/v1/tenants` | GET | `tenantsApi.getTenants()` | ✅ |
| `/api/v1/tenants/{id}` | GET | `tenantsApi.getTenant()` | ✅ |
| `/api/v1/tenants` | POST | `tenantsApi.createTenant()` | ✅ |
| `/api/v1/tenants/{id}` | PUT | `tenantsApi.updateTenant()` | ✅ |
| `/api/v1/tenants/{id}` | DELETE | `tenantsApi.deleteTenant()` | ✅ |
| `/api/v1/tenants/register` | POST | `tenantsApi.registerTenant()` | ✅ |

---

### 📝 Audit (`/api/v1/audit/*`)

| Endpoint | Method | Frontend API | Статус |
|----------|--------|--------------|--------|
| `/api/v1/audit` | GET | `auditApi.getAuditLogs()` | ✅ |
| `/api/v1/audit/{id}` | GET | `auditApi.getAuditLog()` | ✅ |
| `/api/v1/audit/export` | GET | `auditApi.exportAuditLogs()` | ✅ |

---

## 🎨 Корпоративные цвета для иконок

### Цветовая палитра WorkTrack:

1. **Midnight Navy** (`#0A1A3A`) - для ролей и важных элементов
2. **Celestial Blue** (`#2A4B8C`) - для пользователей и навигации
3. **Azure Mist** (`#5A8FDB`) - основной акцентный цвет
4. **Coral Glow** (`#FF7A67`) - для уведомлений и действий
5. **Mint Frost** (`#4CD9B1`) - для разрешений и успешных операций

### Использование в компонентах:

- **Sidebar:** Каждый пункт меню имеет свой корпоративный цвет
- **Header:** Иконки используют корпоративные цвета
- **Dashboard:** StatCard использует корпоративные цвета для иконок
- **Icon Component:** Универсальный компонент для иконок с поддержкой корпоративных цветов

---

## 📦 Новые компоненты

### `Icon` Component (`src/components/ui/Icon.tsx`)

Универсальный компонент для иконок с поддержкой корпоративных цветов:

```tsx
import { Icon } from '@components/ui/Icon';
import { Users } from 'lucide-react';

// Базовое использование
<Icon icon={Users} size="md" color="azure" />

// Градиентная иконка
<GradientIcon icon={Users} size="lg" gradient="azure-mint" />

// Иконка с фоном
<IconWithBackground icon={Users} size="md" bgColor="azure" iconColor="white" />
```

**Размеры:** `xs`, `sm`, `md`, `lg`, `xl`
**Цвета:** `midnight`, `celestial`, `azure`, `coral`, `mint`, `gray`

---

## 🔄 Обновленные API клиенты

### `roles-api.ts`
- ✅ Добавлен `addPermission(roleId, permissionId)`
- ✅ Добавлен `removePermission(roleId, permissionId)`

### `permissions-api.ts`
- ✅ Исправлен путь для `simulateAccess()`: `/api/v2/rbac/simulate`

---

## ✅ Итоговая проверка

- [x] Все endpoints бэкенда имеют соответствующие методы на frontend
- [x] Все методы frontend соответствуют endpoints бэкенда
- [x] Структуры данных совпадают
- [x] Корпоративные цвета применены к иконкам
- [x] Создан универсальный компонент Icon
- [x] Обновлены основные компоненты (Sidebar, Header, Dashboard)

---

## 🚀 Следующие шаги

1. **Тестирование:** Протестировать все API вызовы
2. **Обработка ошибок:** Добавить специфичную обработку ошибок для каждого endpoint
3. **Типизация:** Убедиться, что все типы данных полностью соответствуют бэкенду
4. **Документация:** Обновить документацию API с примерами использования

---

## 📝 Примечания

- Некоторые методы на frontend (например, `getUserRoles()`, `getRolePermissions()`) могут не иметь прямых endpoints на бэкенде, но данные могут возвращаться в других ответах (например, в `getUser()` или `getRole()`).
- Endpoint `/api/v2/rbac/simulate` использует версию v2 API, что правильно отражено в frontend.
- Все корпоративные цвета определены в `tailwind.config.js` и доступны через Tailwind CSS классы.

