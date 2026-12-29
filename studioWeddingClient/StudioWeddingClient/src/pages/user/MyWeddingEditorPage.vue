<template>
  <div class="atelier-page">
    <div class="studio-container atelier-shell">
    <!-- ==================== ATELIER TOP COMMAND BAR ==================== -->
    <header class="atelier-topbar">
      <div class="atelier-topbar-inner">
        <div class="topbar-left">
          <div class="topbar-title-block">
            <h1 class="atelier-title font-serif">Thiệp cưới của tôi</h1>
            <span v-if="selectedWeddingId" class="status-dot-pill" :class="form.status === 'PUBLISHED' ? 'published' : 'draft'">
              <i></i>
              {{ form.status === 'PUBLISHED' ? 'Đang công khai' : 'Bản nháp' }}
            </span>
          </div>

          <select
            v-if="myWeddings.length > 1"
            v-model="selectedWeddingId"
            class="wedding-switcher"
            aria-label="Chọn thiệp cưới"
            @change="handleSelectWedding"
          >
            <option v-for="w in myWeddings" :key="w.weddingId" :value="w.weddingId">
              {{ w.groomName }} &amp; {{ w.brideName }}
            </option>
          </select>
        </div>

        <!-- Center Navigation Tabs -->
        <nav class="atelier-tabs" aria-label="Phân khu quản lý thiệp">
          <button
            type="button"
            class="atelier-tab"
            :class="{ active: activeTab === 'list' }"
            @click="activeTab = 'list'"
          >
            Danh sách ({{ myWeddings.length }})
          </button>
          <button
            type="button"
            class="atelier-tab"
            :class="{ active: activeTab === 'editor' }"
            @click="activeTab = 'editor'"
          >
            Thiết kế
          </button>
          <button
            type="button"
            class="atelier-tab"
            :class="{ active: activeTab === 'rsvps' }"
            :disabled="!selectedWeddingId"
            @click="openGuestsTab('rsvps')"
          >
            Khách RSVP ({{ guestsDashboard?.totalRsvpSubmissions ?? currentSummary?.rsvpCount ?? 0 }})
          </button>
          <button
            type="button"
            class="atelier-tab"
            :class="{ active: activeTab === 'wishes' }"
            :disabled="!selectedWeddingId"
            @click="openGuestsTab('wishes')"
          >
            Lời chúc ({{ guestsDashboard?.wishes.length ?? currentSummary?.wishCount ?? 0 }})
          </button>
        </nav>

        <!-- Right Primary Actions (Always Accessible) -->
        <div class="topbar-actions">
          <button
            type="button"
            class="btn-ghost"
            title="Xem trước toàn màn hình"
            @click="openDemoPopup()"
          >
            <i class="fa-regular fa-eye"></i>
            <span class="hide-sm">Xem Demo</span>
          </button>

          <button
            v-if="selectedWeddingId && form.slug"
            type="button"
            class="btn-ghost"
            title="Chia sẻ đường dẫn & mã QR"
            @click="sharePopupOpen = true"
          >
            <i class="fa-solid fa-qrcode"></i>
            <span class="hide-sm">Chia sẻ</span>
          </button>

          <button
            v-if="activeTab === 'editor'"
            type="button"
            class="btn-outline"
            :disabled="isSaving"
            @click="saveWedding('DRAFT')"
          >
            Lưu nháp
          </button>

          <button
            v-if="activeTab === 'editor'"
            type="button"
            class="btn-lacquer"
            :disabled="isSaving"
            @click="saveWedding('PUBLISHED')"
          >
            {{ isSaving ? 'Đang lưu...' : 'Xuất bản' }}
          </button>

          <button
            v-else
            type="button"
            class="btn-lacquer"
            @click="startNewWedding"
          >
            + Tạo thiệp mới
          </button>
        </div>
      </div>
    </header>

    <!-- ==================== TAB 0: MY WEDDINGS GALLERY LIST ==================== -->
    <main v-if="activeTab === 'list'" class="atelier-container">
      <div class="section-intro-bar">
        <div>
          <h2 class="section-heading font-serif">Bộ sưu tập thiệp cưới của bạn</h2>
          <p class="section-desc">Quản lý, chỉnh sửa, xem demo toàn màn hình hoặc lấy mã QR chia sẻ từng trang cưới.</p>
        </div>
        <button type="button" class="btn-lacquer" @click="startNewWedding">
          + Tạo thiệp cưới mới
        </button>
      </div>

      <div v-if="myWeddings.length === 0" class="empty-atelier">
        <i class="fa-regular fa-envelope-open empty-ico"></i>
        <h3 class="font-serif">Bạn chưa có trang thiệp cưới nào</h3>
        <p>Chọn một mẫu giao diện nghệ thuật từ Hỷ Sự Studio và cá nhân hóa trong vài phút.</p>
        <div class="empty-actions">
          <button type="button" class="btn-lacquer" @click="startNewWedding">Tạo thiệp ngay</button>
          <router-link to="/mau-thiep-cuoi" class="btn-outline">Xem kho mẫu thiệp</router-link>
        </div>
      </div>

      <div v-else class="wedding-cards-grid">
        <article
          v-for="w in myWeddings"
          :key="w.weddingId"
          class="wedding-card"
          :class="{ 'is-current': selectedWeddingId === w.weddingId }"
        >
          <div class="wcard-cover" @click="editWeddingFromList(w.weddingId)">
            <img
              :src="resolveThemeCoverImage(w.templateKey, w.coverImageUrl)"
              :alt="`${w.groomName} & ${w.brideName}`"
            />
            <div class="wcard-cover-overlay">
              <span class="status-chip" :class="w.status === 'PUBLISHED' ? 'published' : 'draft'">
                {{ w.status === 'PUBLISHED' ? 'Đang công khai' : w.status === 'DRAFT' ? 'Bản nháp' : 'Lưu trữ' }}
              </span>
              <span class="tpl-badge">{{ w.templateName }}</span>
            </div>
          </div>

          <div class="wcard-body">
            <h3 class="wcard-names font-serif">{{ w.groomName }} &amp; {{ w.brideName }}</h3>
            <p class="wcard-slug">/thiep-cuoi/{{ w.slug }}</p>

            <div class="wcard-metrics">
              <div>
                <strong>{{ w.viewCount }}</strong>
                <span>Lượt xem</span>
              </div>
              <div>
                <strong>{{ w.totalAttendingGuests }}</strong>
                <span>Khách dự kiến</span>
              </div>
              <div>
                <strong>{{ w.wishCount }}</strong>
                <span>Lời chúc</span>
              </div>
            </div>

            <div class="wcard-footer">
              <button type="button" class="card-btn primary" @click="editWeddingFromList(w.weddingId)">
                Thiết kế
              </button>
              <button type="button" class="card-btn" @click="previewWeddingFromList(w.weddingId)">
                Xem Demo
              </button>
              <button type="button" class="card-btn" @click="openShareForWedding(w)">
                Chia sẻ
              </button>
              <button
                type="button"
                class="card-btn icon-danger"
                title="Xóa thiệp cưới"
                aria-label="Xóa thiệp cưới"
                @click="confirmDeleteWedding(w)"
              >
                <i class="fa-regular fa-trash-can"></i>
              </button>
            </div>
          </div>
        </article>
      </div>
    </main>

    <!-- ==================== TAB 1: MODERN SPLIT ATELIER EDITOR ==================== -->
    <main v-else-if="activeTab === 'editor'" class="atelier-split">
      <!-- LEFT FOCUSED WHITE RAIL -->
      <aside class="editor-rail">
        <!-- Compact 5-Step Switcher -->
        <div class="step-pills" role="tablist" aria-label="Các mục chỉnh sửa">
          <button
            v-for="st in editorSteps"
            :key="st.id"
            type="button"
            role="tab"
            :aria-selected="editorStep === st.id"
            class="step-pill"
            :class="{ active: editorStep === st.id }"
            @click="editorStep = st.id"
          >
            <i :class="st.icon"></i>
            <span>{{ st.label }}</span>
          </button>
        </div>

        <!-- Scrollable Active Step Body -->
        <div class="rail-body">
          <!-- STEP 1: TEMPLATE & CORE INFO -->
          <div v-if="editorStep === 'basic'" class="step-panel">
            <div class="step-header">
              <h2 class="step-title font-serif">Mẫu giao diện &amp; Thông tin chính</h2>
              <p class="step-hint">Đổi mẫu giao diện bất kỳ lúc nào mà không mất dữ liệu đã nhập.</p>
            </div>

            <div class="tpl-selector-grid">
              <button
                v-for="tpl in templates"
                :key="tpl.templateId"
                type="button"
                class="tpl-swatch-card"
                :class="{ active: form.templateId === tpl.templateId }"
                @click="form.templateId = tpl.templateId"
              >
                <div class="swatch-thumb">
                  <img :src="resolveThemeCoverImage(tpl.templateKey, tpl.previewImageUrl)" :alt="tpl.name" />
                  <span v-if="form.templateId === tpl.templateId" class="swatch-check">
                    <i class="fa-solid fa-check"></i>
                  </span>
                </div>
                <strong>{{ tpl.name }}</strong>
                <span>{{ tpl.category }}</span>
              </button>
            </div>

            <div class="field-row-2">
              <label class="modern-field">
                <span>Tên Chú rể *</span>
                <input v-model="form.groomName" type="text" placeholder="Nguyễn Quốc Bảo" />
              </label>
              <label class="modern-field">
                <span>Tên Cô dâu *</span>
                <input v-model="form.brideName" type="text" placeholder="Lê Minh Anh" />
              </label>
            </div>

            <div class="field-row-2">
              <label class="modern-field">
                <span>Ngày cưới chính thức</span>
                <input v-model="form.eventDate" type="date" />
              </label>
              <label class="modern-field">
                <span>Đường dẫn riêng (slug)</span>
                <input v-model="form.slug" type="text" placeholder="quoc-bao-minh-anh" />
              </label>
            </div>

            <label class="modern-field">
              <span>Tên địa điểm tổ chức</span>
              <input v-model="form.venueName" type="text" placeholder="Trung tâm Tiệc cưới Hỷ Sự Palace" />
            </label>

            <label class="modern-field">
              <span>Dòng mở đầu thiệp</span>
              <input v-model="content.headline" type="text" />
            </label>

            <label class="modern-field">
              <span>Câu trích dẫn tình yêu</span>
              <textarea v-model="content.quote" rows="2"></textarea>
            </label>
          </div>

          <!-- STEP 2: FAMILIES & LOVE STORY -->
          <div v-else-if="editorStep === 'story'" class="step-panel">
            <div class="step-header">
              <h2 class="step-title font-serif">Hai gia đình &amp; Chuyện tình yêu</h2>
              <p class="step-hint">Giới thiệu song thân hai họ và những cột mốc đáng nhớ của hai bạn.</p>
            </div>

            <div class="field-row-2">
              <label class="modern-field">
                <span>Song thân Nhà trai</span>
                <input v-model="content.groomParents" type="text" placeholder="Ông ... & Bà ..." />
              </label>
              <label class="modern-field">
                <span>Song thân Nhà gái</span>
                <input v-model="content.brideParents" type="text" placeholder="Ông ... & Bà ..." />
              </label>
            </div>

            <div class="field-row-2">
              <label class="modern-field">
                <span>Đôi nét về Chú rể</span>
                <textarea v-model="content.groomBio" rows="2"></textarea>
              </label>
              <label class="modern-field">
                <span>Đôi nét về Cô dâu</span>
                <textarea v-model="content.brideBio" rows="2"></textarea>
              </label>
            </div>

            <div class="sub-bar">
              <span>Các mốc kỷ niệm</span>
              <button type="button" class="mini-pill-btn" @click="addMilestone">+ Thêm mốc</button>
            </div>

            <div
              v-for="(m, idx) in content.storyMilestones"
              :key="idx"
              class="nested-card"
            >
              <div class="field-row-2">
                <input v-model="m.date" type="text" placeholder="Thời gian (VD: 10/2023)" />
                <input v-model="m.title" type="text" placeholder="Tiêu đề mốc" />
              </div>
              <textarea v-model="m.description" rows="2" placeholder="Kể ngắn gọn khoảnh khắc đó..."></textarea>
              <button type="button" class="text-danger-btn" @click="content.storyMilestones.splice(idx, 1)">
                Xóa mốc này
              </button>
            </div>
          </div>

          <!-- STEP 3: SCHEDULE & GOOGLE MAPS -->
          <div v-else-if="editorStep === 'schedule'" class="step-panel">
            <div class="step-header-row">
              <div>
                <h2 class="step-title font-serif">Lịch trình &amp; Chỉ đường</h2>
                <p class="step-hint">Thêm Lễ Vu Quy, Lễ Thành Hôn và Tiệc cưới kèm link Google Maps.</p>
              </div>
              <button type="button" class="mini-pill-btn" @click="addSchedule">+ Thêm lễ</button>
            </div>

            <div
              v-for="(ev, idx) in content.scheduleEvents"
              :key="idx"
              class="nested-card"
            >
              <div class="field-row-3">
                <input v-model="ev.name" type="text" placeholder="Lễ Vu Quy / Tiệc cưới" />
                <input v-model="ev.time" type="text" placeholder="18:00" />
                <input v-model="ev.date" type="text" placeholder="20/02/2027" />
              </div>
              <input v-model="ev.venue" type="text" placeholder="Tên địa điểm / Tư gia" />
              <input v-model="ev.address" type="text" placeholder="Địa chỉ chi tiết" />
              <input v-model="ev.mapUrl" type="url" placeholder="Link Google Maps (https://maps.google.com/...)" />
              <button type="button" class="text-danger-btn" @click="content.scheduleEvents.splice(idx, 1)">
                Xóa lịch này
              </button>
            </div>
          </div>

          <!-- STEP 4: COVER & GALLERY PHOTOS -->
          <div v-else-if="editorStep === 'photos'" class="step-panel">
            <div class="step-header">
              <h2 class="step-title font-serif">Ảnh bìa &amp; Album cưới</h2>
              <p class="step-hint">Tải ảnh trực tiếp từ máy hoặc chọn ảnh có sẵn từ thư viện Hỷ Sự Studio.</p>
            </div>

            <div class="cover-preview-card">
              <img :src="resolveThemeCoverImage(activeTemplateKey, form.coverImageUrl)" alt="Ảnh bìa" />
              <div class="cover-preview-actions">
                <label class="mini-pill-btn upload-trigger">
                  <i class="fa-solid fa-upload"></i>
                  <span>{{ isUploadingPhoto ? 'Đang tải...' : 'Đổi ảnh bìa' }}</span>
                  <input type="file" accept="image/*" hidden :disabled="isUploadingPhoto" @change="handleUploadCover" />
                </label>
                <button type="button" class="mini-pill-btn" @click="openStudioPhotoPicker">
                  <i class="fa-regular fa-images"></i>
                  <span>Thư viện Studio</span>
                </button>
              </div>
            </div>

            <label class="modern-field">
              <span>Hoặc dán URL ảnh bìa</span>
              <input v-model="form.coverImageUrl" type="text" placeholder="/uploads/... hoặc https://..." />
            </label>

            <div class="sub-bar">
              <span>Album ảnh trong thiệp ({{ content.galleryUrls.length }} ảnh)</span>
              <label class="mini-pill-btn upload-trigger">
                + Tải ảnh lên
                <input type="file" accept="image/*" hidden :disabled="isUploadingPhoto" @change="handleUploadGallery" />
              </label>
            </div>

            <div v-if="content.galleryUrls.length > 0" class="gallery-grid-thumbs">
              <div v-for="(url, idx) in content.galleryUrls" :key="`${url}-${idx}`" class="thumb-tile">
                <img :src="resolveMediaUrl(url)" :alt="`Ảnh ${idx + 1}`" />
                <button
                  type="button"
                  class="thumb-del"
                  aria-label="Xóa ảnh"
                  @click="content.galleryUrls.splice(idx, 1)"
                >
                  ×
                </button>
              </div>
            </div>
            <p v-else class="step-hint">
              Chưa có ảnh riêng nào — khi bấm Xem Demo hệ thống sẽ minh họa bằng bộ ảnh mẫu của Hỷ Sự Studio.
            </p>
          </div>

          <!-- STEP 5: VIETQR GIFT BOX -->
          <div v-else-if="editorStep === 'gift'" class="step-panel">
            <div class="step-header">
              <h2 class="step-title font-serif">Hộp mừng cưới VietQR</h2>
              <p class="step-hint">Nhập số tài khoản để tự sinh mã QR mừng cưới cho khách ở xa (để trống nếu không muốn hiển thị).</p>
            </div>

            <div class="nested-card">
              <strong class="bank-title">Tài khoản Nhà trai</strong>
              <div class="field-row-2">
                <input v-model="content.groomBank.bankCode" type="text" placeholder="Mã NH (VCB, MB, TCB...)" />
                <input v-model="content.groomBank.bankName" type="text" placeholder="Tên ngân hàng" />
              </div>
              <div class="field-row-2">
                <input v-model="content.groomBank.accountNumber" type="text" placeholder="Số tài khoản" />
                <input v-model="content.groomBank.accountHolder" type="text" placeholder="Chủ tài khoản" />
              </div>
            </div>

            <div class="nested-card">
              <strong class="bank-title">Tài khoản Nhà gái</strong>
              <div class="field-row-2">
                <input v-model="content.brideBank.bankCode" type="text" placeholder="Mã NH (MB, VCB, ACB...)" />
                <input v-model="content.brideBank.bankName" type="text" placeholder="Tên ngân hàng" />
              </div>
              <div class="field-row-2">
                <input v-model="content.brideBank.accountNumber" type="text" placeholder="Số tài khoản" />
                <input v-model="content.brideBank.accountHolder" type="text" placeholder="Chủ tài khoản" />
              </div>
            </div>
          </div>
        </div>

        <!-- Rail Footer: Step Navigation + Delete -->
        <footer class="rail-footer">
          <button
            v-if="selectedWeddingId && currentSummary"
            type="button"
            class="text-danger-btn"
            @click="confirmDeleteWedding(currentSummary)"
          >
            Xóa thiệp
          </button>
          <span v-else></span>

          <div class="step-nav-btns">
            <button
              type="button"
              class="mini-pill-btn"
              :disabled="currentStepIndex <= 0"
              @click="goStep(-1)"
            >
              Mục trước
            </button>
            <button
              v-if="currentStepIndex < editorSteps.length - 1"
              type="button"
              class="btn-lacquer compact"
              @click="goStep(1)"
            >
              Mục tiếp
            </button>
            <button
              v-else
              type="button"
              class="btn-lacquer compact"
              :disabled="isSaving"
              @click="saveWedding('PUBLISHED')"
            >
              {{ isSaving ? 'Đang lưu...' : 'Xuất bản ngay' }}
            </button>
          </div>
        </footer>
      </aside>

      <!-- RIGHT GALLERY-WALL LIVE PREVIEW STAGE -->
      <section class="preview-stage">
        <div class="stage-toolbar">
          <div class="device-segmented">
            <button
              type="button"
              :class="{ active: previewDevice === 'mobile' }"
              @click="previewDevice = 'mobile'"
            >
              <i class="fa-solid fa-mobile-screen"></i>
              <span>Điện thoại</span>
            </button>
            <button
              type="button"
              :class="{ active: previewDevice === 'desktop' }"
              @click="previewDevice = 'desktop'"
            >
              <i class="fa-solid fa-display"></i>
              <span>Máy tính</span>
            </button>
          </div>

          <button type="button" class="stage-expand-btn" @click="openDemoPopup()">
            <i class="fa-solid fa-up-right-and-down-left-from-center"></i>
            <span>Mở Popup Demo toàn màn hình</span>
          </button>
        </div>

        <!-- Framed Device Mockup -->
        <div class="stage-canvas">
          <!-- Phone Mockup -->
          <div v-if="previewDevice === 'mobile'" class="phone-mockup">
            <div class="phone-notch" aria-hidden="true"></div>
            <div class="phone-screen">
              <WeddingTemplateRenderer
                :template-key="activeTemplateKey"
                :slug="form.slug"
                :groom-name="form.groomName || 'Quốc Bảo'"
                :bride-name="form.brideName || 'Minh Anh'"
                :event-date="form.eventDate || '2027-02-20'"
                :venue-name="form.venueName || 'Hỷ Sự Palace — Quận 1'"
                :cover-image-url="form.coverImageUrl"
                :content="content"
                :is-preview="true"
              />
            </div>
          </div>

          <!-- Browser Mockup -->
          <div v-else class="browser-mockup">
            <div class="browser-chrome">
              <span class="chrome-dots" aria-hidden="true"><i></i><i></i><i></i></span>
              <span class="chrome-url">
                {{ publicInvitationUrl || 'hysustudio.vn/#/thiep-cuoi/ten-cap-doi' }}
              </span>
            </div>
            <div class="browser-screen">
              <WeddingTemplateRenderer
                :template-key="activeTemplateKey"
                :slug="form.slug"
                :groom-name="form.groomName || 'Quốc Bảo'"
                :bride-name="form.brideName || 'Minh Anh'"
                :event-date="form.eventDate || '2027-02-20'"
                :venue-name="form.venueName || 'Hỷ Sự Palace — Quận 1'"
                :cover-image-url="form.coverImageUrl"
                :content="content"
                :is-preview="true"
              />
            </div>
          </div>
        </div>
      </section>
    </main>

    <!-- ==================== TAB 2: RSVP GUESTS DASHBOARD ==================== -->
    <main v-else-if="activeTab === 'rsvps'" class="atelier-container">
      <div class="kpi-row" v-if="guestsDashboard">
        <div class="kpi-tile">
          <span>Lượt phản hồi</span>
          <strong class="font-serif">{{ guestsDashboard.totalRsvpSubmissions }}</strong>
        </div>
        <div class="kpi-tile highlight">
          <span>Tổng khách dự kiến đi</span>
          <strong class="font-serif">{{ guestsDashboard.totalExpectedGuests }} người</strong>
        </div>
        <div class="kpi-tile">
          <span>Nhà trai / Nhà gái / Cả hai</span>
          <strong class="font-serif">
            {{ guestsDashboard.groomSideGuests }} / {{ guestsDashboard.brideSideGuests }} / {{ guestsDashboard.bothSideGuests }}
          </strong>
        </div>
        <div class="kpi-tile">
          <span>Bận / Đang sắp xếp</span>
          <strong class="font-serif">{{ guestsDashboard.declinedCount }} / {{ guestsDashboard.maybeCount }}</strong>
        </div>
      </div>

      <div class="section-intro-bar">
        <h2 class="section-heading font-serif">Danh sách khách mời xác nhận tham dự</h2>
        <button
          type="button"
          class="btn-outline"
          :disabled="!guestsDashboard || guestsDashboard.rsvps.length === 0"
          @click="exportRsvpsToExcel"
        >
          <i class="fa-regular fa-file-excel"></i>
          <span>Xuất danh sách Excel</span>
        </button>
      </div>

      <div v-if="guestsDashboard && guestsDashboard.rsvps.length > 0" class="modern-table-shell">
        <table class="modern-table">
          <thead>
            <tr>
              <th>Khách mời</th>
              <th>Số điện thoại</th>
              <th>Phía gia đình</th>
              <th>Trạng thái</th>
              <th>Số khách</th>
              <th>Ghi chú</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="r in guestsDashboard.rsvps" :key="r.rsvpId">
              <td><strong>{{ r.guestName }}</strong></td>
              <td>{{ r.phone || '—' }}</td>
              <td>{{ sideLabel(r.guestSide) }}</td>
              <td>
                <span class="rsvp-pill" :class="r.attendanceStatus.toLowerCase()">
                  {{ attendanceLabel(r.attendanceStatus) }}
                </span>
              </td>
              <td>{{ r.guestCount }}</td>
              <td>{{ r.note || '—' }}</td>
              <td>
                <button type="button" class="text-danger-btn" @click="removeRsvp(r.rsvpId)">Xóa</button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
      <div v-else class="empty-atelier">
        <p>Chưa có khách mời nào gửi xác nhận tham dự.</p>
      </div>
    </main>

    <!-- ==================== TAB 3: WISHES MODERATION ==================== -->
    <main v-else-if="activeTab === 'wishes'" class="atelier-container">
      <div class="section-intro-bar">
        <div>
          <h2 class="section-heading font-serif">Sổ lưu bút lời chúc</h2>
          <p class="section-desc">Bạn có thể ẩn hoặc hiện lại bất kỳ lời chúc nào trên trang thiệp công khai.</p>
        </div>
      </div>

      <div v-if="guestsDashboard && guestsDashboard.wishes.length > 0" class="wishes-grid">
        <article
          v-for="w in guestsDashboard.wishes"
          :key="w.wishId"
          class="wish-tile"
          :class="{ 'is-hidden': !w.isVisible }"
        >
          <div class="wish-tile-head">
            <div>
              <strong>{{ w.guestName }}</strong>
              <span v-if="w.relationship" class="wish-rel">{{ w.relationship }}</span>
            </div>
            <button
              type="button"
              class="mini-pill-btn"
              @click="handleToggleWish(w.wishId, !w.isVisible)"
            >
              {{ w.isVisible ? 'Ẩn lời chúc' : 'Hiện lại' }}
            </button>
          </div>
          <p class="wish-body">“{{ w.message }}”</p>
        </article>
      </div>
      <div v-else class="empty-atelier">
        <p>Chưa có lời chúc nào trên sổ lưu bút.</p>
      </div>
    </main>
    </div>

    <!-- ==================== POPUP 1: MODERN FULLSCREEN DEMO MODAL ==================== -->
    <q-dialog v-model="demoPopupOpen" transition-show="fade" transition-hide="fade">
      <div class="demo-popup-shell">
        <header class="demo-popup-bar">
          <div class="demo-popup-left">
            <strong class="font-serif">{{ form.groomName || 'Quốc Bảo' }} &amp; {{ form.brideName || 'Minh Anh' }}</strong>
            <div class="demo-theme-pills">
              <button
                v-for="tpl in templates"
                :key="tpl.templateId"
                type="button"
                class="demo-theme-pill"
                :class="{ active: form.templateId === tpl.templateId }"
                @click="form.templateId = tpl.templateId"
              >
                {{ tpl.name }}
              </button>
            </div>
          </div>

          <div class="demo-popup-right">
            <div class="device-segmented light">
              <button
                type="button"
                :class="{ active: demoPopupDevice === 'mobile' }"
                @click="demoPopupDevice = 'mobile'"
              >
                <i class="fa-solid fa-mobile-screen"></i>
                <span>Mobile</span>
              </button>
              <button
                type="button"
                :class="{ active: demoPopupDevice === 'tablet' }"
                @click="demoPopupDevice = 'tablet'"
              >
                <i class="fa-solid fa-tablet-screen-button"></i>
                <span>iPad</span>
              </button>
              <button
                type="button"
                :class="{ active: demoPopupDevice === 'desktop' }"
                @click="demoPopupDevice = 'desktop'"
              >
                <i class="fa-solid fa-display"></i>
                <span>Desktop</span>
              </button>
            </div>

            <button
              type="button"
              class="btn-lacquer compact"
              :disabled="isSaving"
              @click="publishFromDemo"
            >
              {{ isSaving ? 'Đang lưu...' : 'Xuất bản mẫu này' }}
            </button>

            <button
              type="button"
              class="popup-close-circle"
              aria-label="Đóng xem demo"
              @click="demoPopupOpen = false"
            >
              <i class="fa-solid fa-xmark"></i>
            </button>
          </div>
        </header>

        <div class="demo-popup-stage" :class="`device-${demoPopupDevice}`">
          <div class="demo-popup-frame">
            <WeddingTemplateRenderer
              :key="`${form.templateId}-${demoReplayKey}`"
              :template-key="activeTemplateKey"
              :slug="form.slug"
              :groom-name="form.groomName || 'Quốc Bảo'"
              :bride-name="form.brideName || 'Minh Anh'"
              :event-date="form.eventDate || '2027-02-20'"
              :venue-name="form.venueName || 'Hỷ Sự Palace — Quận 1'"
              :cover-image-url="form.coverImageUrl"
              :content="content"
              :wishes="guestsDashboard?.wishes.filter((x) => x.isVisible) || []"
              :is-preview="true"
              :show-envelope="true"
              :guest-name="personalizedGuestName || 'Gia đình anh Minh'"
            />
          </div>
        </div>
      </div>
    </q-dialog>

    <!-- ==================== POPUP 2: SHARE LINK & QR CODE MODAL ==================== -->
    <q-dialog v-model="sharePopupOpen" transition-show="scale" transition-hide="fade">
      <div class="share-popup-card">
        <header class="share-popup-head">
          <div>
            <h3 class="font-serif">Chia sẻ thiệp cưới online</h3>
            <p>Gửi đường dẫn qua Zalo/Facebook hoặc tải mã QR để in lên thiệp giấy.</p>
          </div>
          <button type="button" class="popup-close-circle" aria-label="Đóng" @click="sharePopupOpen = false">
            <i class="fa-solid fa-xmark"></i>
          </button>
        </header>

        <div class="share-popup-body">
          <div v-if="shareTargetStatus !== 'PUBLISHED'" class="share-warning-note">
            Thiệp này đang ở trạng thái <strong>Bản nháp</strong>. Hãy bấm <strong>Xuất bản</strong> trước khi gửi link cho khách mời.
          </div>

          <label class="modern-field">
            <span>Cá nhân hóa tên khách mời trên phong bì (tuỳ chọn)</span>
            <input
              v-model="personalizedGuestName"
              type="text"
              placeholder="VD: Gia đình anh Minh, Bạn Hải Đăng..."
            />
          </label>

          <div class="share-qr-box">
            <img :src="shareQrImageUrl" alt="Mã QR trang thiệp cưới" />
            <span>Quét mã bằng camera điện thoại để mở thiệp ngay</span>
          </div>

          <div class="share-url-row">
            <input :value="shareTargetUrl" type="text" readonly />
            <button type="button" class="btn-lacquer compact" @click="copyShareTargetUrl">
              Sao chép
            </button>
          </div>

          <div class="share-popup-actions">
            <a
              :href="shareTargetUrl"
              target="_blank"
              rel="noopener noreferrer"
              class="btn-outline full"
            >
              Mở trang thiệp trong tab mới
            </a>
          </div>
        </div>
      </div>
    </q-dialog>

    <!-- ==================== POPUP 3: STUDIO PHOTO PICKER ==================== -->
    <q-dialog v-model="studioPickerOpen">
      <div class="picker-modal">
        <header class="share-popup-head">
          <div>
            <h3 class="font-serif">Thư viện ảnh Hỷ Sự Studio</h3>
            <p>Chọn nhanh ảnh làm ảnh bìa hoặc thêm vào album của thiệp cưới.</p>
          </div>
          <button type="button" class="popup-close-circle" aria-label="Đóng" @click="studioPickerOpen = false">
            <i class="fa-solid fa-xmark"></i>
          </button>
        </header>

        <div class="picker-grid">
          <div v-for="photo in studioPhotos" :key="photo.photoId" class="picker-tile">
            <img :src="resolveMediaUrl(photo.imageUrl)" :alt="photo.albumTitle" />
            <div class="picker-tile-bar">
              <button type="button" class="mini-pill-btn" @click="pickAsCover(photo.imageUrl)">Ảnh bìa</button>
              <button type="button" class="mini-pill-btn" @click="pickToGallery(photo.imageUrl)">+ Album</button>
            </div>
          </div>
        </div>
      </div>
    </q-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useQuasar } from 'quasar'
