import axios from 'axios'
const API_BASE_URL = 'http://localhost:5000/api'


const api = axios.create({
    baseURL: API_BASE_URL,
    headers: {
        'Content-Type': 'application/json'
    },
    timeout: 10000
})

// Ajoute le token JWT à chaque requête
api.interceptors.request.use(
    (config) => {
        const token = localStorage.getItem('token')
        if (token) {
            config.headers.Authorization = `Bearer ${token}`
        }
        return config
    },
    (error) => {
        return Promise.reject(error)
    }
)

// Gère les erreurs de réponse
api.interceptors.response.use(
    (response) => response,
    (error) => {
        if (error.response && error.response.status === 401) {
            localStorage.removeItem('token')
            localStorage.removeItem('user')

            if (window.location.pathname !== '/login') {
                window.location.href = '/login'
            }
        }
        return Promise.reject(error)
    }
)

// Service d'authentification
export const authService = {
    async register(name, email, password) {
        const response = await api.post('/auth/register', {
            name,
            email,
            password
        })
        return response.data
    },

    async login(email, password) {
        const response = await api.post('/auth/login', {
            email,
            password
        })
        return response.data
    },

    async getCurrentUser() {
        const response = await api.get('/auth/me')
        return response.data
    }
}

// Service des cartes de crédit
export const creditCardService = {
    async getAll() {
        const response = await api.get('/creditcards')
        return response.data
    },

    async getById(id) {
        const response = await api.get(`/creditcards/${id}`)
        return response.data
    },

    async create(cardData) {
        const response = await api.post('/creditcards', cardData)
        return response.data
    },

    async update(id, cardData) {
        const response = await api.put(`/creditcards/${id}`, cardData)
        return response.data
    },

    async delete(id) {
        const response = await api.delete(`/creditcards/${id}`)
        return response.data
    }
}

export default {
    authService,
    creditCardService
}
