<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/authStore'
import { useCardStore } from '@/stores/cardStore'

const router = useRouter()
const authStore = useAuthStore()
const cardStore = useCardStore()

const showModal = ref(false)
const isEditing = ref(false)
const editingCardId = ref(null)

const formData = ref({
  cardNumber: '',
  cardHolderName: '',
  expirationDate: '',
  cardType: 'Visa'
})
const formError = ref('')

onMounted(async () => {
  const isAuth = await authStore.checkAuth()
  if (!isAuth) {
    router.push('/login')
    return
  }
  await cardStore.fetchCards()
})

function handleLogout() {
  authStore.logout()
  cardStore.clearCards()
  router.push('/login')
}

function openAddModal() {
  isEditing.value = false
  editingCardId.value = null
  formData.value = { cardNumber: '', cardHolderName: '', expirationDate: '', cardType: 'Visa' }
  formError.value = ''
  showModal.value = true
}

function openEditModal(card) {
  isEditing.value = true
  editingCardId.value = card.id
  formData.value = { cardNumber: '', cardHolderName: card.cardHolderName, expirationDate: formatDateForInput(card.expirationDate), cardType: card.cardType }
  formError.value = ''
  showModal.value = true
}

function closeModal() {
  showModal.value = false
  formError.value = ''
}

async function handleSubmit() {
  formError.value = ''
  if (!isEditing.value) {
    const cleanNumber = formData.value.cardNumber.replace(/\s/g, '')
    if (!/^\d{16}$/.test(cleanNumber)) {
      formError.value = 'Le numéro doit contenir 16 chiffres'
      return
    }
  }
  const expDate = new Date(formData.value.expirationDate + '-01')
  if (expDate <= new Date()) {
    formError.value = 'La date doit être dans le futur'
    return
  }
  if (isEditing.value) {
    const result = await cardStore.updateCard(editingCardId.value, { cardHolderName: formData.value.cardHolderName, expirationDate: expDate.toISOString() })
    if (result.success) closeModal()
    else formError.value = result.error
  } else {
    const result = await cardStore.addCard({ cardNumber: formData.value.cardNumber.replace(/\s/g, ''), cardHolderName: formData.value.cardHolderName, expirationDate: expDate.toISOString(), cardType: formData.value.cardType })
    if (result.success) closeModal()
    else formError.value = result.error
  }
}

async function handleDelete(card) {
  if (confirm('Supprimer cette carte ?')) await cardStore.deleteCard(card.id)
}

function formatDateForInput(dateString) {
  const date = new Date(dateString)
  return date.getFullYear() + '-' + String(date.getMonth() + 1).padStart(2, '0')
}

function formatExpirationDate(dateString) {
  const date = new Date(dateString)
  return String(date.getMonth() + 1).padStart(2, '0') + '/' + String(date.getFullYear()).slice(-2)
}

function getCardClass(cardType) {
  const type = cardType.toLowerCase()
  if (type.includes('visa')) return 'visa'
  if (type.includes('master')) return 'mastercard'
  return 'default'
}

function formatCardNumber(value) {
  const cleaned = value.replace(/\D/g, '').slice(0, 16)
  const groups = cleaned.match(/.{1,4}/g)
  formData.value.cardNumber = groups ? groups.join(' ') : cleaned
}
</script>

<template>
  <div class="dashboard">
    <header class="header">
      <div class="header-content">
        <h1>💳 Mes Cartes</h1>
        <div class="user-section">
          <span class="user-name">{{ authStore.userName }}</span>
          <button class="btn-logout" @click="handleLogout">Déconnexion</button>
        </div>
      </div>
    </header>
    <main class="main">
      <div class="action-bar">
        <button class="btn-add" @click="openAddModal">+ Ajouter une carte</button>
      </div>
      <div v-if="cardStore.loading" class="loading">Chargement...</div>
      <div v-else-if="!cardStore.hasCards" class="empty">
        <div class="empty-icon">💳</div>
        <h2>Aucune carte</h2>
        <p>Ajoutez votre première carte</p>
      </div>
      <div v-else class="cards-grid">
        <div v-for="card in cardStore.cards" :key="card.id" class="credit-card" :class="getCardClass(card.cardType)">
          <div class="card-header">
            <span class="card-type">{{ card.cardType }}</span>
            <div class="card-actions">
              <button @click="openEditModal(card)">✏️</button>
              <button @click="handleDelete(card)">🗑️</button>
            </div>
          </div>
          <div class="card-number">{{ card.maskedCardNumber }}</div>
          <div class="card-footer">
            <div><span class="label">TITULAIRE</span><span class="value">{{ card.cardHolderName }}</span></div>
            <div><span class="label">EXPIRE</span><span class="value">{{ formatExpirationDate(card.expirationDate) }}</span></div>
          </div>
        </div>
      </div>
    </main>
    <div v-if="showModal" class="modal-overlay" @click.self="closeModal">
      <div class="modal">
        <div class="modal-header">
          <h2>{{ isEditing ? 'Modifier' : 'Nouvelle carte' }}</h2>
          <button class="btn-close" @click="closeModal">&times;</button>
        </div>
        <form class="modal-form" @submit.prevent="handleSubmit">
          <div v-if="!isEditing" class="form-group">
            <label>Numéro de carte</label>
            <input :value="formData.cardNumber" placeholder="1234 5678 9012 3456" maxlength="19" required @input="formatCardNumber($event.target.value)" />
          </div>
          <div class="form-group">
            <label>Nom du titulaire</label>
            <input v-model="formData.cardHolderName" placeholder="JEAN DUPONT" required />
          </div>
          <div class="form-group">
            <label>Date d'expiration</label>
            <input v-model="formData.expirationDate" type="month" required />
          </div>
          <div v-if="!isEditing" class="form-group">
            <label>Type de carte</label>
            <select v-model="formData.cardType" required>
              <option value="Visa">Visa</option>
              <option value="Mastercard">Mastercard</option>
            </select>
          </div>
          <div v-if="formError" class="form-error">{{ formError }}</div>
          <div class="form-actions">
            <button type="button" class="btn-cancel" @click="closeModal">Annuler</button>
            <button type="submit" class="btn-submit">{{ isEditing ? 'Modifier' : 'Ajouter' }}</button>
          </div>
        </form>
      </div>
    </div>
  </div>
