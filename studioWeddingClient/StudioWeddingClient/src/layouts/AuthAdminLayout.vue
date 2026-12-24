<template>
  <q-layout view="lHh Lpr lFf" class="auth-admin-layout">
    <q-page-container>
      <div class="auth-admin-shell">
        <router-view />
      </div>
    </q-page-container>
  </q-layout>
</template>

<script setup lang="ts">
</script>

<style scoped lang="scss">
.auth-admin-layout {
  min-height: 100vh;
  background-color: #ffffff;
}

.auth-admin-shell {
  min-height: 100vh;
  width: 100%;
  background-color: #ffffff;
  display: flex;
  align-items: stretch;
}
</style>
