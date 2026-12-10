<template>
  <div>
    <div style="font-size: 16px; font-weight: bold">I. HÀNH CHÍNH</div>
    <div class="mt-3">
      <v-row :gutters="20">
        <v-col xl="6" lg="6" md="5" sm="6" class="d-flex align-end padding-cols">
          <div class="mr-2 title-lable">Họ tên:</div>
          <div style="font-weight: 600" class="content-pchung">
            {{ form.hoTen }}
          </div>
        </v-col>

        <v-col xl="3" lg="3" md="3" sm="6" class="d-flex align-end padding-cols">
          <div class="mr-2 title-lable">Ngày sinh:</div>
          <div class="content-pchung">
            {{
              form.ngaySinh
                ? new Date(form.ngaySinh).toLocaleDateString("en-GB")
                : ""
            }}
          </div>
        </v-col>
        <v-col xl="2" lg="2" md="2" sm="3" class="d-flex align-end padding-cols">
          <div class="mr-2 pt-4 title-lable">Dân tộc:</div>
          <div class="content-pchung">
            {{ form.danToc ? form.danToc.tenDanToc : "" }}
          </div>
        </v-col>
        <v-col xl="1" lg="1" md="2" sm="3" class="d-flex align-end padding-cols">
          <div class="mr-2 title-lable">Tuổi:</div>
          <div class="content-pchung">{{ form.tuoi }}</div>
        </v-col>

        <v-col xl="3" lg="3" md="5" sm="6" class="d-flex align-end padding-cols">
          <div class="mr-4 title-lable">Giới tính:</div>
          <el-radio-group row v-model="form.gioiTinh" style="padding-bottom: 6px">
            <el-radio :label="1">Nam</el-radio>
            <el-radio :label="2">Nữ</el-radio>
          </el-radio-group>
        </v-col>
        <v-col xl="3" lg="3" md="3" sm="6" class="d-flex align-end padding-cols">
          <div class="mr-2 pt-4 title-lable">Nghề nghiệp:</div>
          <div class="content-pchung">
            {{ form.ngheNghiep ? form.ngheNghiep.tenNn : "" }}
          </div>
        </v-col>
        <v-col xl="6" lg="6" md="4" sm="6" class="d-flex align-end padding-cols">
          <div class="mr-2 pt-4 title-lable">Ngoại Kiều:</div>
          <div class="content-pchung">
            {{ form.quocGia ? form.quocGia.tenQg : "" }}
          </div>
        </v-col>
        <!-- <v-col xl="6" lg="6" md="5" sm="12" class="d-flex align-end padding-cols">
            <div class="mr-2 pt-4 title-lable">Họ tên bố:</div>
            <div class="content-pchung">{{ form.hoTenCha }}</div>
          </v-col>
          <v-col xl="6" lg="6" md="5" sm="12" class="d-flex align-end padding-cols">
            <div class="mr-2 pt-4 title-lable">Họ tên mẹ:</div>
            <div class="content-pchung">{{ form.hoTenMe }}</div>
          </v-col>
          <v-col xl="6" lg="6" md="5" sm="12" class="d-flex align-end padding-cols">
            <div class="mr-2 pt-4 title-lable">Trình độ HV của bố:</div>
            <div class="content-pchung">{{ form.trinhDoVHBo }}</div>
          </v-col>
          <v-col xl="6" lg="6" md="5" sm="12" class="d-flex align-end padding-cols">
            <div class="mr-2 pt-4 title-lable">Trình độ HV của mẹ:</div>
            <div class="content-pchung">{{ form.trinhDoHVMe }}</div>
          </v-col>
          <v-col xl="6" lg="6" md="5" sm="12" class="d-flex align-end padding-cols">
            <div class="mr-2 pt-4 title-lable">Nghề nghiệp của bố:</div>
            <div class="content-pchung">{{ form.maNgheNghiepBo }}</div>
          </v-col>
          <v-col xl="6" lg="6" md="5" sm="12" class="d-flex align-end padding-cols">
            <div class="mr-2 pt-4 title-lable">Nghề nghiệp của mẹ:</div>
            <div class="content-pchung">{{ form.maNgheNghiepMe }}</div>
          </v-col> -->
        <v-col xl="6" lg="6" md="7" sm="12" class="d-flex align-end padding-cols">
          <div class="mr-2 title-lable">Đối tượng:</div>
          <el-radio-group row hide-details v-model="form.doiTuong.maDt" style="padding-bottom: 6px"
            @change="thayDoiDoiTuong()">
            <el-radio label="1">BHXH</el-radio>
            <el-radio label="2">Thu phí</el-radio>
            <el-radio label="3">Miễn</el-radio>
            <el-radio label="4">Khác</el-radio>
          </el-radio-group>
        </v-col>
        <v-col xl="3" lg="3" md="5" sm="6" class="d-flex align-end padding-cols">
          <div class="mr-2 pt-4 title-lable">Số thẻ BHYT:</div>
          <div class="content-pchung">{{ form.soTheBhyt }}</div>
        </v-col>

        <v-col xl="3" lg="3" md="7" sm="6" class="d-flex align-end padding-cols">

          <div class="mr-2 pt-4 title-lable">Giá trị thẻ BHYT từ:</div>
          <div class="content-pchung">
            {{
              form.gtbhyttn
                ? new Date(form.gtbhyttn).toLocaleDateString("en-GB")
                : ""
            }}
          </div>
        </v-col>
        <v-col xl="3" lg="3" md="7" sm="6" class="d-flex align-end padding-cols">
          <div class="mr-2 pt-4 title-lable">Giá trị thẻ BHYT đến:</div>
          <div class="content-pchung">
            {{
              form.gtbhytdn
                ? new Date(form.gtbhytdn).toLocaleDateString("en-GB")
                : ""
            }}
          </div>
        </v-col>

        <v-col xl="6" lg="6" md="8" sm="7" class="d-flex align-end padding-cols">
          <div class="mr-2 pt-4 title-lable">
            Họ tên, địa chỉ người nhà khi cần báo tin:
          </div>
          <div class="content-pchung">{{ form.lienHe }}</div>
        </v-col>
        <v-col xl="3" lg="3" md="4" sm="5" class="d-flex align-end padding-cols">
          <div class="mr-2 pt-4 title-lable">Số điện thoại:</div>
          <div class="content-pchung">{{ form.soDienThoai }}</div>
        </v-col>
        <v-col xl="9" lg="9" md="12" sm="12" class="d-flex align-end padding-cols">
          <div class="mr-2 pt-4 title-lable">Địa chỉ hiện tại:
          </div>
          <div class="content-pchung">{{ diaChi }}</div>
        </v-col>
        <v-col
          xl="12"
          lg="12"
          md="12"
          sm="12"
          class="d-flex align-end padding-cols"
        >
          <div class="mr-2 pt-4 title-lable">Đến khám bệnh lúc:</div>
          <div class="content-pchung">  {{
                        new Date(ngayVaoVienvv).toLocaleString("en-GB") 
                    }}</div>
        </v-col>
        <v-col xl="12" lg="12" md="12" sm="12" class="d-flex align-end padding-cols">
          <div class="mr-2 pt-4 title-lable">Chẩn đoán của nơi giới thiệu:
          </div>
          <div class="content-pchung">{{ ChuanDoanNoiGT  }}</div>
        </v-col>
       
      </v-row>
    </div>
  </div>
