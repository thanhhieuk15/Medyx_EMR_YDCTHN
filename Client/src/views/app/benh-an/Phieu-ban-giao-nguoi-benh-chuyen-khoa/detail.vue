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
                  ? "Chi tiết phiếu bàn gia người bệnh chuyển khoa"
                  : "Thêm mới phiếu bàn gia người bệnh chuyển khoa"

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
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Danh cho">
              <el-select size="mini" style="width: 100%" v-model="form.loaiPhieu" @change="handleLoaiChange">
                <el-option label="Bác sĩ" :value="1" />
                <el-option label="Điều dưỡng" :value="2" />
              </el-select>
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
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Mã phiếu bàn giao">
              <el-input v-model="form.maPhieuBG" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Ngày bàn giao">
              <el-date-picker v-model="form.ngayBanGiao" type="datetime" size="small" placeholder="dd/mm/yyyy hh:mm"
                style="width: 100%" format="dd/MM/yyyy HH:mm" value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Người bàn giao">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.nguoiGiao" :label="(item) =>
                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                " keyValue="maNv" :apiFunc="getDanhDSNhanVien" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Người nhận">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.nguoiNhan" :label="(item) =>
                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                " keyValue="maNv" :apiFunc="getDanhDSNhanVien" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="12" sm="12" class="padding-cols">
            <el-form-item label="Lý do nhập viện">
              <el-input v-model="form.lyDoVV" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="12" sm="12" class="padding-cols">
            <el-form-item label="Lý do chuyển">
              <el-input v-model="form.lyDoChuyen" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="12" sm="12" class="padding-cols">
            <el-form-item label="Chẩn đoán">
              <base-select-async v-model="form.chanDoan" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                keyValue="maBenh" :apiFunc="getChanDoanBenh" clearable placeholder="" style="width: 100%" size="small">
              </base-select-async>
            </el-form-item>
          </v-col>
          <v-row v-show="form.loaiPhieu == 1" style="margin:0 !important">

            <v-col cols="12" sm="12" class="padding-cols">
              <el-form-item label="Diễn biến bệnh">
                <el-input v-model="form.dienBienBenh" size="small" type="text"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="12" sm="12" class="padding-cols">
              <el-form-item label="Đã can thiệp">
                <el-input v-model="form.daCanThiep" size="small" type="text"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="12" sm="12" class="padding-cols">
              <el-form-item label="Tình trạng hiện tại">
                <el-input v-model="form.tinhTrangHienTai" size="small" type="text"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="12" sm="12" class="padding-cols">
              <el-form-item label="Kế hoạch điều trị tiếp theo">
                <el-input v-model="form.khdtTiep" size="small" type="text"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols">
              <el-form-item label="Khoa bàn giao">
                <base-select-async v-model="form.khoaBG" placeholder="Tìm kiếm theo khoa điều trị"
                  @get-item="getItemKhoaChamSoc" :label="(item) => `${item.maKhoa} - ${item.tenKhoa}`" keyValue="maKhoa"
                  :apiFunc="getKhoaBanGiao" style="width: 100%" size="small">
                </base-select-async>
              </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols">
              <el-form-item label="Khoa nhận">
                <base-select-async v-model="form.khoaNhan" placeholder="Tìm kiếm theo khoa điều trị"
                  @get-item="getItemKhoaChamSoc" :label="(item) => `${item.maKhoa} - ${item.tenKhoa}`" keyValue="maKhoa"
                  :apiFunc="getKhoaNhan" style="width: 100%" size="small">
                </base-select-async>
              </el-form-item>
            </v-col>
          </v-row>
          <v-row v-show="form.loaiPhieu == 2" style="margin:0 !important">
            <v-col cols="4" sm="4" class="padding-cols">
              <el-form-item label="Bác sĩ chỉ định chuyển">
                <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.bscdChuyen" :label="(item) =>
                  `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                  " keyValue="maNv" :apiFunc="getDanhDSNhanVien" style="width: 100%" size="small"></base-select-async>
              </el-form-item>
            </v-col>
            <v-col cols="4" sm="4" class="padding-cols">
              <el-form-item label="Chuyển từ">
                <el-input v-model="form.chuyenTu" size="small" type="text"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="4" sm="4" class="padding-cols">
              <el-form-item label="Đến từ">
                <el-input v-model="form.chuyenDen" size="small" type="text"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="12" sm="12" class="padding-cols">
              <el-form-item label="Chuyển theo yêu cầu của người bệnh/thân nhân">
                <el-checkbox type="checkbox" v-model="form.chuyenTheoYC" :true-value="true"
                  :false-value="false"></el-checkbox> </el-form-item>
            </v-col>
            <v-col cols="12" sm="12" class="padding-cols">
              <el-form-item label="Tình trạng người bệnh">
                <el-checkbox @change="setModelFormCheckbox(TinhTrangNguoiBenh)"
                  v-for="(item, index) in TinhTrangNguoiBenh" :key="index" v-model="item.checkbox">{{ item.ten }}
                </el-checkbox>
              </el-form-item>
            </v-col>
            <v-col cols="12" sm="12" class="padding-cols">
              <el-form-item label="Mức độ tỉnh táo">
                <el-checkbox @change="setModelFormCheckboxTinhTao(MucDoTinhTao)" v-for="(item, index) in MucDoTinhTao"
                  :key="index" v-model="item.checkbox">{{ item.ten }}
                </el-checkbox>
              </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
              <el-form-item label="Đau">
                <el-checkbox type="checkbox" v-model="form.dau" :true-value="true" :false-value="false"></el-checkbox>
              </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols">
              <el-form-item label="Thang điểm đau">
                <el-input type="number" v-model="form.diemDau" size="mini" controls-position="right"
                  style="width: 100%"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
              <el-form-item label="Nguy cơ té ngã">
                <el-checkbox type="checkbox" v-model="form.nga" :true-value="true" :false-value="false"></el-checkbox>
              </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols">
              <el-form-item label="Thang điểm nguy cơ té ngã">
                <el-input type="number" v-model="form.diemNga" size="mini" controls-position="right"
                  style="width: 100%"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="4" sm="4" class="padding-cols">
              <el-form-item label="Nhiệt độ">
                <el-input type="number" v-model="form.nhietDo" size="mini" :step="0.01" controls-position="right"
                  style="width: 100%"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="4" sm="4" class="padding-cols">
              <el-form-item label="Mạch">
                <el-input type="number" v-model="form.mach" size="mini" controls-position="right"
                  style="width: 100%"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="4" sm="4" class="padding-cols">
              <el-form-item label="Huyết áp">
                <el-input v-model="form.huyetAp" size="mini" style="width: 100%"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="4" sm="4" class="padding-cols">
              <el-form-item label="Nhịp thở (lần/phút):">
                <el-input type="number" v-model="form.nhipTho" size="mini" controls-position="right"
                  style="width: 100%">
                </el-input>
              </el-form-item>
            </v-col>
            <v-col cols="4" sm="4" class="padding-cols">
              <el-form-item label="SpO2">
                <el-input type="number" v-model="form.spO2" size="mini" controls-position="right" style="width: 100%">
                </el-input> </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
              <el-form-item label="Dị ứng">
                <el-checkbox v-model="form.diUng" :true-label="true" :false-label="false"></el-checkbox> </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols">
              <el-form-item label="Có, ghi rõ:">
                <el-input v-model="form.coDiUng" type="text" size="small" style="width: 100%"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="4" sm="4" class="padding-cols stylecheckbox">
              <el-form-item label="Đường truyền tĩnh mạch ngoại biên">
                <el-checkbox type="checkbox" v-model="form.duongTruyenTMNB" :true-value="true"
                  :false-value="false"></el-checkbox> </el-form-item>
            </v-col>
            <v-col cols="4" sm="4" class="padding-cols">
              <el-form-item label="Nơi đặt">
                <el-input v-model="form.noiDatTMNB" type="text" size="small" style="width: 100%"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="4" sm="4" class="padding-cols">
              <el-form-item label="Ngày đặt">
                <el-date-picker v-model="form.ngayDatTMNB" type="datetime" size="small" placeholder="dd/mm/yyyy hh:mm"
                  style="width: 100%" format="dd/MM/yyyy HH:mm" value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
              </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
              <el-form-item label="Đường truyền tĩnh mạch trung tâm">
                <el-checkbox type="checkbox" v-model="form.duongTruyenTMTT" :true-value="true"
                  :false-value="false"></el-checkbox> </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols">
              <el-form-item label="Ngày đặt">
                <el-date-picker v-model="form.ngayDatTMTT" type="datetime" size="small" placeholder="dd/mm/yyyy hh:mm"
                  style="width: 100%" format="dd/MM/yyyy HH:mm" value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
              </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
              <el-form-item label="Đường truyền động mạch ">
                <el-checkbox type="checkbox" v-model="form.duongTruyenDM" :true-value="true"
                  :false-value="false"></el-checkbox> </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols">
              <el-form-item label="Ngày đặt">
                <el-date-picker v-model="form.ngayDatDM" type="datetime" size="small" placeholder="dd/mm/yyyy hh:mm"
                  style="width: 100%" format="dd/MM/yyyy HH:mm" value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
              </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
              <el-form-item label="Ống thông tiểu">
                <el-checkbox type="checkbox" v-model="form.ongThongTieu" :true-value="true"
                  :false-value="false"></el-checkbox> </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols">
              <el-form-item label="Ngày đặt">
                <el-date-picker v-model="form.ngayDatOngTT" type="datetime" size="small" placeholder="dd/mm/yyyy hh:mm"
                  style="width: 100%" format="dd/MM/yyyy HH:mm" value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
              </el-form-item>
            </v-col>
            <v-col cols="4" sm="4" class="padding-cols stylecheckbox">
              <el-form-item label="Dẫn lưu">
                <el-checkbox type="checkbox" v-model="form.danLuu" :true-value="true"
                  :false-value="false"></el-checkbox> </el-form-item>
            </v-col>
            <v-col cols="4" sm="4" class="padding-cols">
              <el-form-item label="Nơi đặt 1">
                <el-input v-model="form.noiDatDL1" size="small" type="text"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="4" sm="4" class="padding-cols">
              <el-form-item label="Nơi đặt 2">
                <el-input v-model="form.noiDatDL2" size="small" type="text"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="12" sm="12" class="padding-cols">
              <el-form-item label="Khác">
                <el-input v-model="form.khac" size="small" type="text"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
              <el-form-item label="Liều thở Oxy">
                <el-checkbox type="checkbox" v-model="form.oxy" :true-value="true" :false-value="false">
                </el-checkbox></el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols">
              <el-form-item label="Ghi rõ">
                <el-input v-model="form.lieuOxy" size="small" type="text"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
              <div style="font-weight: 500">Da:</div>
              <el-form-item label="Vét loét do tỳ đè">
                <el-checkbox type="checkbox" v-model="form.loet" :true-value="true" :false-value="false"></el-checkbox>
              </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols">
              <el-form-item label="Ghi rõ">
                <el-input v-model="form.ghiLoet" size="small" type="text"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
              <el-form-item label="Băng vết thương">
                <el-checkbox type="checkbox" v-model="form.bang" :true-value="true" :false-value="false"></el-checkbox>
              </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols">
              <el-form-item label="Ghi rõ">
                <el-input v-model="form.ghiBang" size="small" type="text"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="12" sm="12" class="padding-cols">
              <el-form-item label="Ngày cắt chỉ">
                <el-date-picker v-model="form.ngayCatChi" type="datetime" size="small" placeholder="dd/mm/yyyy hh:mm"
                  style="width: 100%" format="dd/MM/yyyy HH:mm" value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
              </el-form-item>
            </v-col>
            <v-col cols="12" sm="12" class="padding-cols">
              <el-form-item label="Dinh dưỡng">
                <el-checkbox @change="setModelFormCheckboxDinhDuong(DinhDuong)" v-for="(item, index) in DinhDuong"
                  :key="index" v-model="item.checkbox">{{
                    item.ten }}
                </el-checkbox>
              </el-form-item>
            </v-col>
            <v-col cols="12" sm="12" class="padding-cols">
              <el-form-item label="">
                <el-input v-model="form.cheDoAn" size="small" type="text"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="12" sm="12" class="padding-cols">
              <el-form-item label="Vận động">
                <el-checkbox @change="setModelFormCheckboxVanDong(VanDongBNCK)" v-for="(item, index) in VanDongBNCK"
                  :key="index" v-model="item.checkbox">{{
                    item.ten }}
                </el-checkbox>
              </el-form-item>
            </v-col>
            <v-col cols="12" sm="12" class="padding-cols">
              <el-form-item label="Bài tiết">
                <el-checkbox @change="setModelFormCheckboxBaiTiet(BaiTiet)" v-for="(item, index) in BaiTiet"
                  :key="index" v-model="item.checkbox">{{
                    item.ten }}
                </el-checkbox>
              </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
              <el-form-item label="Đã điều trị thuốc trong ngày ">
                <el-checkbox type="checkbox" v-model="form.thuocTrongNgay" :true-value="true"
                  :false-value="false"></el-checkbox>
              </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols">
              <el-form-item label="Lúc">
                <el-input v-model="form.gioThuocTN" size="small" type="time" format="HH:mm"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
              <el-form-item label="Cần sử dụng thuốc tiếp">
                <el-checkbox type="checkbox" v-model="form.thuocDungTiep" :true-value="true"
                  :false-value="false"></el-checkbox>
              </el-form-item>
            </v-col>
            <v-col cols="6" sm="6" class="padding-cols">
              <el-form-item label="Lúc">
                <el-input v-model="form.gioThuocDungTiep" size="small" type="time" format="HH:mm" />
              </el-form-item>
            </v-col>
            <v-col cols="12" sm="12" class="padding-cols">
              <el-form-item label="Tài liệu bàn giao">
                <el-checkbox @change="setModelFormCheckboxTaiLieu(TaiLieuBanGiao)"
                  v-for="(item, index) in TaiLieuBanGiao" :key="index" v-model="item.checkbox">{{ item.ten }}
                </el-checkbox>
              </el-form-item>
            </v-col>
          </v-row>

        </v-row>

      </el-form>
    </div>
  </app-wrapper>
</template>
<script>
import { getNhanVien } from "@/api/phieu-kham-benh-vao-vien";
import * as khoa from "@/api/khoa.js";
import * as apiKhoaDT from "@/api/khoa-dieu-tri.js";
import { detail, update, GetDMKetQuaTTDD } from "@/api/phieu-ban-giao";
import { getSelectBox } from '@/api/danh-muc.js';
import { getDichVu, GetMaGayMe } from "@/api/danh-muc";
import * as apiBenhTat from "@/api/benh-tat.js";
import {
  chiTietToBenhAn,
} from "@/api/benh-an.js";
export default {
  props: ["id", "stt", "maPhieuBG"],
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
        maPhieuBG: null,
        loaiPhieu: null,
        lyDoChuyen: null,
        lyDoVV: null,
        dienBienBenh: null,
        chanDoan: null,
        daCanThiep: null,
        tinhTrangHienTai: null,
        khdtTiep: null,
        ngayBanGiao: null,
        khoaBG: null,
        khoaNhan: null,
        nguoiGiao: null,
        nguoiNhan: null,
        bscdChuyen: null,
        chuyenTu: null,
        chuyenDen: null,
        chuyenTheoYC: null,
        tinhTrangBN: null,
        tinhTao: null,
        dau: null,
        diemDau: null,
        nga: null,
        diemNga: null,
        nhietDo: null,
        mach: null,
        huyetAp: null,
        nhipTho: null,
        diUng: null,
        coDiUng: null,
        spO2: null,
        duongTruyenTMNB: null,
        noiDatTMNB: null,
        ngayDatTMNB: null,
        duongTruyenTMTT: null,
        ngayDatTMTT: null,
        duongTruyenDM: null,
        ngayDatDM: null,
        ongThongTieu: null,
        ngayDatOngTT: null,
        danLuu: null,
        noiDatDL1: null,
        noiDatDL2: null,
        khac: null,
        loet: null,
        ghiLoet: null,
        bang: null,
        ghiBang: null,
        ngayCatChi: null,
        dinhDuong: null,
        cheDoAn: null,
        vanDong: null,
        baiTiet: null,
        thuocTrongNgay: null,
        gioThuocTN: null,
        thuocDungTiep: null,
        gioThuocDungTiep: null,
        taiLieuBG: null,
        oxy: null,
        lieuOxy: null,
      },
      dialogVisible: false,
      formDataBa: null,
      rules: {
        sttKhoa: [
          { required: true, message: "Phải chọn khoa", trigger: "change" },
        ],

      },
      TinhTrangNguoiBenh: [
        { ten: "Tốt", checkbox: false },
        { ten: "Nhẹ", checkbox: false },
        { ten: "Nặng", checkbox: false },
        { ten: "Dị ứng", checkbox: false },
        { ten: "Rượu", checkbox: false },
        { ten: "Ma túy", checkbox: false },
        { ten: "Thuốc lá", checkbox: false },
        { ten: "Khác", checkbox: false }
      ],
      MucDoTinhTao: [
        { ten: "Tỉnh táo", checkbox: false },
        { ten: "Buồn ngủ/ngủ gà", checkbox: false },
        { ten: "Kích động", checkbox: false },
        { ten: "Lú lẫn", checkbox: false },
        { ten: "Hôn mê", checkbox: false },

      ],
      DinhDuong: [
        { ten: "Nhịn ăn uống", checkbox: false },
        { ten: "Qua ống thông", checkbox: false },
        { ten: "Chế độ ăn", checkbox: false },

      ],
      VanDongBNCK: [
        { ten: "Không phụ thuộc", checkbox: false },
        { ten: "Xe lăn", checkbox: false },
        { ten: "Ngồi ghế", checkbox: false },
        { ten: "Nằm tuyệt đối tại giường", checkbox: false },

      ],
      BaiTiet: [
        { ten: "Tiểu có tự chủ", checkbox: false },
        { ten: "Tiểu không tự chủ", checkbox: false },
        { ten: "Quả lỗ bài tiết nhân tạo", checkbox: false },

      ],
      TaiLieuBanGiao: [
        { ten: "Hồ sơ bệnh án", checkbox: false },
        { ten: "Vật dụng cá nhân", checkbox: false },
        { ten: "Khác", checkbox: false },

      ],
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
    setCheckbox(model, checkBoxArray) {
      if (model) {
        let arrModel = model.split(",")
        arrModel = arrModel.map(item => item = item.trim())
        return checkBoxArray.map(item => {
          item.checkbox = false;
          if (arrModel.includes(item.ma)) {
            item.checkbox = true;
          }
          return item
        })
      }
      return checkBoxArray
    },
    setModelFormCheckbox(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach(item => {
        if (item.checkbox) {
          ma = ma + item.ma + ","
        }
      })
      this.form.tinhTrangBN = ma;
    },
    setModelFormCheckboxDinhDuong(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach(item => {
        if (item.checkbox) {
          ma = ma + item.ma + ","
        }
      })
      this.form.dinhDuong = ma;
    },
    setModelFormCheckboxTinhTao(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach(item => {
        if (item.checkbox) {
          ma = ma + item.ma + ","
        }
      })
      this.form.tinhTao = ma;
    },
    setModelFormCheckboxVanDong(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach(item => {
        if (item.checkbox) {
          ma = ma + item.ma + ","
        }
      })
      this.form.vanDong = ma;
    },
    setModelFormCheckboxBaiTiet(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach(item => {
        if (item.checkbox) {
          ma = ma + item.ma + ","
        }
      })
      this.form.baiTiet = ma;
    },
    setModelFormCheckboxTaiLieu(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach(item => {
        if (item.checkbox) {
          ma = ma + item.ma + ","
        }
      })
      this.form.taiLieuBG = ma;
    },
    getTenBenhChinhVv(item) {
      if (item) {
        this.form.benhChinh.tenBenh = item.tenBenh;
      }
      else {
        this.form.benhChinh.tenBenh = null
      }
    },
    async getChanDoanBenh(params) {
      return await apiBenhTat.index(params);
    },
    async getKhoaDieuTri(params) {
      return await apiKhoaDT.index(this.idba, params);
    },
    async getKhoaBanGiao(params) {
      return await khoa.index(params);
    },
    async getKhoaNhan(params) {
      return await khoa.index(params);
    },
    async getDanhDSNhanVien() {
      return await getNhanVien();

    },
    resetForm() {
      this.form = {
        idba: this.id,
        sttKhoa: this.sttKhoa,
        maPhieuBG: this.maPhieuBG,
        loaiPhieu: null,
        lyDoChuyen: null,
        lyDoVV: null,
        dienBienBenh: null,
        chanDoan: null,
        daCanThiep: null,
        tinhTrangHienTai: null,
        khdtTiep: null,
        ngayBanGiao: null,
        khoaBG: null,
        khoaNhan: null,
        nguoiGiao: null,
        nguoiNhan: null,
        bscdChuyen: null,
        chuyenTu: null,
        chuyenDen: null,
        chuyenTheoYC: null,
        tinhTrangBN: null,
        tinhTao: null,
        dau: null,
        diemDau: null,
        nga: null,
        diemNga: null,
        nhietDo: null,
        mach: null,
        huyetAp: null,
        nhipTho: null,
        diUng: null,
        coDiUng: null,
        spO2: null,
        duongTruyenTMNB: null,
        noiDatTMNB: null,
        ngayDatTMNB: null,
        duongTruyenTMTT: null,
        ngayDatTMTT: null,
        duongTruyenDM: null,
        ngayDatDM: null,
        ongThongTieu: null,
        ngayDatOngTT: null,
        danLuu: null,
        noiDatDL1: null,
        noiDatDL2: null,
        khac: null,
        loet: null,
        ghiLoet: null,
        bang: null,
        ghiBang: null,
        ngayCatChi: null,
        dinhDuong: null,
        cheDoAn: null,
        vanDong: null,
        baiTiet: null,
        thuocTrongNgay: null,
        gioThuocTN: null,
        thuocDungTiep: null,
        gioThuocDungTiep: null,
        taiLieuBG: null,
        oxy: null,
        lieuOxy: null,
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
        const maPhieuBG = window.location.href.split("/").at(-1);
        await update(this.id, this.stt, maPhieuBG, this.form)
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
      const maPhieuBG = window.location.href.split("/").at(-1);
      if (this.stt) {
        let data = await detail(this.id, this.stt, maPhieuBG);
        
        for (let key in this.form) {
          if (data && data.data && data.data.hasOwnProperty(key)) {
            this.form[key] = data.data[key];
          }
        }
        data = await getSelectBox({ MaParent: '249' });
        this.TinhTrangNguoiBenh = this.setCheckbox(this.form.tinhTrangBN, data.data)
        data = await getSelectBox({ MaParent: '250' });
        this.MucDoTinhTao = this.setCheckbox(this.form.tinhTao, data.data)
        data = await getSelectBox({ MaParent: '251' });
        this.DinhDuong = this.setCheckbox(this.form.dinhDuong, data.data)
        data = await getSelectBox({ MaParent: '252' });
        this.VanDongBNCK = this.setCheckbox(this.form.vanDong, data.data)
        data = await getSelectBox({ MaParent: '253' });
        this.BaiTiet = this.setCheckbox(this.form.baiTiet, data.data)
        data = await getSelectBox({ MaParent: '254' });
        this.TaiLieuBanGiao = this.setCheckbox(this.form.taiLieuBG, data.data)
      }


    },
    async handleSign() {
      const host = `${window.location.protocol}//${window.location.hostname}${window.location.port ? ":" + window.location.port : ""
        }`;

      try {
        this.isLoading2 = true
        const fileSignUrl = `${host}/api/benh-an-phieu-ban-giao-benh-nhan-chuyen-khoa/${this.id}/print-ba-file/${this.stt}_${this.form.maPhieuBG}.pdf`;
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

.stylecheckbox {
  margin-top: 30px;
}
</style>