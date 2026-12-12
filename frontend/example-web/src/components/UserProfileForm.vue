<script setup lang="ts">
import { computed, reactive, ref, watch } from "vue";
import { MOCK_OCCUPATIONS } from "../data/occupations";
import { createUserProfile } from "../services/userProfileService";
import "../styles/userProfileForm.css";
import type { CreateUserProfileRequest } from "../types/userProfile";

const form = reactive<CreateUserProfileRequest>({
  firstName: "",
  lastName: "",
  birthDay: "",
  email: "",
  phone: "",
  occupation: "",
  profileImg: "",
  sex: "",
});

const selectedOccupation = ref("");
const selectedFileName = ref("");
const fileInputRef = ref<HTMLInputElement | null>(null);

const submitted = ref(false);
const isSubmitting = ref(false);
const errorMessage = ref("");
const successMessage = ref("");

watch(selectedOccupation, (val) => {
  form.occupation = val;
});

const fieldErrors = computed(() => {
  if (!submitted.value) {
    return {
      firstName: "",
      lastName: "",
      birthDay: "",
      email: "",
      phone: "",
      occupation: "",
      profileImg: "",
      sex: "",
    };
  }

  const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  const phonePattern = /^[0-9+\-\s()]{8,20}$/;

  return {
    firstName: !form.firstName.trim()
      ? "Please provide a valid First Name"
      : "",
    lastName: !form.lastName.trim() ? "Please provide a valid Last Name" : "",
    birthDay: !form.birthDay.trim() ? "Please provide a valid Birth Day" : "",
    email: !emailPattern.test(form.email.trim())
      ? "Please provide a valid Email"
      : "",
    phone: !phonePattern.test(form.phone.trim())
      ? "Please provide a valid Phone"
      : "",
    occupation: !form.occupation.trim() ? "Please selected any Occupation" : "",
    profileImg: !form.profileImg.trim() ? "Please selected any profile" : "",
    sex: !form.sex.trim() ? "Please select Sex" : "",
  };
});

const hasValidationError = computed(() =>
  Object.values(fieldErrors.value).some((msg) => msg !== ""),
);

function triggerFileBrowse() {
  fileInputRef.value?.click();
}

function handleFileChange(event: Event) {
  const input = event.target as HTMLInputElement;
  const file = input.files?.[0];
  errorMessage.value = "";

  if (!file) {
    form.profileImg = "";
    selectedFileName.value = "";
    return;
  }

  selectedFileName.value = file.name;

  const reader = new FileReader();
  reader.onload = () => {
    form.profileImg = typeof reader.result === "string" ? reader.result : "";
  };
  reader.onerror = () => {
    errorMessage.value = "ไม่สามารถอ่านไฟล์รูปภาพได้";
  };
  reader.readAsDataURL(file);
}

function clearForm() {
  form.firstName = "";
  form.lastName = "";
  form.sex = "";
  form.email = "";
  form.phone = "";
  form.birthDay = "";
  form.occupation = "";
  form.profileImg = "";

  selectedOccupation.value = "";
  selectedFileName.value = "";
  submitted.value = false;
  errorMessage.value = "";
  successMessage.value = "";

  if (fileInputRef.value) {
    fileInputRef.value.value = "";
  }
}

function handleClear() {
  clearForm();
}

async function handleSubmit() {
  submitted.value = true;
  errorMessage.value = "";
  successMessage.value = "";

  const payload: CreateUserProfileRequest = {
    firstName: form.firstName.trim(),
    lastName: form.lastName.trim(),
    birthDay: form.birthDay.trim(),
    sex: form.sex.trim(),
    email: form.email.trim(),
    phone: form.phone.trim(),
    occupation: form.occupation.trim(),
    profileImg: form.profileImg.trim(),
  };

  if (
    hasValidationError.value ||
    !payload.firstName ||
    !payload.lastName ||
    !payload.birthDay ||
    !payload.sex ||
    !payload.email ||
    !payload.phone ||
    !payload.occupation ||
    !payload.profileImg
  ) {
    errorMessage.value = "กรุณากรอกข้อมูลและแนบรูปภาพให้ครบทุกช่อง";
    return;
  }

  isSubmitting.value = true;

  try {
    const result = await createUserProfile(payload);
    if (result.id) {
      clearForm();
      successMessage.value = `save data success id: ${result.id}`;
    } else {
      successMessage.value = "save error";
    }
  } catch (err) {
    errorMessage.value =
      err instanceof Error ? err.message : "เกิดข้อผิดพลาดที่ไม่คาดคิด";
  } finally {
    isSubmitting.value = false;
  }
}
</script>

