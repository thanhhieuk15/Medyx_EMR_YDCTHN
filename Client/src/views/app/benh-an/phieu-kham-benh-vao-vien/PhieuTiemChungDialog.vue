<template>
    <div>
        <v-dialog v-model="show_dialog" scrollable max-width="1000px">
            <el-form :model="form" :rules="rules" ref="form">
                <v-card>
                    <v-card-title>Thêm Phiếu tiêm chủng</v-card-title>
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
                                    <el-form-item label="Họ tên bố/mẹ">
                                        <el-input v-model="form.hoTenBo" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" class="padding-cols">
                                    <el-form-item label="Ngày sinh">
                                        <el-date-picker v-model="form.ngaySinh" type="datetime" size="small"
                                            placeholder="dd/mm/yyyy hh:mm" style="width: 100%" format="dd/MM/yyyy HH:mm"
                                            value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" class="padding-cols">
                                    <el-form-item label="Tuổi thai:">
                                        <el-input type="number" v-model="form.tuoiThai" size="mini" :step="0.01"
                                            controls-position="right" style="width: 100%"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" class="padding-cols">
                                    <el-form-item label="Cân Nặng:">
                                        <el-input type="number" v-model="form.canNang" size="mini" :step="0.01"
                                            controls-position="right" style="width: 100%"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" class="padding-cols">
                                    <el-form-item label="Thân nhiệt:">
                                        <el-input type="number" v-model="form.nhietDo" size="mini" :step="0.01"
                                            controls-position="right" style="width: 100%"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" class="padding-cols">
                                    <el-form-item label="Mẹ đã xét nghiệm HbsAg:">
                                        <el-radio-group v-model="form.hbsAg" style="width: 100%">
                                            <el-radio :label="true">Có</el-radio>
                                            <el-radio :label="false">Không</el-radio>
                                        </el-radio-group>
                                    </el-form-item>
                                </v-col>
                                 <v-col cols="6" class="padding-cols">
                                    <el-form-item label="Kết quả">
                                        <el-radio-group v-model="form.kq" style="width: 100%">
                                            <el-radio :label="true">Có</el-radio>
                                            <el-radio :label="false">Không</el-radio>
                                        </el-radio-group>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="12" sm="12" class="padding-cols">
                                    <el-form-item label="I.Khám sàng lọc">
                                    </el-form-item>
                                </v-col>
                                <v-col cols="12" sm="12" class="padding-cols">
                                    <el-form-item label="Các dấy hiệu nhận biết">
                                    </el-form-item>
                                </v-col>
                                <v-col xl="12" lg="12" md="12" class="padding-cols">
                                    <el-form-item label="1.Tình trạng sức khỏe chưa ổn định">
                                        <input type="checkbox" v-model="form.skChuaOn" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>
                                <v-col xl="12" lg="12" md="12" class="padding-cols">
                                    <el-form-item
                                        label="2.Sốt/Hạ thân nhiệt (Sốt: nhiệt độ ≥ 38 ºC; Hạ thân nhiệt: nhiệt độ ≤ 35,5 ºC)">
                                        <input type="checkbox" v-model="form.sot" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>
                                <v-col xl="12" lg="12" md="12" class="padding-cols">
                                    <el-form-item label="3. Khóc bé hoặc không khóc">
                                        <input type="checkbox" v-model="form.khoc" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>
                                <v-col xl="12" lg="12" md="12" class="padding-cols">
                                    <el-form-item label="4. Da, môi không hồng">
                                        <input type="checkbox" v-model="form.da" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>
                                <v-col xl="12" lg="12" md="12" class="padding-cols">
                                    <el-form-item label="5. Bú kém hoặc bỏ bú">
                                        <input type="checkbox" v-model="form.bu" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>
                                <v-col xl="12" lg="12" md="12" class="padding-cols">
                                    <el-form-item label="6. Tuổi thai < 28 tuần">
                                        <input type="checkbox" v-model="form.tuoiThai28" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>
                                <v-col xl="12" lg="12" md="12" class="padding-cols">
                                    <el-form-item label="7. Tuổi thai < 34 tuần*">
                                        <input type="checkbox" v-model="form.tuoiThai34" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>
                                <v-col xl="12" lg="12" md="12" class="padding-cols">
                                    <el-form-item
                                        label="8.Suy giảm miễn dịch chưa xác định mức độ hoặc mức độ nặng, có biểu hiện lâm sàng nghi nhiễm HIV*">
                                        <input type="checkbox" v-model="form.hiv" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>
                                <v-col xl="12" lg="12" md="12" class="padding-cols">
                                    <el-form-item label="9. Các chống chỉ định">
                                        <input type="checkbox" v-model="form.chongChiDinh" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>
                                <v-col cols="12" sm="12" class="padding-cols">
                                    <el-form-item label="Ghi rõ:">
                                        <el-input v-model="form.coChongChiDinh" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khám sàng lọc chuyên khoa">
                                        <el-radio-group v-model="form.kham" style="width: 100%">
                                            <el-radio :label="true">Có</el-radio>
                                            <el-radio :label="false">Không</el-radio>
                                        </el-radio-group>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Chuyên khoa">
                                        <el-input v-model="form.chuyenKhoa" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>

                                <v-col cols="12" sm="12" class="padding-cols">
                                    <el-form-item label="Lý do:">
                                        <el-input v-model="form.lyDo" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="12" sm="12" class="padding-cols">
                                    <el-form-item label="Kết quả:">
                                        <el-input v-model="form.ketQua" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="12" sm="12" class="padding-cols">
                                    <el-form-item label="Kết luận:">
                                        <el-input v-model="form.ketLuan" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Ngày thực hiện">
                                        <el-date-picker v-model="form.ngaySL" type="datetime" size="small"
                                            placeholder="dd/mm/yyyy hh:mm" style="width: 100%" format="dd/MM/yyyy HH:mm"
                                            value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Người thực hiện">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.nguoiSL"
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
import { store } from "@/api/benh-an-phieu-tiem-chung";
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
            tuoiThai: null,
            hbsAg: null,
            kq: null,
            skChuaOn: null,
            sot: null,
            khoc: null,
            da: null,
            bu: null,
            tuoiThai28: null,
            tuoiThai34: null,
            hiv: null,
            chongChiDinh: null,
            coChongChiDinh: null,
            kham: null,
            chuyenKhoa: null,
            lyDo: null,
            ketQua: null,
            ngaySL: null,
            nguoiSL: null,
            ngaySinh: null,
            ketLuan: null,
            hoTenBo: null,
            canNang: null,
            nhietDo: null,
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
