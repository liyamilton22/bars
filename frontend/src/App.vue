<script setup>
import { ref, onMounted, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppHeader from './components/AppHeader.vue'
import { logout, isAuthenticated } from './api/tickets'

const route = useRoute()
const router = useRouter()

const currentLogin = ref(localStorage.getItem('login') || '')
const currentRole = ref(localStorage.getItem('role') || '')
const authenticated = ref(isAuthenticated())

// обновляем состояние при навигации (после логина/выхода)
watch(() => route.path, () => {
  currentLogin.value = localStorage.getItem('login') || ''
  currentRole.value = localStorage.getItem('role') || ''
  authenticated.value = isAuthenticated()
})

function onLogout() {
  logout()
  authenticated.value = false
  currentLogin.value = ''
  currentRole.value = ''
  router.push('/login')
}

onMounted(() => {
  authenticated.value = isAuthenticated()
})
</script>

<template>
  <AppHeader />

  <div class="user-bar" v-if="authenticated">
    <span>Вы вошли как <b>{{ currentLogin }}</b> ({{ currentRole }})</span>
    <button type="button" @click="onLogout">Выйти</button>
  </div>

  <main>
    <router-view />
  </main>
</template>

<style>
  main {
    max-width: 800px;
    margin: 0 auto;
    padding: 1rem;
  }

  table {
    width: 100%;
    border-collapse: collapse;
  }

  th,
  td {
    border: 1px solid #999;
    padding: 0.4rem 0.6rem;
    text-align: left;
  }

  form {
    display: flex;
    flex-direction: column;
    gap: 0.5rem;
    max-width: 400px;
  }

  .user-bar {
    max-width: 800px;
    margin: 0 auto;
    padding: 0.5rem 1rem;
    display: flex;
    justify-content: space-between;
    align-items: center;
    background: #f3f3f3;
    border-bottom: 1px solid #ddd;
  }
</style>