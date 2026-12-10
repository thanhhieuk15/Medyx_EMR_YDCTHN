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
                                    ? "Chi tiết phiếu đánh giá do loét tỳ đè"
                                    : "Thêm mới phiếu đánh giá do loét tỳ đè"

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
                        <el-form-item label="Khoa (*)">
                            <base-select-async v-model="form.sttKhoa" placeholder="Tìm kiếm theo stt khoa điều trị"
                                @get-item="getItemKhoaChamSoc"
                                :label="(item) => `${item.maKhoa} - ${item.khoa.tenKhoa}`" keyValue="stt"
                                :apiFunc="getKhoaDieuTri" style="width: 100%" size="small">
                            </base-select-async>
                        </el-form-item>
                    </v-col>
                    <v-col cols="12" class="padding-cols">
                        <el-form-item label="I.Tư vấn, hướng dẫn khi bắt đầu nhập viện">
                        </el-form-item>
                    </v-col>
                    <v-col cols="12" class="padding-cols">
                        <table border="1" cellspacing="0" cellpadding="6"
                            style="border-collapse: collapse; width: 100%; text-align: left;">
                            <thead>
                                <tr>
                                    <th style="width: 5%;">STT</th>
                                    <th style="width: 50%;">Nội dung hướng dẫn</th>
                                    <th style="width: 15%; text-align: center;">Nhu cầu hướng dẫn
                                    </th>
                                    <th style="width: 15%; text-align: center;">Kết quả hướng dẫn hướng dẫn
                                        thêm
                                    </th>
                                    <th style="width: 15%; text-align: center;">Hoàn thành hướng dẫn
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td colspan="1" style=" text-align: center;">1</td>
                                    <td colspan="1">Hướng dẫn chế độ BHYT
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.cdbh"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.cdbH_HT"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.cdbH_HDT"
                                            :true-value="true" :false-value="false">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1" style=" text-align: center;">2</td>
                                    <td colspan="1">Phổ biến nội quy, quy định của bệnh viện, khoa phòng,...
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.phoBienNoiQui"
                                            :true-value="true" :false-value="false"></td>
                                    <td style="text-align: center;"> <input type="checkbox"
                                            v-model="form.phoBienNoiQui_HT" :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox"
                                            v-model="form.phoBienNoiQui_HDT" :true-value="true" :false-value="false">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1" style=" text-align: center;">3</td>
                                    <td colspan="1">Hướng dẫn sử dụng các trang thiết bị trong phòng bênh:
                                        Giường, gọi nhân viên y tế, sử dụng nhà vệ sinh ...
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.sdtb"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.sdtB_HT"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.sdtB_HDT"
                                            :true-value="true" :false-value="false">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1" style=" text-align: center;">4</td>
                                    <td colspan="1">Phổ biến các dịch vụ hiện có tại khoa: giường bệnh dịch
                                        vụ, các kỹ thuật mới trong công tác điều trị và chăm sóc
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.phoBienDV"
                                            :true-value="true" :false-value="false"></td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.phoBienDV_HT"
                                            :true-value="true" :false-value="false"></td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.phoBienDV_HDT"
                                            :true-value="true" :false-value="false"></td>
                                </tr>
                                <tr>
                                    <td colspan="1" style=" text-align: center;">5</td>
                                    <td colspan="1">Hướng dẫn chế độ ăn phù hợp với tình trạng bệnh và trước
                                        phẫu thuật
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.cdAn"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.cdAn_HT"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.cdAn_HDT"
                                            :true-value="true" :false-value="false">
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </v-col>
                    <v-col cols="6" sm="6" class="padding-cols">
                        <el-form-item label="Thời điểm tư vấn">
                            <el-date-picker v-model="form.ngayTVVV" type="datetime" size="small"
                                placeholder="dd/mm/yyyy hh:mm" style="width: 100%" format="dd/MM/yyyy HH:mm"
                                value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6" sm="6" class="padding-cols">
                        <el-form-item label="Người thực hiện">
                            <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.nguoiTVVV" :label="(item) =>
                                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                " keyValue="maNv" :apiFunc="getDanhDSNhanVien" style="width: 100%"
                                size="small"></base-select-async>
                        </el-form-item>
                    </v-col>

                    <v-col cols="12" class="padding-cols">
                        <el-form-item label="II.Tư vấn, hướng dẫn trong khi nằm viện">
                        </el-form-item>
                    </v-col>
                    <v-col cols="12" class="padding-cols">
                        <table border="1" cellspacing="0" cellpadding="6"
                            style="border-collapse: collapse; width: 100%; text-align: left;">
                            <thead>
                                <tr>
                                    <th style="width: 5%;">STT</th>
                                    <th style="width: 50%;">Nội dung hướng dẫn</th>
                                    <th style="width: 15%; text-align: center;">Nhu cầu hướng dẫn
                                    </th>
                                    <th style="width: 15%; text-align: center;">Kết quả hướng dẫn hướng dẫn
                                        thêm
                                    </th>
                                    <th style="width: 15%; text-align: center;">Hoàn thành hướng dẫn
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td colspan="1" style=" text-align: center;">1</td>
                                    <td colspan="1">Giải thích các kỹ thuật, thủ thuật trước, trong và sau
                                        khi thực hiện trên người bệnh liên quan đến công tác chăm sóc
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.giaiThichTT"
                                            :true-value="true" :false-value="false"></td>
                                    <td style="text-align: center;"> <input type="checkbox"
                                            v-model="form.giaiThichTT_HT" :true-value="true" :false-value="false"></td>
                                    <td style="text-align: center;"> <input type="checkbox"
                                            v-model="form.giaiThichTT_HDT" :true-value="true" :false-value="false"></td>
                                </tr>
                                <tr>
                                    <td colspan="1" style=" text-align: center;">2</td>
                                    <td colspan="1">Hưỡng dẫn sử dụng thuốc an toàn và hiệu quả
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.sdThuoc"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.sdThuoc_HT"
                                            :true-value="true" :false-value="false"></td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.sdThuoc_HDT"
                                            :true-value="true" :false-value="false"></td>
                                </tr>
                                <tr>
                                    <td colspan="1" style=" text-align: center;">3</td>
                                    <td colspan="1">Hướng dẫn tự phát hiện và theo dõi các dấu hiệu khác
                                        thường
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.theoDoi"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.theoDoi_HT"
                                            :true-value="true" :false-value="false"></td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.theoDoi_HDT"
                                            :true-value="true" :false-value="false"></td>
                                </tr>
                                <tr>
                                    <td colspan="1" style=" text-align: center;">4</td>
                                    <td colspan="1">Hưỡng dẫn chế độ dinh dưỡng theo bệnh lý, tương tác giữa
                                        thực phẩm và thuốc (nếu có)
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.cddd"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.cddD_HT"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.cddD_HDT"
                                            :true-value="true" :false-value="false">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1" style=" text-align: center;">5</td>
                                    <td colspan="1">Hướng dẫn các vấn đề an toàn người bệnh: Đề phòng té
                                        ngã, loét do tì đè
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.nga"
                                            :true-value="true" :false-value="false"></td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.nga_HT"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.nga_HDT"
                                            :true-value="true" :false-value="false">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1" style=" text-align: center;">6</td>
                                    <td colspan="1">Hướng dẫn chế độ vận động theo bệnh lý, nghỉ ngơi hợp
                                        lý.
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.vanDong"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.vanDong_HT"
                                            :true-value="true" :false-value="false"></td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.vanDong_HDT"
                                            :true-value="true" :false-value="false"></td>
                                </tr>
                                <tr>
                                    <td colspan="1" style=" text-align: center;">7</td>
                                    <td colspan="1">Hướng dẫn chăm sóc vệ sinh cá nhân.
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.vscn"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.vscN_HT"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.vscN_HDT"
                                            :true-value="true" :false-value="false">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1" style=" text-align: center;">8</td>
                                    <td colspan="1">Tìm hiểu nhu cầu và hỗ trợ người bệnh "Giai đoạn cuối"
                                        về thể chất - tinh thần
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.timHieuTT"
                                            :true-value="true" :false-value="false"></td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.timHieuTT_HT"
                                            :true-value="true" :false-value="false"></td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.timHieuTT_HDT"
                                            :true-value="true" :false-value="false"></td>
                                </tr>
                            </tbody>
                        </table>
                    </v-col>
                    <v-col cols="6" sm="6" class="padding-cols">
                        <el-form-item label="Thời điểm tư vấn">
                            <el-date-picker v-model="form.ngayTVNV" type="datetime" size="small"
                                placeholder="dd/mm/yyyy hh:mm" style="width: 100%" format="dd/MM/yyyy HH:mm"
                                value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6" sm="6" class="padding-cols">
                        <el-form-item label="Người thực hiện">
                            <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.nguoiTVNV" :label="(item) =>
                                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                " keyValue="maNv" :apiFunc="getDanhDSNhanVien" style="width: 100%"
                                size="small"></base-select-async>
                        </el-form-item>
                    </v-col>
                    <v-col cols="12" class="padding-cols">
                        <el-form-item label="III.Tư vấn, hướng dẫn trước khi ra viện">
                        </el-form-item>
                    </v-col>
                    <v-col cols="12" class="padding-cols">
                        <table border="1" cellspacing="0" cellpadding="6"
                            style="border-collapse: collapse; width: 100%; text-align: left;">
                            <thead>
                                <tr>
                                    <th style="width: 5%;">STT</th>
                                    <th style="width: 50%;">Nội dung hướng dẫn</th>
                                    <th style="width: 15%; text-align: center;">Nhu cầu hướng dẫn
                                    </th>
                                    <th style="width: 15%; text-align: center;">Kết quả hướng dẫn hướng dẫn
                                        thêm
                                    </th>
                                    <th style="width: 15%; text-align: center;">Hoàn thành hướng dẫn
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td colspan="1" style=" text-align: center;">1</td>
                                    <td colspan="1">Hướng dẫn cách theo dõi và chăm sóc tại nhà sau khi xuất
                                        viện
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.csTaiNha"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.csTaiNha_HT"
                                            :true-value="true" :false-value="false"></td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.csTaiNha_HDT"
                                            :true-value="true" :false-value="false"></td>
                                </tr>
                                <tr>
                                    <td colspan="1" style=" text-align: center;">2</td>
                                    <td colspan="1">Hưỡng dẫn NB về nhà uống thuốc theo đơn
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.uongThuoc"
                                            :true-value="true" :false-value="false"></td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.uongThuoc_HT"
                                            :true-value="true" :false-value="false"></td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.uongThuoc_HDT"
                                            :true-value="true" :false-value="false"></td>
                                </tr>
                                <tr>
                                    <td colspan="1" style=" text-align: center;">3</td>
                                    <td colspan="1">Tư vấn chế độ nghỉ ngơi, dinh dưỡng, vệ sinh tại nhà
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.tuVanCD"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.tuVanCD_HT"
                                            :true-value="true" :false-value="false"></td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.tuVanCD_HDT"
                                            :true-value="true" :false-value="false"></td>
                                </tr>
                                <tr>
                                    <td colspan="1" style=" text-align: center;">4</td>
                                    <td colspan="1">Khám định kỳ và khi cần tại cơ sở y tế
                                    </td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.khamDinhKy"
                                            :true-value="true" :false-value="false"></td>
                                    <td style="text-align: center;"> <input type="checkbox" v-model="form.khamDinhKy_HT"
                                            :true-value="true" :false-value="false"></td>
                                    <td style="text-align: center;"> <input type="checkbox"
                                            v-model="form.khamDinhKy_HDT" :true-value="true" :false-value="false"></td>
                                </tr>

                            </tbody>
                        </table>
                    </v-col>
                    <v-col cols="6" sm="6" class="padding-cols">
                        <el-form-item label="Thời điểm tư vấn">
                            <el-date-picker v-model="form.ngayTVRV" type="datetime" size="small"
                                placeholder="dd/mm/yyyy hh:mm" style="width: 100%" format="dd/MM/yyyy HH:mm"
                                value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6" sm="6" class="padding-cols">
                        <el-form-item label="Người thực hiện">
                            <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.nguoiTVRV" :label="(item) =>
                                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                " keyValue="maNv" :apiFunc="getDanhDSNhanVien" style="width: 100%"
                                size="small"></base-select-async>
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
import { detail, update } from "@/api/benh-an-gdsk";
import { saveAs } from "file-saver";
import { getDichVu } from "@/api/danh-muc";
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
                cdbh: null,
                cdbH_HT: null,
                cdbH_HDT: null,
                phoBienNoiQui: null,
                phoBienNoiQui_HT: null,
                phoBienNoiQui_HDT: null,
                sdtb: null,
                sdtB_HT: null,
                sdtB_HDT: null,
                phoBienDV: null,
                phoBienDV_HT: null,
                phoBienDV_HDT: null,
                cdAn: null,
                cdAn_HT: null,
                cdAn_HDT: null,
                giaiThichTT: null,
                giaiThichTT_HT: null,
                giaiThichTT_HDT: null,
                sdThuoc: null,
                sdThuoc_HT: null,
                sdThuoc_HDT: null,
                theoDoi: null,
                theoDoi_HT: null,
                theoDoi_HDT: null,
                cddd: null,
                cddD_HT: null,
                cddD_HDT: null,
                nga: null,
                nga_HT: null,
                nga_HDT: null,
                vanDong: null,
                vanDong_HT: null,
                vanDong_HDT: null,
                vscn: null,
                vscN_HT: null,
                vscN_HDT: null,
                timHieuTT: null,
                timHieuTT_HT: null,
                timHieuTT_HDT: null,
                csTaiNha: null,
                csTaiNha_HT: null,
                csTaiNha_HDT: null,
                uongThuoc: null,
                uongThuoc_HT: null,
                uongThuoc_HDT: null,
                tuVanCD: null,
                tuVanCD_HT: null,
                tuVanCD_HDT: null,
                khamDinhKy: null,
                khamDinhKy_HT: null,
                khamDinhKy_HDT: null,
                ngayTVVV: null,
                nguoiTVVV: null,
                ngayTVNV: null,
                nguoiTVNV: null,
                ngayTVRV: null,
                nguoiTVRV: null,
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
                thayQuanAo: null,
                giuVaiGiuongThang: null,
                dungDem: null,
                xoayTro: null,
                chemLot: null,
                dinhDuong: null,
                diChuyen: null,
                nangBN: null,
                xoaBop: null,
                tapVanDong: null,
                chieuDen: null,
                chamSocVetLoet: null,
                thayQuanAo_DD: null,
                giuVaiGiuongThang_DD: null,
                dungDem_DD: null,
                xoayTro_DD: null,
                chemLot_DD: null,
                dinhDuong_DD: null,
                diChuyen_DD: null,
                nangBN_DD: null,
                xoaBop_DD: null,
                tapVanDong_DD: null,
                chieuDen_DD: null,
                chamSocVetLoet_DD: null,
                ngayCanThiep: null,
                nguoiCanThiep: null,
                ngayDG: null,
                ngayDG1: null,
                nhanBietCamGiac: null,
                nhanBietCamGiac1: null,
                tinhTrangDa: null,
                tinhTrangDa1: null,
                hoatDong: null,
                hoatDong1: null,
                vanDong: null,
                vanDong1: null,
                dgDinhDuong: null,
                dgDinhDuong1: null,
                maSat: null,
                maSat1: null,
                nguoiDG: null,
                nguoiDG1: null,
            };
        },
        async getDanhDSNhanVien(params) {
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
                const fileSignUrl = `${host}/api/danh-gia-loet/${this.id}/print-ba-file/${this.stt}_${this.form.sttKhoa}.pdf`;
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