import * as XLSX from 'xlsx'
import WeddingTemplateRenderer from '@/components/user/wedding-templates/WeddingTemplateRenderer.vue'
import { resolveThemeCoverImage } from '@/components/user/wedding-templates/useWeddingInvitation'
import {
  createMyWedding,
  deleteMyWedding,
  deleteWeddingRsvp,
  getMyWeddingById,
  getMyWeddingGuests,
  getMyWeddings,
  getPublicWeddingTemplates,
  getStudioPhotoOptions,
  toggleWeddingWishVisibility,
  updateMyWedding,
  uploadCoupleWeddingPhoto
} from '@/services/weddingTemplateService'
import {
  createDefaultWeddingContent,
  parseWeddingContent,
  resolveMediaUrl,
  type CoupleWeddingContent,
  type CoupleWeddingGuestsDashboard,
  type CoupleWeddingSummary,
  type UserStudioPhotoOption,
  type WeddingTemplateItem
} from '@/types/weddingTemplate'

type EditorStepId = 'basic' | 'story' | 'schedule' | 'photos' | 'gift'

const editorSteps: { id: EditorStepId; label: string; icon: string }[] = [
  { id: 'basic', label: 'Cơ bản', icon: 'fa-solid fa-palette' },
  { id: 'story', label: 'Gia đình', icon: 'fa-regular fa-heart' },
  { id: 'schedule', label: 'Lịch trình', icon: 'fa-regular fa-calendar' },
  { id: 'photos', label: 'Hình ảnh', icon: 'fa-regular fa-images' },
  { id: 'gift', label: 'VietQR', icon: 'fa-solid fa-qrcode' }
]

