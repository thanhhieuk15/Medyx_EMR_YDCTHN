<template>
    <Crud :fields="fields" :apiCrudFunctions="apiCrudFunctions" :apiCategoryFunctions="apiCategoryFunctions"
        :actions="actions" :disableActions="disableActions" primaryKey="maPhieu.stt" label-width="100px"
        tableHeight="400px" :wrapper="false" onlyTable :hasExit="false" ref="table"
        :customFormFields="customFormFields">
    </Crud>
</template>

<script>
import { getDmDonVi } from "@/api/dung-cu-mo.js";
import { index, addGayMeTeC, updateGayMeTeC, detroyGayMeTeC, GetDMThuoc } from "@/api/phieu-gay-me-te-c.js";
import Crud from "@/components/crud/Index.vue";
import { formatDate } from "@/utils/formatters";
import PhieuKhamGayMeTeSelection from "./PhieuKhamGayMeTeSelection.vue";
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
        maPhieu: {
            type: String,
        },
        loai: {
            type: String,
        }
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
        maPhieu(v) {
        }
    },
    methods: {

    },
    data(vm) {
        return {
            textMap: {
                1: "Nhiệt độ",
                2: "Huyết Áp",
                3: "Mạch",
                4: "Nhịp thở",
                5: "ALĐMP/ALĐMPB/ALTMTU",
                6: "TTLT",
                7: "FECO2",
                8: "Áp lực",
                9: "SPO2",
                10: "FiO2",
                11: "%HaI/ISO/N2O",
                12: "Mất máu",
                13: "Nước tiểu",

            },
            customFormFields() {
                return (h) =>
                    h(PhieuKhamGayMeTeSelection, {
                        props: {
                            loai: this.loai
                        }
                    });
            },
            currentUser: JSON.parse(localStorage.getItem("currentUser")),
            apiCategoryFunctions: {
                getDmDonVi: {
                    func: getDmDonVi,
                    textField: "tenDvt",
                    valueField: "maDvt",
                },
                GetDMThuoc: {
                    func: GetDMThuoc,
                    textField: "tenTm",
                    valueField: "maThuoc",
                },
            },
            actions: ["edit", "delete", "create"],
            disableActions: {
                edit: (item) => item.huy,
                delete: (item) => item.huy,
            },
        };
    },
    computed: {
        fieldText() {
            return this.textMap[this.loai] || "";
        },
        fields() {
            const extraFieldsByType = {
                12: [
                    {
                        text: "DVT",
                        value: "dmDonVi.tenDvt",
                        searchValue: "dmDonVi.tenDvt",
                        showable: true,
                        filterable: false,
                        filterValue: "dmDonVi.tenDvt",
                        type: "text",
                        align: "center",
                        width: 200,
                        form: {
                            value: "donVi",
                            fromValue: "dmDonVi.maDvt",
                            default: null,
                            creatable: true,
                            editable: true,
                            type: "select-async",
                            label: (item) => `${item.tenDvt}- ${item.maDvt} `,
                            keyValue: "maDvt",
                            apiFunc: getDmDonVi,
                        },

                    },
                ],
                13: [
                    {
                        text: "DVT",
                        value: "dmDonVi.tenDvt",
                        searchValue: "dmDonVi.tenDvt",
                        showable: true,
                        filterable: false,
                        filterValue: "dmDonVi.tenDvt",
                        type: "text",
                        align: "center",
                        width: 200,
                        form: {
                            value: "donVi",
                            fromValue: "dmDonVi.maDvt",
                            default: null,
                            creatable: true,
                            editable: true,
                            type: "select-async",
                            label: (item) => `${item.tenDvt}- ${item.maDvt} `,
                            keyValue: "maDvt",
                            apiFunc: getDmDonVi,
                        },

                    },
                ],
                14: [
                    {
                        text: "Tên thuốc",
                        value: "dmThuoc.tenTm",
                        searchValue: "dmThuoc.tenTm",
                        showable: true,
                        filterable: false,
                        type: "text",
                        align: "center",
                        width: 250,
                        form: {
                            value: "giaTri",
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
                        text: "DVT",
                        value: "dmDonVi.tenDvt",
                        type: "text",
                        align: "center",
                        width: 200,
                        form: {
                            value: "donVi",
                            fromValue: "dmDonVi.maDvt",
                            default: null,
                            creatable: true,
                            editable: true,
                            type: "select-async",
                            label: (item) => `${item.tenDvt} - ${item.maDvt}`,
                            keyValue: "maDvt",
                            apiFunc: getDmDonVi,
                        },
                    },
                    {
                        text: "SL",
                        value: "soLuong",
                        searchValue: "soLuong",
                        showable: true,
                        filterable: false,
                        filterValue: "soLuong",
                        type: "text",
                        align: "center",
                        width: 150,
                        form: {
                            value: "soLuong",
                            fromValue: "soLuong",
                            type: "text",
                            creatable: true,
                            editable: true,


                        },
                    },
                ],
                15: [
                    {
                        text: "Tên thuốc(truyền dịch)",
                        value: "dmThuoc.tenTm",
                        searchValue: "dmThuoc.tenTm",
                        showable: true,
                        filterable: false,
                        type: "text",
                        align: "center",
                        width: 250,
                        form: {
                            value: "giaTri",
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
                        text: "DVT",
                        value: "dmDonVi.tenDvt",
                        type: "text",
                        align: "center",
                        width: 200,
                        form: {
                            value: "donVi",
                            fromValue: "dmDonVi.maDvt",
                            default: null,
                            creatable: true,
                            editable: true,
                            type: "select-async",
                            label: (item) => `${item.tenDvt} - ${item.maDvt}`,
                            keyValue: "maDvt",
                            apiFunc: getDmDonVi,
                        },
                    },
                    {
                        text: "SL",
                        value: "soLuong",
                        searchValue: "soLuong",
                        showable: true,
                        filterable: false,
                        align: "center",
                        filterValue: "soLuong",
                        type: "text",
                        width: 150,
                        form: {
                            value: "soLuong",
                            fromValue: "soLuong",
                            type: "text",
                            creatable: true,
                            editable: true,


                        },
                    },
                ],
            };
            return [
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
                    text: "Ngày nhập",
                    type: "datetime",
                    sortable: true,
                    showable: true,
                    filterable: false,
                    value: "ngayNhap",
                    searchValue: "ngayNhap",
                    width: 150,
                    align: "center",
                    formatter: function (_, __, value) {
                        return formatDate(value);
                    },
                    form: {
                        value: "ngayNhap",
                        fromValue: "ngayNhap",
                        default: 1,
                        type: "datetime",
                        align: "center",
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
                ...(this.loai == 14 || this.loai == 15
                    ? []
                    : [{
                        text: this.fieldText,
                        value: "giaTri",
                        searchValue: "giaTri",
                        showable: true,
                        filterable: false,
                        filterValue: "giaTri",
                        type: "text",
                        align: "center",
                        width: 200,
                        form: {
                            value: "giaTri",
                            fromValue: "giaTri",
                            type: "text",
                            creatable: true,
                            editable: true,


                        },
                    }]
                ),
                ...(extraFieldsByType[this.loai] || []),

            ];
        },
        apiCrudFunctions() {
            return {
                index: async (params) => {
                    try {
                        const response = await index({
                            ...params,
                            maPhieu: this.maPhieu,
                            loai: this.loai
                        })

                        return response;
                    } catch (error) {
                        console.error("Lỗi khi tải dữ liệu:", error);
                        return null;
                    }
                },
                store: async (data) => {
                    try {
                        await addGayMeTeC({
                            maPhieu: this.maPhieu,
                            loai: this.loai,
                            ...data,
                        });
                        this.$refs.table.refresh();
                    } catch (error) {
                        console.error("Lỗi khi thêm dữ liệu:", error);
                    }
                },
                update: async (...data) => {
                    try { 
                        data[2].loai= this.loai;
                        await updateGayMeTeC(data[0], data[1], data[2]);
                        this.$refs.table.load(response.data);
                    } catch (error) {
                        console.error("Lỗi khi cập nhật:", error);
                    }
                },
                destroy: async (...data) => {
                    try {
                        await detroyGayMeTeC(data[0], data[1]);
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