</template>

<style scoped>
.dashboard { min-height: 100vh; background: #f0f2f5; }
.header { background: linear-gradient(135deg, #1a1f71, #764ba2); color: white; padding: 20px; }
.header-content { max-width: 1200px; margin: 0 auto; display: flex; justify-content: space-between; align-items: center; }
.header h1 { margin: 0; }
.user-section { display: flex; align-items: center; gap: 16px; }
.btn-logout { background: rgba(255,255,255,0.2); color: white; border: none; padding: 8px 16px; border-radius: 8px; cursor: pointer; }
.main { max-width: 1200px; margin: 0 auto; padding: 32px 20px; }
.action-bar { margin-bottom: 24px; }
.btn-add { background: linear-gradient(135deg, #1a1f71, #764ba2); color: white; border: none; padding: 14px 28px; border-radius: 12px; cursor: pointer; }
.loading, .empty { text-align: center; padding: 60px; }
.empty-icon { font-size: 64px; }
.cards-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(320px, 1fr)); gap: 24px; }
.credit-card { background: linear-gradient(135deg, #667eea, #764ba2); color: white; padding: 24px; border-radius: 16px; min-height: 180px; display: flex; flex-direction: column; justify-content: space-between; }
.credit-card.visa { background: linear-gradient(135deg, #1a1f71, #00579f); }
.credit-card.mastercard { background: linear-gradient(135deg, #eb001b, #f79e1b); }
.card-header { display: flex; justify-content: space-between; }
.card-type { font-weight: 600; text-transform: uppercase; }
.card-actions { display: flex; gap: 8px; }
.card-actions button { background: rgba(255,255,255,0.2); border: none; width: 32px; height: 32px; border-radius: 8px; cursor: pointer; }
.card-number { font-size: 20px; font-family: monospace; text-align: center; margin: 20px 0; }
.card-footer { display: flex; justify-content: space-between; }
.card-footer .label { display: block; font-size: 10px; opacity: 0.8; }
.card-footer .value { font-weight: 600; }
.modal-overlay { position: fixed; top: 0; left: 0; right: 0; bottom: 0; background: rgba(0,0,0,0.5); display: flex; align-items: center; justify-content: center; z-index: 1000; }
.modal { background: white; border-radius: 16px; width: 100%; max-width: 400px; }
.modal-header { display: flex; justify-content: space-between; align-items: center; padding: 20px; border-bottom: 1px solid #eee; }
.modal-header h2 { margin: 0; }
.btn-close { background: none; border: none; font-size: 24px; cursor: pointer; }
.modal-form { padding: 20px; display: flex; flex-direction: column; gap: 16px; }
.form-group { display: flex; flex-direction: column; gap: 6px; }
.form-group label { font-weight: 600; }
.form-group input, .form-group select { padding: 12px; border: 2px solid #e5e7eb; border-radius: 8px; }
.form-error { background: #fef2f2; color: #dc2626; padding: 12px; border-radius: 8px; }
.form-actions { display: flex; gap: 12px; justify-content: flex-end; }
.btn-cancel { background: #f3f4f6; border: none; padding: 12px 20px; border-radius: 8px; cursor: pointer; }
.btn-submit { background: linear-gradient(135deg, #1a1f71, #764ba2); color: white; border: none; padding: 12px 20px; border-radius: 8px; cursor: pointer; }
</style>