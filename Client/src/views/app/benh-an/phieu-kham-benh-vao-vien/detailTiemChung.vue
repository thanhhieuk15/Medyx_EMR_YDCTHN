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
                                    ? "Chi tiết phiếu đánh giá và can thiệp té ngã"
                                    : "Thêm mới phiếu đánh giá và can thiệp té ngã"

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
                        <el-form-item label="Khoa">
                            <base-select-async v-model="form.sttkhoa" placeholder="Tìm kiếm theo stt khoa điều trị"
                                @get-item="getItemKhoaChamSoc"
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
                            <input type="checkbox" v-model="form.skChuaOn" :true-value="true" :false-value="false">
                        </el-form-item>
                    </v-col>
                    <v-col xl="12" lg="12" md="12" class="padding-cols">
                        <el-form-item
                            label="2.Sốt/Hạ thân nhiệt (Sốt: nhiệt độ ≥ 38 ºC; Hạ thân nhiệt: nhiệt độ ≤ 35,5 ºC)">
                            <input type="checkbox" v-model="form.sot" :true-value="true" :false-value="false">
                        </el-form-item>
                    </v-col>
                    <v-col xl="12" lg="12" md="12" class="padding-cols">
                        <el-form-item label="3. Khóc bé hoặc không khóc">
                            <input type="checkbox" v-model="form.khoc" :true-value="true" :false-value="false">
                        </el-form-item>
                    </v-col>
                    <v-col xl="12" lg="12" md="12" class="padding-cols">
                        <el-form-item label="4. Da, môi không hồng">
                            <input type="checkbox" v-model="form.da" :true-value="true" :false-value="false">
                        </el-form-item>
                    </v-col>
                    <v-col xl="12" lg="12" md="12" class="padding-cols">
                        <el-form-item label="5. Bú kém hoặc bỏ bú">
                            <input type="checkbox" v-model="form.bu" :true-value="true" :false-value="false">
                        </el-form-item>
                    </v-col>
                    <v-col xl="12" lg="12" md="12" class="padding-cols">
                        <el-form-item label="6. Tuổi thai < 28 tuần">
                            <input type="checkbox" v-model="form.tuoiThai28" :true-value="true" :false-value="false">
                        </el-form-item>
                    </v-col>
                    <v-col xl="12" lg="12" md="12" class="padding-cols">
                        <el-form-item label="7. Tuổi thai < 34 tuần*">
                            <input type="checkbox" v-model="form.tuoiThai34" :true-value="true" :false-value="false">
                        </el-form-item>
                    </v-col>
                    <v-col xl="12" lg="12" md="12" class="padding-cols">
                        <el-form-item
                            label="8.Suy giảm miễn dịch chưa xác định mức độ hoặc mức độ nặng, có biểu hiện lâm sàng nghi nhiễm HIV*">
                            <input type="checkbox" v-model="form.hiv" :true-value="true" :false-value="false">
                        </el-form-item>
                    </v-col>
                    <v-col xl="12" lg="12" md="12" class="padding-cols">
                        <el-form-item label="9. Các chống chỉ định">
                            <input type="checkbox" v-model="form.chongChiDinh" :true-value="true" :false-value="false">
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
                            <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.nguoiSL" :label="(item) =>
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
import { detail, update } from "@/api/benh-an-phieu-tiem-chung";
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
                sttkhoa: null,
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
            dialogVisible: false,
            formDataBa: null,
            rules: {
                sttkhoa: [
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
                sttkhoa: null,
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
                const fileSignUrl = `${host}/api/benh-an-ndbdvv/${this.id}/print-ba-file/${this.stt}_${this.form.sttkhoa}.pdf`;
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