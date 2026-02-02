import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { creditCardService } from '@/services/api'

export const useCardStore = defineStore('cards', () => {
    const cards = ref([])
    const loading = ref(false)
    const error = ref(null)

    const cardCount = computed(() => cards.value.length)
    const hasCards = computed(() => cards.value.length > 0)

    async function fetchCards() {
        loading.value = true
        error.value = null
        try {
            const data = await creditCardService.getAll()
            cards.value = data
            return { success: true }
        } catch (err) {
            const message = err.response?.data?.message || 'Erreur lors du chargement'
            error.value = message
            return { success: false, error: message }
        } finally {
            loading.value = false
        }
    }

    async function addCard(cardData) {
        error.value = null
        try {
            const newCard = await creditCardService.create(cardData)
            cards.value.unshift(newCard)
            return { success: true, card: newCard }
        } catch (err) {
            const message = err.response?.data?.message || 'Erreur lors de l\'ajout'
            error.value = message
            return { success: false, error: message }
        }
    }

    async function updateCard(id, cardData) {
        error.value = null
        try {
            await creditCardService.update(id, cardData)
            await fetchCards()
            return { success: true }
        } catch (err) {
            const message = err.response?.data?.message || 'Erreur lors de la modification'
            error.value = message
            return { success: false, error: message }
        }
    }

    async function deleteCard(id) {
        error.value = null
        try {
            await creditCardService.delete(id)
            cards.value = cards.value.filter(c => c.id !== id)
            return { success: true }
        } catch (err) {
            const message = err.response?.data?.message || 'Erreur lors de la suppression'
            error.value = message
            return { success: false, error: message }
        }
    }

    function clearCards() {
        cards.value = []
        error.value = null
    }

    function clearError() {
        error.value = null
    }

    return {
        cards,
        loading,
        error,
        cardCount,
        hasCards,
        fetchCards,
        addCard,
        updateCard,
        deleteCard,
        clearCards,
        clearError
    }
})