</template>

<script>
import { getDetailBenhAn } from "@/api/benh-an.js";
export default {
  data: () => ({
    form: {
      doiTuong: {},
      gioiTinh: "",
      ChuanDoanNoiGT:null,
      ngayVaoVienvv:null,
    },
    diaChi: "",
  }),
  mounted() {
    this.getThongTinChung();

  },
  watch: {
    form: {
      handler(val) {
        this.$emit('get-thongtinbenhnhan', val)
      },
      deep: true
    },
  },
  methods: {
    thayDoiDoiTuong() {
      this.form.gtbhytdn = null
      this.form.maDt = this.form.doiTuong.maDt;
      this.$emit("get-thongtinbenhnhan", this.form);
    },
    async getThongTinChung() {
      let res = null;
      const id = window.location.href.split("/").at(-1);
      res = await getDetailBenhAn(id);
      this.form = res.data.benhNhan;
      this.ngayVaoVienvv = res.data.ngayVv;
      this.ChuanDoanNoiGT = res.data.tenBenhKemVv1;
      this.getDiaChi();
    },
    getDiaChi() {
      this.diaChi = `${this.form.soNha ? (this.form.soNha) : ''} ${this.form.thon ? (',' + this.form.thon) : ""} ${this.form.phuongXa ? (this.form.phuongXa.tenPxa ? (',' + this.form.phuongXa.tenPxa) : "") : ''
        }  ${this.form.quanHuyen ? (this.form.quanHuyen.tenQh ? (',' + this.form.quanHuyen.tenQh) : "") : ''}  ${this.form.tinh ? (this.form.tinh.tenTinh ? (',' + this.form.tinh.tenTinh) : "") : ''
        } ${this.form.quocGia ? (this.form.quocGia.tenQgtenQg ? (',' + this.form.quocGia.tenQg) : "") : ''} `;
    },
  },
};
</script>

<style scoped>
.padding-cols {
  padding-bottom: 0px !important;
  padding-top: 0px !important;
}

.title-lable {
  font-weight: 500;
}

.content-pchung {
  border-bottom: 1px solid #cacfd2;
  widows: 100%;
  flex: 1;
}
</style>