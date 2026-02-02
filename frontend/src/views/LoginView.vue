<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/authStore'

const router = useRouter()
const authStore = useAuthStore()

// Form data
const email = ref('')
const password = ref('')
const showPassword = ref(false)

// Handle form submission
    async function handleSubmit() {
        console.log('1. Tentative de login...')
        console.log('Email:', email.value)

        const result = await authStore.login(email.value, password.value)

        console.log('2. Résultat:', result)

        if (result.success) {
            console.log('3. Redirection vers dashboard...')
            router.push('/dashboard')
        } else {
            console.log('3. Échec du login')
        }
    }

// Toggle password visibility
function togglePassword() {
  showPassword.value = !showPassword.value
}
</script>

<template>
    <div class="auth-container">
        <div class="auth-card">
            <!-- Header -->
            <div class="auth-header">
                <div class="logo">💳</div>
                <h1>Credit Card Manager</h1>
                <p>Connectez-vous à votre compte</p>
            </div>

            <!-- Form -->
            <form @submit.prevent="handleSubmit" class="auth-form">
                <!-- Email -->
                <div class="form-group">
                    <label for="email">Email</label>
                    <input id="email"
                           v-model="email"
                           type="email"
                           placeholder="votre@email.com"
                           required
                           autocomplete="email" />
                </div>

                <!-- Password -->
                <div class="form-group">
                    <label for="password">Mot de passe</label>
                    <div class="password-input">
                        <input id="password"
                               v-model="password"
                               :type="showPassword ? 'text' : 'password'"
                               placeholder="••••••••"
                               required
                               autocomplete="current-password" />
                        <button type="button"
                                class="toggle-password"
                                @click="togglePassword">
                            {{ showPassword ? '🙈' : '👁️' }}
                        </button>
                    </div>
                </div>

                <!-- Error Message -->
                <div v-if="authStore.error" class="error-message">
                    {{ authStore.error }}
                </div>

                <!-- Submit Button -->
                <button type="submit"
                        class="btn-submit"
                        :disabled="authStore.loading">
                    <span v-if="authStore.loading" class="spinner"></span>
                    <span v-else>Se connecter</span>
                </button>
            </form>

            <!-- Footer -->
            <p class="auth-footer">
                Pas encore de compte ?
                <router-link to="/register">S'inscrire</router-link>
            </p>
        </div>
    </div>
</template>

<style scoped>
    .auth-container {
        min-height: 100vh;
        display: flex;
        align-items: center;
        justify-content: center;
        background: linear-gradient(135deg, #1a1f71 0%, #764ba2 100%);
        padding: 20px;
    }

    .auth-card {
        background: white;
        padding: 40px;
        border-radius: 24px;
        box-shadow: 0 25px 50px rgba(0, 0, 0, 0.25);
        width: 100%;
        max-width: 420px;
    }

    .auth-header {
        text-align: center;
        margin-bottom: 32px;
    }

    .logo {
        font-size: 48px;
        margin-bottom: 16px;
    }

    .auth-header h1 {
        font-size: 24px;
        color: #1a1f71;
        margin-bottom: 8px;
        font-weight: 700;
    }

    .auth-header p {
        color: #6b7280;
        font-size: 14px;
    }

    .auth-form {
        display: flex;
        flex-direction: column;
        gap: 20px;
    }

    .form-group {
        display: flex;
        flex-direction: column;
        gap: 8px;
    }

        .form-group label {
            font-weight: 600;
            color: #374151;
            font-size: 14px;
        }

        .form-group input {
            padding: 14px 16px;
            border: 2px solid #e5e7eb;
            border-radius: 12px;
            font-size: 16px;
            transition: all 0.2s ease;
            width: 100%;
        }

            .form-group input:focus {
                outline: none;
                border-color: #1a1f71;
                box-shadow: 0 0 0 4px rgba(26, 31, 113, 0.1);
            }

    .password-input {
        position: relative;
        display: flex;
    }

        .password-input input {
            padding-right: 50px;
        }

    .toggle-password {
        position: absolute;
        right: 12px;
        top: 50%;
        transform: translateY(-50%);
        background: none;
        border: none;
        cursor: pointer;
        font-size: 18px;
        padding: 4px;
    }

    .error-message {
        background: #fef2f2;
        color: #dc2626;
        padding: 12px 16px;
        border-radius: 12px;
        font-size: 14px;
        text-align: center;
    }

    .btn-submit {
        background: linear-gradient(135deg, #1a1f71 0%, #764ba2 100%);
        color: white;
        border: none;
        padding: 16px;
        border-radius: 12px;
        font-size: 16px;
        font-weight: 600;
        cursor: pointer;
        transition: all 0.2s ease;
        display: flex;
        align-items: center;
        justify-content: center;
        gap: 8px;
    }

        .btn-submit:hover:not(:disabled) {
            transform: translateY(-2px);
            box-shadow: 0 10px 25px rgba(26, 31, 113, 0.3);
        }

        .btn-submit:disabled {
            opacity: 0.7;
            cursor: not-allowed;
        }

    .spinner {
        width: 20px;
        height: 20px;
        border: 2px solid rgba(255, 255, 255, 0.3);
        border-top-color: white;
        border-radius: 50%;
        animation: spin 0.8s linear infinite;
    }

    @keyframes spin {
        to {
            transform: rotate(360deg);
        }
    }

    .auth-footer {
        text-align: center;
        margin-top: 24px;
        color: #6b7280;
        font-size: 14px;
    }

        .auth-footer a {
            color: #1a1f71;
            text-decoration: none;
            font-weight: 600;
        }

            .auth-footer a:hover {
                text-decoration: underline;
            }

    @media (max-width: 480px) {
        .auth-card {
            padding: 32px 24px;
        }

        .auth-header h1 {
            font-size: 20px;
        }
    }
</style>