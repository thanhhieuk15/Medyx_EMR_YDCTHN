<template>
    <div>
        <v-dialog v-model="show_dialog" scrollable max-width="1000px">
            <el-form :model="form" :rules="rules" ref="form">
                <v-card>
                    <v-card-title>Thêm Phiếu nhận định ban đầu</v-card-title>
                    <v-card-text class="mt-4">
                        <v-container>
                            <v-row>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Khoa">
                                        <base-select-async v-model="form.sttKhoa"
                                            placeholder="Tìm kiếm theo stt khoa điều trị" @get-item="getItemKhoaChamSoc"
                                            :label="(item) => `${item.maKhoa} - ${item.khoa.tenKhoa}`" keyValue="stt"
                                            :apiFunc="getKhoaDieuTri" style="width: 100%" size="small">
                                        </base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Tiền sử dị ứng">
                                        <el-radio-group v-model="form.tienSuDiUng" style="width: 100%">
                                            <el-radio :label="true">Có</el-radio>
                                            <el-radio :label="false">Không</el-radio>
                                        </el-radio-group>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Ghi rõ tiền sử dị ứng">
                                        <el-input v-model="form.moTaTSDU" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Đánh giá đau">
                                        <el-radio-group v-model="form.danhGiaDau" style="width: 100%">
                                            <el-radio :label="true">Có</el-radio>
                                            <el-radio :label="false">Không</el-radio>
                                        </el-radio-group>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Vị trí">
                                        <el-input v-model="form.viTri" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Thang điểm Vas">
                                        <el-input v-model="form.thangDiemVAS" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Tri giác">
                                        <el-radio-group v-model="form.triGiac" style="width: 100%">
                                            <el-radio :label="1">Tỉnh táo</el-radio>
                                            <el-radio :label="2">Lơ mơ</el-radio>
                                            <el-radio :label="3">Hôn mê</el-radio>
                                            <el-radio :label="4">Khác</el-radio>
                                        </el-radio-group>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khác">
                                        <el-input v-model="form.triGiacKhac" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Da, niêm mạc">
                                        <el-radio-group v-model="form.da" style="width: 100%">
                                            <el-radio :label="1">Bình thường</el-radio>
                                            <el-radio :label="2">Hồng</el-radio>
                                            <el-radio :label="3">Nhợt</el-radio>
                                            <el-radio :label="4">Xanh</el-radio>
                                            <el-radio :label="5">Khác</el-radio>
                                        </el-radio-group>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khác">
                                        <el-input v-model="form.daKhac" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Loét do tì đẻ">
                                        <el-radio-group v-model="form.loet" style="width: 100%">
                                            <el-radio :label="true">Có (Thực hiển đánh giá nguy cơ)</el-radio>
                                            <el-radio :label="false">Không</el-radio>
                                        </el-radio-group>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Đánh giá loét">
                                        <el-input v-model="form.danhGiaLoet" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Kiểu thở">
                                        <el-radio-group v-model="form.kieuTho" style="width: 100%">
                                            <el-radio :label="1">Bình thường</el-radio>
                                            <el-radio :label="2">Khó thở</el-radio>
                                            <el-radio :label="3">Thở rít</el-radio>
                                            <el-radio :label="4">Khác</el-radio>
                                        </el-radio-group>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khác">
                                        <el-input v-model="form.kieuThoKhac" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Ho">
                                        <el-radio-group v-model="form.ho" style="width: 100%">
                                            <el-radio :label="1">Không ho</el-radio>
                                            <el-radio :label="2">Ho không đờm</el-radio>
                                            <el-radio :label="3">Ho có đờm</el-radio>
                                            <el-radio :label="4">Khác</el-radio>
                                        </el-radio-group>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khác">
                                        <el-input v-model="form.hoKhac" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Tim mạch">
                                        <el-radio-group v-model="form.timMach" style="width: 100%">
                                            <el-radio :label="1">Mạch đều</el-radio>
                                            <el-radio :label="2">Mạch không đều</el-radio>
                                            <el-radio :label="3">Khác</el-radio>
                                        </el-radio-group>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khác">
                                        <el-input v-model="form.timMachKhac" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Ăn uống">
                                        <el-radio-group v-model="form.an" style="width: 100%">
                                            <el-radio :label="1">Bình thường</el-radio>
                                            <el-radio :label="2">Ngon miệng</el-radio>
                                            <el-radio :label="3">Chán ăn</el-radio>
                                            <el-radio :label="4">Khác</el-radio>
                                        </el-radio-group>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khác">
                                        <el-input v-model="form.anKhac" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Kiểu ăn">
                                        <el-radio-group v-model="form.kieuAn" style="width: 100%">
                                            <el-radio :label="1">Tự ăn được</el-radio>
                                            <el-radio :label="2">Ống thông dạ dày</el-radio>
                                            <el-radio :label="3">Khác</el-radio>
                                        </el-radio-group>
                                    </el-form-item>

                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khác">
                                        <el-input v-model="form.kieuAnKhac" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Đại tiện">
                                        <el-radio-group v-model="form.daiTien" style="width: 100%">
                                            <el-radio :label="1">Bình thường</el-radio>
                                            <el-radio :label="2">Không tự chủ</el-radio>
                                            <el-radio :label="3">Khác</el-radio>
                                        </el-radio-group>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khác">
                                        <el-input v-model="form.daiTienKhac" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Tiểu tiện">
                                        <el-radio-group v-model="form.tieuTien" style="width: 100%">
                                            <el-radio :label="1">Bình thường</el-radio>
                                            <el-radio :label="2">Không tự chủ</el-radio>
                                            <el-radio :label="3">Khác</el-radio>
                                        </el-radio-group>
                                    </el-form-item>

                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khác">
                                        <el-input v-model="form.tieuTienKhac" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khả năng nghe">
                                        <el-radio-group v-model="form.nghe" style="width: 100%">
                                            <el-radio :label="1">Bình thường</el-radio>
                                            <el-radio :label="2">Hỗ trợ</el-radio>
                                            <el-radio :label="3">Không nghe được</el-radio>
                                            <el-radio :label="4">Khác</el-radio>
                                        </el-radio-group>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khác">
                                        <el-input v-model="form.ngheKhac" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khả năng nói">
                                        <el-radio-group v-model="form.noi" style="width: 100%">
                                            <el-radio :label="1">Bình thường</el-radio>
                                            <el-radio :label="2">Nói ngọng</el-radio>
                                            <el-radio :label="3">Thất ngôn</el-radio>
                                            <el-radio :label="4">Khác</el-radio>
                                        </el-radio-group>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khác">
                                        <el-input v-model="form.noiKhac" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khả năng nhìn">
                                        <el-radio-group v-model="form.nhin" style="width: 100%">
                                            <el-radio :label="1">Bình thường</el-radio>
                                            <el-radio :label="2">Nhìn mờ</el-radio>
                                            <el-radio :label="3">Không nhìn thấy</el-radio>
                                            <el-radio :label="4">Khác</el-radio>
                                        </el-radio-group>
                                    </el-form-item>

                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khác">
                                        <el-input v-model="form.nhinKhac" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Vận động">
                                        <el-radio-group v-model="form.vanDong" style="width: 100%">
                                            <el-radio :label="1">Tự đi được</el-radio>
                                            <el-radio :label="2">Hỗ trợ</el-radio>
                                            <el-radio :label="3">Phụ thuộc hoàn toàn</el-radio>
                                        </el-radio-group>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Vệ sinh cá nhân">
                                        <el-radio-group v-model="form.vSCN" style="width: 100%">
                                            <el-radio :label="1">Tự làm được</el-radio>
                                            <el-radio :label="2">Hỗ trợ</el-radio>
                                            <el-radio :label="3">Phụ thuộc hoàn toàn</el-radio>
                                        </el-radio-group>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Vấn đề khác">
                                        <el-input v-model="form.vanDeKhac" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Ngày DG">
                                        <el-date-picker v-model="form.ngayDG" type="datetime" size="small"
                                            placeholder="dd/mm/yyyy hh:mm" style="width: 100%" format="dd/MM/yyyy HH:mm"
                                            value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Bác sĩ điều trị">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.nguoiDG"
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
import { store } from "@/api/benh-an-ndbdvv";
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
            tienSuDiUng: null,
            moTaTSDU: null,
            danhGiaDau: null,
            viTri: null,
            thangDiemVAS: null,
            triGiac: null,
            triGiacKhac: null,
            da: null,
            daKhac: null,
            loet: null,
            danhGiaLoet: null,
            kieuTho: null,
            kieuThoKhac: null,
            ho: null,
            hoKhac: null,
            timMach: null,
            timMachKhac: null,
            an: null,
            anKhac: null,
            kieuAn: null,
            kieuAnKhac: null,
            daiTien: null,
            daiTienKhac: null,
            tieuTien: null,
            tieuTienKhac: null,
            nghe: null,
            ngheKhac: null,
            noi: null,
            noiKhac: null,
            nhin: null,
            nhinKhac: null,
            vanDong: null,
            vSCN: null,
            vanDeKhac: null,
            ngayDG: null,
            nguoiDG: null,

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
