<template>
  <Fragment>
    <el-form-item prop="tuNgay" :style="{ 'margin-bottom': 0 }">
      <portal
        :to="
          isEditForm
            ? `${crudId}-editing-${this.currentEditingRowId}-tuNgay`
            : `${crudId}-creating-tuNgay`
        "
      >
        <el-date-picker
          v-model="form.tuNgay"
          type="datetime"
          size="small"
          placeholder="dd/mm/yyyy hh:mm"
          style="width: 100%"
          format="dd/MM/yyyy HH:mm"
          value-format="yyyy-MM-ddTHH:mm:ss"
        ></el-date-picker>
      </portal>
    </el-form-item>
<el-form-item prop="denNgay" :style="{ 'margin-bottom': 0 }">
      <portal
        :to="
          isEditForm
            ? `${crudId}-editing-${this.currentEditingRowId}-denNgay`
            : `${crudId}-creating-denNgay`
        "
      >
        <el-date-picker
          v-model="form.denNgay"
          type="datetime"
          size="small"
          placeholder="dd/mm/yyyy hh:mm"
          style="width: 100%"
          format="dd/MM/yyyy HH:mm"
          value-format="yyyy-MM-ddTHH:mm:ss"
        ></el-date-picker>
      </portal>
    </el-form-item>
    <el-form-item prop="tenCQ" :style="{ 'margin-bottom': 0 }">
      <portal
        :to="
          isEditForm
            ? `${crudId}-editing-${this.currentEditingRowId}-tenCQ`
            : `${crudId}-creating-tenCQ`
        "
      >
        <el-input v-model="form.tenCQ" size="small"></el-input>
      </portal>
    </el-form-item>
    <el-form-item prop="giaTri" :style="{ 'margin-bottom': 0 }">
      <portal
        :to="
          isEditForm
            ? `${crudId}-editing-${this.currentEditingRowId}-giaTri`
            : `${crudId}-creating-giaTri`
        "
      >
        <el-input v-model="form.giaTri" size="small"></el-input>
      </portal>
    </el-form-item>
  </Fragment>
</template>

<script>
import { getNhanVien } from "@/api/phieu-kham-benh-vao-vien.js";
export default {
  props: {
    form: Object,
    crudId: String,
    currentEditingRowId: String,
    isEditForm: {
      type: Boolean,
      default: false,
    },
  },
  data() {
    return {};
  },
  watch: {
    currentEditingRowId() {},
  },
  created() {},
  methods: {
    async getDsPhuaThuatVien(params) {
      return await getNhanVien(params);
    },
    async getDsBSGayMe(params) {
      return await getNhanVien(params);
    },
  },
};
</script>
