<template>
    <Fragment>
        <el-form-item prop="mat" :style="{ 'margin-bottom': 0 }">
            <portal :to="isEditForm
                ? `${crudId}-editing-${this.currentEditingRowId}-mat`
                : `${crudId}-creating-mat`
                ">
                <el-input v-model="form.mat" size="small"></el-input>
            </portal>
        </el-form-item>
        <el-form-item prop="tenThuoc" :style="{ 'margin-bottom': 0 }">

            <portal :to="isEditForm
                ? `editing-${this.currentEditingRowId}-tenThuoc`
                : 'creating-tenThuoc'
                ">
                <base-select-async v-model="form.tenThuoc" :label="(item) =>
                    `${item.tenTm} - ${item.maThuoc}`
                    " keyValue="maThuoc" :apiFunc="getDMThuoc">
                </base-select-async>
            </portal>
        </el-form-item>
        <el-form-item prop="lieuDung" :style="{ 'margin-bottom': 0 }">
            <portal :to="isEditForm
                ? `${crudId}-editing-${this.currentEditingRowId}-lieuDung`
                : `${crudId}-creating-lieuDung`
                ">
                <el-input v-model="form.lieuDung" size="small"></el-input>
            </portal>
        </el-form-item>
        <el-form-item prop="thoiGianSD" :style="{ 'margin-bottom': 0 }">
            <portal :to="isEditForm
                ? `${crudId}-editing-${this.currentEditingRowId}-thoiGianSD`
                : `${crudId}-creating-thoiGianSD`
                ">
                <el-date-picker v-model="form.thoiGianSD" type="datetime" size="small" placeholder="dd/mm/yyyy hh:mm"
                    style="width: 100%" format="dd/MM/yyyy HH:mm" value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
            </portal>
        </el-form-item>
        <el-form-item prop="ghiChu" :style="{ 'margin-bottom': 0 }">
            <portal :to="isEditForm
                ? `${crudId}-editing-${this.currentEditingRowId}-ghiChu`
                : `${crudId}-creating-ghiChu`
                ">
                <el-input v-model="form.ghiChu" size="small"></el-input>
            </portal>
        </el-form-item>

    </Fragment>
</template>

<script>
import { GetDMThuoc } from "@/api/phieu-gay-me-te-c.js";
export default {
    props: {
        form: Object,
        crudId: String,
        currentEditingRowId: String,
        isEditForm: {
            type: Boolean,
            default: false,
        },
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


    },
};
</script>