import type { RouteRecordRaw } from 'vue-router';

const routes: RouteRecordRaw[] = [
  {

    path: "/",
    redirect: "/trang-chu"
  },

  {
    path: '/quan-tri-hy-su-studio',
    component: () => import('@/layouts/AdminLayout.vue'),
    meta: { requiresAdmin: true },
    children: [
      { path: '', redirect: '/quan-tri-hy-su-studio/tong-quan' },
      { path: 'tong-quan', component: () => import('@/pages/admin/AdminDashboardPage.vue') },
      { path: 'don-dat-lich', component: () => import('@/pages/admin/AdminBookingsPage.vue') },
      { path: 'thanh-toan', component: () => import('@/pages/admin/AdminPaymentsPage.vue') },
      { path: 'danh-gia', component: () => import('@/pages/admin/AdminReviewsPage.vue') },
      { path: 'khach-hang', component: () => import('@/pages/admin/AdminCustomersPage.vue') },
      { path: 'tu-van', component: () => import('@/pages/admin/AdminContactsPage.vue') },
      { path: 'album', component: () => import('@/pages/admin/AdminAlbumsPage.vue') },
      { path: 'video', component: () => import('@/pages/admin/AdminVideosPage.vue') },
      { path: 'banner', component: () => import('@/pages/admin/AdminBannersPage.vue') },
      { path: 'dich-vu', component: () => import('@/pages/admin/AdminServicesPage.vue') },
      { path: 'goi-cuoi', component: () => import('@/pages/admin/AdminPackagesPage.vue') },
      { path: 'mau-thiep-cuoi', component: () => import('@/pages/admin/AdminWeddingTemplatesPage.vue') },
      {
        path: 'phan-quyen',
        component: () => import('@/pages/admin/AdminRbacPage.vue'),
        meta: { requiresOnlyAdmin: true }
      },
    ],
  },
  {
    path: '/',
    component: () => import('@/layouts/UserLayout.vue'),
    children: [
      { path: '', redirect: '/trang-chu' },
      { path: 'trang-chu', component: () => import('@/pages/user/UserHomePage.vue') },
      { path: 'gioi-thieu', component: () => import('@/pages/user/AboutPage.vue') },
      { path: 'album', component: () => import('@/pages/user/AlbumPage.vue') },
      { path: 'album/:slug', component: () => import('@/pages/user/AlbumDetailPage.vue') },
      { path: 'video-cuoi', component: () => import('@/pages/user/VideoPage.vue') },
      { path: 'video-cuoi/:slug', component: () => import('@/pages/user/VideoDetailPage.vue') },
      { path: 'dich-vu', component: () => import('@/pages/user/ServicePage.vue') },
      { path: 'dich-vu/:slug', component: () => import('@/pages/user/ServiceDetailPage.vue') },
      { path: 'goi-cuoi', component: () => import('@/pages/user/PackagePage.vue') },
      { path: 'goi-cuoi/:slug', component: () => import('@/pages/user/PackageDetailPage.vue') },
      { path: 'mau-thiep-cuoi', component: () => import('@/pages/user/WeddingTemplatesPage.vue') },
      {
        path: 'thiep-cuoi-cua-toi',
        component: () => import('@/pages/user/MyWeddingEditorPage.vue'),
        meta: { requiresAuth: true }
      },
      { path: 'lien-he', component: () => import('@/pages/user/ContactPage.vue') },
      { path: 'dat-lich', component: () => import('@/pages/user/BookingCheckoutPage.vue') },
      { path: 'tra-cuu', component: () => import('@/pages/user/BookingLookupPage.vue') },
      {
        path: 'tai-khoan',
        component: () => import('@/pages/user/ProfilePage.vue'),
        meta: { requiresAuth: true }
      },
      {
        path: 'don-dat-cua-toi',
        component: () => import('@/pages/user/MyBookingsPage.vue'),
        meta: { requiresAuth: true }
      },
      {
        path: 'don-dat-cua-toi/:bookingCode',
        component: () => import('@/pages/user/BookingDetailPage.vue'),
        meta: { requiresAuth: true }
      },
      { path: 'second', component: () => import('@/pages/SecondPage.vue') },
    ]
  },
  {
    path: '/thiep-cuoi/:slug',
    component: () => import('@/pages/user/PublicWeddingInvitationPage.vue')
  },
  {
    path: '/dang-nhap-quan-tri-hy-su-studio',
    component: () => import('@/layouts/AuthAdminLayout.vue'),
    children: [
      { path: '', component: () => import('@/pages/admin/AdminLoginPage.vue') },
    ]
  },
  {
    path: '/',
    component: () => import('@/layouts/AuthUserLayout.vue'),
    children: [
      { path: 'dang-nhap', component: () => import('@/pages/auth/LoginPage.vue') },
      { path: 'dang-ky', component: () => import('@/pages/auth/RegisterPage.vue') },
      { path: 'quen-mat-khau', component: () => import('@/pages/auth/ForgotPasswordPage.vue') },
    ],
  },

  // Always leave this as last one,
  // but you can also remove it
  {
    path: '/:catchAll(.*)*',
    component: () => import('@/pages/ErrorNotFound.vue'),
  },
];

export default routes;
