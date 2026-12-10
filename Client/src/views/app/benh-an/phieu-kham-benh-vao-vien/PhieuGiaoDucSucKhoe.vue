<template>
    <Crud :fields="fields" :apiCrudFunctions="apiCrudFunctions" :apiCategoryFunctions="apiCategoryFunctions"
        :actions="actions" :disableActions="disableActions" primaryKey="idba.stt.sttKhoa" label-width="100px"
        tableHeight="calc(100vh - 450px)" title="Danh sách phiếu tư vấn - hướng dẫn - giáo dục sức khỏe"
        :permission="permission" :headerComponent="headerComponent" :wrapper="false" ref="table" @reload="getData">
    </Crud>
</template>

<script>
import Crud from "@/components/crud/Index.vue";
import { index, destroy, printDigitalSig } from "@/api/benh-an-gdsk";
import { formatDate, formatDatetime } from "@/utils/formatters";
import AppWrapper from "../../../../components/AppWrapper.vue";
import Header from "./components/HeaderGDSK.vue";
export default {
    components: {
        Crud,
        AppWrapper
    },
    props: {
        id: {
            type: [Number, Array],
            required: true,
        },
        permission: {
            type: Array,
            required: true,
        },
        showThongTinChungBenhAn: {
            type: Boolean,
            default: true
        }

    },

    data(vm) {

        return {
            tableData: null,
            headerComponent: Header,
            currentUser: JSON.parse(localStorage.getItem("currentUser")),
            fields: [
                {
                    text: "STT",
                    value: "stt",
                    showable: true,
                    filterable: false,
                    filterValue: "stt",
                    type: "text",
                    sortable: true,
                    align: "center",
                    width: 200,
                },
                {
                    text: "STT Khoa",
                    type: "text",
                    showable: true,
                    filterable: false,
                    value: "sttKhoa",
                    searchValue: "sttKhoa",
                    sortable: true,
                    width: 200,
                    align: "center",
                },
                {
                    text: "Người tư vấn vào viện",
                    type: "text",
                    showable: true,
                    filterable: false,
                    value: "nguoiVaoVienDto.hoTen",
                    searchValue: "nguoiDG",
                    filterValue: "nguoiDG",
                    width: 400,
                },
                {
                    text: "Người tư vấn nằm viện",
                    type: "text",
                    showable: true,
                    filterable: false,
                    value: "nguoiNamVienDto.hoTen",
                    searchValue: "nguoiCanThiep",
                    width: 200,
                    sortable: true,
                },
                {
                    text: "Người tư vấn ra viện",
                    type: "text",
                    showable: true,
                    filterable: false,
                    value: "nguoiRaVienDto.hoTen",
                    searchValue: "nguoiCanThiep",
                    width: 200,
                    sortable: true,
                },
            ],
            apiCategoryFunctions: {},
            actions: [
                "delete",
                "print",
                "detail:/HSBADS/ChiTietGDSK/:idba/chi-tiet/:stt", "printDigitalSig",
            ],
            disableActions: {
                edit: (item) => item.huy && !vm.currentUser.is_admin,
                delete: (item) => item.huy,
                print: (item) => item.huy,
                printDigitalSig: (item) => item.huy,
            },
            phieuNhanDinh: []
        };
    },
    mounted() {

    },
    methods: {
        async printDigitalSig(...item) {
            const loaiTaiLieu = 50
            const response = await printDigitalSig(this.id, item.stt, item.sttkhoa);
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
        print(...item) {
            const host = `${window.location.protocol}//${window.location.hostname}${window.location.port ? ":" + window.location.port : ""
                }`;
            try {
                this.isLoading2 = true
                const fileSignUrl = `${host}/api/benh-an-gdsk/${this.id}/print-ba-file/${item[1]}_${item[2]}.pdf`;
                window.open(fileSignUrl);
                this.isLoading2 = false
            } catch (error) {
                console.log(error);
                this.isLoading2 = false
            }
        }
    },

    computed: {
        apiCrudFunctions() {
            return {
                index: (params) => {
                    if (this.currentUser.is_admin) {
                        const res = index({ ...params, idba: this.id });

                        return res;
                    } else {
                        return index({ ...params, idba: this.id, huy: false });
                    }
                },
                destroy: (...item) => destroy(...item),
                print: (...item) => this.print(...item),
                printDigitalSig: (...item) => this.printDigitalSig(this.id, ...item, loaiTaiLieu),

            };
        },

    },
};
</script>
