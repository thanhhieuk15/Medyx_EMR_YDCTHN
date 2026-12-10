<template>
  <Crud :fields="fields" :apiCrudFunctions="apiCrudFunctions" :apiCategoryFunctions="apiCategoryFunctions"
    :actions="actions" :disableActions="disableActions" primaryKey="stt.sttPhieuChamSoc" label-width="100px" tableHeight="400px"
    :wrapper="false" onlyTable :hasExit="false" ref="table" :customFormFields="customFormFields">
  </Crud>
</template>

<script>
import {
  getDeatilCoQuanKhac,
  addCoQuanKhac,
  updateCoQuanKhac,
  detroyCoQuanKhac,
} from "@/api/benh-an.js";

import Crud from "@/components/crud/Index.vue";
import { getNhanVien, getNhanVienBSPT } from "@/api/to-dieu-tri";
import { formatDate } from "@/utils/formatters";
import coQuanKhacSelection from "./coQuanKhacSelection.vue";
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
    stt: {
      type: Number,
    },
    id: {
      type: Number,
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
  mounted() { },
  watch: {
    params: {
      handler: function (neVal) {
        this.$refs.table.reset();
      },
      deep: true,
    },
  },
  data: (vm) => ({
    customFormFields: coQuanKhacSelection,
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
        text: "STT Phiếu Chăm sóc",
        type: "text",
        sortable: true,
        showable: true,
        filterable: false,
        value: "sttPhieuChamSoc",
        searchValue: "sttPhieuChamSoc",
        width: 70,
        align: "center",
      },
      //  {
      //   text: "STT Khoa",
      //   type: "text",
      //   sortable: true,
      //   showable: true,
      //   filterable: false,
      //   value: "sttKhoa",
      //   searchValue: "sttKhoa",
      //   width: 70,
      //   align: "center",
      // },
      {
        text: "Từ Ngày",
        type: "datetime",
        sortable: true,
        showable: true,
        filterable: false,
        value: "tuNgay",
        searchValue: "tuNgay",
        width: 250,
        align: "center",
        formatter: function (_, __, value) {
          return formatDate(value);
        },
        form: {
          value: "tuNgay",
          fromValue: "tuNgay",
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
        text: "Đến Ngày",
        type: "datetime",
        sortable: true,
        showable: true,
        filterable: false,
        value: "denNgay",
        searchValue: "denNgay",
        width: 250,
        align: "center",
        formatter: function (_, __, value) {
          return formatDate(value);
        },
        form: {
          value: "denNgay",
          fromValue: "denNgay",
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
        text: "Tên cơ quan",
        type: "text",
        sortable: true,
        showable: true,
        filterable: false,
        value: "tenCQ",
        searchValue: "tenCQ",
        width: 350,
        form: {
          value: "tenCQ",
          fromValue: "tenCQ",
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
        text: "Giá trị",
        type: "text",
        sortable: true,
        showable: true,
        filterable: false,
        value: "giaTri",
        searchValue: "giaTri",
        width: 350,
        form: {
          value: "giaTri",
          fromValue: "giaTri",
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

    actions: ["edit", "delete", "create"],
    disableActions: {
      edit: (item) => item.huy,
      delete: (item) => item.huy,
    },
  }),
  created() {
  },
  computed: {
    apiCrudFunctions() {
      if (this.stt == undefined) {
        this.stt = 0
      }
      return {
        index: async (params) => {
          try {
            const response = await getDeatilCoQuanKhac(this.id, this.stt);
            console.log(response);
            return response;
          } catch (error) {
            console.error("Lỗi khi tải dữ liệu:", error);
            return null;
          }
        },
        store: async (data) => {
          try {
            await addCoQuanKhac({
              idba: this.id,
              sttPhieuChamSoc:this.stt,
              ...data,
            });
            this.$refs.table.refresh();
          } catch (error) {
            console.error("Lỗi khi thêm dữ liệu:", error);
          }
        },
        update: async (...data) => {
          try {
            await updateCoQuanKhac(this.id, data[0], data[1],data[2]);
            this.$refs.table.load(response.data);
          } catch (error) {
            console.error("Lỗi khi cập nhật:", error);
          }
        },
        destroy: async (...data) => {
          try {
            await detroyCoQuanKhac(this.id, ...data[0]);
          } catch (error) {
            console.error("Lỗi khi xóa:", error);
          }
        },
      };
    },
  },
};
</script>