const route = useRoute()
const router = useRouter()
const $q = useQuasar()

const templates = ref<WeddingTemplateItem[]>([])
const myWeddings = ref<CoupleWeddingSummary[]>([])
const selectedWeddingId = ref<number | null>(null)

const activeTab = ref<'list' | 'editor' | 'rsvps' | 'wishes'>('editor')
const editorStep = ref<EditorStepId>('basic')
const previewDevice = ref<'mobile' | 'desktop'>('mobile')

const demoPopupOpen = ref(false)
const demoPopupDevice = ref<'mobile' | 'tablet' | 'desktop'>('desktop')
const demoReplayKey = ref(0)
const sharePopupOpen = ref(false)
const shareOverride = ref<{ slug: string; status: string } | null>(null)
const personalizedGuestName = ref('')

const isSaving = ref(false)
const isUploadingPhoto = ref(false)
const studioPickerOpen = ref(false)
const studioPhotos = ref<UserStudioPhotoOption[]>([])
const guestsDashboard = ref<CoupleWeddingGuestsDashboard | null>(null)

const form = ref<{
  templateId: number
  bookingId: number | null
  slug: string
  title: string
  groomName: string
  brideName: string
  eventDate: string
  venueName: string
  venueAddress: string
  coverImageUrl: string
  musicUrl: string
  status: string
}>({
  templateId: 0,
  bookingId: null,
  slug: '',
  title: '',
  groomName: '',
  brideName: '',
  eventDate: '',
  venueName: '',
  venueAddress: '',
  coverImageUrl: '',
  musicUrl: '',
  status: 'DRAFT'
})

