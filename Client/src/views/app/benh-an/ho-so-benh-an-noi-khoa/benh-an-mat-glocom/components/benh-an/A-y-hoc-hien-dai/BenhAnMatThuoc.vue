<template>
    <Crud :fields="fields" :apiCrudFunctions="apiCrudFunctions" :apiCategoryFunctions="apiCategoryFunctions"
        :actions="actions" :disableActions="disableActions" primaryKey="idba.stt" label-width="100px"
        tableHeight="400px" :wrapper="false" onlyTable :hasExit="false" ref="table"
        :customFormFields="customFormFields">
    </Crud>
</template>

<script>
import { getBenhAnMatThuoc, addBenhAnMatThuoc, updateBenhAnMatThuoc, detroyBenhAnMatThuoc } from "@/api/benh-an.js";
import Crud from "@/components/crud/Index.vue";
import { formatDate } from "@/utils/formatters";
import BenhAnMatThuocSelection from "./BenhAnMatThuocSelection.vue";
import { GetDMThuoc } from "@/api/phieu-gay-me-te-c.js";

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
    data: (vm) => ({
        customFormFields: BenhAnMatThuocSelection,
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
                text: "Mắt",
                type: "text",
                sortable: true,
                showable: true,
                filterable: false,
                value: "mat",
                searchValue: "mat",
                width: 200,
                form: {
                    value: "mat",
                    fromValue: "mat",
                    type: "text",
                    creatable: true,
                    editable: true,
                    rules: [
                        {
                            validator: (v) => v !== null && v !== undefined,
                            message: "Trường này bắt buộc nhập",
                        },

                    ],
                },
            },
            {
                text: "Tên thuốc",
                value: "dmThuoc.tenTm",
                searchValue: "dmThuoc.tenTm",
                showable: true,
                filterable: false,
                type: "text",
                align: "center",
                width: 200,
                form: {
                    value: "tenThuoc",
                    fromValue: "dmThuoc.maThuoc",
                    default: null,
                    creatable: true,
                    editable: true,
                    type: "select-async",
                    label: (item) => `${item.tenTm} - ${item.maThuoc}`,
                    keyValue: "maThuoc",
                    apiFunc: GetDMThuoc,
                },
            },
            {
                text: "Liều dùng",
                type: "text",
                sortable: true,
                showable: true,
                filterable: false,
                value: "lieuDung",
                searchValue: "lieuDung",
                width: 200,
                form: {
                    value: "lieuDung",
                    fromValue: "lieuDung",
                    type: "text",
                    creatable: true,
                    editable: true,
                    rules: [
                        {
                            validator: (v) => v !== null && v !== undefined,
                            message: "Trường này bắt buộc nhập",
                        },

                    ],
                },
            },
            {
                text: "Thời gian đã dùng",
                type: "datetime",
                sortable: false,
                showable: true,
                filterable: false,
                value: "thoiGianSD",
                searchValue: "thoiGianSD",
                width: 150,
                align: "center",
                formatter: function (_, __, value) {
                    return formatDate(value);
                },
                form: {
                    value: "thoiGianSD",
                    fromValue: "thoiGianSD",
                    default: 1,
                    type: "datetime",
                    creatable: true,
                    editable: true,
                    rules: [
                        {
                            validator: (v) => v !== null && v !== undefined,
                            message: "Trường này bắt buộc nhập",
                        },

                    ],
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
                    rules: [
                        {
                            validator: (v) => v !== null && v !== undefined,
                            message: "Trường này bắt buộc nhập",
                        },

                    ],
                },
            },

        ],
        apiCategoryFunctions: {
           
        },
        actions: ["edit", "delete", "create"],
        disableActions: {
            edit: (item) => item.huy,
            delete: (item) => item.huy,
        },

    }),
    computed: {
        apiCrudFunctions() {

            const id = window.location.pathname.split("/").filter(Boolean).at(-1);
            return {
                index: async (params) => {
                    try {
                        const response = await getBenhAnMatThuoc(id);
                        return response;
                    } catch (error) {
                        console.error("Lỗi khi tải dữ liệu:", error);
                        return null;
                    }
                },
                store: async (data) => {
                    try {
                        await addBenhAnMatThuoc({
                            idba: id,
                            ...data,
                        });
                        this.$refs.table.refresh();
                    } catch (error) {
                        console.error("Lỗi khi thêm dữ liệu:", error);
                    }
                },
                update: async (...data) => {
                    try {
                        data[2].STT = data[1];
                        await updateBenhAnMatThuoc(id, data[1], data[2]);
                        this.$refs.table.load(response.data);
                    } catch (error) {
                        console.error("Lỗi khi cập nhật:", error);
                    }
                },
                destroy: async (...data) => {
                    try {
                        await detroyBenhAnMatThuoc(id, data[1]);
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