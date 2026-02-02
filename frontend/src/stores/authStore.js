import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import api from '@/services/api.js'

const { authService } = api
export const useAuthStore = defineStore('auth', () => {
    const user = ref(null)
    const token = ref(localStorage.getItem('token'))
    const loading = ref(false)
    const error = ref(null)

    const isAuthenticated = computed(() => !!token.value)
    const userName = computed(() => user.value?.name || '')
    const userEmail = computed(() => user.value?.email || '')

    function init() {
        const savedUser = localStorage.getItem('user')
        if (savedUser) {
            try {
                user.value = JSON.parse(savedUser)
            } catch (e) {
                clearAuth()
            }
        }
    }

    function setAuth(authData) {
        token.value = authData.token
        user.value = authData.user
        localStorage.setItem('token', authData.token)
        localStorage.setItem('user', JSON.stringify(authData.user))
    }

    function clearAuth() {
        token.value = null
        user.value = null
        localStorage.removeItem('token')
        localStorage.removeItem('user')
    }

    async function register(name, email, password) {
        loading.value = true
        error.value = null
        try {
            const data = await authService.register(name, email, password)
            setAuth(data)
            return { success: true }
        } catch (err) {
            const message = err.response?.data?.message || 'Erreur lors de l\'inscription'
            error.value = message
            return { success: false, error: message }
        } finally {
            loading.value = false
        }
    }

    async function login(email, password) {
        loading.value = true
        error.value = null
        try {
            const data = await authService.login(email, password)
            setAuth(data)
            return { success: true }
        } catch (err) {
            const message = err.response?.data?.message || 'Email ou mot de passe incorrect'
            error.value = message
            return { success: false, error: message }
        } finally {
            loading.value = false
        }
    }

    async function checkAuth() {
        if (!token.value) return false
        try {
            const userData = await authService.getCurrentUser()
            user.value = userData
            localStorage.setItem('user', JSON.stringify(userData))
            return true
        } catch (err) {
            clearAuth()
            return false
        }
    }

    function logout() {
        clearAuth()
    }

    function clearError() {
        error.value = null
    }

    init()

    return {
        user,
        token,
        loading,
        error,
        isAuthenticated,
        userName,
        userEmail,
        register,
        login,
        logout,
        checkAuth,
        clearError
    }
})