const content = ref<CoupleWeddingContent>(createDefaultWeddingContent())

const currentStepIndex = computed(() =>
  editorSteps.findIndex((s) => s.id === editorStep.value)
)

const activeTemplateKey = computed(() => {
  const found = templates.value.find((t) => t.templateId === form.value.templateId)
  return found?.templateKey || 'saigon-90s'
})

const currentSummary = computed(() =>
  myWeddings.value.find((w) => w.weddingId === selectedWeddingId.value) || null
)

function buildPublicInvitationUrl(slug: string, guest?: string): string {
  if (!slug) return ''
  const query = guest && guest.trim() ? { guest: guest.trim() } : undefined
  const resolved = router.resolve({ path: `/thiep-cuoi/${encodeURIComponent(slug)}`, query }).href
  return new URL(resolved, window.location.origin).href
}

const publicInvitationUrl = computed(() => buildPublicInvitationUrl(form.value.slug))

const shareTargetSlug = computed(() => shareOverride.value?.slug || form.value.slug)
const shareTargetStatus = computed(() => shareOverride.value?.status || form.value.status)
const shareTargetUrl = computed(() =>
  buildPublicInvitationUrl(shareTargetSlug.value, personalizedGuestName.value)
)
const shareQrImageUrl = computed(() => {
  if (!shareTargetUrl.value) return ''
  return `https://api.qrserver.com/v1/create-qr-code/?size=220x220&margin=8&data=${encodeURIComponent(shareTargetUrl.value)}`
})

function goStep(delta: number) {
  const next = editorSteps[currentStepIndex.value + delta]
  if (next) editorStep.value = next.id
}

function addMilestone() {
  content.value.storyMilestones.push({ date: '', title: '', description: '' })
}

function addSchedule() {
  content.value.scheduleEvents.push({
    name: 'Tiệc Cưới',
    time: '18:00',
    date: '',
    venue: '',
    address: '',
    mapUrl: ''
  })
}

function startNewWedding() {
  selectedWeddingId.value = null
  guestsDashboard.value = null
  activeTab.value = 'editor'
  editorStep.value = 'basic'
  const firstTemplate = templates.value[0]
  form.value = {
    templateId: firstTemplate?.templateId || 0,
    bookingId: null,
    slug: '',
    title: '',
    groomName: '',
    brideName: '',
    eventDate: '',
    venueName: '',
    venueAddress: '',
    coverImageUrl: firstTemplate?.previewImageUrl || '',
    musicUrl: '',
    status: 'DRAFT'
  }
  content.value = createDefaultWeddingContent()
}

