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
                                    ? "Chi tiết phiếu khám nhận định ban đầu vào viện"
                                    : "Thêm mới phiếu khám nhận định ban đầu vào viện"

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
                            <base-select-async v-model="form.sttKhoa" placeholder="Tìm kiếm theo stt khoa điều trị"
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
                            <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.nguoiDG" :label="(item) =>
                                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%"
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
import { detail, update } from "@/api/benh-an-ndbdvv";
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
                stt: null,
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
                stt: null,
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
                const fileSignUrl = `${host}/api/benh-an-ndbdvv/${this.id}/print-ba-file/${this.stt}_${this.form.sttKhoa}.pdf`;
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