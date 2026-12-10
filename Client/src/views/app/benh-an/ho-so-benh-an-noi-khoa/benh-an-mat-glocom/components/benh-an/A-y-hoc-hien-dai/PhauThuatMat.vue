<template>
    <Crud :fields="fields" :apiCrudFunctions="apiCrudFunctions" :apiCategoryFunctions="apiCategoryFunctions"
        :actions="actions" :disableActions="disableActions" primaryKey="idba.stt" label-width="100px"
        tableHeight="400px" :wrapper="false" onlyTable :hasExit="false" ref="table" :customFormFields="customFormFields"
        :title="loaiPT == 'MP' ? 'Danh sách mắt phải' : 'Danh sách mắt trái'">
    </Crud>
</template>

<script>
import { getBenhAnMatPT, addBenhAnMatPT, getLoaiPTMat, updateBenhAnMatPT,detroyBenhAnMatPT } from "@/api/benh-an.js";
import Crud from "@/components/crud/Index.vue";
import { formatDate } from "@/utils/formatters";
import PhauThuatMatSelection from "./PhauThuatMatSelection.vue";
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
        loaiPT: {
            type: String,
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
        customFormFields: PhauThuatMatSelection,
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
                width: 100,
                align: "center",

            },
            {
                text: "Loại phẫu thuật thủ thuật",
                value: "tenLoaiPTTT.ten",
                searchValue: "tenLoaiPTTT.ten",
                showable: true,
                filterable: false,
                filterValue: "tenLoaipttt.ten",
                type: "text",
                width: 200,
                form: {
                    value: "loaiPTTT",
                    fromValue: "tenLoaiPTTT.ma",
                    default: null,
                    creatable: true,
                    editable: true,
                    type: "select-async",
                    label: (item) => `${item.ma}- ${item.ten} `,
                    keyValue: "ma",
                    apiFunc: () => getLoaiPTMat({ TenCombo: "LoaiPT" }),
                },

            },
            {
                text: "Thời điểm PT",
                type: "datetime",
                sortable: false,
                showable: true,
                filterable: false,
                value: "thoiDiemPhauThuat",
                searchValue: "thoiDiemPhauThuat",
                width: 200,
                align: "center",
                formatter: function (_, __, value) {
                    return formatDate(value);
                },
                form: {
                    value: "thoiDiemPhauThuat",
                    fromValue: "thoiDiemPhauThuat",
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
                text: "Nơi phẫu thuật",
                value: "tenNoiPT.ten",
                searchValue: "tenNoiPT.ten",
                showable: true,
                filterable: false,
                filterValue: "tenNoiPT.ten",
                type: "text",
                width: 200,
                form: {
                    value: "noiPhauThuat",
                    fromValue: "tenNoiPT.ma",
                    default: null,
                    creatable: true,
                    editable: true,
                    type: "select-async",
                    label: (item) => `${item.ma}- ${item.ten} `,
                    keyValue: "ma",
                    apiFunc: () => getLoaiPTMat({ TenCombo: "NoiPT" }),
                },

            },

        ],
        apiCategoryFunctions: {
            getLoaiPTMat: {
                func: getLoaiPTMat({ TenCombo: "LoaiPT" }),
                textField: "ten",
                valueField: "ma",
            },
            getNoiPT: {
                func: getLoaiPTMat({ TenCombo: "NoiPT" }),
                textField: "ten",
                valueField: "ma",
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

            const id = window.location.pathname.split("/").filter(Boolean).at(-1);
            return {
                index: async (params) => {
                    try {
                        const response = await getBenhAnMatPT(id, this.loaiPT);
                        return response;
                    } catch (error) {
                        console.error("Lỗi khi tải dữ liệu:", error);
                        return null;
                    }
                },
                store: async (data) => {
                    try {
                        await addBenhAnMatPT({
                            idba: id,
                            PhanLoai: this.loaiPT,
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
                        data[2].PhanLoai = this.loaiPT;
                        await updateBenhAnMatPT(id, data[1], data[2]);
                        this.$refs.table.load(response.data);
                    } catch (error) {
                        console.error("Lỗi khi cập nhật:", error);
                    }
                },
                destroy: async (...data) => {
                    try {
                        await detroyBenhAnMatPT(id, data[1],this.loaiPT);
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