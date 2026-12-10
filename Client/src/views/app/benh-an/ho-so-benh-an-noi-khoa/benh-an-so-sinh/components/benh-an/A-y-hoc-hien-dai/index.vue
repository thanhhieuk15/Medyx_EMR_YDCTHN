<template>
  <div>
    <div style="font-size: 16px; font-weight: bold" class="mb-3">A. Y HỌC HIỆN ĐẠI</div>
    <el-form :model="form" :rules="rules" ref="form">
      <v-row>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="I. LÝ DO VÀO VIỆN">
            <el-input v-model="form.lyDoVv" type="textarea" rows="2"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="II.Hỏi bệnh: (diễn biến bệnh của sơ sinh) ">
            <el-input v-model="form.benhSu" type="textarea" rows="3"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="a.	Tình hình sản phụ trong khi đẻ:">
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Ối vỡ">
            <el-date-picker type="datetime" value-format="yyyy-MM-ddTHH:mm:ss" format="dd/MM/yyyy HH:mm"
              v-model="form.meThoiGianVoOi" size="small" style="width: 100%"></el-date-picker>
          </el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item class="item-form" label="Màu sắc">
            <el-input v-model="form.meMauSac" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="6">
          <el-form-item label="Cách đẻ">
            <el-radio-group v-model="form.meCachDe" style="width: 100%">
              <el-radio :label="1">Đẻ thường</el-radio>
              <el-radio :label="2">Can thiệp</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Ngày giờ đẻ">
            <el-date-picker type="datetime" value-format="yyyy-MM-ddTHH:mm:ss" format="dd/MM/yyyy HH:mm"
              v-model="form.meGioDe" size="small" style="width: 100%"></el-date-picker>
          </el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item class="item-form" label="Lần sinh">
            <el-input v-model="form.lansinh" type="number"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item>
            <div class="title-group-checkbox mr-4">Tiền thai (Para)</div>
            <v-row>
              <v-col cols="3"><el-input v-model="form.para1" type="number" size="small"></el-input></v-col>
              <v-col cols="3"><el-input v-model="form.para2" type="number" size="small"></el-input></v-col>
              <v-col cols="3"><el-input v-model="form.para3" type="number" size="small"></el-input></v-col>
              <v-col cols="3"><el-input v-model="form.para4" type="number" size="small"></el-input></v-col>
            </v-row>
          </el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item class="item-form" label="Nhóm máu mẹ">
            <el-input v-model="form.nhomMauMe" type="text" size="small"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Lý do can thiệp:">
            <el-input v-model="form.meLyDo" type="textarea" rows="2"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="b. Tình trạng sơ sinh khi ra đời:">
            <el-radio-group v-model="form.tinhtrangcon" style="width: 100%">
              <el-radio :label="'1'">Khóc ngay</el-radio>
              <el-radio :label="'2'">Ngạt</el-radio>
              <el-radio :label="'3'">Khác</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Họ tên, chức danh người đỡ đẻ, phẫu thuật:">
            <base-select-async v-model="form.meNguoiDoDe" placeholder="Tìm kiếm theo tên"
              :label="(item) => `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`" keyValue="maNv"
              :apiFunc="getNhanVien" style="width: 100%" size="small"></base-select-async>
          </el-form-item>
        </v-col>
        <v-col cols="3" class="padding-cols">
          <el-form-item label="Apgar 1 phút (điểm)">
            <el-input v-model="form.meApgar1" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="3" class="padding-cols">
          <el-form-item label="Apgar 5 phút (điểm)">
            <el-input v-model="form.meApgar5" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="3" class="padding-cols">
          <el-form-item label="Apgar 10 phút (điểm)">
            <el-input v-model="form.meApgar10" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="3" class="padding-cols">
          <el-form-item label="Cân nặng (gram)">
            <el-input v-model="form.canNangRaDoi" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tình trạng dinh dưỡng sau sinh:">
            <el-input v-model="form.dinhDuongSauSinh" type="textarea" rows="2"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="c- Phương pháp hồi sinh ngay sau đẻ:">
            <el-checkbox @change="setModelFormCheckboxPPHS(phuongPhapPhucHoiSauDe)"
              v-for="(item, index) in phuongPhapPhucHoiSauDe" :key="index" v-model="item.checkbox">{{ item.ten }}
            </el-checkbox>
          </el-form-item>
        </v-col>

        <!-- Thêm nốt  -->

        <v-col cols="12" class="padding-cols">
          <el-form-item label="III. KHÁM BỆNH"></el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Họ tên, chức danh người chuyển sơ sinh: ">
            <el-input v-model="form.nguoiChuyen" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="1.Toàn thân:"></el-form-item>
        </v-col>
        <v-col cols="6">
          <el-form-item label="Dị tật bẩm sinh">
            <el-radio-group v-model="form.diTat" style="width: 100%">
              <el-radio :label="true">Có</el-radio>
              <el-radio :label="false">Không</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="6">
          <el-form-item label="Có hậu môn">
            <el-radio-group v-model="form.diTathaumon" style="width: 100%">
              <el-radio :label="true">Có</el-radio>
              <el-radio :label="false">Không</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Cụ thể dị tật">
            <el-input v-model="form.cuThe" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tình hình sơ sinh khi vào khoa:">
            <el-input v-model="form.tinhHinhKhiVaoKhoa" type="textarea" rows="4"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tình trạng toàn thân:">
            <el-input v-model="form.tinhTrangToanThan" type="textarea" rows="4"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12">
          <v-row>
            <v-col cols="3" class="padding-cols">
              <el-form-item label="Cân (gr)" prop="can">
                <el-input type="number" v-model="form.canNang" size="mini" controls-position="right"
                  style="width: 100%"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="3" class="padding-cols">
              <el-form-item label="Chiều dài (cm)" prop="chieuDai">
                <el-input type="number" v-model="form.chieuCao" size="mini" controls-position="right"
                  style="width: 100%"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="3" class="padding-cols">
              <el-form-item label="Vòng đầu (cm)" prop="vongDau">
                <el-input type="number" v-model="form.vongDau" size="mini" controls-position="right"
                  style="width: 100%"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="3" class="padding-cols">
              <el-form-item label="Nhiệt độ (℃):">
                <el-input type="number" v-model="form.nhietDo" size="mini" :step="0.01" controls-position="right"
                  style="width: 100%"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="3" class="padding-cols">
              <el-form-item label="Nhịp thở (lần/phút):">
                <el-input type="number" v-model="form.nhipTho" size="mini" controls-position="right"
                  style="width: 100%">
                </el-input>
              </el-form-item>
            </v-col>
          </v-row>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Màu sắc da">
            <el-radio-group v-model="form.da" style="width: 100%">
              <el-radio :label="1">Hồng hào</el-radio>
              <el-radio :label="2">Xanh tái</el-radio>
              <el-radio :label="3">Vàng</el-radio>
              <el-radio :label="4">Tím</el-radio>
              <el-radio :label="5">Khác</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Khác">
            <el-input v-model="form.khac" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols mt-4">
          <el-form-item label="2.Các cơ quan:"></el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Hô hấp:"></el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Nhịp thở(lần/phút)">
            <el-input v-model="form.hoHapNhipTho" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Nghe phổi">
            <el-input v-model="form.nghePhoi" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Chỉ số Silverman (điểm)">
            <el-input v-model="form.chiSoSilerman" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tim mạch: Nhịp tim (lần/phút)">
            <el-input v-model="form.nhipTim" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Bụng">
            <el-input v-model="form.bung" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Cơ quan sinh dục ngoài">
            <el-input v-model="form.sinhDucNgoai" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Xướng khớp">
            <el-input v-model="form.xuongKhop" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Thần kinh">
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Phản xạ">
            <el-input v-model="form.phanXa" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Trương lực cơ">
            <el-input v-model="form.truongLucCo" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="3.Các xét nghiệm cận lâm sàng cần làm">
            <el-input v-model="form.cacXetNghiemCanLamSangCanLam" type="textarea" rows="5"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="4. Tóm tắt bệnh án">
            <el-input v-model="form.tomTat" type="textarea" rows="6"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="5. Chỉ định theo dõi">
            <el-input v-model="form.chiDinh" type="textarea" rows="6"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="4" sm="4" class="padding-cols">
          <el-form-item label="Khoa">
            <base-select-async v-model="form.sttKhoa" placeholder="Tìm kiếm theo stt khoa điều trị"
              @get-item="getItemKhoaChamSoc" :label="(item) => `${item.maKhoa} - ${item.khoa.tenKhoa}`" keyValue="stt"
              :apiFunc="getKhoaDieuTri" style="width: 100%" size="small">
            </base-select-async>
          </el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Ngày giờ khám bệnh">
            <el-date-picker v-model="form.ngayKham" style="width: 100%" type="datetime" size="small"
              format="dd/mm/yyyy HH:mm" value-format="yyyy-MM-ddTHH:mm:ss"
              placeholder="dd/mm/yyyy HH:mm"></el-date-picker>
          </el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Bác sỹ làm bệnh án">
            <base-select-async v-model="form.bsKham" placeholder="Tìm kiếm theo tên"
              :label="(item) => `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`" keyValue="maNv"
              :apiFunc="getNhanVien" style="width: 100%" size="small"></base-select-async>
          </el-form-item>
        </v-col>
        <!-- <v-col cols="12" class="padding-cols">
          <el-form-item label="IV. Chẩn đoán khi vào khoa điều trị"></el-form-item>
        </v-col>
        <v-col cols="6">
          <b>Bệnh chính</b>
          <el-form-item label="Mã bệnh">
            <base-select-async v-model="form.maBenhChinhVv" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable size="small"
              @get-item="getTenBenhChinhVv" :firstEmitGetItem="false">
            </base-select-async>
          </el-form-item>
          <el-form-item label="Tên bệnh">
            <el-input v-model="form.tenBenhChinhVv" size="small"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="6">
          <b>Bệnh kèm theo 1</b>
          <el-form-item label="Mã bệnh">
            <base-select-async v-model="form.maBenhKemVv1" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable size="small"
              @get-item="getTenBenhKem1Vv" @change="onChangeBenhKem">
            </base-select-async>
          </el-form-item>
          <el-form-item label="Tên bệnh">
            <el-input v-model="form.tenBenhKemVv1" size="small"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Phân biệt:">
            <base-select-async v-model="form.tenBenhPhanBiet" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" size="small">
            </base-select-async>
          </el-form-item>
        </v-col> -->
      </v-row>
    </el-form>
  </div>
