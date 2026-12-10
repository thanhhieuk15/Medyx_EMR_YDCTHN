<template>
    <app-wrapper :idba="id">
        <div class="ma-5">
            <div>
                <div class="d-flex justify-space-between align-flex-end mb-3">
                    <div class="d-flex align-center mb-3">
                        <v-btn class="mr-5" fab small color="primary" depressed outlined @click="goback()">
                            <v-icon dark> mdi-arrow-left </v-icon>
                        </v-btn>
                        <div style="font-size: 20px; font-weight: bold">
                            Phiếu bảng kiểm trước phẫu thuật
                        </div>
                    </div>
                    <div>
                        <div class="d-flex mb-3">
                            <v-btn class="mr-5" color="primary" @click="print" small :disabled="!disableActions.export">
                                <i class="el-icon-printer mr-2"></i>In phiếu bảng kiểm trước phẫu thuật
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
                    <v-col xl="3" lg="4" md="4" class="padding-cols">
                        <el-form-item label="Khoa">
                            <base-select-async v-model="form.sttkhoa" placeholder="Tìm kiếm theo stt khoa điều trị"
                                @get-item="getItemKhoaChamSoc"
                                :label="(item) => `${item.maKhoa} - ${item.khoa.tenKhoa}`" keyValue="stt"
                                :apiFunc="getKhoaDieuTri" style="width: 100%" size="small" :disabled="true">
                            </base-select-async>
                        </el-form-item>
                    </v-col>
                </v-row>
                <v-row>
                    <v-col cols="6">
                        <el-form-item label="Vệ sinh vùng mổ">
                            <el-radio-group v-model="form.veSinhVungMo" style="width: 100%">
                                <el-radio :label="true">Có</el-radio>
                                <el-radio :label="false">Không</el-radio>
                            </el-radio-group>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6">
                        <el-form-item label="Ghi chú">
                            <el-input v-model="form.veSinhVungMo_GC" size="small"></el-input>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6">
                        <el-form-item label="Đánh dấu vùng mổ">
                            <el-radio-group v-model="form.danhDauVungMo" style="width: 100%">
                                <el-radio :label="true">Có</el-radio>
                                <el-radio :label="false">Không</el-radio>
                            </el-radio-group>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6">
                        <el-form-item label="Ghi chú">
                            <el-input v-model="form.danhDauVungMo_GC" size="small"></el-input>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6">
                        <el-form-item label="Thảo bỏ răng giả tháo lắp (nếu có), tháo bỏ trang sức">
                            <el-radio-group v-model="form.thaoTrangSuc" style="width: 100%">
                                <el-radio :label="true">Có</el-radio>
                                <el-radio :label="false">Không</el-radio>
                            </el-radio-group>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6">
                        <el-form-item label="Ghi chú">
                            <el-input v-model="form.thaoTrangSuc_GC" size="small"></el-input>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6">
                        <el-form-item label="Móng chân, móng tay đã được cắt ngắn, tẩy móng(nếu có)">
                            <el-radio-group v-model="form.catMongTay" style="width: 100%">
                                <el-radio :label="true">Có</el-radio>
                                <el-radio :label="false">Không</el-radio>
                            </el-radio-group>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6">
                        <el-form-item label="Ghi chú">
                            <el-input v-model="form.catMongTay_GC" size="small"></el-input>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6">
                        <el-form-item label="Buộc tóc gọn gàng, thay quần áo mổ đúng quy định">
                            <el-radio-group v-model="form.buocToc" style="width: 100%">
                                <el-radio :label="true">Có</el-radio>
                                <el-radio :label="false">Không</el-radio>
                            </el-radio-group>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6">
                        <el-form-item label="Ghi chú">
                            <el-input v-model="form.buocToc_GC" size="small"></el-input>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6">
                        <el-form-item label="Thụt tháo">
                            <el-radio-group v-model="form.thut" style="width: 100%">
                                <el-radio :label="true">Có</el-radio>
                                <el-radio :label="false">Không</el-radio>
                            </el-radio-group>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6">
                        <el-form-item label="Ghi chú">
                            <el-input v-model="form.thut_GC" size="small" type="text"></el-input>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6">
                        <el-form-item label="Nhịn ăn, uống">
                            <el-radio-group v-model="form.nhinAn" style="width: 100%">
                                <el-radio :label="true">Có</el-radio>
                                <el-radio :label="false">Không</el-radio>
                            </el-radio-group>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6">
                        <el-form-item label="Ghi chú">
                            <el-input v-model="form.nhinAn_GC" size="small"></el-input>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6">
                        <el-form-item label="Đeo vòng tên vào tay cho người bệnh">
                            <el-radio-group v-model="form.deoVongTen" style="width: 100%">
                                <el-radio :label="true">Có</el-radio>
                                <el-radio :label="false">Không</el-radio>
                            </el-radio-group>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6">
                        <el-form-item label="Ghi chú">
                            <el-input v-model="form.deoVongTen_GC" size="small"></el-input>
                        </el-form-item>
                    </v-col>
                    <v-col cols="12">
                        <el-form-item label="Thuốc dùng trước mổ:Tên">
                            <el-input v-model="form.thuocDungTruocMo" size="small"></el-input>
                        </el-form-item>
                    </v-col>
                    <v-col cols="12">
                        <el-form-item label="Sử dụng lúc">
                            <el-input v-model="form.suDungLuc" size="small"></el-input>
                        </el-form-item>
                    </v-col>
                    <v-col cols="6">
                        <el-form-item label="TB">
                            <input type="checkbox" v-model="form.tb" :true-value="true" :false-value="false">
                        </el-form-item>
                    </v-col>
                    <v-col cols="6">
                        <el-form-item label="TM">
                            <input type="checkbox" v-model="form.tm" :true-value="true" :false-value="false">
                        </el-form-item>
                    </v-col>
                    <v-col xl="6" lg="6" md="6" class="padding-cols">
                        <el-form-item label="Kiểm tra - ĐD Dụng cụ">
                            <base-select-async v-model="form.ddDungCu" placeholder="Tìm kiếm theo tên" :label="(item) =>
                                `${item.maNv} - ${item.hoTen} ${item.khoa.tenKhoa ? '-' + item.khoa.tenKhoa : ''
                                }`
                                " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%" size="small">
                            </base-select-async>
                        </el-form-item>
                    </v-col>
                    <v-col xl="6" lg="6" md="6" class="padding-cols">
                        <el-form-item label="ĐD Khoa lâm sàng">
                            <base-select-async v-model="form.ddKhoaLS" placeholder="Tìm kiếm theo tên" :label="(item) =>
                                `${item.maNv} - ${item.hoTen} ${item.khoa.tenKhoa ? '-' + item.khoa.tenKhoa : ''
                                }`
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
import {
    detailPhieuBangKiemTruocPT,
    updatePhieuBangKiemTruocPT,
    detroyPhieuBangKiemTruocPT,
    addPhieuBangKiemTruocPT, printDigitalSig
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
                veSinhVungMo: null,
                veSinhVungMo_GC: null,
                danhDauVungMo: null,
                danhDauVungMo_GC: null,
                thaoTrangSuc: null,
                thaoTrangSuc_GC: null,
                catMongTay: null,
                catMongTay_GC: null,
                buocToc: null,
                buocToc_GC: null,
                thut: null,
                thut_GC: null,
                nhinAn: null,
                nhinAn_GC: null,
                deoVongTen: null,
                deoVongTen_GC: null,
                thuocDungTruocMo: null,
                suDungLuc: null,
                tb: null,
                tm: null,
                ddDungCu: null,
                ddKhoaLS: null,
            },
            data: null,

        };
    },
    mounted() {
        this.getData();
    },
    methods: {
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
            let data = await detailPhieuBangKiemTruocPT(this.id, this.stt);
            for (let key in this.form) {
                if (data && data.data && data.data.hasOwnProperty(key)) {
                    this.form[key] = data.data[key];
                }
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
                    await updatePhieuBangKiemTruocPT(this.id, this.stt, this.form);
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
                this.form.idba = this.id;
                this.form.maBa = null;
                this.form.maBn = null;
                try {
                    await addPhieuBangKiemTruocPT(this.form);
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
            const fileSignUrl = `${window.origin}/api/bang-kiem-truoc-pt/${this.id}/print-ba-file/${this.stt}.pdf`;
            window.open(
                fileSignUrl,
                "_blank"
            );
        },
        async printDigitalSig() {
            const loaiTaiLieu = 54
            const response = await printDigitalSig(this.id, this.stt, this.form.sttKhoa);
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
</style>
