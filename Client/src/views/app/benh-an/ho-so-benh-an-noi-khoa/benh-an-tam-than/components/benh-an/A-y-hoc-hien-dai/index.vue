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
          <el-form-item label="Vào ngày thứ của bệnh">
            <el-input v-model="form.vaoNgayThu" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="II. Hỏi bệnh">
            <div>
              1. Quá trình bệnh lý:(khởi phát, diễn biến, chẩn đoán, điều trị của tuyến
              dưới v.v ).
            </div>
            <el-input v-model="form.benhSu" type="textarea" rows="2"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="2.Tiền sử bệnh"></el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Bản Thân">
            <el-input v-model="form.tienSuBanThan" type="textarea" rows="2"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item>
            <br />
            <el-checkbox
              @change="setModelFormCheckbox(tienSuBenhAnNew)"
              v-for="(item, index) in tienSuBenhAnNew"
              :key="index"
              v-model="item.checkbox"
              >{{ item.ten }}
            </el-checkbox>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Gia đình">
            <el-input v-model="form.tienSuGiaDinh" type="textarea" rows="2"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="IV. KHÁM BỆNH"></el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item>
            <div>
              <div style="font-weight: 500">1.Toàn thân:</div>
              <div style="font-style: italic; line-height: 8px" class="pb-4">
                (Ý thức, da niêm mạc, hệ thống hạch, tuyến giáp, vị trí, kích thước, số
                lượng, di động...)
              </div>
            </div>
            <el-input v-model="form.toanThan" type="textarea" rows="4"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12">
          <v-row>
            <v-col cols="3" class="padding-cols">
              <el-form-item label="Mạch (lần/phút):" prop="mach">
                <el-input
                  type="number"
                  v-model="form.mach"
                  size="mini"
                  controls-position="right"
                  style="width: 100%"
                ></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="3" class="padding-cols">
              <el-form-item label="Nhiệt độ (℃):">
                <el-input
                  type="number"
                  v-model="form.nhietDo"
                  size="mini"
                  :step="0.01"
                  controls-position="right"
                  style="width: 100%"
                ></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="3" class="padding-cols">
              <el-form-item label="Huyết áp (mmHg):">
                <el-input
                  v-model="form.huyetAp"
                  size="mini"
                  style="width: 100%"
                ></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="3" class="padding-cols">
              <el-form-item label="Nhịp thở (lần/phút):">
                <el-input
                  type="number"
                  v-model="form.nhipTho"
                  size="mini"
                  controls-position="right"
                  style="width: 100%"
                >
                </el-input>
              </el-form-item>
            </v-col>
            <v-col cols="3" class="padding-cols">
              <el-form-item label="Cân Nặng (kg):">
                <el-input
                  type="number"
                  v-model="form.canNang"
                  size="mini"
                  :step="0.01"
                  controls-position="right"
                  style="width: 100%"
                ></el-input>
              </el-form-item>
            </v-col>
          </v-row>
        </v-col>
        <v-col cols="12" class="padding-cols mt-4">
          <el-form-item label="2. Các cơ quan"></el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tuần hoàn:">
            <el-input v-model="form.tuanHoan" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Hô hấp:"></el-form-item>
          <el-input v-model="form.hoHap" type="textarea"></el-input>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tiêu hóa:">
            <el-input v-model="form.tieuHoa" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Thận -Tiết niệu-sinh dục:">
            <el-input v-model="form.thanTnieuSduc" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Cơ xương khớp:">
            <el-input v-model="form.xuongKhop" type="textarea"></el-input>
          </el-form-item>
        </v-col>

        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tai mũi họng:">
            <el-input v-model="form.taiMuiHong" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Răng hàm mặt:">
            <el-input v-model="form.rangHamMat" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Mắt:">
            <el-input v-model="form.mat" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Nội tiết, dinh dưỡng vã các bênh lý khác(nếu có):">
            <el-input v-model="form.noiTietDd" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols mt-4">
          <el-form-item label="3. Khám"></el-form-item>
          <div style="font-style: italic; line-height: 8px" class="pb-4">a.Thần kinh</div>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Dây thân kinh sọ não:">
            <el-input v-model="form.thanKinhSoNao" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Đáy mắt">
            <el-input v-model="form.dayMat" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Vận động">
            <el-input v-model="form.vanDong" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Trương lực cơ">
            <el-input v-model="form.truongLucCo" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Cảm giác (nông, sâu): ">
            <el-input v-model="form.camGiac" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Phản xạ">
            <el-input v-model="form.phanXa" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols mt-4">
          <el-form-item label="b. Tâm thần:"></el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Biểu hiện chung">
            <el-input v-model="form.bieuHienChung" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Ý thức định hướng lực"> </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Không gian">
            <el-input v-model="form.huongLucKhongGian" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Thời gian">
            <el-input v-model="form.huongLucThoiGian" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Bản thân">
            <el-input v-model="form.huongLucBanThan" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tình cảm, cảm xúc">
            <el-input v-model="form.tinhCamCamXuc" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item
            label="Tri giác: (khả năng nhận thức thực tại khách quan, các rối loạn):"
          >
            <el-input v-model="form.triGiac" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tư duy"> </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Hình thức">
            <el-input v-model="form.hinhThuc" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Nội dung">
            <el-input v-model="form.noiDung" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Hành vi tác phong"> </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Hoạt động có ý chí">
            <el-input v-model="form.hoatDongCoYChi" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Hoạt động bản năng">
            <el-input v-model="form.hoatDongBanNang" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Trí nhớ"> </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Nhớ máy móc">
            <el-input v-model="form.triNho_MayMoc" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Nhớ thông hiểu">
            <el-input v-model="form.triNho_ThongHieu" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Trí năng"> </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Khả năng phân tích">
            <el-input v-model="form.triNang_PhanTich" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Khả năng tổng hợp">
            <el-input v-model="form.triNang_TongHop" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Chú ý">
            <el-input v-model="form.chuY" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="4.Các xét nghiệm cận lâm sàng cần làm: ">
            <el-input v-model="form.canLamSang" type="textarea" rows="5"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="5. Tóm tắt triệu chứng và hội chứng">
            <el-input v-model="form.tomTatBenhAn" type="textarea" rows="6"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="VII. CHẨN ĐOÁN"></el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Bệnh chính:">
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
          <el-form-item label="Bệnh kèm theo 1(nếu có):">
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
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Bệnh phân biệt:">
            <base-select-async
              v-model="form.tenBenhPhanBiet"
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
      </v-row>
    </el-form>
  </div>