async function loadWeddingDetail(weddingId: number) {
  const detail = await getMyWeddingById(weddingId)
  selectedWeddingId.value = detail.weddingId
  form.value = {
    templateId: detail.templateId,
    bookingId: detail.bookingId ?? null,
    slug: detail.slug,
    title: detail.title,
    groomName: detail.groomName,
    brideName: detail.brideName,
    eventDate: detail.eventDate || '',
    venueName: detail.venueName || '',
    venueAddress: detail.venueAddress || '',
    coverImageUrl: detail.coverImageUrl || '',
    musicUrl: detail.musicUrl || '',
    status: detail.status || 'DRAFT'
  }
  content.value = parseWeddingContent(detail.contentJson)
}

async function handleSelectWedding() {
  if (!selectedWeddingId.value) return
  await loadWeddingDetail(selectedWeddingId.value)
  if (activeTab.value === 'rsvps' || activeTab.value === 'wishes') {
    guestsDashboard.value = await getMyWeddingGuests(selectedWeddingId.value)
  }
}

async function openGuestsTab(tab: 'rsvps' | 'wishes') {
  if (!selectedWeddingId.value) return
  activeTab.value = tab
  guestsDashboard.value = await getMyWeddingGuests(selectedWeddingId.value)
}

function openDemoPopup() {
  demoReplayKey.value += 1
  demoPopupDevice.value = window.innerWidth <= 700 ? 'mobile' : 'desktop'
  demoPopupOpen.value = true
}

async function previewWeddingFromList(weddingId: number) {
  await loadWeddingDetail(weddingId)
  openDemoPopup()
}

function openShareForWedding(w: CoupleWeddingSummary) {
  shareOverride.value = { slug: w.slug, status: w.status }
  sharePopupOpen.value = true
}

async function editWeddingFromList(weddingId: number) {
  await loadWeddingDetail(weddingId)
  activeTab.value = 'editor'
  editorStep.value = 'basic'
}

async function saveWedding(targetStatus: 'DRAFT' | 'PUBLISHED') {
  if (!form.value.groomName.trim() || !form.value.brideName.trim()) {
    editorStep.value = 'basic'
    $q.notify({ type: 'warning', message: 'Vui lòng nhập đầy đủ tên Chú rể và Cô dâu.' })
    return
  }

  isSaving.value = true
  try {
    const payload = {
      templateId: form.value.templateId,
      bookingId: form.value.bookingId,
      slug: form.value.slug || undefined,
      title: form.value.title || `Lễ Thành Hôn ${form.value.groomName} & ${form.value.brideName}`,
      groomName: form.value.groomName,
      brideName: form.value.brideName,
      eventDate: form.value.eventDate || null,
      venueName: form.value.venueName || null,
      venueAddress: form.value.venueAddress || null,
      coverImageUrl: form.value.coverImageUrl || null,
      musicUrl: form.value.musicUrl || null,
      contentJson: JSON.stringify(content.value),
      status: targetStatus
    }

    const res = selectedWeddingId.value
      ? await updateMyWedding(selectedWeddingId.value, payload)
      : await createMyWedding(payload)

    if (res.data) {
      selectedWeddingId.value = res.data.weddingId
      form.value.slug = res.data.slug
      form.value.status = res.data.status || targetStatus
      shareOverride.value = null
    }

    myWeddings.value = await getMyWeddings()
    $q.notify({
      type: 'positive',
      message: targetStatus === 'PUBLISHED'
        ? 'Đã xuất bản thiệp cưới! Bạn có thể bấm Chia sẻ để lấy link và mã QR.'
        : 'Đã lưu bản nháp thiệp cưới.'
    })

    if (targetStatus === 'PUBLISHED') {
      sharePopupOpen.value = true
    }
  } catch (err: unknown) {
    const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message
    $q.notify({ type: 'negative', message: msg || 'Không thể lưu thiệp cưới. Vui lòng thử lại.' })
  } finally {
    isSaving.value = false
  }
}

async function publishFromDemo() {
  demoPopupOpen.value = false
  await saveWedding('PUBLISHED')
}

async function copyShareTargetUrl() {
  if (!shareTargetUrl.value) return
  try {
    await navigator.clipboard.writeText(shareTargetUrl.value)
    $q.notify({ type: 'positive', message: 'Đã sao chép đường dẫn thiệp cưới!' })
  } catch {
    $q.notify({ type: 'warning', message: 'Không thể sao chép tự động, vui lòng bôi đen đường dẫn.' })
  }
}

function confirmDeleteWedding(wedding: CoupleWeddingSummary) {
  $q.dialog({
    title: 'Xóa trang thiệp cưới',
    message: `Bạn có chắc muốn xóa thiệp "${wedding.groomName} & ${wedding.brideName}"? Toàn bộ RSVP và lời chúc thuộc thiệp này sẽ bị xóa.`,
    cancel: true,
    persistent: true
  }).onOk(() => {
    void (async () => {
      try {
        await deleteMyWedding(wedding.weddingId)
        myWeddings.value = await getMyWeddings()
        if (selectedWeddingId.value === wedding.weddingId) {
          if (myWeddings.value.length > 0 && myWeddings.value[0]) {
            await loadWeddingDetail(myWeddings.value[0].weddingId)
          } else {
            startNewWedding()
          }
        }
        $q.notify({ type: 'positive', message: 'Đã xóa trang thiệp cưới.' })
      } catch {
        $q.notify({ type: 'negative', message: 'Không thể xóa thiệp cưới lúc này.' })
      }
    })()
  })
}

async function handleUploadCover(e: Event) {
  const input = e.target as HTMLInputElement
  const file = input.files?.[0]
  if (!file) return
  isUploadingPhoto.value = true
  try {
    const url = await uploadCoupleWeddingPhoto(file)
    form.value.coverImageUrl = url
    $q.notify({ type: 'positive', message: 'Đã cập nhật ảnh bìa.' })
  } catch {
    $q.notify({ type: 'negative', message: 'Tải ảnh thất bại. Chỉ hỗ trợ JPG/PNG/WebP dưới 8MB.' })
  } finally {
    isUploadingPhoto.value = false
    input.value = ''
  }
}

async function handleUploadGallery(e: Event) {
  const input = e.target as HTMLInputElement
  const file = input.files?.[0]
  if (!file) return
  isUploadingPhoto.value = true
  try {
    const url = await uploadCoupleWeddingPhoto(file)
    content.value.galleryUrls.push(url)
    $q.notify({ type: 'positive', message: 'Đã thêm ảnh vào Album cưới.' })
  } catch {
    $q.notify({ type: 'negative', message: 'Tải ảnh thất bại.' })
  } finally {
    isUploadingPhoto.value = false
    input.value = ''
  }
}

async function openStudioPhotoPicker() {
  studioPickerOpen.value = true
  if (studioPhotos.value.length === 0) {
    studioPhotos.value = await getStudioPhotoOptions(48)
  }
}

function pickAsCover(url: string) {
  form.value.coverImageUrl = url
  $q.notify({ type: 'positive', message: 'Đã đặt làm ảnh bìa.' })
}

function pickToGallery(url: string) {
  if (!content.value.galleryUrls.includes(url)) {
    content.value.galleryUrls.push(url)
  }
  $q.notify({ type: 'positive', message: 'Đã thêm vào album thiệp cưới.' })
}

async function handleToggleWish(wishId: number, nextVisible: boolean) {
  if (!selectedWeddingId.value) return
  await toggleWeddingWishVisibility(selectedWeddingId.value, wishId, nextVisible)
  guestsDashboard.value = await getMyWeddingGuests(selectedWeddingId.value)
}

async function removeRsvp(rsvpId: number) {
  if (!selectedWeddingId.value) return
  await deleteWeddingRsvp(selectedWeddingId.value, rsvpId)
  guestsDashboard.value = await getMyWeddingGuests(selectedWeddingId.value)
}

function sideLabel(side: string): string {
  if (side === 'GROOM') return 'Nhà trai'
  if (side === 'BRIDE') return 'Nhà gái'
  return 'Cả hai'
}

function attendanceLabel(st: string): string {
  if (st === 'ATTENDING') return 'Tham dự'
  if (st === 'DECLINED') return 'Bận'
  return 'Đang sắp xếp'
}

function exportRsvpsToExcel() {
  if (!guestsDashboard.value) return
  const rows = guestsDashboard.value.rsvps.map((r, idx) => ({
    STT: idx + 1,
    'Họ tên khách mời': r.guestName,
    'Số điện thoại': r.phone || '',
    'Phía gia đình': sideLabel(r.guestSide),
    'Trạng thái': attendanceLabel(r.attendanceStatus),
    'Số khách dự kiến': r.guestCount,
    'Ghi chú': r.note || ''
  }))
  const ws = XLSX.utils.json_to_sheet(rows)
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, 'KhachMoiRSVP')
  XLSX.writeFile(wb, `danh-sach-khach-moi-${form.value.slug || 'hy-su'}.xlsx`)
}

onMounted(async () => {
  const [tplList, mine] = await Promise.all([
    getPublicWeddingTemplates(),
    getMyWeddings()
  ])
  templates.value = tplList
  myWeddings.value = mine

  const requestedTplId = Number(route.query.templateId)
  const requestedBookingId = Number(route.query.bookingId)

  if (requestedTplId > 0) {
    startNewWedding()
    const matched = tplList.find((t) => t.templateId === requestedTplId)
    if (matched) {
      form.value.templateId = matched.templateId
      form.value.coverImageUrl = matched.previewImageUrl || ''
    }
    if (requestedBookingId > 0) form.value.bookingId = requestedBookingId
    return
  }

  if (mine.length > 0 && mine[0]) {
    await loadWeddingDetail(mine[0].weddingId)
    activeTab.value = 'editor'
  } else {
    startNewWedding()
  }
})
</script>

