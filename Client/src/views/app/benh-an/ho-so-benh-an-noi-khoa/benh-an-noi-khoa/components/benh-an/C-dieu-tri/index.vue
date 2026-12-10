<template>
  <div class="pt-4">
   
    <el-form>
      <v-row>
        <v-col cols="12" class="padding-cols mt-4 pt-2 mb-1">
          <label>V. Tiên lượng</label>
        </v-col> 

        <v-col cols="12" class="padding-cols">
          <el-form-item>
            <el-input v-model="form.tienLuong" type="textarea" rows="4"></el-input>
          </el-form-item>
        </v-col>
           <v-col cols="12" class="padding-cols mt-4 pt-2 mb-1">
          <label>VI. Hướng điều trị</label>
        </v-col> 

        <v-col cols="12" class="padding-cols">
          <el-form-item>
            <el-input v-model="form.huongDtyhhd" type="textarea" rows="4"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Ngày giờ khám bệnh">
            <el-date-picker
              v-model="form.ngayKham"
              style="width: 100%"
              type="datetime"
              size="small"
              format="dd/mm/yyyy HH:mm"
              value-format="yyyy-MM-ddTHH:mm:ss"
              placeholder="dd/mm/yyyy HH:mm"
            ></el-date-picker>
          </el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Thầy thuốc khám bệnh chữa bệnh">
            <base-select-async v-model="form.bskham" placeholder="Tìm kiếm theo tên"
              :label="(item) => `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`" keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%"
              size="small"></base-select-async>
          </el-form-item>
        </v-col>
       
      </v-row>
    </el-form>
  </div>
</template>

<script>
import * as apiNhanVien from "@/api/nhan-vien.js";
import { getKhamYhct, getKhamYhhd } from "@/api/benh-an.js";
export default {
  data: () => ({
    trangThai: ["Đã kí", "Chưa kí"],
    form:{
      phuongDuoc:null,
      ppdtkhongDungThuoc:null,
      ppdtyhct:null,
      ppkhac:null,
      bskham:null,
      trangThai:null,
      huongDtyhhd:null,
      tienLuong:null,
      ngayKham:null,
    }
  }),
  mounted() {
    this.getData();
  },
  watch: {
    form: {
      handler(val) {
        this.$emit('get-phanC', val)
      },
      deep: true
    },
  },
  methods:{
    async getNhanVien(params) {
      return await apiNhanVien.index(params);
    },
    async getData() {
      const id = window.location.href.split("/").at(-1);
      let data = await getKhamYhct(id)
      for (let key in this.form) {
        if (data && data.data && data.data.hasOwnProperty(key)) {
          this.form[key] = data.data[key]
        }
      }
      data = await getKhamYhhd(id);
      console.log(data.data);
      
      for (let key in this.form) {
        if (data && data.data && data.data.hasOwnProperty(key)) {
          this.form[key] = data.data[key]
        }
      }
    }
  }
};
</script>

<style>
.padding-cols {
  padding-bottom: 0px !important;
  padding-top: 0px !important;
}
</style>
