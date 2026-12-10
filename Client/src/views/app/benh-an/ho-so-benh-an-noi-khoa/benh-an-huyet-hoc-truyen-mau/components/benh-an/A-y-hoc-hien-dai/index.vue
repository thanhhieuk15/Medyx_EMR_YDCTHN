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
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tinh thần của người bệnh:">
            <el-input
              v-model="form.tinhThanNguoiBenh"
              type="textarea"
              rows="4"
            ></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Hình dáng tư thế: ">
            <el-input v-model="form.hinhDangTuThe" type="textarea" rows="4"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Da, niêm mạc: ">
            <el-input v-model="form.daNiemMac" type="textarea" rows="4"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Triệu chứng xuất huyết (mô tả chi tiết):  ">
            <el-input
              v-model="form.trieuChunngXuatHuyet"
              type="textarea"
              rows="4"
            ></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Hệ thống lông, tóc, móng">
            <el-input v-model="form.heThong" type="textarea" rows="4"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Triệu chứng phù">
            <el-input v-model="form.trieuChungPhu" type="textarea" rows="4"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tuyến giáp: ">
            <el-input v-model="form.tuyenGiap" type="textarea" rows="4"></el-input>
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
          <el-form-item label="Gan: Kích thước">
            <el-input v-model="form.kichThuocGan" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Mật độ">
            <el-input v-model="form.matDoGan" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Bờ">
            <el-input v-model="form.boGan" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Mặt gan">
            <el-input v-model="form.matGan" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Đau">
            <el-input v-model="form.dauGan" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Lách: Kích thước">
            <el-input v-model="form.kichThuocLach" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Mật độ">
            <el-input v-model="form.matDoLach" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Bờ">
            <el-input v-model="form.boLach" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Mặt gan">
            <el-input v-model="form.matGanLach" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Đau">
            <el-input v-model="form.dauLach" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Hạch: Vị trí:">
            <el-input v-model="form.viTriHach" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Kích thước:">
            <el-input v-model="form.kichThuocHach" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Số lượng:">
            <el-input v-model="form.soLuong" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Độ di động:">
            <el-input v-model="form.doDiDong" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Đau">
            <el-input v-model="form.dauHach" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Thần kinh:">
            <el-input v-model="form.thanKinh" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tim mạch:">
            <el-input v-model="form.timMach" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Hô hấp:">
            <el-input v-model="form.hoHap" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tiêu hóa:">
            <el-input v-model="form.tieuHoa" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tiết niệu">
            <el-input v-model="form.thanTnieuSduc" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Khác:">
            <el-input v-model="form.noiTietDd" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols mt-4">
          <el-form-item label="3.Các xét nghiệm cận lâm sàng cần làm:"></el-form-item>
          <div style="font-style: italic; line-height: 8px" class="pb-4">Huyết học</div>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Huyết đồ:">
            <el-input v-model="form.huyetDo" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tuỷ đồ">
            <el-input v-model="form.tuyDo" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Sinh thiết tuỷ">
            <el-input v-model="form.sinhThietTuy" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Sinh thiết hạch">
            <el-input v-model="form.sinhThietHach" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Đông máu toàn bộ ">
            <el-input v-model="form.dongMauToanBo" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Định lượng yếu tố đông máu">
            <el-input v-model="form.dhytDongMau" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Điện di HST">
            <el-input v-model="form.dienDiHST" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Nhiễm sắc thể">
            <el-input v-model="form.nhiemSacThe" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols mt-4">
          <el-form-item
            label="Truyền máu"
            style="font-style: italic; line-height: 8px"
          ></el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Nhóm máu">
            <el-input v-model="form.nhomMau" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Coombs test">
            <el-input v-model="form.coombsTest" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Kháng thể bất thường">
            <el-input v-model="form.khangTheBatThuong" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols mt-4">
          <el-form-item
            label="Các xét nghiệm liên quan"
            style="font-style: italic; line-height: 8px"
          ></el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Sinh hoá">
            <el-input v-model="form.sinhHoa" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="GPB">
            <el-input v-model="form.gpb" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Vi sinh">
            <el-input v-model="form.viSinh" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="X quang">
            <el-input v-model="form.xQuang" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Các xét nghiệm khác">
            <el-input v-model="form.canLamSang" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="4. Tóm tắt bệnh án">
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
        <v-col cols="3" class="padding-cols">
          <el-form-item label="1.	Khối hồng cầu:">
            <el-input
              v-model="form.khoiHongCau"
              type="text"
              size="small"
              style="width: 100%"
            ></el-input
          ></el-form-item>
        </v-col>
        <v-col cols="3" class="padding-cols">
          <el-form-item label="2.	Hồng cầu rửa">
            <el-input
              v-model="form.hongCauRua"
              type="text"
              size="small"
              style="width: 100%"
            ></el-input
          ></el-form-item>
        </v-col>
        <v-col cols="3" class="padding-cols">
          <el-form-item label="3.	Khối tiểu cầu">
            <el-input
              v-model="form.khoiTieuCau"
              type="text"
              size="small"
              style="width: 100%"
            ></el-input
          ></el-form-item>
        </v-col>
        <v-col cols="3" class="padding-cols">
          <el-form-item label="4.	Khối bạch cầu hạt">
            <el-input
              v-model="form.khoiBachCauHat"
              type="text"
              size="small"
              style="width: 100%"
            ></el-input
          ></el-form-item>
        </v-col>
        <v-col cols="3" class="padding-cols">
          <el-form-item label="5.	Huyết tương:">
            <el-input
              v-model="form.huyetTuong"
              type="text"
              size="small"
              style="width: 100%"
            ></el-input
          ></el-form-item>
        </v-col>
        <v-col cols="3" class="padding-cols">
          <el-form-item label="6.	Huyết tương tươi đông lạnh:">
            <el-input
              v-model="form.huyetTTDongLanh"
              type="text"
              size="small"
              style="width: 100%"
            ></el-input
          ></el-form-item>
        </v-col>
        <v-col cols="3" class="padding-cols">
          <el-form-item label="7.	Tủa VIII:">
            <el-input
              v-model="form.tua"
              type="text"
              size="small"
              style="width: 100%"
            ></el-input
          ></el-form-item>
        </v-col>
        <v-col cols="3" class="padding-cols">
          <el-form-item label="8.	Truyền máu toàn phần:">
            <el-input
              v-model="form.truyenMauToanPhan"
              type="text"
              size="small"
              style="width: 100%"
            ></el-input
          ></el-form-item>
        </v-col>
        <v-col cols="4">
          <el-form-item label=" Các phản ứng khi truyền máu">
            <el-radio-group v-model="form.cacPhanUngTruyenMau" style="width: 100%">
              <el-radio :label="1">Có</el-radio>
              <el-radio :label="2">Không</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>

        <v-col cols="8" class="padding-cols">
          <el-form-item label="Loại">
            <br />
            <el-checkbox
              @change="setModelFormCheckboxTruyenMau(phanUngTruyenMau)"
              v-for="(item, index) in phanUngTruyenMau"
              :key="index"
              v-model="item.checkbox"
              >{{ item.ten }}
            </el-checkbox>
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
  getBenhAnHuyetHocTruyenMau,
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
        tinhThanNguoiBenh: null,
        hinhDangTuThe: null,
        daNiemMac: null,
        trieuChunngXuatHuyet: null,
        heThong: null,
        trieuChungPhu: null,
        tuyenGiap: null,
        kichThuocGan: null,
        matDoGan: null,
        boGan: null,
        matGan: null,
        dauGan: null,
        kichThuocLach: null,
        matDoLach: null,
        boLach: null,
        matGanLach: null,
        dauLach: null,
        viTriHach: null,
        kichThuocHach: null,
        soLuong: null,
        doDiDong: null,
        dauHach: null,
        huyetDo: null,
        tuyDo: null,
        sinhThietTuy: null,
        sinhThietHach: null,
        dongMauToanBo: null,
        dhytDongMau: null,
        dienDiHST: null,
        nhiemSacThe: null,
        nhomMau: null,
        coombsTest: null,
        khangTheBatThuong: null,
        sinhHoa: null,
        gpb: null,
        viSinh: null,
        xQuang: null,
        timMach: null,
        cacPhanUngTM: null,
        khoiHongCau: null,
        hongCauRua: null,
        khoiTieuCau: null,
        khoiBachCauHat: null,
        huyetTuong: null,
        huyetTTDongLanh: null,
        tua: null,
        truyenMauToanPhan: null,
        cacPhanUngTruyenMau: null,
        benhSu: null,
        spO2: null,
        bmi: null,
        vaoNgayThu: null,
        canLamSang: null,
        canNang: null,
        canNangNhi:null,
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
      phanUngTruyenMau: [
        { ten: "Mẩn ngứa", checkbox: false },
        { ten: "Sốt rét run", checkbox: false },
        { ten: "Choáng phản vệ", checkbox: false },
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
    // "form.canNang": function (val) {
    //   if (val && this.form.chieuCao) {
    //     this.form.bmi = (
    //       val /
    //       ((this.form.chieuCao / 100) * (this.form.chieuCao / 100))
    //     ).toFixed(2);
    //   }
    // },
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
      data = await getBenhAnHuyetHocTruyenMau(id, { getModelNull: true });
      console.log(data.data);

      for (let key in this.form) {
        if (data && data.data && data.data.hasOwnProperty(key)) {
          this.form[key] = data.data[key];
        }
      }
      data = await getSelectBox({ MaParent: "218" });
      this.phanUngTruyenMau = this.setCheckbox(this.form.cacPhanUngTM, data.data);
      data = await getTienSuBenh(id, { getModelNull: true });
      for (let key in this.form) {
        if (data && data.data && data.data.hasOwnProperty(key)) {
         if (key == "canNang") {
            this.form.canNangNhi = data.data[key];
          }else{
            this.form[key] = data.data[key];
          }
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
    setModelFormCheckboxTruyenMau(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.cacPhanUngTM = ma;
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