<style lang="scss" scoped>
.atelier-page {
  min-height: calc(100vh - var(--header-height));
  background: transparent;
  color: var(--color-ink);
  display: flex;
  flex-direction: column;
}

.atelier-shell {
  padding-top: 14px;
  padding-bottom: 48px;
  display: flex;
  flex-direction: column;
  gap: 16px;
  min-width: 0;

  @media (max-width: 600px) {
    padding-top: 8px;
    padding-bottom: 36px;
    gap: 12px;
  }
}

/* ==================== TOP COMMAND BAR ==================== */
.atelier-topbar {
  background: rgba(255, 255, 255, 0.94);
  backdrop-filter: blur(14px);
  border: 1px solid var(--color-border-light);
  border-radius: 20px;
  box-shadow: var(--shadow-card);
  max-width: 100%;
  overflow: hidden;

  @media (max-width: 600px) {
    border-radius: 16px;
  }
}

.atelier-topbar-inner {
  width: 100%;
  padding: 12px 20px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 14px;
  flex-wrap: wrap;

  @media (max-width: 768px) {
    flex-direction: column;
    align-items: stretch;
    gap: 10px;
    padding: 12px 14px;
  }
}

.topbar-left {
  display: flex;
  align-items: center;
  gap: 12px;
  flex-wrap: wrap;

  @media (max-width: 768px) {
    justify-content: space-between;
    width: 100%;
  }
}

.topbar-title-block {
  display: flex;
  align-items: center;
  gap: 10px;
}

.atelier-title {
  margin: 0;
  font-size: 1.45rem;
  font-weight: 500;
  line-height: 1.1;
  color: #1B1917;
}

.status-dot-pill {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 3px 10px;
  border-radius: 999px;
  font-size: 0.74rem;
  font-weight: 500;

  i {
    width: 6px;
    height: 6px;
    border-radius: 50%;
    display: block;
  }

  &.published {
    background-color: #ECFDF5;
    color: #065F46;
    i { background-color: #10B981; }
  }

  &.draft {
    background-color: #FEF3C7;
    color: #92400E;
    i { background-color: #D97706; }
  }
}

.wedding-switcher {
  padding: 6px 10px;
  border: 1px solid #DDD5C7;
  border-radius: 6px;
  background-color: #FAF8F4;
  font-size: 0.82rem;
  color: #1B1917;
}

.atelier-tabs {
  display: inline-flex;
  background-color: #F4EFE6;
  padding: 3px;
  border-radius: 10px;
  gap: 2px;
  max-width: 100%;

  @media (max-width: 768px) {
    display: flex;
    width: 100%;
    overflow-x: auto;
    scrollbar-width: none;

    &::-webkit-scrollbar {
      display: none;
    }
  }
}

.atelier-tab {
  padding: 6px 13px;
  border: none;
  border-radius: 8px;
  background: transparent;
  font-size: 0.82rem;
  font-weight: 500;
  color: #686259;
  white-space: nowrap;
  flex-shrink: 0;
  cursor: pointer;
  transition: background-color 0.16s ease, color 0.16s ease;

  &.active {
    background-color: #FFFFFF;
    color: #B82948;
    font-weight: 600;
    box-shadow: 0 1px 3px rgba(27, 25, 23, 0.08);
  }

  &:disabled {
    opacity: 0.42;
    cursor: not-allowed;
  }

  @media (max-width: 600px) {
    padding: 6px 10px;
    font-size: 0.78rem;
  }
}

.topbar-actions {
  display: flex;
  align-items: center;
  gap: 8px;
  flex-wrap: wrap;

  @media (max-width: 768px) {
    width: 100%;
    justify-content: space-between;

    .btn-outline,
    .btn-lacquer {
      flex: 1;
      padding: 8px 12px;
      font-size: 0.8rem;
    }
  }
}

.hide-sm {
  @media (max-width: 720px) {
    display: none;
  }
}

/* ==================== BUTTONS ==================== */
.btn-lacquer,
.btn-outline,
.btn-ghost,
.mini-pill-btn {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 7px;
  font-family: var(--font-sans);
  font-size: 0.83rem;
  font-weight: 500;
  border-radius: 6px;
  cursor: pointer;
  text-decoration: none;
  transition: background-color 0.16s ease, border-color 0.16s ease, color 0.16s ease;

  &:disabled {
    opacity: 0.45;
    cursor: not-allowed;
  }
}

.btn-lacquer {
  padding: 8px 18px;
  border-radius: 999px;
  background-color: #B82948;
  color: #FFFFFF;
  border: 1px solid #B82948;

  &:hover:not(:disabled) {
    background-color: #941E38;
    border-color: #941E38;
  }

  &.compact {
    padding: 7px 15px;
    font-size: 0.81rem;
  }
}

.btn-outline {
  padding: 8px 16px;
  border-radius: 999px;
  background-color: #FFFFFF;
  color: var(--color-ink);
  border: 1px solid var(--color-border-dark);

  &:hover:not(:disabled) {
    border-color: #B82948;
    color: #B82948;
    background-color: var(--color-blush-soft);
  }

  &.full {
    width: 100%;
  }
}

.btn-ghost {
  padding: 8px 14px;
  border-radius: 999px;
  background-color: transparent;
  color: var(--color-ink-soft);
  border: 1px solid transparent;

  &:hover:not(:disabled) {
    background-color: var(--color-blush-soft);
    color: #B82948;
  }
}

.mini-pill-btn {
  padding: 6px 11px;
  font-size: 0.78rem;
  background-color: #FFFFFF;
  color: #2B2825;
  border: 1px solid #DCD4C7;

  &:hover:not(:disabled) {
    border-color: #B82948;
    color: #B82948;
  }
}

.text-danger-btn {
  background: none;
  border: none;
  padding: 4px 0;
  font-size: 0.8rem;
  color: #B91C1C;
  cursor: pointer;

  &:hover {
    text-decoration: underline;
  }
}

/* ==================== SPLIT ATELIER EDITOR ==================== */
.atelier-split {
  width: 100%;
  max-width: 100%;
  display: grid;
  grid-template-columns: 440px minmax(0, 1fr);
  min-height: calc(100vh - var(--header-height) - 110px);
  border-radius: 24px;
  overflow: hidden;
  border: 1px solid var(--color-border-light);
  box-shadow: var(--shadow-card);
  background: rgba(255, 255, 255, 0.92);

  @media (max-width: 1080px) {
    grid-template-columns: minmax(0, 1fr);
    min-height: auto;
  }

  @media (max-width: 600px) {
    border-radius: 16px;
  }
}

.editor-rail {
  min-width: 0;
  max-width: 100%;
  background-color: #FFFFFF;
  border-right: 1px solid var(--color-border-light);
  display: flex;
  flex-direction: column;
  height: calc(100vh - var(--header-height) - 110px);
  position: sticky;
  top: calc(var(--header-height) + 12px);

  @media (max-width: 1080px) {
    position: static;
    height: auto;
    border-right: none;
    border-bottom: 1px solid var(--color-border-light);
  }
}

.step-pills {
  flex-shrink: 0;
  display: grid;
  grid-template-columns: repeat(5, minmax(0, 1fr));
  gap: 4px;
  padding: 10px 14px;
  background-color: #FAF8F4;
  border-bottom: 1px solid #EAE3D7;

  @media (max-width: 600px) {
    gap: 3px;
    padding: 8px 8px;
  }
}

.step-pill {
  min-width: 0;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 4px;
  padding: 8px 4px;
  border: 1px solid transparent;
  border-radius: 8px;
  background: transparent;
  color: #6E675E;
  font-size: 0.72rem;
  font-weight: 500;
  white-space: nowrap;
  cursor: pointer;
  transition: background-color 0.16s ease, color 0.16s ease, border-color 0.16s ease;

  i {
    font-size: 0.88rem;
  }

  &.active {
    background-color: #FFFFFF;
    color: #B82948;
    border-color: #E2D9CB;
  }

  @media (max-width: 600px) {
    padding: 7px 2px;
    font-size: 0.66rem;
    gap: 3px;

    i {
      font-size: 0.82rem;
    }
  }
}

.rail-body {
  flex: 1;
  min-width: 0;
  overflow-y: auto;
  overflow-x: hidden;
  padding: 20px 20px 24px;

  @media (max-width: 600px) {
    padding: 16px 14px 18px;
    overflow-y: visible;
  }
}

.step-panel {
  min-width: 0;
  display: flex;
  flex-direction: column;
  gap: 14px;
}

.step-header {
  margin-bottom: 2px;
}

.step-header-row {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 10px;
}

.step-title {
  margin: 0 0 3px;
  font-size: 1.4rem;
  font-weight: 500;
  color: #1B1917;
}

.step-hint {
  margin: 0;
  font-size: 0.81rem;
  line-height: 1.5;
  color: #6E675E;
}

.tpl-selector-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 10px;

  @media (max-width: 480px) {
    gap: 6px;
  }
}

.tpl-swatch-card {
  padding: 7px;
  text-align: left;
  background-color: #FAF8F4;
  border: 1.5px solid #E6DFD3;
  border-radius: 6px;
  cursor: pointer;
  transition: border-color 0.16s ease;

  strong {
    display: block;
    margin-top: 7px;
    font-size: 0.77rem;
    line-height: 1.25;
    color: #1B1917;
  }

  span {
    display: block;
    margin-top: 2px;
    font-size: 0.7rem;
    color: #7D766B;
  }

  &.active {
    border-color: #B82948;
    background-color: #FDF7F7;

    strong {
      color: #B82948;
    }
  }
}

.swatch-thumb {
  position: relative;
  aspect-ratio: 4 / 3;
  border-radius: 4px;
  overflow: hidden;

  img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    display: block;
  }

  .swatch-check {
    position: absolute;
    top: 5px;
    right: 5px;
    width: 20px;
    height: 20px;
    border-radius: 50%;
    background-color: #B82948;
    color: #FFFFFF;
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 0.65rem;
  }
}

