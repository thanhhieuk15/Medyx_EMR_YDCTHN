<template>
  <div>
    <div
      style="width: 100%; font-size: 18px; font-weight: bold"
      class="d-flex justify-center"
    >
      TỔNG KẾT RA VIỆN
    </div>
    <el-form>
      <v-row>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="1. Chuẩn đoán bệnh chính"> </el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Lâm sàng">
            <base-select-async
              v-model="form.maBenhChinhVv"
              :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh"
              :apiFunc="getChanDoanBenh"
              placeholder=""
              style="width: 100%"
              size="small"
            >
            </base-select-async>
          </el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Nguyên nhân">
            <base-select-async
              v-model="form.maBenhKemVv1"
              :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh"
              :apiFunc="getChanDoanBenh"
              placeholder=""
              style="width: 100%"
              size="small"
            >
            </base-select-async>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="2. Quá trình điều trị"> </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Nội khoa">
            <el-input size="small" v-model="form.lyDoVv"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="6">
          <el-form-item label="Phẫu Thuật">
            <el-radio-group v-model="form2.phauThuatYhhd" style="width: 100%">
              <el-radio :label="1">Có</el-radio>
              <el-radio :label="2">Không</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="6">
          <el-form-item label="Thủ Thuật">
            <el-radio-group v-model="form2.thuThuatYhhd" style="width: 100%">
              <el-radio :label="1">Có</el-radio>
              <el-radio :label="2">Không</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <PhauThuatPhieuPttt />
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tình trạng người bệnh khi ra viện">
            <el-input size="small" v-model="form.tinhTrangBnrv"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Thị lực vào viện: Không kính: MP"></el-form-item>
          <el-input v-model="form.quaTrinhBenhLy" type="textarea"></el-input>
        </v-col>

        <v-col cols="6" class="padding-cols">
          <el-form-item label="Thị lực vào viện: Không kính: MT"></el-form-item>
          <el-input v-model="form.tomTatKetQuaCls" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Thị lực vào viện: Có kính: MP"></el-form-item>
          <el-input v-model="form.ppdttheoYhhd" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Thị lực vào viện: Có kính: MT"></el-form-item>
          <el-input v-model="form.ppdttheoYhct" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Nhãn vào viện MP:"></el-form-item>
          <el-input v-model="form.vanDong" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Nhãn vào viện MT:"></el-form-item>
          <el-input v-model="form.chucNangSHHangNgay" type="textarea"></el-input>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Hướng điều trị">
            <el-input v-model="form.huongDt" size="small"></el-input>
          </el-form-item>
        </v-col>
        <v-col xl="3" lg="3" md="4" cols="3" class="padding-cols">
          <el-form-item label="Số tờ X-Quang">
            <el-input-number
              style="width: 100%"
              size="small"
              controls-position="right"
              v-model="form.soToXquang"
            >
            </el-input-number>
          </el-form-item>
        </v-col>
        <v-col xl="3" lg="3" md="4" cols="3" class="padding-cols">
          <el-form-item label="Số tờ CT Scanner">
            <el-input-number
              style="width: 100%"
              size="small"
              controls-position="right"
              v-model="form.soToCt"
            >
            </el-input-number>
          </el-form-item>
        </v-col>
        <v-col xl="3" lg="3" md="4" cols="3" class="padding-cols">
          <el-form-item label="Số tờ siêu âm">
            <el-input-number
              style="width: 100%"
              size="small"
              controls-position="right"
              v-model="form.soToSa"
            >
            </el-input-number>
          </el-form-item>
        </v-col>
        <v-col xl="3" lg="3" md="4" cols="3" class="padding-cols">
          <el-form-item label="Số tờ xét nghiệm">
            <el-input-number
              style="width: 100%"
              size="small"
              controls-position="right"
              v-model="form.soToXn"
            >
            </el-input-number>
          </el-form-item>
        </v-col>
        <v-col xl="3" lg="3" md="4" cols="3" class="padding-cols">
          <el-form-item label="Khác">
            <el-input size="small" v-model="form.khac"></el-input>
          </el-form-item>
        </v-col>
        <v-col xl="3" lg="3" md="4" cols="3" class="padding-cols">
          <el-form-item label="Số tờ khác">
            <el-input-number
              style="width: 100%"
              size="small"
              controls-position="right"
              v-model="form.soToKhac"
            >
            </el-input-number>
          </el-form-item>
        </v-col>
        <v-col xl="3" lg="3" md="4" cols="3" class="padding-cols">
          <el-form-item label="Số tờ toàn bộ hồ sơ">
            <el-input-number
              style="width: 100%"
              size="small"
              controls-position="right"
              v-model="form.soToToanBoHs"
            >
            </el-input-number>
          </el-form-item>
        </v-col>
        <v-col xl="3" lg="3" md="4" cols="3" class="padding-cols">
          <el-form-item label="Người giao hồ sơ">
            <base-select-async
              v-model="form.nguoiGiaoHs"
              placeholder="Tìm kiếm theo tên"
              :label="(item) => `${item.hoTen} - ${item.maNv} - ${item.khoa.tenKhoa}`"
              keyValue="maNv"
              :apiFunc="getNhanVien"
              style="width: 100%"
              size="small"
            ></base-select-async>
          </el-form-item>
        </v-col>
        <v-col xl="3" lg="3" md="4" cols="3" class="padding-cols">
          <el-form-item label="Người nhận hồ sơ">
            <base-select-async
              v-model="form.nguoiNhanHs"
              placeholder="Tìm kiếm theo tên"
              :label="(item) => `${item.hoTen} - ${item.maNv} - ${item.khoa.tenKhoa}`"
              keyValue="maNv"
              :apiFunc="getNhanVien"
              style="width: 100%"
              size="small"
            ></base-select-async>
          </el-form-item>
        </v-col>
        <v-col xl="3" lg="3" md="4" cols="3" class="padding-cols">
          <el-form-item label="Ngày tháng năm ký">
            <el-date-picker
              type="datetime"
              style="width: 100%"
              size="small"
              v-model="form.ngayKy"
              format="dd/mm/yyyy HH:mm:ss"
              value-format="yyyy-MM-ddTHH:mm:ss"
              placeholder="dd/mm/yyyy HH:mm"
            ></el-date-picker>
          </el-form-item>
        </v-col>
        <v-col xl="3" lg="3" md="4" cols="3" class="padding-cols">
          <el-form-item label="Bác sĩ khám, chữa bệnh">
            <base-select-async
              v-model="form.bsdieuTri"
              placeholder="Tìm kiếm theo tên"
              :label="(item) => `${item.hoTen} - ${item.maNv} - ${item.khoa.tenKhoa}`"
              keyValue="maNv"
              :apiFunc="getNhanVien"
              style="width: 100%"
              size="small"
            ></base-select-async>
          </el-form-item>
        </v-col>
      </v-row>
    </el-form>
  </div>
