<template>
    <div>
        <v-dialog v-model="show_dialog" scrollable max-width="1000px">
            <el-form :model="form" :rules="rules" ref="form">
                <v-card>
                    <v-card-title>Thêm Phiếu bàn giao người bệnh chuyển khoa</v-card-title>
                    <v-card-text class="mt-4">
                        <v-container>
                            <v-row class="">
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Danh cho">
                                        <el-select size="mini" style="width: 100%" v-model="form.loaiPhieu"
                                            @change="handleLoaiChange">
                                            <el-option label="Bác sĩ" :value="1" />
                                            <el-option label="Điều dưỡng" :value="2" />
                                        </el-select>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Khoa">
                                        <base-select-async v-model="form.sttKhoa"
                                            placeholder="Tìm kiếm theo stt khoa điều trị" @get-item="getItemKhoaChamSoc"
                                            :label="(item) => `${item.maKhoa} - ${item.khoa.tenKhoa}`" keyValue="stt"
                                            :apiFunc="getKhoaDieuTri" style="width: 100%" size="small">
                                        </base-select-async>
                                    </el-form-item>
                                </v-col>
                                <!-- <v-col cols="4" sm="4" class="padding-cols">
                                        <el-form-item label="Mã phiếu bàn giao">
                                            <el-input v-model="form.maPhieuBG" size="small" type="text"></el-input>
                                        </el-form-item>
                                    </v-col> -->
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Ngày bàn giao">
                                        <el-date-picker v-model="form.ngayBanGiao" type="datetime" size="small"
                                            placeholder="dd/mm/yyyy hh:mm" style="width: 100%" format="dd/MM/yyyy HH:mm"
                                            value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Người bàn giao">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.nguoiGiao"
                                            :label="(item) =>
                                                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                                " keyValue="maNv" :apiFunc="getDanhDSNhanVien" style="width: 100%"
                                            size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Người nhận">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.nguoiNhan"
                                            :label="(item) =>
                                                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                                " keyValue="maNv" :apiFunc="getDanhDSNhanVien" style="width: 100%"
                                            size="small"></base-select-async>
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
                                        <base-select-async v-model="form.chanDoan"
                                            :label="(item) => `${item.maBenh} - ${item.tenBenh}`" keyValue="maBenh"
                                            :apiFunc="getChanDoanBenh" clearable placeholder="" style="width: 100%"
                                            size="small">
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
                                            <el-input v-model="form.tinhTrangHienTai" size="small"
                                                type="text"></el-input>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="12" sm="12" class="padding-cols">
                                        <el-form-item label="Kế hoạch điều trị tiếp theo">
                                            <el-input v-model="form.khdtTiep" size="small" type="text"></el-input>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols">
                                        <el-form-item label="Khoa bàn giao">
                                            <base-select-async v-model="form.khoaBG"
                                                placeholder="Tìm kiếm theo khoa điều trị" @get-item="getItemKhoaChamSoc"
                                                :label="(item) => `${item.maKhoa} - ${item.tenKhoa}`" keyValue="maKhoa"
                                                :apiFunc="getKhoaBanGiao" style="width: 100%" size="small">
                                            </base-select-async>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols">
                                        <el-form-item label="Khoa nhận">
                                            <base-select-async v-model="form.khoaNhan"
                                                placeholder="Tìm kiếm theo khoa điều trị" @get-item="getItemKhoaChamSoc"
                                                :label="(item) => `${item.maKhoa} - ${item.tenKhoa}`" keyValue="maKhoa"
                                                :apiFunc="getKhoaNhan" style="width: 100%" size="small">
                                            </base-select-async>
                                        </el-form-item>
                                    </v-col>
                                </v-row>
                                <v-row v-show="form.loaiPhieu == 2" style="margin:0 !important">
                                    <v-col cols="4" sm="4" class="padding-cols">
                                        <el-form-item label="Bác sĩ chỉ định chuyển">
                                            <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.bscdChuyen"
                                                :label="(item) =>
                                                    `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                                    " keyValue="maNv" :apiFunc="getDanhDSNhanVien" style="width: 100%"
                                                size="small"></base-select-async>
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
                                                v-for="(item, index) in TinhTrangNguoiBenh" :key="index"
                                                v-model="item.checkbox">{{ item.ten }}
                                            </el-checkbox>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="12" sm="12" class="padding-cols">
                                        <el-form-item label="Mức độ tỉnh táo">
                                            <el-checkbox @change="setModelFormCheckboxTinhTao(MucDoTinhTao)"
                                                v-for="(item, index) in MucDoTinhTao" :key="index"
                                                v-model="item.checkbox">{{ item.ten }}
                                            </el-checkbox>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
                                        <el-form-item label="Đau">
                                            <el-checkbox type="checkbox" v-model="form.dau" :true-value="true"
                                                :false-value="false"></el-checkbox> </el-form-item>
                                    </v-col>
                                     <v-col cols="6" sm="6" class="padding-cols">
                                        <el-form-item label="Thang điểm đau">
                                            <el-input type="number" v-model="form.diemDau" size="mini" 
                                                controls-position="right" style="width: 100%"></el-input>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
                                        <el-form-item label="Nguy cơ té ngã">
                                            <el-checkbox type="checkbox" v-model="form.nga" :true-value="true"
                                                :false-value="false"></el-checkbox> </el-form-item>
                                    </v-col>
                                     <v-col cols="6" sm="6" class="padding-cols">
                                        <el-form-item label="Thang điểm nguy cơ té ngã">
                                            <el-input type="number" v-model="form.diemNga" size="mini" 
                                                controls-position="right" style="width: 100%"></el-input>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="4" sm="4" class="padding-cols">
                                        <el-form-item label="Nhiệt độ">
                                            <el-input type="number" v-model="form.nhietDo" size="mini" :step="0.01"
                                                controls-position="right" style="width: 100%"></el-input>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="4" sm="4" class="padding-cols">
                                        <el-form-item label="Mạch">
                                            <el-input type="number" v-model="form.mach" size="mini"
                                                controls-position="right" style="width: 100%"></el-input>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="4" sm="4" class="padding-cols">
                                        <el-form-item label="Huyết áp">
                                            <el-input v-model="form.huyetAp" size="mini" style="width: 100%"></el-input>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="4" sm="4" class="padding-cols">
                                        <el-form-item label="Nhịp thở (lần/phút):">
                                            <el-input type="number" v-model="form.nhipTho" size="mini"
                                                controls-position="right" style="width: 100%">
                                            </el-input>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="4" sm="4" class="padding-cols">
                                        <el-form-item label="SpO2">
                                            <el-input type="number" v-model="form.spO2" size="mini"
                                                controls-position="right" style="width: 100%">
                                            </el-input> </el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
                                        <el-form-item label="Dị ứng">
                                            <el-checkbox v-model="form.diUng" :true-label="true"
                                                :false-label="false"></el-checkbox> </el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols">
                                        <el-form-item label="Có, ghi rõ:">
                                            <el-input v-model="form.coDiUng" type="text" size="small"
                                                style="width: 100%"></el-input>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="4" sm="4" class="padding-cols stylecheckbox">
                                        <el-form-item label="Đường truyền tĩnh mạch ngoại biên">
                                            <el-checkbox type="checkbox" v-model="form.duongTruyenTMNB"
                                                :true-value="true" :false-value="false"></el-checkbox> </el-form-item>
                                    </v-col>
                                    <v-col cols="4" sm="4" class="padding-cols">
                                        <el-form-item label="Nơi đặt">
                                            <el-input v-model="form.noiDatTMNB" type="text" size="small"
                                                style="width: 100%"></el-input>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="4" sm="4" class="padding-cols">
                                        <el-form-item label="Ngày đặt">
                                            <el-date-picker v-model="form.ngayDatTMNB" type="datetime" size="small"
                                                placeholder="dd/mm/yyyy hh:mm" style="width: 100%"
                                                format="dd/MM/yyyy HH:mm"
                                                value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
                                        <el-form-item label="Đường truyền tĩnh mạch trung tâm">
                                            <el-checkbox type="checkbox" v-model="form.duongTruyenTMTT"
                                                :true-value="true" :false-value="false"></el-checkbox> </el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols">
                                        <el-form-item label="Ngày đặt">
                                            <el-date-picker v-model="form.ngayDatTMTT" type="datetime" size="small"
                                                placeholder="dd/mm/yyyy hh:mm" style="width: 100%"
                                                format="dd/MM/yyyy HH:mm"
                                                value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
                                        <el-form-item label="Đường truyền động mạch ">
                                            <el-checkbox type="checkbox" v-model="form.duongTruyenDM" :true-value="true"
                                                :false-value="false"></el-checkbox> </el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols">
                                        <el-form-item label="Ngày đặt">
                                            <el-date-picker v-model="form.ngayDatDM" type="datetime" size="small"
                                                placeholder="dd/mm/yyyy hh:mm" style="width: 100%"
                                                format="dd/MM/yyyy HH:mm"
                                                value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
                                        <el-form-item label="Ống thông tiểu">
                                            <el-checkbox type="checkbox" v-model="form.ongThongTieu" :true-value="true"
                                                :false-value="false"></el-checkbox> </el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols">
                                        <el-form-item label="Ngày đặt">
                                            <el-date-picker v-model="form.ngayDatOngTT" type="datetime" size="small"
                                                placeholder="dd/mm/yyyy hh:mm" style="width: 100%"
                                                format="dd/MM/yyyy HH:mm"
                                                value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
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
                                            <el-checkbox type="checkbox" v-model="form.oxy" :true-value="true"
                                                :false-value="false"> </el-checkbox></el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols">
                                        <el-form-item label="Ghi rõ">
                                            <el-input v-model="form.lieuOxy" size="small" type="text"></el-input>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
                                        <div style="font-weight: 500">Da:</div>
                                        <el-form-item label="Vét loét do tỳ đè">
                                            <el-checkbox type="checkbox" v-model="form.loet" :true-value="true"
                                                :false-value="false"></el-checkbox>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols">
                                        <el-form-item label="Ghi rõ">
                                            <el-input v-model="form.ghiLoet" size="small" type="text"></el-input>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
                                        <el-form-item label="Băng vết thương">
                                            <el-checkbox type="checkbox" v-model="form.bang" :true-value="true"
                                                :false-value="false"></el-checkbox>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols">
                                        <el-form-item label="Ghi rõ">
                                            <el-input v-model="form.ghiBang" size="small" type="text"></el-input>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="12" sm="12" class="padding-cols">
                                        <el-form-item label="Ngày cắt chỉ">
                                            <el-date-picker v-model="form.ngayCatChi" type="datetime" size="small"
                                                placeholder="dd/mm/yyyy hh:mm" style="width: 100%"
                                                format="dd/MM/yyyy HH:mm"
                                                value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="12" sm="12" class="padding-cols">
                                        <el-form-item label="Dinh dưỡng">
                                            <el-checkbox @change="setModelFormCheckboxDinhDuong(DinhDuong)"
                                                v-for="(item, index) in DinhDuong" :key="index"
                                                v-model="item.checkbox">{{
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
                                            <el-checkbox @change="setModelFormCheckboxVanDong(VanDongBNCK)"
                                                v-for="(item, index) in VanDongBNCK" :key="index" v-model="item.checkbox">{{
                                                    item.ten }}
                                            </el-checkbox>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="12" sm="12" class="padding-cols">
                                        <el-form-item label="Bài tiết">
                                            <el-checkbox @change="setModelFormCheckboxBaiTiet(BaiTiet)"
                                                v-for="(item, index) in BaiTiet" :key="index" v-model="item.checkbox">{{
                                                    item.ten }}
                                            </el-checkbox>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols stylecheckbox">
                                        <el-form-item label="Đã điều trị thuốc trong ngày ">
                                            <el-checkbox type="checkbox" v-model="form.thuocTrongNgay"
                                                :true-value="true" :false-value="false"></el-checkbox>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="6" sm="6" class="padding-cols">
                                        <el-form-item label="Lúc">
                                            <el-input v-model="form.gioThuocTN" size="small" type="time"  format="HH:mm"></el-input>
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
                                            <el-input v-model="form.gioThuocDungTiep" size="small" type="time"  format="HH:mm"/>
                                        </el-form-item>
                                    </v-col>
                                    <v-col cols="12" sm="12" class="padding-cols">
                                        <el-form-item label="Tài liệu bàn giao">
                                            <el-checkbox @change="setModelFormCheckboxTaiLieu(TaiLieuBanGiao)"
                                                v-for="(item, index) in TaiLieuBanGiao" :key="index"
                                                v-model="item.checkbox">{{ item.ten }}
                                            </el-checkbox>
                                        </el-form-item>
                                    </v-col>
                                </v-row>

                            </v-row>
                        </v-container>
                    </v-card-text>
                    <v-card-actions>
                        <v-spacer></v-spacer>
                        <v-btn color="blue darken-1" text @click="close()"> Hủy </v-btn>
                        <v-btn color="blue darken-1" text @click="save()"> {{ isEdit ? 'Cập nhật' : 'Lưu' }}</v-btn>
                    </v-card-actions>
                </v-card>
            </el-form>
        </v-dialog>
    </div>
</template>
<script>
import { getKhoa, getNhanVien } from "@/api/phieu-kham-benh-vao-vien";
import * as apiKhoaDT from "@/api/khoa-dieu-tri.js";
import * as khoa from "@/api/khoa.js";
import { store } from "@/api/phieu-ban-giao";
import { getSelectBox } from '@/api/danh-muc.js';
import * as apiBenhTat from "@/api/benh-tat.js";
export default {
    props: {
        id: {
            type: [Number, Array],
            required: true,
        },

        isEdit: Boolean,

    },
    data: () => ({
        idba: null,
        show_dialog: false,
        show: false,
        khoaDieuTri: null,
        showMenu: false,
        form: {
            idba: null,
            sttKhoa: null,
            //maPhieuBG: null,
            loaiPhieu: 1,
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
        rules: {
            sttKhoa: [
                { required: true, message: "Phải chọn khoa", trigger: "change" },
            ],

        },
        data: [],

    }),
    mounted() {
        this.$on('set-id', (id) => {
            this.idba = id;
            this.getKhoaDieuTri();
        });
        this.getDanhDSNhanVien();
        this.getKhoaDieuTri();
        this.getData();
    },
    watch: {
        id(newValue) {
            this.idba = newValue
            this.getKhoaDieuTri();

        },

    },
    methods: {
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
        getItemKhoaChamSoc(item) {
            this.form.maKhoa = item.maKhoa
        },
        open() {
            this.show_dialog = true; // Mở dialog

        },
        close() {
            this.show_dialog = false; // Đóng dialog
        },
        async getData() {
            let data = await getSelectBox({ MaParent: '249' });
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
        },
        async save() {
            if (this.isEdit) {
                this.$emit('reset', { ...this.form, idba: this.form.idba });
            } else {
                try {
                    this.form.idba = this.id
                    const response = await store(this.form);
                    this.$message({
                        message: response.message,
                        type: "success",
                    });
                    this.$emit('reset');
                    this.close();
                } catch (error) {
                    this.$message.error("thất bại");
                }
            }

        },
    },
};
</script>
<style scoped>
.title-field {
    font-size: 16px;
    color: black;
}

.padding-cols {
    padding-bottom: 10px !important;
    padding-top: 5px !important;
}

.red-dot {
    color: red;
    font-size: 18px;
    font-weight: bold;
}

.el-select {
    width: 100%;
}

select {
    padding: 0px 8px;
    border: 1px solid #dcdfe6;
    border-radius: 4px;
    background-color: #fff;
    font-size: 14px;
    width: 100%;
    appearance: none;
    /* Xoá style mặc định trình duyệt */
    background-image: url("data:image/svg+xml;charset=US-ASCII,%3Csvg width='16' height='16' fill='gray' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M4 6l4 4 4-4'/%3E%3C/svg%3E");
    background-repeat: no-repeat;
    background-position: right 10px center;
    background-size: 16px 16px;
    transition: border-color 0.3s, box-shadow 0.3s;
    color: "black";
    width: 100%;
    height: 31px;
    margin-top: 5px;
}

select:focus {
    border-color: #409EFF;
    outline: none;
    box-shadow: 0 0 0 2px rgba(64, 158, 255, 0.2);
}

/* Tuỳ chọn kích thước nhỏ */
select[size="small"] {
    padding: 0px 10px;
    font-size: 13px;
}

/* Hover state */
select:hover {
    border-color: #c0c4cc;
}

/* Định dạng option nếu cần */
option {
    padding: 8px;
}

.stylecheckbox {
    margin-top: 30px;
}
</style>