.field-row-2 {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 10px;

  @media (max-width: 520px) {
    grid-template-columns: 1fr;
  }
}

.field-row-3 {
  display: grid;
  grid-template-columns: 1.3fr 0.8fr 0.9fr;
  gap: 8px;

  @media (max-width: 560px) {
    grid-template-columns: 1fr;
  }
}

.modern-field {
  display: flex;
  flex-direction: column;
  gap: 5px;

  span {
    font-size: 0.78rem;
    font-weight: 500;
    color: #554F47;
  }
}

input,
textarea {
  width: 100%;
  padding: 8px 10px;
  font-family: var(--font-sans);
  font-size: 0.85rem;
  color: #1B1917;
  background-color: #FAF8F5;
  border: 1px solid #DFD8CC;
  border-radius: 6px;
  outline: none;
  transition: border-color 0.16s ease, background-color 0.16s ease;

  &:focus {
    background-color: #FFFFFF;
    border-color: #B82948;
  }
}

.sub-bar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  font-size: 0.83rem;
  font-weight: 600;
  color: #2B2825;
  padding-top: 6px;
}

.nested-card {
  padding: 12px;
  background-color: #FAF8F4;
  border: 1px solid #E8E1D5;
  border-radius: 6px;
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.bank-title {
  font-size: 0.82rem;
  color: #B82948;
}

.cover-preview-card {
  position: relative;
  border-radius: 8px;
  overflow: hidden;
  border: 1px solid #E6DFD3;
  aspect-ratio: 16 / 9;

  img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    display: block;
  }
}

.cover-preview-actions {
  position: absolute;
  bottom: 10px;
  right: 10px;
  display: flex;
  gap: 6px;
}

.gallery-grid-thumbs {
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: 8px;

  @media (max-width: 480px) {
    grid-template-columns: repeat(3, minmax(0, 1fr));
  }
}

.thumb-tile {
  position: relative;
  aspect-ratio: 1;
  border-radius: 5px;
  overflow: hidden;
  border: 1px solid #E2D9CB;

  img {
    width: 100%;
    height: 100%;
    object-fit: cover;
  }

  .thumb-del {
    position: absolute;
    top: 3px;
    right: 3px;
    width: 20px;
    height: 20px;
    border-radius: 50%;
    border: none;
    background: rgba(27, 25, 23, 0.78);
    color: #FFFFFF;
    cursor: pointer;
    line-height: 1;
  }
}

.rail-footer {
  flex-shrink: 0;
  padding: 12px 20px;
  border-top: 1px solid #EAE3D7;
  background-color: #FFFFFF;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 10px;

  @media (max-width: 600px) {
    padding: 12px 14px;
  }
}

.step-nav-btns {
  display: flex;
  gap: 8px;
}

/* ==================== RIGHT GALLERY-WALL PREVIEW STAGE ==================== */
.preview-stage {
  min-width: 0;
  max-width: 100%;
  display: flex;
  flex-direction: column;
  padding: 18px 24px 28px;
  background-color: rgba(250, 246, 244, 0.85);
  background-image: radial-gradient(rgba(184, 41, 72, 0.13) 1px, transparent 1px);
  background-size: 20px 20px;

  @media (max-width: 600px) {
    padding: 14px 12px 20px;
  }
}

.stage-toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  margin-bottom: 18px;
  flex-wrap: wrap;

  @media (max-width: 600px) {
    flex-direction: column;
    align-items: stretch;
    gap: 8px;
    margin-bottom: 14px;

    .device-segmented {
      width: 100%;
      display: grid;
      grid-template-columns: 1fr 1fr;

      button {
        justify-content: center;
      }
    }

    .stage-expand-btn {
      width: 100%;
      justify-content: center;
    }
  }
}

.device-segmented {
  display: inline-flex;
  padding: 3px;
  background-color: #FFFFFF;
  border: 1px solid #DDD5C7;
  border-radius: 8px;
  gap: 2px;

  button {
    display: inline-flex;
    align-items: center;
    gap: 6px;
    padding: 6px 12px;
    border: none;
    border-radius: 6px;
    background: transparent;
    font-size: 0.79rem;
    font-weight: 500;
    color: #686259;
    cursor: pointer;

    &.active {
      background-color: #1B1917;
      color: #FFFFFF;
    }
  }
}

.stage-expand-btn {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  padding: 7px 14px;
  background-color: #FFFFFF;
  color: #1B1917;
  border: 1px solid #DDD5C7;
  border-radius: 8px;
  font-size: 0.8rem;
  font-weight: 500;
  cursor: pointer;

  &:hover {
    border-color: #B82948;
    color: #B82948;
  }
}

.stage-canvas {
  flex: 1;
  min-width: 0;
  width: 100%;
  display: flex;
  align-items: flex-start;
  justify-content: center;
}

/* Realistic Phone Bezel */
.phone-mockup {
  position: relative;
  width: min(394px, 100%);
  max-width: 100%;
  height: min(740px, calc(100vh - 208px));
  min-height: 540px;
  padding: 11px;
  border-radius: 44px;
  background-color: #1C1B18;
  box-shadow: 0 26px 60px rgba(27, 25, 23, 0.24), inset 0 0 0 2px #3A3631;
  display: flex;
  flex-direction: column;

  @media (max-width: 600px) {
    width: 100%;
    max-width: 340px;
    height: 600px;
    min-height: 460px;
    padding: 8px;
    border-radius: 32px;
  }
}

.phone-notch {
  position: absolute;
  top: 18px;
  left: 50%;
  transform: translateX(-50%);
  width: 96px;
  height: 22px;
  border-radius: 999px;
  background-color: #141311;
  z-index: 5;

  @media (max-width: 600px) {
    top: 14px;
    width: 76px;
    height: 18px;
  }
}

.phone-screen {
  flex: 1;
  border-radius: 34px;
  overflow-y: auto;
  overflow-x: hidden;
  background-color: #FFFFFF;
  scrollbar-width: thin;

  @media (max-width: 600px) {
    border-radius: 25px;
  }
}

/* Realistic Browser Frame */
.browser-mockup {
  width: 100%;
  max-width: 940px;
  height: min(740px, calc(100vh - 208px));
  min-height: 540px;
  border-radius: 10px;
  overflow: hidden;
  border: 1px solid #D5CCC0;
  background-color: #FFFFFF;
  box-shadow: 0 22px 54px rgba(27, 25, 23, 0.14);
  display: flex;
  flex-direction: column;

  @media (max-width: 600px) {
    height: 520px;
    min-height: 420px;
  }
}

.browser-chrome {
  flex-shrink: 0;
  display: flex;
  align-items: center;
  gap: 14px;
  padding: 9px 14px;
  background-color: #FAF8F4;
  border-bottom: 1px solid #E6DFD3;
}

.chrome-dots {
  display: inline-flex;
  gap: 6px;

  i {
    width: 9px;
    height: 9px;
    border-radius: 50%;
    background-color: #D5CCC0;
    display: block;
  }
}

.chrome-url {
  flex: 1;
  padding: 4px 12px;
  background-color: #FFFFFF;
  border: 1px solid #E6DFD3;
  border-radius: 5px;
  font-size: 0.76rem;
  color: #686259;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.browser-screen {
  flex: 1;
  overflow-y: auto;
}

/* ==================== CONTAINER TABS (LIST / RSVP / WISHES) ==================== */
.atelier-container {
  width: 100%;
  padding: 8px 0 36px;
}

.section-intro-bar {
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 16px;
  flex-wrap: wrap;
  margin-bottom: 22px;
}

.section-heading {
  margin: 0 0 4px;
  font-size: 1.8rem;
  font-weight: 500;
}

.section-desc {
  margin: 0;
  font-size: 0.88rem;
  color: #686259;
}

.empty-atelier {
  padding: 56px 24px;
  text-align: center;
  background-color: #FFFFFF;
  border: 1px solid #E6DFD3;
  border-radius: 10px;

  .empty-ico {
    font-size: 2rem;
    color: #B82948;
    margin-bottom: 12px;
  }

  h3 {
    margin: 0 0 8px;
    font-size: 1.5rem;
    font-weight: 500;
  }

  p {
    margin: 0 0 18px;
    color: #686259;
  }
}

.empty-actions {
  display: flex;
  justify-content: center;
  gap: 10px;
}

.wedding-cards-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(min(100%, 300px), 1fr));
  gap: 20px;
}

.wedding-card {
  background-color: #FFFFFF;
  border: 1px solid #E6DFD3;
  border-radius: 10px;
  overflow: hidden;
  display: flex;
  flex-direction: column;
  transition: border-color 0.18s ease, box-shadow 0.18s ease;

  &.is-current,
  &:hover {
    border-color: #B82948;
    box-shadow: 0 12px 32px rgba(27, 25, 23, 0.08);
  }
}

