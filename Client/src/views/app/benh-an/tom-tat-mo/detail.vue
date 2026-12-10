<template>
  <app-wrapper :idba="id">
    <div class="ma-5">
      <div class="d-flex justify-space-between align-flex-end mb-3">
        <div class="d-flex">
          <v-btn fab small color="primary" depressed outlined @click="goBack()">
            <v-icon dark> mdi-arrow-left </v-icon>
          </v-btn>
          <div class="ml-3">
            <div style="font-size: 20px; font-weight: bold">
              {{
                edit
                  ? "Chi tiết phiếu đánh giá và can thiệp té ngã"
                  : "Thêm mới phiếu đánh giá và can thiệp té ngã"

              }}
            </div>
            <i>(<span style="color: red; font-weight: bold">*</span>) : Mục bắt
              buộc</i>
          </div>
        </div>
        <div>
          <div class="d-flex">
            <v-btn color="primary" @click="submit('form')" small class="mr-4">
              <v-icon small left> mdi-pencil </v-icon>{{ edit ? 'Cập nhật' : 'Thêm mới' }}
            </v-btn>
            <!-- <v-btn color="primary" @click="handleSign" small>
                            <v-icon small left> mdi-printer </v-icon>In Phiếu
                        </v-btn> -->
          </div>
        </div>
      </div>
      <v-progress-linear color="primary" rounded value="100" height="2"></v-progress-linear>
      <br />
      <el-form :model="form" :rules="rules" ref="form" class="px-2">
        <v-row class="mt-0">
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Khoa">
              <base-select-async v-model="form.sttKhoa" placeholder="Tìm kiếm theo stt khoa điều trị"
                @get-item="getItemKhoaChamSoc" :label="(item) => `${item.maKhoa} - ${item.khoa.tenKhoa}`" keyValue="stt"
                :apiFunc="getKhoaDieuTri" style="width: 100%" size="small">
              </base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Chẩn đoán trước mổ">
              <el-input v-model="form.chanDoanTruocMo" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="12" sm="12" class="padding-cols">
            <el-form-item label="Tóm tắt bệnh án mổ">
              <el-input v-model="form.tomTatBA" type="textarea" rows="4"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="12" sm="12" class="padding-cols">
            <el-form-item label="Các xét nghiệm cơ bản (Ô trống ghi các xet nghiệm)">
            </el-form-item>
          </v-col>
          <v-col cols="12" sm="12" class="padding-cols">
            <el-form-item label="Máu cơ bản">
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Thời gian Quick:">
              <el-input v-model="form.quick" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>

          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="TCA">
              <el-input v-model="form.tca" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Prothrombine">
              <el-input v-model="form.prothrombine" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="HC">
              <el-input v-model="form.hc" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Htc">
              <el-input v-model="form.htc" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Hgb">
              <el-input v-model="form.hgb" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="BC">
              <el-input v-model="form.bc" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Trung tính">
              <el-input v-model="form.trungTinh" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Nhóm máu">
              <el-input v-model="form.nhomMau" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="MC">
              <el-input v-model="form.mc" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="MĐ">
              <el-input v-model="form.md" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="X-quang tim phổi">
              <el-input v-model="form.xQuang" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Điện tâm đồ">
              <el-input v-model="form.dienTamDo" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="12" sm="12" class="padding-cols">
            <el-form-item label="Sinh hóa">
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Ion đồ:">
              <el-input v-model="form.ionDo" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Na+:">
              <el-input v-model="form.nA_Plus" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Ca+:">
              <el-input v-model="form.ca_Plus" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>

          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Cl:">
              <el-input v-model="form.cl" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="K+:">
              <el-input v-model="form.k_Plus" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Đạm:">
              <el-input v-model="form.dam" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Đường:">
              <el-input v-model="form.duong" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Urê:">
              <el-input v-model="form.ure" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Bilirubine:">
              <el-input v-model="form.bilirubine" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Toàn phần:">
              <el-input v-model="form.toanPhan" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Trực tiếp:">
              <el-input v-model="form.trucTiep" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Gián tiếp:">
              <el-input v-model="form.gianTiep" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="12" sm="12" class="padding-cols">
            <el-form-item label="Các xét nghiệm khác:">
              <el-input v-model="form.xnKhac" type="textarea" rows="2"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="12" sm="12" class="padding-cols">
            <el-form-item label="Nước tiểu">
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Albumine:">
              <el-input v-model="form.albumine" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Đường:">
              <el-input v-model="form.duong_NT" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="HC:">
              <el-input v-model="form.hC_NT" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="BC:">
              <el-input v-model="form.bC_NT" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Trụ niệu:">
              <el-input v-model="form.truNieu" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="12" sm="12" class="padding-cols">
            <el-form-item label="Phòng mổ đã kiểm tra">
              <el-input v-model="form.pmDaKT" type="textarea" rows="2"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="12" sm="12" class="padding-cols">
            <el-form-item label="Phương pháp phẫu thuật">
              <el-input v-model="form.ppPhauThuat" type="textarea" rows="2"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="12" sm="12" class="padding-cols">
            <el-form-item label="Dự kiến phương pháp vô cảm">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.duKienPPVoCam" :label="(item) =>
                `${item.maCGM} - ${item.tenCGM}`
                " keyValue="maCGM" :apiFunc="GetMaGayMe" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Phẫu thuật viên">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.phauThuatVien" :label="(item) =>
                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Dự kiến ngày mổ">
              <el-date-picker v-model="form.duKienNgayMo" type="datetime" size="small" placeholder="dd/mm/yyyy hh:mm"
                style="width: 100%" format="dd/MM/yyyy HH:mm" value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Giám đốc duyệt">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.giamDoc" :label="(item) =>
                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Trưởng khoa">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.truongKhoa" :label="(item) =>
                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Bác sĩ gây mê">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.bsGayMe" :label="(item) =>
                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
        </v-row>

      </el-form>
    </div>
  </app-wrapper>
