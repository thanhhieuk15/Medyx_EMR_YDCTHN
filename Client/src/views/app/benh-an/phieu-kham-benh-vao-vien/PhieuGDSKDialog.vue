<template>
    <div>
        <v-dialog v-model="show_dialog" scrollable max-width="1000px">
            <el-form :model="form" :rules="rules" ref="form">
                <v-card>
                    <v-card-title>Thêm Phiếu tư vấn - hướng dẫn - giáo dục sức khỏe</v-card-title>
                    <v-card-text class="mt-4">
                        <v-container>
                            <v-row>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Khoa (*)">
                                        <base-select-async v-model="form.sttKhoa"
                                            placeholder="Tìm kiếm theo stt khoa điều trị" @get-item="getItemKhoaChamSoc"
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
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.cdbh" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.cdbH_HT" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.cdbH_HDT" :true-value="true" :false-value="false">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="1" style=" text-align: center;">2</td>
                                                <td colspan="1">Phổ biến nội quy, quy định của bệnh viện, khoa phòng,...
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.phoBienNoiQui" :true-value="true"
                                                        :false-value="false"></td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.phoBienNoiQui_HT" :true-value="true"
                                                        :false-value="false"></td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.phoBienNoiQui_HDT" :true-value="true"
                                                        :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="1" style=" text-align: center;">3</td>
                                                <td colspan="1">Hướng dẫn sử dụng các trang thiết bị trong phòng bênh:
                                                    Giường, gọi nhân viên y tế, sử dụng nhà vệ sinh ...
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.sdtb" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.sdtB_HT" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.sdtB_HDT" :true-value="true" :false-value="false">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="1" style=" text-align: center;">4</td>
                                                <td colspan="1">Phổ biến các dịch vụ hiện có tại khoa: giường bệnh dịch
                                                    vụ, các kỹ thuật mới trong công tác điều trị và chăm sóc
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.phoBienDV" :true-value="true"
                                                        :false-value="false"></td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.phoBienDV_HT" :true-value="true"
                                                        :false-value="false"></td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.phoBienDV_HDT" :true-value="true"
                                                        :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="1" style=" text-align: center;">5</td>
                                                <td colspan="1">Hướng dẫn chế độ ăn phù hợp với tình trạng bệnh và trước
                                                    phẫu thuật
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.cdAn" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.cdAn_HT" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.cdAn_HDT" :true-value="true" :false-value="false">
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
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.nguoiTVVV"
                                            :label="(item) =>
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
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.giaiThichTT" :true-value="true"
                                                        :false-value="false"></td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.giaiThichTT_HT" :true-value="true"
                                                        :false-value="false"></td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.giaiThichTT_HDT" :true-value="true"
                                                        :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="1" style=" text-align: center;">2</td>
                                                <td colspan="1">Hưỡng dẫn sử dụng thuốc an toàn và hiệu quả
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.sdThuoc" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.sdThuoc_HT" :true-value="true"
                                                        :false-value="false"></td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.sdThuoc_HDT" :true-value="true"
                                                        :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="1" style=" text-align: center;">3</td>
                                                <td colspan="1">Hướng dẫn tự phát hiện và theo dõi các dấu hiệu khác
                                                    thường
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.theoDoi" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.theoDoi_HT" :true-value="true"
                                                        :false-value="false"></td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.theoDoi_HDT" :true-value="true"
                                                        :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="1" style=" text-align: center;">4</td>
                                                <td colspan="1">Hưỡng dẫn chế độ dinh dưỡng theo bệnh lý, tương tác giữa
                                                    thực phẩm và thuốc (nếu có)
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.cddd" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.cddD_HT" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.cddD_HDT" :true-value="true" :false-value="false">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="1" style=" text-align: center;">5</td>
                                                <td colspan="1">Hướng dẫn các vấn đề an toàn người bệnh: Đề phòng té
                                                    ngã, loét do tì đè
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.nga" :true-value="true" :false-value="false"></td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.nga_HT" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.nga_HDT" :true-value="true" :false-value="false">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="1" style=" text-align: center;">6</td>
                                                <td colspan="1">Hướng dẫn chế độ vận động theo bệnh lý, nghỉ ngơi hợp
                                                    lý.
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.vanDong" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.vanDong_HT" :true-value="true"
                                                        :false-value="false"></td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.vanDong_HDT" :true-value="true"
                                                        :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="1" style=" text-align: center;">7</td>
                                                <td colspan="1">Hướng dẫn chăm sóc vệ sinh cá nhân.
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.vscn" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.vscN_HT" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.vscN_HDT" :true-value="true" :false-value="false">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="1" style=" text-align: center;">8</td>
                                                <td colspan="1">Tìm hiểu nhu cầu và hỗ trợ người bệnh "Giai đoạn cuối"
                                                    về thể chất - tinh thần
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.timHieuTT" :true-value="true"
                                                        :false-value="false"></td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.timHieuTT_HT" :true-value="true"
                                                        :false-value="false"></td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.timHieuTT_HDT" :true-value="true"
                                                        :false-value="false"></td>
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
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.nguoiTVNV"
                                            :label="(item) =>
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
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.csTaiNha" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.csTaiNha_HT" :true-value="true"
                                                        :false-value="false"></td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.csTaiNha_HDT" :true-value="true"
                                                        :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="1" style=" text-align: center;">2</td>
                                                <td colspan="1">Hưỡng dẫn NB về nhà uống thuốc theo đơn
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.uongThuoc" :true-value="true"
                                                        :false-value="false"></td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.uongThuoc_HT" :true-value="true"
                                                        :false-value="false"></td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.uongThuoc_HDT" :true-value="true"
                                                        :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="1" style=" text-align: center;">3</td>
                                                <td colspan="1">Tư vấn chế độ nghỉ ngơi, dinh dưỡng, vệ sinh tại nhà
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.tuVanCD" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.tuVanCD_HT" :true-value="true"
                                                        :false-value="false"></td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.tuVanCD_HDT" :true-value="true"
                                                        :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="1" style=" text-align: center;">4</td>
                                                <td colspan="1">Khám định kỳ và khi cần tại cơ sở y tế
                                                </td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.khamDinhKy" :true-value="true"
                                                        :false-value="false"></td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.khamDinhKy_HT" :true-value="true"
                                                        :false-value="false"></td>
                                                <td style="text-align: center;"> <input type="checkbox"
                                                        v-model="form.khamDinhKy_HDT" :true-value="true"
                                                        :false-value="false"></td>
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
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.nguoiTVRV"
                                            :label="(item) =>
                                                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                                " keyValue="maNv" :apiFunc="getDanhDSNhanVien" style="width: 100%"
                                            size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>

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
import { store } from "@/api/benh-an-gdsk";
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
    },
    watch: {
        id(newValue) {
            this.idba = newValue
            this.getKhoaDieuTri();

        }
    },
    methods: {

        async getKhoaDieuTri(params) {
            return await apiKhoaDT.index(this.idba, params);
        },
        async getDanhDSNhanVien() {
            return await getNhanVien();

        },
        open() {
            this.show_dialog = true; // Mở dialog

        },
        close() {
            this.show_dialog = false; // Đóng dialog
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
</style>
