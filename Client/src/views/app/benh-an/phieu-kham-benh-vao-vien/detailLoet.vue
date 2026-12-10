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
                        <el-form-item label="CAN THIỆP ĐIỀU DƯỠNG TRONG PHÒNG NGỪA LOÉT CHO NB">
                        </el-form-item>
                    </v-col>
                    <v-col cols="12" class="padding-cols">
                        <table border="1" cellspacing="0" cellpadding="6"
                            style="border-collapse: collapse; width: 100%; text-align: left;">
                            <thead>
                                <tr>
                                    <th style="width: 10%;"></th>
                                    <th style="width: 50%;"></th>
                                    <th style="width: 20%; text-align: center;">Hướng dẫn người nhà phối hợp
                                    </th>
                                    <th style="width: 20%; text-align: center;">Điều dưỡng
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td colspan="1" style=" text-align: center;"><b>1</b></td>
                                    <td colspan="1"><b>Chăm sóc và giữ vệ sinh da sạch sẽ và khô thoáng</b>
                                    </td>
                                    <td> </td>
                                    <td> </td>
                                </tr>
                                <tr>
                                    <td colspan="1"><b></b></td>
                                    <td>+ Thay quần áo và vải trải giường mỗi khi ẩm ướt <br>
                                        + Hàng ngày quan sát vùng dễ bị lớt ép. Lau rửa sạch bằng xà phòng
                                        và nước ấm những vùng ẩm ướt, bẩn: vùng mông, những vùng bị tì đè
                                        nhiều. Sau đó thấm khô.
                                    </td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.thayQuanAo"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.thayQuanAo_DD"
                                            :true-value="true" :false-value="false">
                                    </td>

                                </tr>
                                <tr>
                                    <td colspan="1" style=" text-align: center;"><b>2</b></td>
                                    <td colspan="1"><b>Tránh bị tỳ đè</b>
                                    </td>
                                    <td> </td>
                                    <td> </td>
                                </tr>
                                <tr>
                                    <td colspan="1"></td>
                                    <td>Luôn giữ vải trải giường thẳng, phẳng
                                    </td>
                                    <td style="text-align:center;"><input type="checkbox"
                                            v-model="form.giuVaiGiuongThang" :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align:center;"><input type="checkbox"
                                            v-model="form.giuVaiGiuongThang_DD" :true-value="true" :false-value="false">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1"></td>
                                    <td>Dùng đệm hơi hoặc đệm nước</td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.dungDem"
                                            :true-value="true" :false-value="false"></td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.dungDem_DD"
                                            :true-value="true" :false-value="false"></td>
                                </tr>
                                <tr>
                                    <td colspan="1"></td>
                                    <td>Xoay trở thường xuyên ít nhất 2h/tuần</td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.xoayTro"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.xoayTro_DD"
                                            :true-value="true" :false-value="false">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1"></td>
                                    <td>Chêm lót vùng tỳ đè</td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.chemLot"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.chemLot_DD"
                                            :true-value="true" :false-value="false">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1" style=" text-align: center;"><b>3</b></td>
                                    <td><b>Dinh dưỡng</b>
                                    </td>
                                    <td style="text-align:center;">
                                    </td>
                                    <td style="text-align:center;"></td>
                                </tr>
                                <tr>
                                    <td colspan="1"></td>
                                    <td>Cung cấp đầy đủ dĩnh dưỡng: đặc biệt protein và vitamin</td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.dinhDuong"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.dinhDuong_DD"
                                            :true-value="true" :false-value="false">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1" style=" text-align: center;"><b>4</b></td>
                                    <td><b>Phòng ngừa tổn thương da</b>
                                    </td>
                                    <td style="text-align:center;">
                                    </td>
                                    <td style="text-align:center;">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1"></td>
                                    <td>Di chuyển, xoay trở người bệnh bất động nhẹ nhàng, tránh tổn thương
                                        da do va chạm
                                    </td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.diChuyen"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.diChuyen_DD"
                                            :true-value="true" :false-value="false">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1"></td>
                                    <td>Nâng bệnh nhân lên thay vì kéo lê, di chuyển
                                    </td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.nangBN"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.nangBN_DD"
                                            :true-value="true" :false-value="false">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1" style=" text-align: center;"><b>5</b></td>
                                    <td><b>Kích thích tăng tuần hoàn</b>
                                    </td>
                                    <td style="text-align:center;">
                                    </td>
                                    <td style="text-align:center;">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1"></td>
                                    <td>Xoa bóp vận động vùng da tỳ đè(Sau khi lau rửa, thấm khô kết hợp xoa
                                        bóp bằng cồn và bột tan)
                                    </td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.xoaBop"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.xoaBop_DD"
                                            :true-value="true" :false-value="false">
                                    </td>
                                </tr>

                                <tr>
                                    <td colspan="1"></td>
                                    <td>Tập vận động thụ động, chủ động</td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.tapVanDong"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.tapVanDong_DD"
                                            :true-value="true" :false-value="false">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1"></td>
                                    <td>Dùng sức nóng chiếu đèn</td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.chieuDen"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.chieuDen_DD"
                                            :true-value="true" :false-value="false">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1"></td>
                                    <td>Chăm sóc vết loét( nếu có)
                                    </td>
                                    <td style="text-align:center;"><input type="checkbox" v-model="form.chamSocVetLoet"
                                            :true-value="true" :false-value="false">
                                    </td>
                                    <td style="text-align:center;"><input type="checkbox"
                                            v-model="form.chamSocVetLoet_DD" :true-value="true" :false-value="false">
                                    </td>
                                </tr>

                            </tbody>
                        </table>
                    </v-col>
                    <v-col cols="6" sm="6" class="padding-cols">
                        <el-form-item label="Ngày can thiệp">
                            <el-date-picker v-model="form.ngayCanThiep" type="datetime" size="small"
                                placeholder="dd/mm/yyyy hh:mm" style="width: 100%" format="dd/MM/yyyy HH:mm"
                                value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6" sm="6" class="padding-cols">
                        <el-form-item label="Người can thiệp">
                            <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.nguoiCanThiep" :label="(item) =>
                                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%"
                                size="small"></base-select-async>
                        </el-form-item>
                    </v-col>
                    <v-col cols="12" class="padding-cols">
                        <el-form-item label="BẢNG ĐÁNH GIÁ NGUY CƠ LOÉT DO TỲ ĐÈ">
                        </el-form-item>
                    </v-col>
                    <v-col cols="12" class="padding-cols">
                        <table border="1" cellspacing="0" cellpadding="6"
                            style="border-collapse: collapse; width: 100%; text-align: left;">
                            <thead>
                                <tr>
                                    <th rowspan="2" style=" text-align: center;">Thông số</th>
                                    <th colspan="4" style=" text-align: center;">Đánh giá</th>
                                    <th rowspan="2" style=" text-align: center;">Ngày/Điểm</th>
                                    <th rowspan="2" style=" text-align: center;">Ngày/Điểm</th>
                                </tr>
                                <tr>
                                    <th style=" text-align: center;">4 điểm</th>
                                    <th style=" text-align: center;">3 điểm</th>
                                    <th style=" text-align: center;">2 điểm</th>
                                    <th style=" text-align: center;">1 điểm</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td style="text-align:center;"> <el-form-item>
                                            <el-date-picker v-model="form.ngayDG" type="datetime" size="small"
                                                placeholder="dd/mm/yyyy hh:mm" style="width: 100%"
                                                format="dd/MM/yyyy HH:mm"
                                                value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                        </el-form-item>
                                    </td>
                                    <td style="text-align:center;"> <el-form-item>
                                            <el-date-picker v-model="form.ngayDG1" type="datetime" size="small"
                                                placeholder="dd/mm/yyyy hh:mm" style="width: 100%"
                                                format="dd/MM/yyyy HH:mm"
                                                value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                        </el-form-item>
                                    </td>
                                </tr>
                                <tr>
                                    <td><b>Nhận biết cảm giác</b></td>
                                    <td>Không suy giảm </td>
                                    <td>Giới hạn nhẹ ( đáp ứng bằng lời nói,giảm khả năng nhận biết đau ở 1
                                        trong 2 chi)</td>
                                    <td>Rất giới hạn(Chỉ đáp ứng với kích thích đau)</td>
                                    <td>Giới hạn hoàn toàn(Không đáp ứng với kích thích đau)</td>
                                    <td style="text-align:center;"> <el-input v-model="form.nhanBietCamGiac"
                                            size="small" type="number"></el-input>
                                    </td>
                                    <td style="text-align:center;"> <el-input v-model="form.nhanBietCamGiac1"
                                            size="small" type="number"></el-input>
                                    </td>
                                </tr>
                                <tr>
                                    <td><b>Tình trạng da</b></td>
                                    <td>Hiếm khi ẩm ướt </td>
                                    <td>Thi thoảng ẩm ướt</td>
                                    <td>Thường xuyên ẩm ướt</td>
                                    <td>Luôn luôn ẩm ướt</td>
                                    <td style="text-align:center;"> <el-input v-model="form.tinhTrangDa" size="small"
                                            type="number"></el-input>
                                    </td>
                                    <td style="text-align:center;"> <el-input v-model="form.tinhTrangDa1" size="small"
                                            type="number"></el-input>
                                    </td>
                                </tr>
                                <tr>
                                    <td><b>Hoạt động</b></td>
                                    <td>Đi lại thường xuyên</td>
                                    <td>Đi lại ít</td>
                                    <td>Đi bằng xe lăn</td>
                                    <td>Nằm liệt giường</td>
                                    <td style="text-align:center;"> <el-input v-model="form.hoatDong" size="small"
                                            type="number"></el-input>
                                    </td>
                                    <td style="text-align:center;"> <el-input v-model="form.hoatDong1" size="small"
                                            type="number"></el-input>
                                    </td>
                                </tr>
                                <tr>
                                    <td><b>Vận động</b></td>
                                    <td>Không giới hạn(thường xuyên thay đổi tư thế mà không cần giúp đỡ)
                                    </td>
                                    <td>Giới hạn nhẹ(Thường xuyên thay đổi nhỏ tư thế hay vị trí chi)</td>
                                    <td>Rất giới hạn(Thỉnh thoảng thay đổi nhỏ tư thế hay vị trí chi)</td>
                                    <td>Hoàn toàn bất động(Không thể thay đổi tư thế dù nhỏ khi không được
                                        giúp đỡ)</td>
                                    <td style="text-align:center;"> <el-input v-model="form.vanDong" size="small"
                                            type="number"></el-input>
                                    </td>
                                    <td style="text-align:center;"> <el-input v-model="form.vanDong1" size="small"
                                            type="number"></el-input>
                                    </td>
                                </tr>
                                <tr>
                                    <td><b>Dinh dưỡng</b></td>
                                    <td>Tốt(ăn hết bữa ăn, không bao giờ bỏ bữa, có thể ăn thêm bữa ngoài)
                                    </td>
                                    <td>Khá(Ăn nhiều hơn 1/2 hoặc hết bữa ăn, thỉnh thoảng có bỏ bữa nhưng
                                        có thể ăn thêm bữa)</td>
                                    <td>Trung bình(Hiếm khi ăn hết bữa, ăn ít hơn 1/2 thức ăn, thỉnh thoảng
                                        cần thêm bữa phụ hoặc ăn bằng ống)</td>
                                    <td>Kém(Không ăn được 1 bữa đầy đủ, ăn ít hơn 1/3 thức ăn, cần bổ sung
                                        thêm dịch, ăn đường ống, truyền dịch/truyền tĩnh mạch 5 ngày/lần)
                                    </td>
                                    <td style="text-align:center;"> <el-input v-model="form.dgDinhDuong" size="small"
                                            type="number"></el-input>
                                    </td>
                                    <td style="text-align:center;"> <el-input v-model="form.dgDinhDuong1" size="small"
                                            type="number"></el-input>
                                    </td>
                                </tr>
                                <tr>
                                    <td><b>Ma sát và dịch chuyển</b></td>
                                    <td>
                                    </td>
                                    <td>Không vấn đề gì(di chuyển không cần giúp đỡ, luôn luôn duy trì tư
                                        thế tốt nhất trên giường hay ghế)</td>
                                    <td>Không vấn đề gì(di chuyển không cần giúp đỡ, luôn luôn duy trì tư
                                        thế tốt nhất trên giường hay ghế)</td>
                                    <td>Có vấn đề(Cần giúp đỡ tối đa khi di chuyển, thường xuyên bị trượt
                                        xuống, tình trạng liệt hay co cứng)</td>
                                    <td style="text-align:center;"> <el-input v-model="form.maSat" size="small"
                                            type="number"></el-input>
                                    </td>
                                    <td style="text-align:center;"> <el-input v-model="form.maSat1" size="small"
                                            type="number"></el-input>
                                    </td>
                                </tr>

                                <tr>
                                    <td><b>Người đánh giá</b></td>
                                    <td>
                                    </td>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td style="text-align:center;"> <el-form-item>
                                            <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.nguoiDG"
                                                :label="(item) =>
                                                    `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                                    " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%"
                                                size="small"></base-select-async>
                                        </el-form-item>
                                    </td>
                                    <td style="text-align:center;"> <el-form-item>
                                            <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.nguoiDG1"
                                                :label="(item) =>
                                                    `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                                    " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%"
                                                size="small"></base-select-async>
                                        </el-form-item>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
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
import { detail, update } from "@/api/benh-an-danh-gia-loet";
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