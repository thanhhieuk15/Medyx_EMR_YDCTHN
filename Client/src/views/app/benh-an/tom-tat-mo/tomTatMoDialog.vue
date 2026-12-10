<template>
    <div>
        <v-dialog v-model="show_dialog" scrollable max-width="1000px">
            <el-form :model="form" :rules="rules" ref="form">
                <v-card>
                    <v-card-title>Thêm Tóm tắt thông qua mổ</v-card-title>
                    <v-card-text class="mt-4">
                        <v-container>
                            <v-row class="">
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khoa">
                                        <base-select-async v-model="form.sttKhoa"
                                            placeholder="Tìm kiếm theo stt khoa điều trị" @get-item="getItemKhoaChamSoc"
                                            :label="(item) => `${item.maKhoa} - ${item.khoa.tenKhoa}`" keyValue="stt"
                                            :apiFunc="getKhoaDieuTri" style="width: 100%" size="small">
                                        </base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Chẩn đoán trước mổ">
                                        <el-input v-model="form.chanDoanTruocMo" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="12" sm="12" class="padding-cols">
                                    <el-form-item label="Tóm tắt bệnh án mổ">
                                        <el-input v-model="form.tomTatBA" type="textarea" rows="4"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="12" sm="12" class="padding-cols">
                                    <el-form-item label="Các xét nghiệm cơ bản (Ô trống ghi các xet nghiệm)">
                                    </el-form-item>
                                </v-col>
                                <v-col cols="12" sm="12" class="padding-cols">
                                    <el-form-item label="Máu cơ bản">
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Thời gian Quick:">
                                        <el-input v-model="form.quick" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>

                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="TCA">
                                        <el-input v-model="form.tca" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Prothrombine">
                                        <el-input v-model="form.prothrombine" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="HC">
                                        <el-input v-model="form.hc" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Htc">
                                        <el-input v-model="form.htc" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Hgb">
                                        <el-input v-model="form.hgb" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="BC">
                                        <el-input v-model="form.bc" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Trung tính">
                                        <el-input v-model="form.trungTinh" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Nhóm máu">
                                        <el-input v-model="form.nhomMau" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="MC">
                                        <el-input v-model="form.mc" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="MĐ">
                                        <el-input v-model="form.md" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="X-quang tim phổi">
                                        <el-input v-model="form.xQuang" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Điện tâm đồ">
                                        <el-input v-model="form.dienTamDo" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="12" sm="12" class="padding-cols">
                                    <el-form-item label="Sinh hóa">
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Ion đồ:">
                                        <el-input v-model="form.ionDo" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Na+:">
                                        <el-input v-model="form.nA_Plus" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Ca+:">
                                        <el-input v-model="form.ca_Plus" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>

                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Cl:">
                                        <el-input v-model="form.cl" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="K+:">
                                        <el-input v-model="form.k_Plus" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Đạm:">
                                        <el-input v-model="form.dam" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Đường:">
                                        <el-input v-model="form.duong" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Urê:">
                                        <el-input v-model="form.ure" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Bilirubine:">
                                        <el-input v-model="form.bilirubine" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Toàn phần:">
                                        <el-input v-model="form.toanPhan" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Trực tiếp:">
                                        <el-input v-model="form.trucTiep" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Gián tiếp:">
                                        <el-input v-model="form.gianTiep" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="12" sm="12" class="padding-cols">
                                    <el-form-item label="Các xét nghiệm khác:">
                                        <el-input v-model="form.xnKhac" type="textarea" rows="2"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="12" sm="12" class="padding-cols">
                                    <el-form-item label="Nước tiểu">
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Albumine:">
                                        <el-input v-model="form.albumine" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Đường:">
                                        <el-input v-model="form.duong_NT" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="HC:">
                                        <el-input v-model="form.hC_NT" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="BC:">
                                        <el-input v-model="form.bC_NT" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Trụ niệu:">
                                        <el-input v-model="form.truNieu" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="12" sm="12" class="padding-cols">
                                    <el-form-item label="Phòng mổ đã kiểm tra">
                                        <el-input v-model="form.pmDaKT" type="textarea" rows="2"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="12" sm="12" class="padding-cols">
                                    <el-form-item label="Phương pháp phẫu thuật">
                                        <el-input v-model="form.ppPhauThuat" type="textarea" rows="2"></el-input>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="12" sm="12" class="padding-cols">
                                    <el-form-item label="Dự kiến phương pháp vô cảm">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.duKienPPVoCam"
                                            :label="(item) =>
                                                `${item.maCGM} - ${item.tenCGM}`
                                                " keyValue="maCGM" :apiFunc="GetMaGayMe" style="width: 100%" size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Phẫu thuật viên">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.phauThuatVien"
                                            :label="(item) =>
                                                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                                " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%"
                                            size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Dự kiến ngày mổ">
                                        <el-date-picker v-model="form.duKienNgayMo" type="datetime" size="small"
                                            placeholder="dd/mm/yyyy hh:mm" style="width: 100%" format="dd/MM/yyyy HH:mm"
                                            value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Giám đốc duyệt">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.giamDoc"
                                            :label="(item) =>
                                                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                                " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%"
                                            size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Trưởng khoa">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.truongKhoa"
                                            :label="(item) =>
                                                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                                " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%"
                                            size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Bác sĩ gây mê">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.bsGayMe"
                                            :label="(item) =>
                                                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                                " keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%"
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
import { getDichVu, GetMaGayMe } from "@/api/danh-muc";
import { store } from "@/api/benh-an-tom-tat-mo";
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
            stt: null,
            chanDoanTruocMo: null,
            tomTatBA: null,
            quick: null,
            tca: null,
            prothrombine: null,
            hc: null,
            htc: null,
            hgb: null,
            bc: null,
            trungTinh: null,
            nhomMau: null,
            mc: null,
            md: null,
            ionDo: null,
            nA_Plus: null,
            ca_Plus: null,
            cl: null,
            k_Plus: null,
            dam: null,
            duong: null,
            ure: null,
            bilirubine: null,
            toanPhan: null,
            trucTiep: null,
            gianTiep: null,
            albumine: null,
            duong_NT: null,
            hC_NT: null,
            bC_NT: null,
            truNieu: null,
            xQuang: null,
            dienTamDo: null,
            xnKhac: null,
            pmDaKT: null,
            ppPhauThuat: null,
            duKienPPVoCam: null,
            phauThuatVien: null,
            duKienNgayMo: null,
            giamDoc: null,
            truongKhoa: null,
            bsGayMe: null,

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
        async GetMaGayMe(params) {
            return await GetMaGayMe({ ...params });
        },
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
