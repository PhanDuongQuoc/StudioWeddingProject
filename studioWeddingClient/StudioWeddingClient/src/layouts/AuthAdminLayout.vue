<template>
  <q-layout view="lHh Lpr lFf" class="auth-admin-layout">
    <q-page-container>
      <div class="auth-admin-wrapper">
        <div class="auth-admin-backdrop"></div>
        <div class="auth-admin-content">
          <router-view />
        </div>
      </div>
    </q-page-container>
  </q-layout>
</template>

<script setup lang="ts">
</script>

<style scoped lang="scss">
.auth-admin-layout {
  min-height: 100vh;
  background-color: #182322;
}

.auth-admin-wrapper {
  position: relative;
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 24px;
  background: radial-gradient(circle at top right, rgba(142, 41, 41, 0.35), transparent 55%),
    linear-gradient(135deg, #161f1e 0%, #231919 100%);
}

.auth-admin-content {
  position: relative;
  z-index: 2;
  width: 100%;
  max-width: 460px;
}
</style>