</template>

<script>
import * as apiBenhTat from "@/api/benh-tat.js";
import store from "@/store";
import { getSelectBox } from "@/api/danh-muc.js";
import {
  chiTietToBenhAn,
  getTienSuBenh,
  getKhamYhhd,
  getTongKetBenhAn,
  getKhoaDieuTri,
  getKhamYhct,
  getBenhAnTamThan,
} from "@/api/benh-an.js";
import { getChiTietPhieuKhamVaoVien } from "@/api/phieu-kham-benh-vao-vien";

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
        thanKinhSoNao: null,
        dayMat: null,
        vanDong: null,
        truongLucCo: null,
        camGiac: null,
        phanXa: null,
        bieuHienChung: null,
        huongLucKhongGian: null,
        huongLucThoiGian: null,
        huongLucBanThan: null,
        tinhCamCamXuc: null,
        triGiac: null,
        hinhThuc: null,
        noiDung: null,
        hoatDongCoYChi: null,
        hoatDongBanNang: null,
        triNho_MayMoc: null,
        triNho_ThongHieu: null,
        triNang_PhanTich: null,
        triNang_TongHop: null,
        chuY: null,
        benhSu: null,
        spO2: null,
        bmi: null,
        vaoNgayThu: null,
        canLamSang: null,
        canNang: null,
        cdchamSoc: null,
        cddinhDuong: null,
        chieuCao: null,
        dtketHopYhhd: null,
        hoHap: null,
        huyetAp: null,
        idba: null,
        kqcdha: null,
        kqdt: null,
        kqxnmau: null,
        kqxnnuocTieu: null,
        lyDoVv: null,
        mach: null,
        mat: null,
        nhietDo: null,
        nhipTho: null,
        noiTietDd: null,
        rangHamMat: null,
        taiMuiHong: null,
        tenBenhPhanBiet: null,
        thanKinh: null,
        thanTnieuSduc: null,
        tieuHoa: null,
        toanThan: null,
        tomTatBenhAn: null,
        tuanHoan: null,
        benhNgoaikhoa: null,
        xuongKhop: null,
        maTienSu: null,
        moTaTienSu: null,
        tienSuBanThan: null,
        tienSuGiaDinh: null,
        dacDiemLienQuanBenh: null,
        maBenhChinhVv: null,
        maBenhKemVv1: null,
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
      benh_khac: [
        {
          ten_benh: null,
          ma_benh: null,
        },
      ],
      tienSuBenhAn: [
        { ten: "Dị ứng", checkbox: false },
        { ten: "Ma Túy", checkbox: false },
        { ten: "Rượu Bia", checkbox: false },
        { ten: "Thuốc lá", checkbox: false },
        { ten: "Thuốc Lào", checkbox: false },
      ],
      tienSuBenhAnNew: [
        { ten: "Dị ứng", checkbox: false },
        { ten: "Ma Túy", checkbox: false },
        { ten: "Rượu Bia", checkbox: false },
        { ten: "Thuốc lá", checkbox: false },
        { ten: "Thuốc Lào", checkbox: false },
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
    this.getData();
  },
  watch: {
    form: {
      handler(val) {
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
    async getChanDoanBenh(params) {
      return await apiBenhTat.index(params);
    },
    async getData() {
      const id = window.location.href.split("/").at(-1);
      let data = await getKhamYhhd(id);
      for (let key in this.form) {
        if (data && data.data && data.data.hasOwnProperty(key)) {
          this.form[key] = data.data[key];
        }
      }
      data = await getBenhAnTamThan(id, { getModelNull: true });
      console.log(data.data);
      for (let key in this.form) {
        if (data && data.data && data.data.hasOwnProperty(key)) {
          this.form[key] = data.data[key];
        }
      }
      data = await getTienSuBenh(id, { getModelNull: true });
      for (let key in this.form) {
        if (data && data.data && data.data.hasOwnProperty(key)) {
          this.form[key] = data.data[key];
        }
      }
      data = await getSelectBox({ MaParent: "017" });
      this.tienSuBenhAnNew = this.setCheckbox(this.form.maTienSu, data.data);
      if (this.form.canNang && this.form.chieuCao) {
        this.form.bmi = (
          this.form.canNang /
          ((this.form.chieuCao / 100) * (this.form.chieuCao / 100))
        ).toFixed(2);
      }
      data = await getChiTietPhieuKhamVaoVien(id);
      if (this.form.lyDoVv == null) {
        this.form.lyDoVv = data.data.lyDoVv;
      }
      if (this.form.canLamSang == null) {
        this.form.canLamSang = data.data.tomTatKqcls;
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
  },
};
</script>

<style>
.padding-cols {
  padding-bottom: 0px !important;
  padding-top: 0px !important;
}
</style>
