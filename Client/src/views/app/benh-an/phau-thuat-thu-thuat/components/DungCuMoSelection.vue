<template>
    <Fragment>

        <el-form-item prop="maDC" :style="{ 'margin-bottom': 0 }">
            <portal :to="isEditForm
                ? `${crudId}-editing-${this.currentEditingRowId}-maDC`
                : `${crudId}-creating-maDC`
                ">
                <base-select-async v-model="form.maDC" :label="(item) =>
                    `${item.maDC}-${item.tenDC}`
                    " keyValue="maDC" :apiFunc="getDMDungCu">
                </base-select-async>
            </portal>
        </el-form-item>

        <el-form-item prop="slTruoc" :style="{ 'margin-bottom': 0 }">
            <portal :to="isEditForm
                ? `${crudId}-editing-${this.currentEditingRowId}-slTruoc`
                : `${crudId}-creating-slTruoc`
                ">
                <el-input v-model="form.slTruoc" size="small" type="number"></el-input>
            </portal>
        </el-form-item>
        <el-form-item prop="slSau" :style="{ 'margin-bottom': 0 }">
            <portal :to="isEditForm
                ? `${crudId}-editing-${this.currentEditingRowId}-slSau`
                : `${crudId}-creating-slSau`
                ">
                <el-input v-model="form.slSau" size="small"  type="number"></el-input>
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
import { getDMDungCu } from "@/api/dung-cu-mo.js";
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
        async getDMDungCu(params) {
            return await getDMDungCu(params);
        },



    },
};
</script>