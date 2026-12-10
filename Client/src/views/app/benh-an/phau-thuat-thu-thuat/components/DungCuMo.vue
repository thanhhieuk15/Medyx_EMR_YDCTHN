<template>
    <Crud :fields="fields" :apiCrudFunctions="apiCrudFunctions" :apiCategoryFunctions="apiCategoryFunctions"
        :actions="actions" :disableActions="disableActions" primaryKey="stt" label-width="100px" tableHeight="400px"
        :wrapper="false" onlyTable :hasExit="false" ref="table" :customFormFields="customFormFields">
    </Crud>
</template>

<script>
import { index, addDungCuMo,updateDungCuMo, getDMDungCu, getDmDonVi,detroyDungCuMo } from "@/api/dung-cu-mo.js";
import Crud from "@/components/crud/Index.vue";
import { formatDate } from "@/utils/formatters";
import DungCuMoSelection from "./DungCuMoSelection.vue";
export default {
    components: {
        Crud,
    },
    props: {
        title: {
            type: String,
            default: "",
        },
        params: {
            type: Object,
            default: () => { },
        },
        dataDetail: {
            type: Object,
            default: () => { },
        },
        permission: {
            type: Array,
            default: () => [],
        },
        id: {
            type: Number,
        },
        stt: {
            type: Number,
        },
        sttkhoa: {
            type: Number,
        },
    },
    mounted() {

    },
    watch: {
        params: {
            handler: function (neVal) {
                this.$refs.table.reset();
            },
            deep: true,
        },
    },
    methods: {
    
    },
    data: (vm) => ({
        customFormFields: DungCuMoSelection,
        currentUser: JSON.parse(localStorage.getItem("currentUser")),
        fields: [
            {
                text: "STT",
                type: "text",
                sortable: true,
                showable: true,
                filterable: false,
                value: "stt",
                searchValue: "stt",
                width: 70,
                align: "center",

            },
            {
                text: "Tên dụng cụ",
                value: "dungCu.tenDC",
                searchValue: "dungCu.tenDC",
                showable: true,
                filterable: false,
                filterValue: "dungCu.tenDC",
                type: "text",
                width: 200,
                form: {
                    value: "maDC",
                    fromValue: "dungCu.maDC",
                    default: null,
                    creatable: true,
                    editable: true,
                    type: "select-async",
                    label: (item) => `${item.maDC}- ${item.tenDC} `,
                    keyValue: "maDC",
                    apiFunc: getDMDungCu,
                },

            },
            {
                text: "Đơn vị",
                value: "donVi.tenDvt",
                searchValue: "donVi.tenDvt",
                showable: true,
                filterable: false,
                filterValue: "donVi.tenDvt",
                type: "text",
                width: 200,
            },
            {
                text: "Số lượng trước mổ",
                type: "text",
                sortable: true,
                showable: true,
                filterable: false,
                value: "slTruoc",
                searchValue: "slTruoc",
                width: 250,
                form: {
                    value: "slTruoc",
                    fromValue: "slTruoc",
                    type: "text",
                    creatable: true,
                    editable: true,
                    disabled: (formType) => formType === 'create'


                },
            },
            {
                text: "Số lượng sau mổ",
                type: "text",
                sortable: true,
                showable: true,
                filterable: false,
                value: "slSau",
                searchValue: "slSau",
                width: 250,
                form: {
                    value: "slSau",
                    fromValue: "slSau",
                    type: "text",
                    creatable: true,
                    editable: true,
                    disabled: (formType) => formType === 'create'
                },
            },
            {
                text: "Ghi chú",
                type: "text",
                sortable: true,
                showable: true,
                filterable: false,
                value: "ghiChu",
                searchValue: "ghiChu",
                width: 250,
                form: {
                    value: "ghiChu",
                    fromValue: "ghiChu",
                    type: "text",
                    creatable: true,
                    editable: true,

                },
            },

        ],
        apiCategoryFunctions: {
            getDmDonVi: {
                func: getDmDonVi,
                textField: "tenDvt",
                valueField: "maDvt",
            },
            getDMDungCu: {
                func:  getDMDungCu,
                textField: "tenDC",
                valueField: "maDC",
            },
        },
        actions: ["edit", "delete", "create"],
        disableActions: {
            edit: (item) => item.huy,
            delete: (item) => item.huy,
        },

    }),
    computed: {
        apiCrudFunctions() {
            const id = this.id;
            return {
                index: async (params) => {
                    try {
                        const response = await index(id, params);
                        return response;
                    } catch (error) {
                        console.error("Lỗi khi tải dữ liệu:", error);
                        return null;
                    }
                },
                store: async (data) => {
                    try {
                        await addDungCuMo({
                            idba: id,
                            sttkhoa:this.sttkhoa,
                            ...data,
                        });
                        this.$refs.table.refresh();
                    } catch (error) {
                        console.error("Lỗi khi thêm dữ liệu:", error);
                    }
                },
                update: async (...data) => {
                    try {
                        await updateDungCuMo(id, this.stt, this.sttkhoa, data[1]);
                        this.$refs.table.load(response.data);
                    } catch (error) {
                        console.error("Lỗi khi cập nhật:", error);
                    }
                },
                destroy: async (...data) => {
                    try {
                        await detroyDungCuMo(id, this.stt, this.sttkhoa);
                        this.$refs.table.refresh();
                    } catch (error) {
                        console.error("Lỗi khi xóa:", error);
                    }
                },
            };
        },
    },

};
</script>