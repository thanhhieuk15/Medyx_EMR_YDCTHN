<template>
  <Crud :fields="fields" :apiCrudFunctions="apiCrudFunctions" :apiCategoryFunctions="apiCategoryFunctions"
    :actions="actions" :disableActions="disableActions" primaryKey="idba.stt.maPhieuBG" label-width="100px"
    tableHeight="calc(100vh - 450px)" title="Phiếu ban giao người bệnh chuyển khoa" :headerComponent="headerComponent">
  </Crud>
</template>

<script>
import Crud from "@/components/crud/Index.vue";
import { index, destroy, printDigitalSig } from "@/api/phieu-ban-giao";
import { formatDate, formatDatetime } from "@/utils/formatters";
import { getNhanVien } from "@/api/phieu-kham-benh-vao-vien";
import Header from "./Header.vue";

export default {
  components: {
    Crud,
  },
  props: {
    id: {
      type: [Number, Array],
      required: true,
    },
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
          text: "Mã phiếu bàn giao",
          type: "text",
          showable: true,
          filterable: false,
          value: "maPhieuBG",
          searchValue: "maPhieuBG",
          sortable: true,
          width: 200,
          align: "center",
        },
        {
          text: "Ngày bàn giao",
          sortable: true,
          showable: true,
          formatter: function (_, __, value) {
            return formatDatetime(value);
          },
          value: "ngayBanGiao",
          width: 200,
        },
      ],
      apiCategoryFunctions: {},
      actions: [
        "delete",
        "print",
        "detail:/HSBADS/ChiTietPhieuBanGiaoBN/:idba/chi-tiet/:stt/ma/:maPhieuBG", "printDigitalSig",
      ],
      disableActions: {
        edit: (item) => item.huy && !vm.currentUser.is_admin,
        delete: (item) => item.huy,
        print: (item) => item.huy,
        printDigitalSig: (item) => item.huy,
      },
      loaiBA: null
    };
  },
  methods: {
    async printDigitalSig(...item) {
      const response = await printDigitalSig(this.id, item.stt, item.sttKhoa);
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
        const fileSignUrl = `${host}/api/benh-an-phieu-ban-giao-benh-nhan-chuyen-khoa/${this.id}/print-ba-file/${item[1]}_${item[2]}_${item[3].sttKhoa}.pdf`;
        window.open(fileSignUrl);
        this.isLoading2 = false
      } catch (error) {
        console.log(error);
        this.isLoading2 = false
      }
    },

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
