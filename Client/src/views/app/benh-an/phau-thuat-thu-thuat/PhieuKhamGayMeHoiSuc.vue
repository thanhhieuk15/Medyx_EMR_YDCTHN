<template>
  <app-wrapper :idba="id">
    <div class="ma-5">
      <div>
        <div class="d-flex justify-space-between align-flex-end mb-3">
          <div class="d-flex align-center mb-3">
            <v-btn class="mr-5" fab small color="primary" depressed outlined @click="goback()">
              <v-icon dark> mdi-arrow-left </v-icon>
            </v-btn>
            <div style="font-size: 20px; font-weight: bold">
              Phiếu khám gây mê hồi sức
            </div>
          </div>
          <div>
            <div class="d-flex mb-3">
              <v-btn class="mr-5" color="primary" @click="print" small :disabled="!disableActions.export">
                <i class="el-icon-printer mr-2"></i>In phiếu khám gây mê hồi sức
              </v-btn>
              <v-btn class="mr-5" color="primary" @click="submit('form')" small :disabled="form.idba ? !disableActions.modify : !disableActions.create
                ">
                <i class="el-icon-edit mr-2"></i>{{ form.idba ? "Cập nhật" : "Thêm mới" }}
              </v-btn>
            </div>
          </div>
        </div>
        <v-progress-linear color="primary" rounded value="100" height="2"></v-progress-linear>
        <br />
      </div>
      <el-form :model="form" ref="form" :rules="rules">
        <v-row>
          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Mã phiếu">
              <el-input v-model="form.maPhieu" :disabled="true" size="small"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Nhóm máu">
              <el-input v-model="form.nhomMau" size="small"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Cân nặng (Kg)" prop="canNang">
              <el-input v-model="form.canNang" type="number" :min="0" :max="300" size="small"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Chiều cao (cm)" prop="chieuCao">
              <el-input v-model="form.chieuCao" size="small" type="number" :min="0" :max="300"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Chẩn đoán">
              <base-select-async v-model="form.chanDoan" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable size="small">
              </base-select-async>
            </el-form-item>
          </v-col>
          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Ngày PT">
              <el-date-picker
                v-model="form.ngay_GayMe"
                placeholder="VD:07/09/2022"
                style="width: 100%"
                size="small"
                type="datetime"
                value-format="yyyy-MM-ddTHH:mm:ss"
                format="dd/MM/yyyy HH:mm"
              >
              </el-date-picker>
            
            </el-form-item>
          </v-col>

          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Bắt đầu PT">
                <el-date-picker
                v-model="form.gioBatDau"
                placeholder="VD:07/09/2022"
                style="width: 100%"
                size="small"
                type="datetime"
                value-format="yyyy-MM-ddTHH:mm:ss"
                format="dd/MM/yyyy HH:mm"
              >
              </el-date-picker>
             
            </el-form-item>
          </v-col>
          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Kết thúc PT">
                 <el-date-picker
                v-model="form.gioKetThuc"
                placeholder="VD:07/09/2022"
                style="width: 100%"
                size="small"
                type="datetime"
                value-format="yyyy-MM-ddTHH:mm:ss"
                format="dd/MM/yyyy HH:mm"
              >
              </el-date-picker>
             
            </el-form-item>
          </v-col>
          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Giờ gây mê">
                 <el-date-picker
                v-model="form.gioGayMe"
                placeholder="VD:07/09/2022"
                style="width: 100%"
                size="small"
                type="datetime"
                value-format="yyyy-MM-ddTHH:mm:ss"
                format="dd/MM/yyyy HH:mm"
              >
              </el-date-picker>
            </el-form-item>
          </v-col>
          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Phương pháp PT">
              <el-input v-model="form.pP_PhauThuat" size="small"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Phương pháp vô cảm">
              <el-input v-model="form.pP_VoCam" size="small"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Tư thế">
              <el-input v-model="form.tuThe" size="small"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Loại phẫu thuật">
              <base-select-async v-model="form.loai_PhauThuat" placeholder="Tìm kiếm theo tên"
                :label="(item) => `${item.maPt} - ${item.tenPt}`" keyValue="maPt" :apiFunc="getLoaiPhauThuat"
                style="width: 100%" size="small">
              </base-select-async>
            </el-form-item>
          </v-col>
          <v-col xl="3" lg="4" md="4" class="Tiền mê">
            <el-form-item label="tác dụng">
              <el-input v-model="form.tacDung" size="small"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="12" lg="12" md="12" class="padding-cols">
            <el-form-item label="Bất thường LS/CLS">
              <el-input v-model="form.batThuong_LamSang" size="small"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="12" lg="12" md="12" class="padding-cols">
            <el-form-item label="Tiền sử/Thuốc">
              <el-input v-model="form.tienSuThuoc" size="small"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="12" lg="12" md="12" class="padding-cols">
            <el-form-item label="Dị ứng">
              <el-input v-model="form.di_Ung" size="small"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="12" lg="12" md="12" class="padding-cols">
            <el-form-item label="Quan sát">
              <el-input v-model="form.quanSat" size="small"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="12" lg="12" md="12" class="padding-cols">
            <el-form-item label="Nhận xét và kết luận">
              <el-input v-model="form.nhanXet_KetLuan" size="small"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-col xl="6" lg="6" md="6" class="padding-cols">
              <el-form-item label="ASA">
                <el-select v-model="form.asa" style="width: 100%" size="small">
                  <el-option :value="1"></el-option>
                  <el-option :value="2"></el-option>
                  <el-option :value="3"></el-option>
                  <el-option :value="4"></el-option>
                  <el-option :value="5"></el-option>
                </el-select>
              </el-form-item>
            </v-col>
            <v-col xl="6" lg="6" md="6" class="padding-cols">
              <el-form-item label="Mallampati">
                <el-select v-model="form.mallampati" style="width: 100%" size="small">
                  <el-option value="I"></el-option>
                  <el-option value="II"></el-option>
                  <el-option value="III"></el-option>
                  <el-option value="IV"></el-option>
                </el-select>
              </el-form-item>
            </v-col>
            <v-col xl="6" lg="6" md="6" class="padding-cols">
              <el-form-item label="Tên máy hô hấp">
                <el-input v-model="form.tenMay" size="small"></el-input>
              </el-form-item>
            </v-col>
            <v-col xl="6" lg="6" md="6" class="padding-cols">
              <el-form-item label="Tên máy gây mê">
                <el-input v-model="form.tenMe" size="small"></el-input>
              </el-form-item>
            </v-col>
            <v-col xl="6" lg="6" md="6" class="padding-cols">
              <el-form-item label="Tổng thời gian gây mê">
                <el-input v-model="form.tongThoiGian_MeTe" size="small"></el-input>
              </el-form-item>
            </v-col>
            <v-col xl="6" lg="6" md="6" class="padding-cols" style="margin-top:33px">
              <el-form-item label=" ">
                <el-select v-model="form.capCuu" style="width: 100%" size="small">
                  <el-option label="Dạ dày đầy" value="1"></el-option>
                  <el-option label="Cấp cứu" value="2"></el-option>
                </el-select>
              </el-form-item>
            </v-col>
            <v-col xl="12" lg="12" md="12" class="padding-cols">
              <el-form-item label="Bác sĩ gây mê">
                <base-select-async v-model="form.bS_GayMe" placeholder="Tìm kiếm theo tên" :label="(item) =>
                  `${item.maNv} - ${item.hoTen} ${item.khoa.tenKhoa ? '-' + item.khoa.tenKhoa : ''
                  }`
                  " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%" size="small">
                </base-select-async>
              </el-form-item>
            </v-col>
            <v-col xl="12" lg="12" md="12" class="padding-cols">
              <el-form-item label="Bác sĩ phẫu thuật">
                <base-select-async v-model="form.bS_PhauThuat" placeholder="Tìm kiếm theo tên" :label="(item) =>
                  `${item.maNv} - ${item.hoTen} ${item.khoa.tenKhoa ? '-' + item.khoa.tenKhoa : ''
                  }`
                  " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%" size="small">
                </base-select-async>
              </el-form-item>
            </v-col>
          </v-col>

          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <PhieuKhamGayMeTe :maPhieu="form.maPhieu" :id="id" :loai="1" />
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <PhieuKhamGayMeTe :maPhieu="form.maPhieu" :id="id" :loai="2" />
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <PhieuKhamGayMeTe :maPhieu="form.maPhieu" :id="id" :loai="3" />
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <PhieuKhamGayMeTe :maPhieu="form.maPhieu" :id="id" :loai="4" />
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <PhieuKhamGayMeTe :maPhieu="form.maPhieu" :id="id" :loai="5" />
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <PhieuKhamGayMeTe :maPhieu="form.maPhieu" :id="id" :loai="6" />
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <PhieuKhamGayMeTe :maPhieu="form.maPhieu" :id="id" :loai="7" />
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <PhieuKhamGayMeTe :maPhieu="form.maPhieu" :id="id" :loai="8" />
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <PhieuKhamGayMeTe :maPhieu="form.maPhieu" :id="id" :loai="9" />
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <PhieuKhamGayMeTe :maPhieu="form.maPhieu" :id="id" :loai="10" />
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <PhieuKhamGayMeTe :maPhieu="form.maPhieu" :id="id" :loai="11" />
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <PhieuKhamGayMeTe :maPhieu="form.maPhieu" :id="id" :loai="12" />
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <PhieuKhamGayMeTe :maPhieu="form.maPhieu" :id="id" :loai="13" />
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <PhieuKhamGayMeTe :maPhieu="form.maPhieu" :id="id" :loai="14" />
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">s
            <PhieuKhamGayMeTe :maPhieu="form.maPhieu" :id="id" :loai="15" />
          </v-col>
        </v-row>
      </el-form>
    </div>
  </app-wrapper>
