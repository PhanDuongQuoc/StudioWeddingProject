import { defineRouter } from '#q-app';
import {
  createMemoryHistory,
  createRouter,
  createWebHashHistory,
  createWebHistory,
} from 'vue-router';

import routes from './routes';

/*
 * If not building with SSR mode, you can
 * directly export the Router instantiation;
 *
 * The function below can be async too; either use
 * async/await or return a Promise which resolves
 * with the Router instance.
 */

export default defineRouter((/* { store, ssrContext } */) => {
  const createHistory = import.meta.env.QUASAR_SERVER
    ? createMemoryHistory
    : import.meta.env.QUASAR_VUE_ROUTER_MODE === 'history'
      ? createWebHistory
      : createWebHashHistory;

  const Router = createRouter({
    scrollBehavior: () => ({ left: 0, top: 0 }),
    routes,

    // Leave this as is and make changes in quasar.conf.js instead!
    // quasar.conf.js -> build -> vueRouterMode
    // quasar.conf.js -> build -> publicPath
    history: createHistory(import.meta.env.QUASAR_VUE_ROUTER_BASE),
  });

  Router.beforeEach((to) => {
    const token = localStorage.getItem('access_token');
    let roles: string[];
    try {
      const rawRoles = localStorage.getItem('auth_roles');
      roles = rawRoles ? (JSON.parse(rawRoles) as string[]) : [];
    } catch {
      roles = [];
    }

    const isAdminOrStaff = roles.some((r) => ['ADMIN', 'STAFF'].includes(r.toUpperCase()));
    const isOnlyAdmin = roles.some((r) => r.toUpperCase() === 'ADMIN');

    if (to.matched.some((record) => record.meta?.requiresAdmin)) {
      if (!token || !isAdminOrStaff) {
        return {
          path: '/dang-nhap-quan-tri-hy-su-studio',
          query: { redirect: to.fullPath },
        };
      }
    }

    if (to.matched.some((record) => record.meta?.requiresOnlyAdmin)) {
      if (!isOnlyAdmin) {
        return { path: '/quan-tri-hy-su-studio/tong-quan' };
      }
    }

    if (to.matched.some((record) => record.meta?.requiresAuth)) {
      if (!token) {
        return {
          path: '/dang-nhap',
          query: { redirect: to.fullPath },
        };
      }
    }

    return true;
  });

  return Router;
});
