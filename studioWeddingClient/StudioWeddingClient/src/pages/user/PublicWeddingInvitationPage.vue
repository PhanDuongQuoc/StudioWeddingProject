<template>
  <div class="public-invitation-root">
    <div v-if="isLoading" class="inv-state-screen">
      <p class="font-serif">Đang mở thiệp cưới...</p>
    </div>

    <div v-else-if="notFound || !invitation" class="inv-state-screen">
      <h1 class="font-serif">Không tìm thấy thiệp cưới</h1>
      <p>Đường dẫn thiệp cưới này không tồn tại hoặc cặp đôi chưa công khai thiệp.</p>
      <router-link to="/mau-thiep-cuoi" class="back-btn">Xem kho mẫu thiệp cưới Hỷ Sự Studio</router-link>
    </div>

    <template v-else>
      <WeddingTemplateRenderer
        :template-key="invitation.templateKey"
        :slug="invitation.slug"
        :groom-name="invitation.groomName"
        :bride-name="invitation.brideName"
        :event-date="invitation.eventDate"
        :venue-name="invitation.venueName"
        :cover-image-url="invitation.coverImageUrl"
        :content="parsedContent"
        :wishes="invitation.wishes"
        :is-preview="false"
        :show-envelope="true"
      />
    </template>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import WeddingTemplateRenderer from '@/components/user/wedding-templates/WeddingTemplateRenderer.vue'
import { getPublicWeddingInvitation } from '@/services/weddingTemplateService'
import { parseWeddingContent, type PublicWeddingInvitation } from '@/types/weddingTemplate'

const route = useRoute()

const invitation = ref<PublicWeddingInvitation | null>(null)
const isLoading = ref(true)
const notFound = ref(false)

const parsedContent = computed(() => parseWeddingContent(invitation.value?.contentJson))

onMounted(async () => {
  const slug = String(route.params.slug || '')
  if (!slug) {
    notFound.value = true
    isLoading.value = false
    return
  }

  try {
    invitation.value = await getPublicWeddingInvitation(slug)
    if (invitation.value?.title) {
      document.title = `${invitation.value.title} — Hỷ Sự Studio`
    }
  } catch {
    notFound.value = true
  } finally {
    isLoading.value = false
  }
})
</script>

<style lang="scss" scoped>
.public-invitation-root {
  min-height: 100vh;
}

.inv-state-screen {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  text-align: center;
  padding: 24px;
  background-color: var(--color-paper);
  color: var(--color-ink);

  h1 {
    margin: 0 0 10px;
    font-size: 2.1rem;
    font-weight: 500;
  }

  p {
    margin: 0 0 20px;
    color: var(--color-ink-soft);
  }
}

.back-btn {
  padding: 10px 20px;
  background-color: var(--color-burgundy);
  color: #F7F3EB;
  border-radius: 2px;
  text-decoration: none;
  font-size: 0.9rem;
}
</style>
