<template>
    <div>
        <v-dialog v-model="show_dialog" scrollable max-width="1000px">
            <el-form :model="form" :rules="rules" ref="form">
                <v-card>
                    <v-card-title>Thêm Phiếu đánh giá và can thiệp té ngã</v-card-title>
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
                                    <el-form-item label="BẢNG ĐÁNH GIÁ NGUY CƠ TÉ NGÃ MORSE Ở NGƯỜI LỚN">
                                    </el-form-item>
                                </v-col>
                                <v-col cols="12" class="padding-cols">
                                    <table border="1" cellspacing="0" cellpadding="6"
                                        style="border-collapse: collapse; width: 100%; text-align: center;">
                                        <thead>
                                            <tr>
                                                <th colspan="2"
                                                    style="width: 40%; text-align: center; vertical-align: middle;">Nội
                                                    dung
                                                </th>
                                                <th colspan="3" style="text-align: center; vertical-align: middle;">Thời
                                                    gian đánh giá</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td colspan="2"></td>
                                                <td> <el-form-item>
                                                        <el-date-picker v-model="form.thoiGianDG1" type="datetime"
                                                            size="small" placeholder="dd/mm/yyyy hh:mm"
                                                            style="width: 100%" format="dd/MM/yyyy HH:mm"
                                                            value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                                    </el-form-item></td>
                                                <td> <el-form-item>
                                                        <el-date-picker v-model="form.thoiGianDG2" type="datetime"
                                                            size="small" placeholder="dd/mm/yyyy hh:mm"
                                                            style="width: 100%" format="dd/MM/yyyy HH:mm"
                                                            value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                                    </el-form-item></td>
                                                <td> <el-form-item>
                                                        <el-date-picker v-model="form.thoiGianDG3" type="datetime"
                                                            size="small" placeholder="dd/mm/yyyy hh:mm"
                                                            style="width: 100%" format="dd/MM/yyyy HH:mm"
                                                            value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                                    </el-form-item></td>
                                            </tr>
                                            <tr>
                                                <td colspan="2">Tiền sử té ngã: Vừa mới xảy ra hoặc trong vòng 3 tháng
                                                    qua
                                                </td>
                                                <td> <input type="checkbox" v-model="form.ngaTrong3Thang1"
                                                        :true-value="true" :false-value="false"></td>
                                                <td> <input type="checkbox" v-model="form.ngaTrong3Thang2"
                                                        :true-value="true" :false-value="false"></td>
                                                <td> <input type="checkbox" v-model="form.ngaTrong3Thang3"
                                                        :true-value="true" :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="2">Có bệnh lý kèm theo: tiểu đường, cao HA… và đang dùng
                                                    nhiều
                                                    loại thuốc
                                                    khác nhau</td>
                                                <td> <input type="checkbox" v-model="form.benhKem1" :true-value="true"
                                                        :false-value="false"></td>
                                                <td> <input type="checkbox" v-model="form.benhKem2" :true-value="true"
                                                        :false-value="false"></td>
                                                <td> <input type="checkbox" v-model="form.benhKem3" :true-value="true"
                                                        :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="2">Đang được truyền dịch/catheter, đang dùng thuốc chống
                                                    đông
                                                </td>
                                                <td> <input type="checkbox" v-model="form.truyenDich1" :true-value="true"
                                                        :false-value="false"></td>
                                                <td> <input type="checkbox" v-model="form.truyenDich2" :true-value="true"
                                                        :false-value="false"></td>
                                                <td> <input type="checkbox" v-model="form.truyenDich3" :true-value="true"
                                                        :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td rowspan="3">Sử dụng phương tiện, dụng cụ hỗ trợ đi lại</td>
                                                <td>Đi lại không cần hỗ trợ, nghỉ ngơi tại giường</td>
                                                <td><input type="checkbox" v-model="form.tuDi1" :true-value="true"
                                                        :false-value="false"></td>
                                                <td><input type="checkbox" v-model="form.tuDi2" :true-value="true"
                                                        :false-value="false"></td>
                                                <td><input type="checkbox" v-model="form.tuDi3" :true-value="true"
                                                        :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td>Xe lăn, nạng chống, nạng 4 chân, khung tập đi, điều dưỡng hỗ trợ
                                                </td>
                                                <td><input type="checkbox" v-model="form.diHoTro1" :true-value="true"
                                                        :false-value="false"></td>
                                                <td><input type="checkbox" v-model="form.diHoTro2" :true-value="true"
                                                        :false-value="false"></td>
                                                <td><input type="checkbox" v-model="form.diHoTro3" :true-value="true"
                                                        :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td>Phải vin vào bàn ghế, bờ tường xung quanh để đi lại</td>
                                                <td><input type="checkbox" v-model="form.diVin1" :true-value="true"
                                                        :false-value="false"></td>
                                                <td><input type="checkbox" v-model="form.diVin2" :true-value="true"
                                                        :false-value="false"></td>
                                                <td><input type="checkbox" v-model="form.diVin3" :true-value="true"
                                                        :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td rowspan="3">Tư thế bất thường khi di chuyển</td>
                                                <td>Bình thường</td>
                                                <td><input type="checkbox" v-model="form.diBinhThuong1" :true-value="true"
                                                        :false-value="false"></td>
                                                <td><input type="checkbox" v-model="form.diBinhThuong2" :true-value="true"
                                                        :false-value="false"></td>
                                                <td><input type="checkbox" v-model="form.diBinhThuong3" :true-value="true"
                                                        :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td>Yếu, nằm trên giường bất động</td>
                                                <td><input type="checkbox" v-model="form.diYeu1" :true-value="true"
                                                        :false-value="false"></td>
                                                <td><input type="checkbox" v-model="form.diYeu2" :true-value="true"
                                                        :false-value="false"></td>
                                                <td><input type="checkbox" v-model="form.diYeu3" :true-value="true"
                                                        :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td>Không thăng bằng</td>
                                                <td><input type="checkbox" v-model="form.khongThangBang1"
                                                        :true-value="true" :false-value="false"></td>
                                                <td><input type="checkbox" v-model="form.khongThangBang2"
                                                        :true-value="true" :false-value="false"></td>
                                                <td><input type="checkbox" v-model="form.khongThangBang3"
                                                        :true-value="true" :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td rowspan="2">Tình trạng tinh thần</td>
                                                <td>Định hướng được bản thân</td>
                                                <td><input type="checkbox" v-model="form.tinhTao1" :true-value="true"
                                                        :false-value="false"></td>
                                                <td><input type="checkbox" v-model="form.tinhTao2" :true-value="true"
                                                        :false-value="false"></td>
                                                <td><input type="checkbox" v-model="form.tinhTao3" :true-value="true"
                                                        :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td>Quên, lú lẫn, kích thích, hôn mê</td>
                                                <td><input type="checkbox" v-model="form.quen1" :true-value="true"
                                                        :false-value="false"></td>
                                                <td><input type="checkbox" v-model="form.quen2" :true-value="true"
                                                        :false-value="false"></td>
                                                <td><input type="checkbox" v-model="form.quen3" :true-value="true"
                                                        :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" style="text-align: left;">
                                                    Người đánh giá:
                                                </td>
                                                <td colspan="3"><el-form-item>
                                                        <base-select-async placeholder="Tìm kiếm theo tên"
                                                            v-model="form.nguoiDG" :label="(item) =>
                                                                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                                                " keyValue="maNv" :apiFunc="getDanhDSNhanVien"
                                                            style="width: 100%" size="small"></base-select-async>
                                                    </el-form-item></td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </v-col>

                                <v-col cols="12" class="padding-cols">
                                    <el-form-item label="HÀNH ĐỘNG CAN THIỆP THEO NHÓM NGUY CƠ">
                                    </el-form-item>
                                </v-col>
                                <v-col cols="12" class="padding-cols">
                                    <table border="1" cellspacing="0" cellpadding="6"
                                        style="border-collapse: collapse; width: 100%; text-align: left;">
                                        <thead>
                                            <tr>
                                                <th style="width: 70%;">HÀNH ĐỘNG CAN THIỆP THEO NHÓM NGUY CƠ</th>
                                                <th style="width: 30%; text-align: center;" colspan="2">Thời gian can
                                                    thiệp
                                                </th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td colspan="1"><b>NB CÓ NGUY CƠ NGÃ THẤP: &lt;25đ (CAN THIỆP từ bước 1
                                                        đến
                                                        6)</b></td>
                                                <td> <el-form-item>
                                                        <el-date-picker v-model="form.ngayCanThiep1" type="datetime"
                                                            size="small" placeholder="dd/mm/yyyy hh:mm"
                                                            style="width: 100%" format="dd/MM/yyyy HH:mm"
                                                            value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                                    </el-form-item></td>
                                                <td> <el-form-item>
                                                        <el-date-picker v-model="form.ngayCanThiep2" type="datetime"
                                                            size="small" placeholder="dd/mm/yyyy hh:mm"
                                                            style="width: 100%" format="dd/MM/yyyy HH:mm"
                                                            value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                                    </el-form-item></td>
                                            </tr>
                                            <tr>
                                                <td>1. Báo và giải thích với NB/người nhà về mức độ nguy cơ ngã của NB
                                                    và
                                                    cách giữ giường, báo NVYT nếu NB bị ngã</td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.bao1" :true-value="true" :false-value="false"></td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.bao2" :true-value="true" :false-value="false"></td>

                                            </tr>
                                            <tr>
                                                <td>2. Đặt giường, có thanh chắn, đầu giường ở mức phù hợp và khóa bánh
                                                    xe
                                                </td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.datGiuong1" :true-value="true" :false-value="false"></td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.datGiuong2" :true-value="true" :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td>3. Khuyên NB tránh thay đổi tư thế đột ngột. Hướng dẫn NB sử dụng
                                                    quần
                                                    áo, giày dép có độ vừa, phù hợp, giày dép có đế thấp, chống trượt và
                                                    kín
                                                    hậu</td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.huongDan1" :true-value="true" :false-value="false"></td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.huongDan2" :true-value="true" :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td>4. Đảm bảo ánh sáng trong phòng, hành lang và nhà vệ sinh</td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.damBaoAnhSang1" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.damBaoAnhSang2" :true-value="true" :false-value="false">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>5. Tư vấn tác dụng phụ của thuốc được NB đang dùng (an thần, hạ
                                                    huyết
                                                    áp...)</td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.tuVan1" :true-value="true" :false-value="false"></td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.tuVan2" :true-value="true" :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td>6. Giữ an toàn môi trường (đồ dùng sắp xếp gọn gàng, sàn nhà khô
                                                    ráo)
                                                </td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.giuMT1" :true-value="true" :false-value="false"></td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.giuMT2" :true-value="true" :false-value="false"></td>
                                            </tr>

                                            <tr>
                                                <td colspan="3"><b>NB CÓ NGUY CƠ NGÃ TRUNG BÌNH: 25-45đ (CAN THIỆP từ
                                                        bước 1
                                                        đến 11)</b></td>
                                            </tr>
                                            <tr>
                                                <td>7. Đặt biển báo cảnh báo về nguy cơ té ngã ở những khu vực, vị trí
                                                    dễ té
                                                    ngã</td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.datBien1" :true-value="true" :false-value="false"></td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.datBien2" :true-value="true" :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td>8. Cho NB/Người nhà biết vị trí đặt chuông gọi và sử dụng khi cần hỗ
                                                    trợ
                                                </td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.chinhGiuong1" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.chinhGiuong2" :true-value="true" :false-value="false">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>9. Hướng dẫn NB sử dụng dụng cụ hỗ trợ khi cần (nạng, khung tập
                                                    đi...)
                                                </td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.hdsdDungCuHT1" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.hdsdDungCuHT2" :true-value="true" :false-value="false">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>10. Không để NB tự ý ra khỏi giường mà không có sự hỗ trợ của NVYT
                                                </td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.quanSat1" :true-value="true" :false-value="false"></td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.quanSat2" :true-value="true" :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td>11. Bố trí NB nằm giường gần phòng trực hoặc gần khu vực nhân viên
                                                </td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.boTri1" :true-value="true" :false-value="false"></td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.boTri2" :true-value="true" :false-value="false"></td>
                                            </tr>

                                            <tr>
                                                <td colspan="3"><b>NB CÓ NGUY CƠ NGÃ CAO: &gt;45đ (CAN THIỆP từ bước 1
                                                        đến
                                                        bước 14)</b></td>
                                            </tr>
                                            <tr>
                                                <td>12. Hỗ trợ NB khi di chuyển ngay cả trong khi đi vệ sinh</td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.hoTroDiChuyen1" :true-value="true" :false-value="false">
                                                </td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.hoTroDiChuyen2" :true-value="true" :false-value="false">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>13. Theo dõi NB sát suốt 24 giờ/ngày (Điều dưỡng, người nhà)</td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.giamSat1" :true-value="true" :false-value="false"></td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.giamSat2" :true-value="true" :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td>14. Điều dưỡng nhận hồ sơ và bàn giao NB vào phiên trực tiếp theo
                                                </td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.banGiao1" :true-value="true" :false-value="false"></td>
                                                <td style="text-align:center;"><input type="checkbox"
                                                        v-model="form.banGiao2" :true-value="true" :false-value="false"></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    Người can thiệp (Ký và ghi rõ họ tên):
                                                    <input type="text" style="width: 60%;"
                                                        placeholder="Nhập tên người can thiệp">
                                                </td>
                                                <td colspan="2"><el-form-item>
                                                        <base-select-async placeholder="Tìm kiếm theo tên"
                                                            v-model="form.nguoiCanThiep" :label="(item) =>
                                                                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                                                " keyValue="maNv" :apiFunc="getDanhDSNhanVien"
                                                            style="width: 100%" size="small"></base-select-async>
                                                    </el-form-item></td>
                                            </tr>
                                        </tbody>
                                    </table>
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
import { store } from "@/api/benh-an-phieu-te-nga";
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
            ngaTrong3Thang1: null,
            ngaTrong3Thang2: null,
            ngaTrong3Thang3: null,
            benhKem1: null,
            benhKem2: null,
            benhKem3: null,
            truyenDich1: null,
            truyenDich2: null,
            truyenDich3: null,
            tuDi1: null,
            tuDi2: null,
            tuDi3: null,
            diHoTro1: null,
            diHoTro2: null,
            diHoTro3: null,
            diVin1: null,
            diVin2: null,
            diVin3: null,
            diBinhThuong1: null,
            diBinhThuong2: null,
            diBinhThuong3: null,
            diYeu1: null,
            diYeu2: null,
            diYeu3: null,
            khongThangBang1: null,
            khongThangBang2: null,
            khongThangBang3: null,
            tinhTao1: null,
            tinhTao2: null,
            tinhTao3: null,
            quen1: null,
            quen2: null,
            quen3: null,
            thoiGianDG1: null,
            thoiGianDG2: null,
            thoiGianDG3: null,
            nguoiDG: null,
            bao1: null,
            bao2: null,
            datGiuong1: null,
            datGiuong2: null,
            huongDan1: null,
            huongDan2: null,
            damBaoAnhSang1: null,
            damBaoAnhSang2: null,
            tuVan1: null,
            tuVan2: null,
            giuMT1: null,
            giuMT2: null,
            datBien1: null,
            datBien2: null,
            chinhGiuong1: null,
            chinhGiuong2: null,
            hdsdDungCuHT1: null,
            hdsdDungCuHT2: null,
            quanSat1: null,
            quanSat2: null,
            boTri1: null,
            boTri2: null,
            hoTroDiChuyen1: null,
            hoTroDiChuyen2: null,
            giamSat1: null,
            giamSat2: null,
            banGiao1: null,
            banGiao2: null,
            ngayCanThiep1: null,
            ngayCanThiep2: null,
            nguoiCanThiep: null,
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