</template>
<script>
import * as apiNhanVien from "@/api/nhan-vien.js";
import * as apiKhoa from "@/api/khoa.js";
import * as apiKhoaDT from "@/api/khoa-dieu-tri.js";
import { detail, update } from "@/api/benh-an-tom-tat-mo";
import { saveAs } from "file-saver";
import { getDichVu, GetMaGayMe } from "@/api/danh-muc";
export default {
  props: ["id", "stt"],
  data() {
    return {
      visible: false,
      tienTrinhUpload: 0,
      loading: false,
      files: null,
      edit: true,
      form: {
        idba: null,
        sttKhoa: null,
        stt: null,
        chanDoanTruocMo: null,
        tomTatBA: null,
        quick: null,
        tca: null,
        prothrombine: null,
        hc: null,
        htc: null,
        hgb: null,
        bc: null,
        trungTinh: null,
        nhomMau: null,
        mc: null,
        md: null,
        ionDo: null,
        nA_Plus: null,
        ca_Plus: null,
        cl: null,
        k_Plus: null,
        dam: null,
        duong: null,
        ure: null,
        bilirubine: null,
        toanPhan: null,
        trucTiep: null,
        gianTiep: null,
        albumine: null,
        duong_NT: null,
        hC_NT: null,
        bC_NT: null,
        truNieu: null,
        xQuang: null,
        dienTamDo: null,
        xnKhac: null,
        pmDaKT: null,
        ppPhauThuat: null,
        duKienPPVoCam: null,
        phauThuatVien: null,
        duKienNgayMo: null,
        giamDoc: null,
        truongKhoa: null,
        bsGayMe: null,
      },
      dialogVisible: false,
      formDataBa: null,
      rules: {
        sttKhoa: [
          { required: true, message: "Phải chọn khoa", trigger: "change" },
        ],

      },
    };
  },
  created() {
    this.edit = this.stt ? true : false;
  },
  mounted() {
    this.getData();
  },
  methods: {
    goBack() {
      window.location = "/HSBADS/PhieuKhamBenhVaoVien/" + this.id;
    },
    resetForm() {
      this.form = {
        idba: this.id,
        sttKhoa: null,
        stt: null,
        chanDoanTruocMo: null,
        tomTatBA: null,
        quick: null,
        tCA: null,
        prothrombine: null,
        hC: null,
        hTC: null,
        hGB: null,
        bC: null,
        trungTinh: null,
        nhomMau: null,
        mC: null,
        mD: null,
        ionDo: null,
        nA_Plus: null,
        ca_Plus: null,
        cL: null,
        k_Plus: null,
        dam: null,
        duong: null,
        uRE: null,
        bilirubine: null,
        toanPhan: null,
        trucTiep: null,
        gianTiep: null,
        albumine: null,
        duong_NT: null,
        hC_NT: null,
        bC_NT: null,
        truNieu: null,
        xQuang: null,
        dienTamDo: null,
        xNKhac: null,
        pMDaKT: null,
        pPPhauThuat: null,
        duKienPPVoCam: null,
        phauThuatVien: null,
        duKienNgayMo: null,
        giamDoc: null,
        truongKhoa: null,
        bSGayMe: null,
      };
    },
    async getNhanVien(params) {
      return await apiNhanVien.index(params);
    },
    async getKhoa(params) {
      return await apiKhoa.index(params);
    },
    async getKhoaDieuTri(params) {
      return await apiKhoaDT.index(this.id, params);
    },
    async getDSDichVu(params) {
      return await getDichVu({ ...params, MaChungLoai: 1 });
    },
    async GetMaGayMe(params) {
      return await GetMaGayMe({ ...params });
    },
    submit(formName) {
      this.$refs[formName].validate((valid) => {
        if (valid) {
          if (this.edit) {
            this.updateData();
          } else this.addData();
        } else {
          console.log("error submit!!");
          return false;
        }
      });
    },
    async updateData() {
      try {
        await update(this.id, this.stt, this.form)
        this.$message({
          message: "Cập nhật thành công.",
          type: "success",
        });
        this.getData();
      } catch {
        this.$message({
          message: "Cập nhật không thành công",
          type: "error",
        });
      }
    },
    async addData() {
      try {
        this.addToFormData();
        await add(this.formDataBa)
        this.resetForm();
        this.$message({
          message: "Thêm mới thành công.",
          type: "success",
        });
      } catch (error) { }
    },

    async getData() {
      if (this.stt) {
        let data = await detail(this.id, this.stt);
        for (let key in this.form) {
          if (data && data.data && data.data.hasOwnProperty(key)) {
            this.form[key] = data.data[key];
          }
        }
      }
    },
    async handleSign() {
      const host = `${window.location.protocol}//${window.location.hostname}${window.location.port ? ":" + window.location.port : ""
        }`;

      try {
        this.isLoading2 = true
        const fileSignUrl = `${host}/api/benh-an-ndbdvv/${this.id}/print-ba-file/${this.stt}_${this.form.sttKhoa}.pdf`;
        window.open(fileSignUrl);
        this.isLoading2 = false
      } catch (error) {
        console.log(error);
        this.isLoading2 = false
      }
    },
  },
};
</script>
<style>
.files {
  padding: 10px;
  width: 100%;
  color: rgb(88, 88, 88);
  display: flex;
  align-items: center;
  justify-content: space-between;
  cursor: pointer;
}

.files:hover {
  background: rgba(231, 231, 231, 0.616);
  font-weight: 500;
}

.box-file {
  cursor: pointer;
  border: 2px dashed #d9d9d9;
  width: 100%;
  height: 90px;
}

.box-file:hover {
  border: 2px dashed #2874a6;
}

.padding-cols {
  padding-bottom: 0px !important;
  padding-top: 0px !important;
}

label {
  margin-bottom: -8px !important;
}

.el-form-item {
  margin-bottom: 0px !important;
}

.el-form-item__label {
  font-size: 13px;
}

.el-form-item__content {
  line-height: 35px;
}

.el-dialog__body {
  padding-top: 0px;
}

.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}

.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}

.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 178px;
  height: 178px;
  line-height: 178px;
  text-align: center;
}

.image-ba {
  width: 178px;
  height: 178px;
  display: block;
}

.el-upload__input {
  display: none !important;
}
</style>