</template>

<script>
import * as apiBenhTat from "@/api/benh-tat.js";
import store from "@/store";
import { getSelectBox } from "@/api/danh-muc.js";
import * as apiKhoaDT from "@/api/khoa-dieu-tri.js";
import * as apiNhanVien from "@/api/nhan-vien.js";
import {
  getBenhAnSoSinh,
  getKhoaDieuTri,
  getTienSuBenh,
} from "@/api/benh-an.js";

export default {
  data() {
    var checkMach = (rule, value, callback) => {
      if (!value) {
        return callback(new Error("Phải nhập mạch"));
      }
      setTimeout(() => {
        if (value > 226 || value < 0) {
          callback(new Error("Giá trị nhập lớn hơn 0 và nhỏ hơn 226"));
        } else {
          callback();
        }
      }, 1000);
    };
    return {
      form: {
        idba: null,
        maBALQ: null,
        stt: null,
        sttKhoa: null,
        ngayKham: null,
        bsKham: null,
        meCachDe: null,
        meGioDe: null,
        meThoiGianVoOi: null,
        lyDoVv: null,
        meLyDo: null,
        meMauSac: null,
        meNguoiDoDe: null,
        meApgar1: null,
        meApgar5: null,
        meApgar10: null,
        canNangRaDoi: null,
        phuongPhapHoiSinh: null,
        diTat: null,
        diTathaumon: null,
        cuThe: null,
        nguoiChuyen: null,
        nhipTim: null,
        xuongKhop: null,
        nhietDo: null,
        nhipTho: null,
        canNang: null,
        chieuCao: null,
        vongDau: null,
        vongNguc: null,
        khac: null,
        da: null,
        nghePhoi: null,
        chiSoSilerman: null,
        bung: null,
        sinhDucNgoai: null,
        phanXa: null,
        truongLucCo: null,
        dieuTri: null,
        benhSu: null,
        hoHapNhipTho: null,
        cacXetNghiemCanLamSangCanLam: null,
        dinhDuongSauSinh: null,
        tinhHinhKhiVaoKhoa: null,
        tinhTrangToanThan: null,
        tomTat: null,
        chiDinh: null,
        tinhtrangcon: null,
        lansinh: null,
        ngaySinhCuaBo: null,
        para: null,
        nhomMauMe: null,
        para1: null,
        para2: null,
        para3: null,
        para4: null,
        maBenhChinhVv: null,
        tenBenhChinhVv: null,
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
        tenBenhKemVv1: null,
        maBenhKemVv1: null,
        tenBenhKemVv2: null,
        maBenhKemVv2: null,
        tenBenhKemVv3: null,
        maBenhKemVv3: null,
        maBenhKemVv4: null,
        tenBenhKemVv4: null,
        maBenhKemVv5: null,
        tenBenhKemVv5: null,
        maBenhKemVv6: null,
        tenBenhKemVv6: null,
        maBenhKemVv7: null,
        tenBenhKemVv7: null,
        maBenhKemVv8: null,
        tenBenhKemVv8: null,
        maBenhKemVv9: null,
        tenBenhKemVv9: null,
        isClickBenhKem: false,
      },
      benh_khac: [
        {
          ten_benh: null,
          ma_benh: null,
        },
      ],
      mauDa: [
        { ten: "Hồng hào", checkbox: false },
        { ten: "Xanh tái", checkbox: false },
        { ten: "Vàng", checkbox: false },
        { ten: "Tím", checkbox: false },
        { ten: "Khác", checkbox: false },
      ],
      phuongPhapPhucHoiSauDe: [
        { ten: "Hút dịch", checkbox: false },
        { ten: "Xoa bóp tim", checkbox: false },
        { ten: "Thở O2", checkbox: false },
        { ten: "Đặt nội khí quản", checkbox: false },
        { ten: "Bóp bóng O2", checkbox: false },
        { ten: "Khác", checkbox: false },
      ],
      rules: {
        mach: [
          {
            validator: checkMach,
            trigger: "blur",
          },
        ],
      },
    };
  },
  mounted() {
    this.processPara();
    this.getData();
  },
  watch: {
    form: {
      handler(val) {
        this.processPara();
        this.$emit("get-phanA", val);
        store.dispatch("hosobenhan/setChanDoanYHHD", val);
      },
      deep: true,
    },
    "form.canNang": function (val) {
      if (val && this.form.chieuCao) {
        this.form.bmi = (
          val /
          ((this.form.chieuCao / 100) * (this.form.chieuCao / 100))
        ).toFixed(2);
      }
    },
    "form.chieuCao": function (val) {
      if (this.form.canNang && val) {
        this.form.bmi = (this.form.canNang / ((val / 100) * (val / 100))).toFixed(2);
      }
    },
    "form.para": function (val) {
      let parts = val.split(",");
      if (
        parts[0] !== this.form.para1 ||
        parts[1] !== this.form.para2 ||
        parts[2] !== this.form.para3 ||
        parts[3] !== this.form.para4
      ) {
        this.form.para1 = parts[0] || "";
        this.form.para2 = parts[1] || "";
        this.form.para3 = parts[2] || "";
        this.form.para4 = parts[3] || "";
      }
    },
    CHANDOAN: {
      handler(val) {
        // console.log(22222, val)
        for (let key in this.form) {
          if (val && val.hasOwnProperty(key)) {
            this.form[key] = val[key];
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
    async getNhanVien(params) {
      return await apiNhanVien.index(params);
    },
    onChangeBenhKem() {
      this.isClickBenhKem = true;
    },
    async getChanDoanBenh(params) {
      return await apiBenhTat.index(params);
    },
    async getKhoaDieuTri(params) {
      const id = window.location.href.split("/").at(-1);
      return await apiKhoaDT.index(id, params);
    },
    getTenBenhChinhVv(item) {
      if (item) {
        this.form.benhChinh.tenBenh = item.tenBenh;
      } else {
        this.form.benhChinh.tenBenh = null;
      }
    },
    getTenBenhKem1Vv(item) {
      if (item) {
        if (!this.form.tenBenhKemVv1) {
          this.form.tenBenhKemVv1 = item.tenBenh;
        } else if (this.isClickBenhKem) {
          this.form.tenBenhKemVv1 = item.tenBenh;
        }
      } else {
        this.form.tenBenhKemVv1 = null;
      }
    },
    getTenBenhKem2Vv(item) {
      if (item) {
        if (!this.form.tenBenhKemVv2) {
          this.form.tenBenhKemVv2 = item.tenBenh;
        } else if (this.isClickBenhKem) {
          this.form.tenBenhKemVv2 = item.tenBenh;
        }
      } else {
        this.form.tenBenhKemVv2 = null;
      }
    },
    getTenBenhKem3Vv(item) {
      if (item) {
        if (!this.form.tenBenhKemVv3) {
          this.form.tenBenhKemVv3 = item.tenBenh;
        } else if (this.isClickBenhKem) {
          this.form.tenBenhKemVv3 = item.tenBenh;
        }
      } else {
        this.form.tenBenhKemVv3 = null;
      }
    },
    getTenBenhKem4Vv(item) {
      if (item) {
        if (!this.form.tenBenhKemVv4) {
          this.form.tenBenhKemVv4 = item.tenBenh;
        } else if (this.isClickBenhKem) {
          this.form.tenBenhKemVv4 = item.tenBenh;
        }
      } else {
        this.form.tenBenhKemVv4 = null;
      }
    },
    getTenBenhKem5Vv(item) {
      if (item) {
        if (!this.form.tenBenhKemVv5) {
          this.form.tenBenhKemVv5 = item.tenBenh;
        } else if (this.isClickBenhKem) {
          this.form.tenBenhKemVv5 = item.tenBenh;
        }
      } else {
        this.form.tenBenhKemVv5 = null;
      }
    },
    getTenBenhKem6Vv(item) {
      if (item) {
        if (!this.form.tenBenhKemVv6) {
          this.form.tenBenhKemVv6 = item.tenBenh;
        } else if (this.isClickBenhKem) {
          this.form.tenBenhKemVv6 = item.tenBenh;
        }
      } else {
        this.form.tenBenhKemVv6 = null;
      }
    },
    getTenBenhKem7Vv(item) {
      if (item) {
        if (!this.form.tenBenhKemVv7) {
          this.form.tenBenhKemVv7 = item.tenBenh;
        } else if (this.isClickBenhKem) {
          this.form.tenBenhKemVv7 = item.tenBenh;
        }
      } else {
        this.form.tenBenhKemVv7 = null;
      }
    },
    getTenBenhKem8Vv(item) {
      if (item) {
        if (!this.form.tenBenhKemVv8) {
          this.form.tenBenhKemVv8 = item.tenBenh;
        } else if (this.isClickBenhKem) {
          this.form.tenBenhKemVv8 = item.tenBenh;
        }
      } else {
        this.form.tenBenhKemVv8 = null;
      }
    },
    getTenBenhKem9Vv(item) {
      if (item) {
        if (!this.form.tenBenhKemVv9) {
          this.form.tenBenhKemVv9 = item.tenBenh;
        } else if (this.isClickBenhKem) {
          this.form.tenBenhKemVv9 = item.tenBenh;
        }
      } else {
        this.form.tenBenhKemVv9 = null;
      }
    },
    async getData() {
      const id = window.location.href.split("/").at(-1);
      // let data = await getBenhAnSoSinh(id);
      // for (let key in this.form) {
      //   if (data && data.data && data.data.hasOwnProperty(key)) {
      //     this.form[key] = data.data[key];
      //   }
      // }
      // let parts = this.form.para.split(","); // OK

      // this.form.para1 = parts[0] || "";
      // this.form.para2 = parts[1] || "";
      // this.form.para3 = parts[2] || "";
      // this.form.para4 = parts[3] || "";

      // // Gộp lại
      // this.form.para = [
      //   this.form.para1,
      //   this.form.para2,
      //   this.form.para3,
      //   this.form.para4
      // ].join(',');
      // data = await getBenhAnSoSinh(id);
      // for (let key in this.form) {
      //   if (data && data.data && data.data.hasOwnProperty(key)) {
      //     this.form[key] = data.data[key];
      //   }
      // }
      // data = await getSelectBox({ MaParent: '255' });
      // this.phuongPhapPhucHoiSauDe = this.setCheckbox(this.form.phuongPhapHoiSinh, data.data)
      // 1. Lấy dữ liệu bệnh án 1 lần
      const res = await getBenhAnSoSinh(id);
      const data = res?.data || {};

      // 2. Gán vào form
      for (let key in this.form) {
        if (data.hasOwnProperty(key)) {
          this.form[key] = data[key];
        }
      }

      // 3. Xử lý PARA (nếu có)
      if (this.form.para) {
        let parts = this.form.para.split(",");

        this.form.para1 = parts[0] || "";
        this.form.para2 = parts[1] || "";
        this.form.para3 = parts[2] || "";
        this.form.para4 = parts[3] || "";
      }

      // 4. Lấy SelectBox PHƯƠNG PHÁP HỒI SINH
      const resPP = await getSelectBox({ MaParent: "255" });
      const ppData = resPP?.data || [];

      // Set checkbox theo giá trị form.phuongPhapHoiSinh
      this.phuongPhapPhucHoiSauDe = this.setCheckbox(
        this.form.phuongPhapHoiSinh,
        ppData
      );

    },
    processPara() {
      this.form.para = [
        this.form.para1,
        this.form.para2,
        this.form.para3,
        this.form.para4,
      ].join(',');
    },
    getTenBenhChinhVv(item) {
      if (item) {
        this.form.benhChinh.tenBenh = item.tenBenh;
      } else {
        this.form.benhChinh.tenBenh = null;
      }
    },
    setCheckbox(model, checkBoxArray) {
      if (model) {
        let arrModel = model.split(",");
        arrModel = arrModel.map((item) => (item = item.trim()));
        return checkBoxArray.map((item) => {
          item.checkbox = false;
          if (arrModel.includes(item.ma)) {
            item.checkbox = true;
          }
          return item;
        });
      }
      return checkBoxArray;
    },
    setModelFormCheckbox(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.maTienSu = ma;
    },
    setModelFormCheckboxPPHS(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.phuongPhapHoiSinh = ma;
    },
  },
};
</script>

<style>
.padding-cols {
  padding-bottom: 0px !important;
  padding-top: 0px !important;
}

.el-form-item__label {
  text-align: left !important;
  line-height: 22px !important;
  margin: 10px 0px !important;
}
</style>
