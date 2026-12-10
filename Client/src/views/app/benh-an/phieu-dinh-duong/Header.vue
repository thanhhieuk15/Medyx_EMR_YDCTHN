<template>
  <v-row>
    <v-col cols="12">
      <div class="d-flex mr-auto">
        <div class="mr-1 align-center">
          <v-avatar color="primary" size="30" tile>
            <v-icon small dark>mdi-table</v-icon>
          </v-avatar>
        </div>
        <div class="mt-1 ml-2" style="font-size: 19px; font-weight: bold">
          {{ title }}
        </div>
        <v-spacer></v-spacer>
        <v-btn small @click="addFile" class="ml-2" color="primary">
          <v-icon>mdi-plus</v-icon>
          Thêm mới
        </v-btn>
        <v-btn small @click="$emit('update:isSearching', !isSearching)" class="ml-2" color="primary"><v-icon>mdi-{{
          isSearching ? "filter-remove" : "filter" }}</v-icon>
          Filter</v-btn>
      </div>
    </v-col>
    <phieuDinhDuongDialog ref="phieuDinhDuong" :id="idba" :isEdit="isEdit" @reset="handleReset" />

  </v-row>
</template>
<script>
import headerMixin from "@/mixins/crud/header";
import phieuDinhDuongDialog from "./phieuDinhDuongDialog.vue";
import {
  chiTietToBenhAn,
} from "@/api/benh-an.js";
export default {
  components: { phieuDinhDuongDialog },
  mixins: [headerMixin],
  data() {
    return {
      khoaDieuTri: null,
      idba: null,
      isEdit: false,
      loaiBA: null
    }
  },
  methods: {
    async addFile() {
      const id = window.location.href.split("/").at(-1); // Lấy id từ URL
      this.idba = id;
      this.isEdit = false;
      this.$nextTick(() => {
        this.$refs.phieuDinhDuong.open(); // Mở dialog sau khi DOM được cập nhật
      });
      let data = await chiTietToBenhAn(this.idba);
      this.loaiBA = data.data.loaiBa
      this.$refs.phieuDinhDuong.$emit('set-id', this.idba);
      this.$refs.phieuDinhDuong.$emit('set-loaiBA', this.loaiBA);

    },
    async handleReset() {
      this.$emit("reload");
    },
  },
  mounted() {

  }
};
</script>
