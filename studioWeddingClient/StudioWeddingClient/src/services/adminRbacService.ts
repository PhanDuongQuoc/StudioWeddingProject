import api from '@/boot/api-gateway/axios'
import type {
  AdminAccountRow,
  AdminPermissionItem,
  AdminRoleDetail,
  PagedAdminResponse
} from '@/types/admin'

export interface RbacActionResult {
  success: boolean
  message: string
}

export const adminRbacService = {
  async getUsers(params: {
    search?: string
    role?: string
    status?: string
    sortBy?: string
    sortDir?: 'asc' | 'desc'
    page?: number
    pageSize?: number
  }): Promise<PagedAdminResponse<AdminAccountRow>> {
    const res = await api.get<PagedAdminResponse<AdminAccountRow>>('/admin/rbac/users', { params })
    return res.data
  },

  async createAccount(payload: {
    username: string
    email: string
    password: string
    fullName?: string
    phone?: string
    roleIds: number[]
    isActive: boolean
  }): Promise<RbacActionResult & { userId?: string }> {
    const res = await api.post<RbacActionResult & { userId?: string }>('/admin/rbac/users', payload)
    return res.data
  },

  async updateAccountRoles(userId: string, roleIds: number[]): Promise<RbacActionResult> {
    const res = await api.put<RbacActionResult>(`/admin/rbac/users/${userId}/roles`, { roleIds })
    return res.data
  },

  async updateAccountStatus(userId: string, isActive: boolean): Promise<RbacActionResult> {
    const res = await api.put<RbacActionResult>(`/admin/rbac/users/${userId}/status`, { isActive })
    return res.data
  },

  async resetAccountPassword(userId: string, newPassword: string): Promise<RbacActionResult> {
    const res = await api.put<RbacActionResult>(`/admin/rbac/users/${userId}/password`, { newPassword })
    return res.data
  },

  async getRolesAndPermissions(): Promise<{
    success: boolean
    message: string
    roles: AdminRoleDetail[]
    permissions: AdminPermissionItem[]
  }> {
    const res = await api.get<{
      success: boolean
      message: string
      roles: AdminRoleDetail[]
      permissions: AdminPermissionItem[]
    }>('/admin/rbac/roles')
    return res.data
  },

  async updateRolePermissions(
    roleId: number,
    payload: { description?: string; permissionIds: number[] }
  ): Promise<RbacActionResult> {
    const res = await api.put<RbacActionResult>(`/admin/rbac/roles/${roleId}/permissions`, payload)
    return res.data
  }
}

export default adminRbacService
