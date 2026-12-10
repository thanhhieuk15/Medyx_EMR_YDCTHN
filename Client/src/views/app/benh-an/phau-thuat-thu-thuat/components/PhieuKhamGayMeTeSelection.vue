<template>
    <Fragment>

        <el-form-item prop="ngayNhap" :style="{ 'margin-bottom': 0 }">
            <portal :to="isEditForm
                ? `${crudId}-editing-${this.currentEditingRowId}-ngayNhap`
                : `${crudId}-creating-ngayNhap`
                ">
                <el-date-picker v-model="form.ngayNhap" type="datetime" size="small" placeholder="dd/mm/yyyy hh:mm"
                    style="width: 100%" format="dd/MM/yyyy HH:mm" value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
            </portal>
        </el-form-item>

        <el-form-item prop="giaTri" :style="{ 'margin-bottom': 0 }" v-if="loai >= 1 && loai <= 12">
            <portal :to="isEditForm
                ? `${crudId}-editing-${this.currentEditingRowId}-giaTri`
                : `${crudId}-creating-giaTri`
                ">
                <el-input v-model="form.giaTri" size="small" type="text"></el-input>
            </portal>
        </el-form-item>
        <el-form-item prop="giaTri" :style="{ 'margin-bottom': 0 }" v-if="loai == 14 || loai == 15">
            <portal :to="isEditForm
                ? `${crudId}-editing-${this.currentEditingRowId}-giaTri`
                : `${crudId}-creating-giaTri`
                ">
                <base-select-async v-model="form.giaTri" :label="(item) =>
                    `${item.tenTm} - ${item.maThuoc}`
                    " keyValue="maThuoc" :apiFunc="getDMThuoc">
                </base-select-async>
            </portal>
        </el-form-item>
        <el-form-item prop="donVi" :style="{ 'margin-bottom': 0 }" v-if="[12, 13, 14, 15].includes(loai)">
            <portal :to="isEditForm
                ? `${crudId}-editing-${this.currentEditingRowId}-donVi`
                : `${crudId}-creating-donVi`
                ">
                <base-select-async v-model="form.donVi" :label="(item) =>
                    `${item.maDvt}-${item.tenDvt}`
                    " keyValue="maDvt" :apiFunc="getDmDonVi">
                </base-select-async>
            </portal>
        </el-form-item>
        <el-form-item prop="soLuong" v-if="loai == 14 || loai == 15" :style="{ 'margin-bottom': 0 }">
            <portal :to="isEditForm
                ? `${crudId}-editing-${this.currentEditingRowId}-soLuong`
                : `${crudId}-creating-soLuong`
                ">
                <el-input v-model="form.soLuong" size="small" type="text"></el-input>
            </portal>
        </el-form-item>
    </Fragment>
</template>

<script>
import { GetDMThuoc } from "@/api/phieu-gay-me-te-c.js";
import { getDmDonVi } from "@/api/dung-cu-mo.js";
export default {
    props: {
        form: Object,
        crudId: String,
        currentEditingRowId: String,
        isEditForm: {
            type: Boolean,
            default: false,
        },
        loai: Number
    },
    data() {
        return {
        };
    },
    watch: {
        currentEditingRowId() {

        },
    },
    created() {

    },
    methods: {
        async getDMThuoc(params) {
            return await GetDMThuoc(params);
        },
        async getDmDonVi(params) {
            return await getDmDonVi(params);
        },
    },
};
</script>