</template>
<script>
import * as apiNhanVien from "@/api/nhan-vien.js";
import * as apiBenhTat from "@/api/benh-tat.js";
import * as apiKhoaDT from "@/api/khoa-dieu-tri.js";
import * as apiKhoa from "@/api/khoa.js";
import * as apiBenhTatCT from "@/api/benh-tat-yhct.js";
import { formatDate, formatDatetime } from "@/utils/formatters";
import { getDanhMucPhauThuat } from "@/api/danh-muc.js";
import PhieuKhamGayMeTe from "./components/PhieuKhamGayMeTe.vue"
import {
  updateGayMeTe,
  detailGayMeTe,
  detroyGayMeTe,
  addGayMeTe,
  SelectNewMaPhieu
} from "@/api/phieu-hoi-suc-gay-me";

export default {
  props: {
    id: {
      type: Number,
    },
    stt: {
      type: Number,
    },
    sttkhoa: {
      type: Number,
    },
    permission: {
      type: Array,
      default: () => [],
    },
  },
  components: {
    PhieuKhamGayMeTe
  },
  data(vm) {
    var checkMach = (rule, value, callback) => {
      // if (!value) {
      //   return callback(new Error("Phải nhập mạch"));
      // }
      setTimeout(() => {
        if (value && (value > 200 || value < 0)) {
          callback(new Error("Giá trị nhập lớn hơn 0 và nhỏ hơn 200"));
        } else {
          callback();
        }
      }, 1000);
    };
    var checkCanNang = (rule, value, callback) => {
      // if (!value) {
      //   return callback(new Error("Phải nhập cân nặng"));
      // }
      setTimeout(() => {
        if (value && (value > 200 || value < 0)) {
          callback(new Error("Giá trị nhập lớn hơn 0 và nhỏ hơn 300"));
        } else {
          callback();
        }
      }, 1000);
    };
    var checkChieuCao = (rule, value, callback) => {
      // if (!value) {
      //   return callback(new Error("Phải nhập cân chiều cao"));
      // }
      setTimeout(() => {
        if (value && (value > 300 || value < 0)) {
          callback(new Error("Giá trị nhập lớn hơn 0 và nhỏ hơn 300"));
        } else {
          callback();
        }
      }, 1000);
    };
    return {
      disableActions: {
        modify: vm.permission.find(
          (e) => e.ActionDetailsName == "/HSBA/PhieuKhamGayMe/modify"
        ),
        create: vm.permission.find(
          (e) => e.ActionDetailsName == "/HSBA/PhieuKhamGayMe/create"
        ),
        export: vm.permission.find(
          (e) => e.ActionDetailsName == "/HSBA/PhieuKhamGayMe/export"
        ),
      },
      form: {
        idba: this.idba,
        sttkhoa: this.sttkhoa,
        maPhieu: null,
        stt_PhauThuat: this.stt,
        maKhoa: null,
        canNang: null,
        chieuCao: null,
        nhomMau: null,
        chanDoan: null,
        pP_PhauThuat: null,
        loai_PhauThuat: null,
        gioBatDau: null,
        gioKetThuc: null,
        gioGayMe: null,
        ngay_GayMe: null,
        pP_VoCam: null,
        bS_GayMe: null,
        bS_PhauThuat: null,
        asa: null,
        mallampati: null,
        di_Ung: null,
        tienSuThuoc: null,
        batThuong_LamSang: null,
        quanSat: null,
        nhanXet_KetLuan: null,
        tongThoiGian_MeTe: null,
        tuThe: null,
        tienMe: null,
        tacDung: null,
        capCuu: null,
        tenMay: null,
        tenMe: null,
      },
      data: null,
      rules: {
        canNang: [
          {
            validator: checkCanNang,
            trigger: "blur",
          },
          // { required: true, message: "Phải nhập cân nặng", trigger: "change" },
        ],
        chieuCao: [
          {
            validator: checkChieuCao,
            trigger: "blur",
          },
          // { required: true, message: "Phải nhập chiều cao", trigger: "change" },
        ],
        mach: [
          {
            validator: checkMach,
            trigger: "blur",
          },
          // {
          //   required: true,
          //   message: "Phải nhập số đo mạch",
          //   trigger: "change",
          // },
        ],
      },
    };
  },
  mounted() {
    this.getData();
  },
  watch: {
    "form.maPhieu"(v) {
    }
  },
  methods: {
    async loadNewMaPhieu() {
      try {
        const res = await SelectNewMaPhieu();
        this.form.maPhieu = res.data;

      } catch (err) {
        console.error(err);
      }
    },
    async getNhanVien(params) {
      return await apiNhanVien.index(params);
    },
    async getChanDoanBenh(params) {
      return await apiBenhTat.index(params);
    },
    async getChanDoanBenhCT(params) {
      return await apiBenhTatCT.index(params);
    },
    async getKhoaDieuTri(params) {
      return await apiKhoaDT.index(this.id, params);
    },
    async getLoaiPhauThuat(params) {
      return await getDanhMucPhauThuat(params);
    },
    async getData() {
      const { data } = await detailGayMeTe(this.id, this.stt, this.sttkhoa);
      this.form = { ...this.form, ...data };
      if (!this.form.maPhieu) {
        await this.loadNewMaPhieu();
      }
    },
    submit(formName) {
      this.$refs[formName].validate((valid) => {
        if (valid) {
          this.updateData();
        } else {
          return false;
        }
      });
    },
    async updateData() {
      if (this.form.idba) {
        try {
          await updateGayMeTe(this.id, this.stt,this.form.maPhieu, this.form);
          this.$message({
            message: "Cập nhật thành công.",
            type: "success",
          });
        } catch (error) {
          this.$message({
            message: `Cập nhật thất bại ${error}`,
            type: "error",
          });
        }
      } else {
        this.form.stt_PhauThuat = this.stt;
        this.form.idba = this.id;
        this.form.sttkhoa = this.sttkhoa;
        this.form.maBa = null;
        this.form.maBn = null;
        try {
          await addGayMeTe(this.form);
          this.$message({
            message: "Thêm mới thành công.",
            type: "success",
          });
        } catch (error) {
          this.form.idba = null
          this.$message({
            message: `Thêm mới thất bại ${error}`,
            type: "error",
          });
        }
      }
    },
    goback() {
      window.location = `/HSBADS/LoaiPhieuPhauThuat/${this.id}/loai-phieu/${this.stt}`;
    },
    print() {
      window.open(
        `${window.origin}/api/benh-gay-me-gay-te/${this.form.maPhieu}/print-ba-file/${this.stt}.pdf`,
        "_blank"
      );
    },
  },
};
</script>
<style>
.padding-cols {
  padding-bottom: 0px !important;
  padding-top: 0px !important;
}

label {
  margin-bottom: -8px !important;
}

.el-form-item {
  margin-bottom: 10px !important;
}

.el-form-item__label {
  font-size: 14px;
}

.el-form-item__content {
  line-height: 35px;
}
</style>
