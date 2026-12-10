<template>
    <app-wrapper :idba="id">
        <div class="ma-5">
            <div>
                <div class="d-flex justify-space-between align-flex-end mb-3">
                    <div class="d-flex align-center mb-3">
                        <v-btn class="mr-5" fab small color="primary" depressed outlined @click="goback()">
                            <v-icon dark> mdi-arrow-left </v-icon>
                        </v-btn>
                        <div style="font-size: 20px; font-weight: bold">Bảng kiểm an toàn phẫu thuật</div>
                    </div>
                    <div>
                        <div class="d-flex mb-3">
                            <v-btn class="mr-5" color="primary" @click="print" small :disabled="!disableActions.export">
                                <i class="el-icon-printer mr-2"></i>In phiếu bảng kiểm an toàn phẫu thuật
                            </v-btn>
                            <v-btn class="mr-5" color="primary" @click="printSign" small
                                :disabled="!disableActions.export">
                                <i class="el-icon-printer mr-2"></i>In phiếu đã ký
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
                    <v-col xl="4" lg="4" md="4" class="padding-cols">
                        <el-form-item label="Khoa">
                            <base-select-async v-model="form.sttkhoa" placeholder="Tìm kiếm theo stt khoa điều trị"
                                @get-item="getItemKhoaChamSoc"
                                :label="(item) => `${item.maKhoa} - ${item.khoa.tenKhoa}`" keyValue="stt"
                                :apiFunc="getKhoaDieuTri" style="width: 100%" size="small" :disabled="true">
                            </base-select-async>
                        </el-form-item>
                    </v-col>
                    <v-col xl="4" lg="4" md="4" class="padding-cols">
                        <el-form-item label="Phương pháp phẫu thuật">
                            <el-input size="small" v-model="form.ppPhauThuat"></el-input>
                        </el-form-item>
                    </v-col>
                    <v-col xl="4" lg="4" md="4" class="padding-cols">
                        <el-form-item label="Dự kiến phương pháp vô cảm">
                            <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.ppVoCam" :label="(item) =>
                                `${item.maCGM} - ${item.tenCGM}`
                                " keyValue="maCGM" :apiFunc="GetMaGayMe" style="width: 100%"
                                size="small"></base-select-async>
                        </el-form-item>
                    </v-col>
                    <v-col xl="3" lg="3" md="3" class="padding-cols">
                        <el-form-item label="Phẫu thuật chương trình">
                            <el-radio-group v-model="form.ptct" style="width: 100%">
                                <el-radio :label="1">Có</el-radio>
                                <el-radio :label="2">Không</el-radio>
                                <el-radio :label="0">Không chọn</el-radio>
                            </el-radio-group>
                        </el-form-item>
                    </v-col>
                    <v-col xl="3" lg="3" md="3" class="padding-cols">
                        <el-form-item label="Phẫu thuật cấp cứu">
                            <el-radio-group v-model="form.ptcc" style="width: 100%">
                                <el-radio :label="1">Có</el-radio>
                                <el-radio :label="2">Không</el-radio>
                                <el-radio :label="0">Không chọn</el-radio>
                            </el-radio-group>
                        </el-form-item>
                    </v-col>
                    <v-col xl="3" lg="3" md="3" class="padding-cols">
                        <el-form-item label="Đại phẫu">
                            <el-radio-group v-model="form.daiPhau" style="width: 100%">
                                <el-radio :label="1">Có</el-radio>
                                <el-radio :label="2">Không</el-radio>
                                <el-radio :label="0">Không chọn</el-radio>
                            </el-radio-group>
                        </el-form-item>
                    </v-col>
                    <v-col xl="3" lg="3" md="3" class="padding-cols">
                        <el-form-item label="Trung phẫu">
                            <el-radio-group v-model="form.trungPhau" style="width: 100%">
                                <el-radio :label="1">Có</el-radio>
                                <el-radio :label="2">Không</el-radio>
                                <el-radio :label="0">Không chọn</el-radio>
                            </el-radio-group> </el-form-item>
                    </v-col>
                    <v-col xl="4" lg="4" md="4" class="padding-cols">
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="TRƯỚC KHI GÂY MÊ (Ít nhất phải có KTV gây mê và Điều dưỡng)">
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item
                                label="1.Người bệnh đã xác định danh tính, vị trí mổ, phương pháp phẫu thuật và đồng ý phẫu thuật chưa">
                                <el-radio-group v-model="form.xacNhanDanhTinh" style="width: 100%">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="2. Vùng mổ có được đánh dấu không">
                                <el-radio-group v-model="form.danhDauVungMo" style="width: 100%">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="3. Thuốc và thiết bị gây mê đã được kiểm tra đầy đủ(KTV GM)">
                                <el-radio-group v-model="form.kiemTraTB" style="width: 100%">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item
                                label="4. Máy đo độ bão hòa oxy trong máu có gắn trên người bệnh và hoạt động bình thường không (KTV GM)">
                                <el-radio-group v-model="form.kiemTraMay" style="width: 100%">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="5. Người bệnh:(GM)">
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="Tiền sử dị ứng?">
                                <el-radio-group v-model="form.tienSuDiUng" style="width: 100%">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="Đường thở khó/nguy cơ sặc?">
                                <el-radio-group v-model="form.thoKho" style="width: 100%">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                    </v-col>
                    <v-col xl="4" lg="4" md="4" class="padding-cols">
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="TRƯỚC KHI RẠCH DA (Phẫu thuật viên, KTV gây mê và Điều dưỡng)">
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <div style="font-weight: 500">1.Xác nhận thông tin</div>
                            <div style="font-style:italic; line-height: 8px;" class="pb-4">
                                KTV gây mê đọc to và cùng kíp phẫu thuật kiểm tra:
                            </div>
                            <el-form-item
                                label="Xác nhận lại tên người bệnh, phương pháp phẫu thuật và vị trí hạch da (PTV)">
                                <el-radio-group v-model="form.xacNhanNguoiBenh" style="width: 100%">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item
                                label="2. Kháng sinh dự phòng có được thực hiện trước khi gây mê không(PTV hỏi KTV GM)">
                                <el-radio-group v-model="form.khangSinhDuPhong" style="width: 100%">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="3.Tiên lượng các vấn đề?">
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <div style="font-style:italic; line-height: 8px;" class="pb-4">
                                Đối với phẫu thuật viên:
                            </div>
                            <el-form-item label="Dự kiến những bất thường có thể xảy ra?">
                                <el-radio-group v-model="form.duKienBatThuong" style="width: 100%">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="Thời gian cho ca phẫu thuật là:">
                                <el-input v-model="form.thoiGianPT" size="small"></el-input>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="Tiên lượng mất máu">
                                <el-radio-group v-model="form.tienLuongMatMau" style="width: 100%">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item
                                label="4.Đối với KTV gây mê: có vấn đề gì đặc biệt về người bệnh cần chú ý không?">
                                <el-radio-group v-model="form.vanDeChuY" style="width: 100%" @change="funcCheckShow">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols" v-if="isCheckShow == true">
                            <el-form-item label="">
                                <el-input v-model="form.coVanDe" size="small"></el-input>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="5. Đối với nhóm Điều dưỡng dụng cụ">
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="Các dụng cụ, phương tiện có đảm bảo vô khuẩn không?">
                                <el-radio-group v-model="form.dungCuVoKhuan" style="width: 100%">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="Có vấn đề gì về chất lượng thiết bị không?">
                                <el-radio-group v-model="form.chatLuongTB" style="width: 100%" @change="funcCheckShow">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols" v-if="isCheckChatLuong">
                            <el-form-item label="">
                                <el-input v-model="form.coChatLuong" size="small"></el-input>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="6. Hình ảnh chuẩn đoán có được trình chiếu/hiển thị không?(GM)">
                                <el-radio-group v-model="form.hinhAnhChanDoan" style="width: 100%">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                    </v-col>
                    <v-col xl="4" lg="4" md="4" class="padding-cols">
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="TRƯỚC KHI NGƯỜI BỆNH RỜI PHONG PHẪU THUẬT">
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <div style="font-weight: 500">1.Điều dưỡng phụ mổ xác định bằng miệng trước khi đóng vết mổ
                            </div>
                            <el-form-item label="Hoàn tất việc đếm kim,gạc và cá dụng cụ phẫu thuật">
                                <el-radio-group v-model="form.kiemKeDungCu" style="width: 100%">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="Vấn đề gì về dụng cụ cần  giải quyết">
                                <el-radio-group v-model="form.dungCuCoVanDe" style="width: 100%">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="2. Trước khi chuyển bệnh phẩm:(ĐD)">
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item
                                label="Dãn nhãn bệnh phẩm, đọc to nhã bệnh phẩm, gồm cả tên người bệnh (nếu có)">
                                <el-radio-group v-model="form.danNhanBenhPham" style="width: 100%">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="Đảm bảo an toàn và vô khuẩn các hệ thống dẫn lưu( nếu có)">
                                <el-radio-group v-model="form.damBaoVoKhuan" style="width: 100%">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="3.Đối với các PTV, bác sỹ gây mê">
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item label="Những vấn đề chính về hồi sức và chăm sóc người bệnh sau mổ?(ghi rõ)">
                                <el-radio-group v-model="form.vanDeHoiSuc" style="width: 100%">
                                    <el-radio :label="1">Có</el-radio>
                                    <el-radio :label="2">Không</el-radio>
                                    <el-radio :label="0">Không chọn</el-radio>
                                </el-radio-group>
                            </el-form-item>
                        </v-col>
                        <v-col xl="12" lg="12" md="12" class="padding-cols">
                            <el-form-item>
                                <el-input v-model="form.coVanDeHoiSuc" size="small" placeholder="Nhập ..."
                                    class="flex-grow-1" :autosize="{ minRows: 5, maxRows: 10 }" show-word-limit
                                    maxlength="5000" type="textarea"></el-input>
                            </el-form-item>
                        </v-col>
                    </v-col>

                    <v-col xl="3" lg="3" md="3" class="padding-cols">
                        <el-form-item label="Bác sĩ phẫu thuật">
                            <base-select-async v-model="form.ptVien" placeholder="Tìm kiếm theo tên" :label="(item) =>
                                `${item.maNv} - ${item.hoTen} 
                                `
                                " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%" size="small">
                            </base-select-async>
                        </el-form-item>
                    </v-col>
                    <v-col xl="3" lg="3" md="3" class="padding-cols">
                        <el-form-item label="Bác sĩ gây mê">
                            <base-select-async v-model="form.bsGayMe" placeholder="Tìm kiếm theo tên" :label="(item) =>
                                `${item.maNv} - ${item.hoTen} 
                                `
                                " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%" size="small">
                            </base-select-async>
                        </el-form-item>
                    </v-col>

                    <v-col xl="3" lg="3" md="3" class="padding-cols">
                        <el-form-item label="KTV gây mê">
                            <base-select-async v-model="form.ktvGayMe" placeholder="Tìm kiếm theo tên" :label="(item) =>
                                `${item.maNv} - ${item.hoTen} 
                                `
                                " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%" size="small">
                            </base-select-async>
                        </el-form-item>
                    </v-col>

                    <v-col xl="3" lg="3" md="3" class="padding-cols">
                        <el-form-item label="Điều dưỡng dụng cụ">
                            <base-select-async v-model="form.ddDungCu" placeholder="Tìm kiếm theo tên" :label="(item) =>
                                `${item.maNv} - ${item.hoTen} 
                                `
                                " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%" size="small">
                            </base-select-async>
                        </el-form-item>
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
import { GetMaGayMe } from "@/api/danh-muc";
import {
    detailBangKiemATPT,
    updateBangKiemATPT,
    detroyBangKiemATPT,
    addBangKiemATPT, printBangKiemATPT
} from "@/api/phau-thuat-thu-thuat";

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
    data(vm) {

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
                ppPhauThuat: null,
                ppVoCam: null,
                ptct: null,
                ptcc: null,
                daiPhau: null,
                trungPhau: null,
                xacNhanDanhTinh: null,
                danhDauVungMo: null,
                kiemTraTB: null,
                kiemTraMay: null,
                tienSuDiUng: null,
                thoKho: null,
                xacNhanNguoiBenh: null,
                khangSinhDuPhong: null,
                duKienBatThuong: null,
                thoiGianPT: null,
                tienLuongMatMau: null,
                vanDeChuY: null,
                coVanDe: null,
                dungCuVoKhuan: null,
                chatLuongTB: null,
                coChatLuong: null,
                hinhAnhChanDoan: null,
                kiemKeDungCu: null,
                dungCuCoVanDe: null,
                danNhanBenhPham: null,
                damBaoVoKhuan: null,
                vanDeHoiSuc: null,
                coVanDeHoiSuc: null,
                ptVien: null,
                bsGayMe: null,
                ktvGayMe: null,
                ddDungCu: null,
            },
            data: null,
            isCheckShow: false,
            isCheckChatLuong: false,
            lastSelected: null // lưu giá trị radio được chọn trước đó
        };
    },
    mounted() {
        this.getData();
        this.funcCheckShow();

    },
    methods: {

        funcCheckShow() {

            if (this.form.vanDeChuY == 1) {
                this.isCheckShow = true
            } else {
                this.isCheckShow = false
            }
            if (this.form.chatLuongTB == 1) {
                this.isCheckChatLuong = true
            } else {
                this.isCheckChatLuong = false
            }
        },
        async GetMaGayMe(params) {
            return await GetMaGayMe({ ...params });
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
        async getData() {
            let data = await detailBangKiemATPT(this.id, this.stt, this.sttkhoa);
            for (let key in this.form) {
                if (data && data.data && data.data.hasOwnProperty(key)) {
                    this.form[key] = data.data[key];
                }
            }
            if (this.form.chatLuongTB == 1) {
                this.isCheckChatLuong = true
            } else {
                this.isCheckChatLuong = false
            }
            if (this.form.vanDeChuY == 1) {
                this.isCheckShow = true
            } else {
                this.isCheckShow = false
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
                    await updateBangKiemATPT(this.id, this.stt, this.sttkhoa, this.form);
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
                this.form.stt = this.stt;
                this.form.sttkhoa = this.sttkhoa;
                this.form.idba = this.id;
                this.form.maBa = null;
                this.form.maBn = null;
                try {
                    await addBangKiemATPT(this.form);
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
            window.location = `/HSBADS/LoaiPhieuPhauThuat/${this.id}/loai-phieu/${this.stt}/khoa/${this.sttkhoa}`;
        },
        print() {
            const fileSignUrl = `${window.origin}/api/bang-kiem-atpt/${this.id}/print-ba-file/${this.stt}_${this.sttkhoa}.pdf`;
            window.open(
                fileSignUrl,
                "_blank"
            );
        },
        async printDigitalSig() {
            const response = await printBangKiemATPT(this.id, this.stt, this.sttKhoa);
            if (response && response.data) {
                console.log(response);
                const file = new Blob([response.data], { type: 'application/pdf' });
                const fileURL = URL.createObjectURL(file);
                window.open(fileURL);
            } else {
                alert("Không có file đã ký nào!");
                console.log("Không có dữ liệu:", response);
            }
        },
        printSign() {
            this.printDigitalSig(this.id, this.stt, this.form.sttKhoa)
        }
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

.el-form-item__label {
    text-align: left !important;
}
</style>