</template>

<script>
import * as apiNhanVien from "@/api/nhan-vien.js";
import * as apiBenhTat from "@/api/benh-tat.js";
import * as apiBenhTatCT from "@/api/benh-tat-yhct.js";
import { getSelectBox } from "@/api/danh-muc.js";
import store from "@/store";
import PhauThuatPhieuPttt from "./phauThuatPhieuPttt.vue";
import {
  chiTietToBenhAn,
  getTienSuBenh,
  getKhamYhhd,
  getKhoaDieuTri,
  getTongKetBenhAn,
  getKhamYhct,
} from "@/api/benh-an.js";
export default {
  components: {
    PhauThuatPhieuPttt,
  },
  data: () => ({
   ketQuaDieuTri: [
            {
                ma: '1',
                ten: 'Khỏi',
            },
            {
                ma: '2',
                ten: 'Đỡ',
            },
            {
                ma: '3',
                ten: 'Không thay đổi',
            },
            {
                ma: '4',
                ten: 'Nặng hơn',
            },
            {
                ma: '5',
                ten: 'Tử Vong'
            }
            ,
            {
                ma: '6',
                ten: 'Chuyển viện'
            }
        ],
    form: {
      ppdttheoYhct: null,
      ppdttheoYhhd: null,
      lyDoVv: null,
      quaTrinhBenhLy: null,
      tomTatKetQuaCls: null,
      tinhTrangBnrv: null,
      soToXquang: null,
      soToCt: null,
      soToMri: null,
      soToSa: null,
      soToXn: null,
      soToKhac: null,
      khac: null,
      soToToanBoHs: null,
      nguoiGiaoHs: null,
      nguoiNhanHs: null,
      ngayKy: null,
      bsdieuTri: null,
      kqdt: null,
      huongDt: null,
      vanDong: null,
      chucNangSHHangNgay: null,
    },
    form2: {
      thuThuatYhhd: null,
      phauThuatYhhd: null,
      maBenhChinhRv: null,
      maBenhChinhRvyhct: null,
      maBenhKemRv1: null,
      maBenhKemRv1yhct: null,
      maBenhKemRv2: null,
      maBenhKemRv2yhct: null,
      maBenhKemRv3: null,
      maBenhKemRv3yhct: null,
      maBenhChinhVvyhct: null,
      maBenhKemVv1yhct: null,
      maBenhKemVv2yhct: null,
      maBenhKemVv3yhct: null,
      benhChinh: {
        maBenh: null,
        tenBenh: null,
      },
      benhKem1: {
        maBenh: null,
        tenBenh: null,
      },
      benhKem2: {
        maBenh: null,
        tenBenh: null,
      },
      benhKem3: {
        maBenh: null,
        tenBenh: null,
      },
    },
  }),
  mounted() {
    this.getData();
    this.getKetQuaDieuTri();
  },
  watch: {
    form: {
      handler(val) {
        this.form.soToToanBoHs =
          this.form.soToXquang +
          this.form.soToCt +
          this.form.soToKhac +
          this.form.soToMri +
          this.form.soToSa +
          this.form.soToXn;
        this.$emit("get-tongKetRaVien", val);
      },
      deep: true,
    },
    form2: {
      handler(val) {
        store.dispatch("hosobenhan/setTongKetRaVien", val);
      },
      deep: true,
    },
    CHANDOAN: {
      handler(val) {
        for (let key in this.form2) {
          if (val && val.hasOwnProperty(key)) {
            this.form2[key] = val[key];
          }
        }
      },
      deep: true,
    },
  },
  computed: {
    CHANDOAN() {
      return this.$store.state.hosobenhan.dataChanDoan;
    },
  },
  methods: {
    async getData() {
      const id = window.location.href.split("/").at(-1);
      let data = await getTongKetBenhAn(id);
      console.log(data.data);
      for (let key in this.form) {
        if (data && data.data && data.data.hasOwnProperty(key)) {
          this.form[key] = data.data[key];
        }
      }
      data = await chiTietToBenhAn(id);

      for (let key in this.form2) {
        if (data && data.data && data.data.hasOwnProperty(key)) {
          this.form2[key] = data.data[key];
        }
      }
      data = await getKhoaDieuTri({ idba: id, forSelect: true });
      data = data && data.data ? data.data[0] : null;
      for (let key in this.form2) {
        if (data && data.hasOwnProperty(key)) {
          this.form2[key] = data[key];
        }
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
    async getKetQuaDieuTri() {
      let data = await getSelectBox({ MaParent: "130" });
      this.ketQuaDieuTri = data.data;
    },
  },
};
</script>

<style>
.padding-cols {
  padding-bottom: 0px !important;
  padding-top: 0px !important;
}
</style>