<template>
  <section class="user-profile-form-card">
    <header class="form-header">
      <span>IT 04-1</span>
    </header>

    <form class="form-body" @submit.prevent="handleSubmit" novalidate>
      <div v-if="errorMessage" class="banner banner-error">
        {{ errorMessage }}
      </div>
      <div v-if="successMessage" class="banner banner-success">
        {{ successMessage }}
      </div>

      <div class="grid-2">
        <div class="field">
          <label for="firstName" class="field-label">First Name</label>
          <input
            id="firstName"
            v-model="form.firstName"
            type="text"
            class="control"
            :class="{ 'is-invalid': !!fieldErrors.firstName }"
            placeholder="Enter first name"
          />
          <small v-if="fieldErrors.firstName" class="error-text">
            {{ fieldErrors.firstName }}
          </small>
        </div>

        <div class="field">
          <label for="lastName" class="field-label">Last Name</label>
          <input
            id="lastName"
            v-model="form.lastName"
            type="text"
            class="control"
            :class="{ 'is-invalid': !!fieldErrors.lastName }"
            placeholder="Enter last name"
          />
          <small v-if="fieldErrors.lastName" class="error-text">
            {{ fieldErrors.lastName }}
          </small>
        </div>

        <div class="field">
          <label for="email" class="field-label">Email</label>
          <input
            id="email"
            v-model="form.email"
            type="email"
            class="control"
            :class="{ 'is-invalid': !!fieldErrors.email }"
            placeholder="name@example.com"
          />
          <small v-if="fieldErrors.email" class="error-text">
            {{ fieldErrors.email }}
          </small>
        </div>

        <div class="field">
          <label for="phone" class="field-label">Phone</label>
          <input
            id="phone"
            v-model="form.phone"
            type="text"
            class="control"
            :class="{ 'is-invalid': !!fieldErrors.phone }"
            placeholder="08X-XXX-XXXX"
          />
          <small v-if="fieldErrors.phone" class="error-text">
            {{ fieldErrors.phone }}
          </small>
        </div>

        <div class="field">
          <label for="profileDisplay" class="field-label">Profile</label>
          <input
            ref="fileInputRef"
            type="file"
            accept="image/*"
            class="hidden-file"
            @change="handleFileChange"
          />
          <div
            class="file-group"
            :class="{ 'is-invalid': !!fieldErrors.profileImg }"
          >
            <input
              id="profileDisplay"
              :value="selectedFileName"
              type="text"
              readonly
              class="file-text"
              placeholder="Choose image file..."
              @click="triggerFileBrowse"
            />
            <button type="button" class="btn-browse" @click="triggerFileBrowse">
              Browse
            </button>
          </div>
          <small v-if="fieldErrors.profileImg" class="error-text">
            {{ fieldErrors.profileImg }}
          </small>
        </div>

        <div class="field">
          <label for="birthDay" class="field-label">Birth Day</label>
          <input
            id="birthDay"
            v-model="form.birthDay"
            type="date"
            class="control"
            :class="{ 'is-invalid': !!fieldErrors.birthDay }"
          />
          <small v-if="fieldErrors.birthDay" class="error-text">
            {{ fieldErrors.birthDay }}
          </small>
        </div>

        <div class="field">
          <label for="occupation" class="field-label">Occupation</label>
          <select
            id="occupation"
            v-model="selectedOccupation"
            class="control select-control"
            :class="{ 'is-invalid': !!fieldErrors.occupation }"
          >
            <option value="" disabled>-- Select Occupation --</option>
            <option v-for="item in MOCK_OCCUPATIONS" :key="item" :value="item">
              {{ item }}
            </option>
          </select>
          <small v-if="fieldErrors.occupation" class="error-text">
            {{ fieldErrors.occupation }}
          </small>
        </div>

        <div class="field">
          <span class="field-label">Sex</span>
          <div class="radio-group">
            <label class="radio-item">
              <input v-model="form.sex" type="radio" name="sex" value="m" />
              <span>Male</span>
            </label>
            <label class="radio-item">
              <input v-model="form.sex" type="radio" name="sex" value="f" />
              <span>Female</span>
            </label>
          </div>
          <small v-if="fieldErrors.sex" class="error-text">
            {{ fieldErrors.sex }}
          </small>
        </div>
      </div>

      <div class="actions">
        <button type="submit" class="btn btn-save" :disabled="isSubmitting">
          {{ isSubmitting ? "Saving..." : "Save" }}
        </button>
        <button
          type="button"
          class="btn btn-clear"
          :disabled="isSubmitting"
          @click="handleClear"
        >
          Clear
        </button>
      </div>
    </form>
  </section>
</template>
