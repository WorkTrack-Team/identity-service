import { Routes, Route } from 'react-router-dom';
import { DashboardLayout } from '@components/layout/DashboardLayout';
import { useHotkeys } from '@hooks/use-hotkeys';
import { DashboardPage } from '@features/dashboard/DashboardPage';
import { UsersListPage } from '@features/users/UsersListPage';
import { UserDetailPage } from '@features/users/UserDetailPage';
import { RolesListPage } from '@features/roles/RolesListPage';
import { RoleDetailPage } from '@features/roles/RoleDetailPage';
import { PermissionsMatrixPage } from '@features/permissions/PermissionsMatrixPage';
import { PermissionSimulatorPage } from '@features/permissions/PermissionSimulatorPage';
import { TenantsListPage } from '@features/tenants/TenantsListPage';
import { TenantDetailPage } from '@features/tenants/TenantDetailPage';
import { TenantRegistrationPage } from '@features/tenants/TenantRegistrationPage';
import { AuditLogPage } from '@features/audit/AuditLogPage';
import { NotFoundPage } from '@components/layout/NotFoundPage';

function App() {
  useHotkeys(); // Глобальная обработка горячих клавиш

  return (
    <Routes>
      <Route
        path="/"
        element={<DashboardLayout />}
      >
        <Route index element={<DashboardPage />} />
        <Route path="users">
          <Route index element={<UsersListPage />} />
          <Route path="new" element={<UserDetailPage />} />
          <Route path=":userId" element={<UserDetailPage />} />
        </Route>
        <Route path="roles">
          <Route index element={<RolesListPage />} />
          <Route path="new" element={<RoleDetailPage />} />
          <Route path=":roleId" element={<RoleDetailPage />} />
        </Route>
        <Route path="permissions">
          <Route index element={<PermissionsMatrixPage />} />
          <Route path="simulate" element={<PermissionSimulatorPage />} />
        </Route>
        <Route path="tenants">
          <Route index element={<TenantsListPage />} />
          <Route path="register" element={<TenantRegistrationPage />} />
          <Route path=":tenantId" element={<TenantDetailPage />} />
        </Route>
        <Route path="audit" element={<AuditLogPage />} />
        <Route path="*" element={<NotFoundPage />} />
      </Route>
    </Routes>
  );
}

export default App;
