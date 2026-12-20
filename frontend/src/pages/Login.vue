<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '../api/tickets'

const router = useRouter()
const loginName = ref('')
const password = ref('')
const errorText = ref('')
const busy = ref(false)

async function onSubmit() {
  errorText.value = ''
  busy.value = true
  try {
    await login(loginName.value.trim(), password.value)
    router.push('/')
  } catch (err) {
    errorText.value = err.message || 'Не удалось войти'
  } finally {
    busy.value = false
  }
}
</script>

<template>
  <section>
    <h2>Вход в систему</h2>

    <form @submit.prevent="onSubmit">
      <label for="login">Логин</label>
      <input id="login" v-model="loginName" name="login" autocomplete="username" required>

      <label for="password">Пароль</label>
      <input id="password" v-model="password" name="password" type="password" autocomplete="current-password" required>

      <button type="submit" :disabled="busy">{{ busy ? 'Вход…' : 'Войти' }}</button>
    </form>

    <p v-if="errorText" role="alert">{{ errorText }}</p>

    <p class="hint">Учебные учётки: dispatcher / executor, пароль Passw0rd!</p>
  </section>
</template>

<style scoped>
form {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  max-width: 400px;
}
.hint {
  color: #666;
  font-size: 0.9rem;
  margin-top: 1rem;
}
</style>