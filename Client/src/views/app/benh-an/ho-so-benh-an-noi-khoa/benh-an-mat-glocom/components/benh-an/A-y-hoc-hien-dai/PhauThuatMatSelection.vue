<template>
    <Fragment>
        <el-form-item prop="loaiPTTT" :style="{ 'margin-bottom': 0 }">
            <portal :to="isEditForm
                ? `editing-${this.currentEditingRowId}-loaiPTTT`
                : 'creating-loaiPTTT'
                ">
                <base-select-async v-model="form.loaiPTTT" :label="(item) =>
                    `${item.ma}-${item.ten}`
                    " keyValue="ma" :apiFunc="getLoaiPTMat({ TenCombo: 'LoaiPT' })">
                </base-select-async>
            </portal>
        </el-form-item>
        <el-form-item prop="thoiDiemPhauThuat" :style="{ 'margin-bottom': 0 }">
            <portal :to="isEditForm
                ? `${crudId}-editing-${this.currentEditingRowId}-thoiDiemPhauThuat`
                : `${crudId}-creating-thoiDiemPhauThuat`
                ">
                <el-date-picker v-model="form.thoiDiemPhauThuat" type="datetime" size="small"
                    placeholder="dd/mm/yyyy hh:mm" style="width: 100%" format="dd/MM/yyyy HH:mm"
                    value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
            </portal>
        </el-form-item>
        <el-form-item prop="noiPhauThuat" :style="{ 'margin-bottom': 0 }">
            <portal :to="isEditForm
                ? `editing-${this.currentEditingRowId}-noiPhauThuat`
                : 'creating-noiPhauThuat'
                ">
                <base-select-async v-model="form.noiPhauThuat" :label="(item) =>
                    `${item.ma}-${item.ten}`
                    " keyValue="ma" :apiFunc="getLoaiPTMat({ TenCombo: 'NoiPT' })">
                </base-select-async>
            </portal>
        </el-form-item>

    </Fragment>
</template>

<script>
import { getLoaiPTMat } from "@/api/benh-an.js";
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
        async getNoiPT(params) {
            return await getLoaiPTMat({ TenCombo: "NoiPT" });
        },
        async getLoaiPTMat(params) {
            return await getLoaiPTMat({ TenCombo: "LoaiPT" });
        },

    },
};
</script>