.wcard-cover {
  position: relative;
  aspect-ratio: 16 / 10;
  cursor: pointer;
  overflow: hidden;

  img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    display: block;
  }
}

.wcard-cover-overlay {
  position: absolute;
  inset: 0;
  padding: 12px;
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  background: linear-gradient(180deg, rgba(27, 25, 23, 0.48) 0%, transparent 55%);
}

.status-chip {
  padding: 3px 10px;
  border-radius: 999px;
  font-size: 0.72rem;
  font-weight: 600;

  &.published {
    background-color: #ECFDF5;
    color: #065F46;
  }

  &.draft {
    background-color: #FEF3C7;
    color: #92400E;
  }
}

.tpl-badge {
  padding: 3px 9px;
  border-radius: 4px;
  font-size: 0.72rem;
  background-color: rgba(27, 25, 23, 0.72);
  color: #FFFFFF;
}

.wcard-body {
  padding: 18px;
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.wcard-names {
  margin: 0;
  font-size: 1.5rem;
  font-weight: 500;
}

.wcard-slug {
  margin: -8px 0 0;
  font-size: 0.8rem;
  color: #7D766B;
}

.wcard-metrics {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  padding: 10px 0;
  border-top: 1px solid #F0EAE0;
  border-bottom: 1px solid #F0EAE0;
  text-align: center;

  strong {
    display: block;
    font-size: 1.05rem;
    color: #1B1917;
  }

  span {
    font-size: 0.73rem;
    color: #7D766B;
  }
}

.wcard-footer {
  display: flex;
  gap: 6px;
}

.card-btn {
  flex: 1;
  padding: 7px 10px;
  border-radius: 6px;
  border: 1px solid #DDD5C7;
  background-color: #FFFFFF;
  color: #1B1917;
  font-size: 0.8rem;
  font-weight: 500;
  cursor: pointer;

  &.primary {
    background-color: #B82948;
    border-color: #B82948;
    color: #FFFFFF;
  }

  &.icon-danger {
    flex: 0 0 34px;
    color: #B91C1C;
    border-color: #FECACA;
  }
}

/* --- KPI & Table --- */
.kpi-row {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(210px, 1fr));
  gap: 14px;
  margin-bottom: 24px;

  @media (max-width: 560px) {
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 10px;
  }
}

.kpi-tile {
  padding: 18px 20px;
  background-color: #FFFFFF;
  border: 1px solid #E6DFD3;
  border-radius: 8px;

  span {
    display: block;
    font-size: 0.8rem;
    color: #686259;
    margin-bottom: 6px;
  }

  strong {
    font-size: 1.7rem;
    font-weight: 500;
  }

  &.highlight strong {
    color: #B82948;
  }
}

.modern-table-shell {
  overflow-x: auto;
  background-color: #FFFFFF;
  border: 1px solid #E6DFD3;
  border-radius: 8px;
}

.modern-table {
  width: 100%;
  border-collapse: collapse;
  font-size: 0.86rem;

  th,
  td {
    padding: 12px 14px;
    text-align: left;
    border-bottom: 1px solid #EFEAE1;
  }

  th {
    background-color: #FAF8F4;
    font-weight: 600;
    color: #4F4A43;
  }
}

.rsvp-pill {
  padding: 3px 9px;
  border-radius: 999px;
  font-size: 0.75rem;
  font-weight: 500;

  &.attending { background: #ECFDF5; color: #065F46; }
  &.declined { background: #FEF2F2; color: #991B1B; }
  &.maybe { background: #FEF3C7; color: #92400E; }
}

.wishes-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(min(100%, 300px), 1fr));
  gap: 16px;
}

.wish-tile {
  padding: 18px;
  background-color: #FFFFFF;
  border: 1px solid #E6DFD3;
  border-radius: 8px;

  &.is-hidden {
    opacity: 0.55;
  }

  .wish-tile-head {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 10px;
    margin-bottom: 10px;
  }

  .wish-rel {
    margin-left: 8px;
    font-size: 0.78rem;
    color: #B82948;
  }

  .wish-body {
    margin: 0;
    font-size: 0.88rem;
    line-height: 1.55;
    color: #4F4A43;
  }
}

/* ==================== POPUP 1: MODERN DEMO MODAL ==================== */
.demo-popup-shell {
  width: min(1320px, 95vw);
  max-width: 95vw !important;
  height: 92vh;
  max-height: 92vh !important;
  background-color: #FAF6F4;
  border-radius: 20px;
  overflow: hidden;
  display: flex;
  flex-direction: column;
  box-shadow: 0 30px 80px rgba(36, 31, 33, 0.3);

  @media (max-width: 680px) {
    width: 100vw;
    max-width: 100vw !important;
    height: 100dvh;
    max-height: 100dvh !important;
    border-radius: 0;
  }
}

.demo-popup-bar {
  flex-shrink: 0;
  padding: 12px 18px;
  background-color: #FFFFFF;
  border-bottom: 1px solid #E6DFD3;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 14px;
  flex-wrap: wrap;

  @media (max-width: 680px) {
    padding: 10px 12px;
    gap: 8px;

    .device-segmented {
      display: none;
    }
  }
}

.demo-popup-left {
  display: flex;
  align-items: center;
  gap: 16px;
  flex-wrap: wrap;

  strong {
    font-size: 1.25rem;
    font-weight: 500;
  }
}

.demo-theme-pills {
  display: flex;
  gap: 6px;
  flex-wrap: wrap;
}

.demo-theme-pill {
  padding: 5px 12px;
  border-radius: 999px;
  border: 1px solid #DDD5C7;
  background-color: #FAF8F4;
  color: #4F4A43;
  font-size: 0.78rem;
  font-weight: 500;
  cursor: pointer;

  &.active {
    background-color: #B82948;
    border-color: #B82948;
    color: #FFFFFF;
  }
}

.demo-popup-right {
  display: flex;
  align-items: center;
  gap: 10px;
}

.popup-close-circle {
  width: 34px;
  height: 34px;
  border-radius: 50%;
  border: 1px solid #DDD5C7;
  background-color: #FFFFFF;
  color: #4F4A43;
  cursor: pointer;
  display: inline-flex;
  align-items: center;
  justify-content: center;

  &:hover {
    border-color: #B82948;
    color: #B82948;
  }
}

.demo-popup-stage {
  flex: 1;
  overflow-y: auto;
  display: flex;
  justify-content: center;
  padding: 20px;

  .demo-popup-frame {
    width: 100%;
    height: fit-content;
    border-radius: 8px;
    overflow: hidden;
    box-shadow: 0 20px 56px rgba(27, 25, 23, 0.18);
  }

  &.device-mobile .demo-popup-frame {
    width: min(390px, 100%);
    border: 10px solid #1C1B18;
    border-radius: 36px;
  }

  &.device-tablet .demo-popup-frame {
    width: min(768px, 100%);
    border: 8px solid #1C1B18;
    border-radius: 20px;
  }

  @media (max-width: 680px) {
    padding: 10px;

    .demo-popup-frame,
    &.device-mobile .demo-popup-frame,
    &.device-tablet .demo-popup-frame {
      width: 100%;
      border: none;
      border-radius: 12px;
    }
  }
}

/* ==================== POPUP 2: SHARE & QR MODAL ==================== */
.share-popup-card {
  width: min(460px, 94vw);
  background-color: #FFFFFF;
  border-radius: 12px;
  overflow: hidden;
  border: 1px solid #E6DFD3;
}

.share-popup-head {
  padding: 16px 20px;
  border-bottom: 1px solid #EFEAE1;
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 12px;

  h3 {
    margin: 0 0 3px;
    font-size: 1.4rem;
    font-weight: 500;
  }

  p {
    margin: 0;
    font-size: 0.82rem;
    color: #686259;
  }
}

.share-popup-body {
  padding: 20px;
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.share-warning-note {
  padding: 10px 12px;
  background-color: #FEF3C7;
  color: #92400E;
  border-radius: 6px;
  font-size: 0.82rem;
}

.share-qr-box {
  padding: 18px;
  background-color: #FAF8F4;
  border: 1px solid #E6DFD3;
  border-radius: 8px;
  text-align: center;

  img {
    display: block;
    width: 196px;
    height: 196px;
    margin: 0 auto 10px;
    background: #FFFFFF;
    padding: 8px;
    border-radius: 6px;
  }

  span {
    font-size: 0.78rem;
    color: #686259;
  }
}

.share-url-row {
  display: flex;
  gap: 8px;

  input {
    flex: 1;
    min-width: 0;
    font-size: 0.81rem;
  }

  @media (max-width: 480px) {
    flex-direction: column;
  }
}

.share-popup-actions {
  display: flex;
}

/* ==================== POPUP 3: STUDIO PHOTO PICKER ==================== */
.picker-modal {
  width: min(860px, 94vw);
  max-height: 84vh;
  display: flex;
  flex-direction: column;
  background-color: #FFFFFF;
  border-radius: 12px;
  overflow: hidden;
  border: 1px solid #E6DFD3;
}

.picker-grid {
  padding: 16px 20px;
  overflow-y: auto;
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(160px, 1fr));
  gap: 12px;
}

.picker-tile {
  border: 1px solid #E6DFD3;
  border-radius: 6px;
  overflow: hidden;

  img {
    width: 100%;
    aspect-ratio: 4 / 3;
    object-fit: cover;
    display: block;
  }
}

.picker-tile-bar {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 5px;
  padding: 6px;
  background-color: #FAF8F4;
}
</style>
