export default {
  props: [
    "title",
    "isSearching",
    "isSortingAsc",
    "onlyTable",
    "actions",
    "paramHeader",
    "hasCheckbox",
    "permission",
    "hasExit",
  ],
  methods: {
    exit() {
      // location.reload();
      location.href = `${window.origin}/HSBADS/Index`;
    },
    handleSearch() {
      this.$emit("search"); // Phát ra sự kiện tìm kiếm
    },
    handleSortAsc() {
      console.log(this.isSortingAsc);
      this.$emit("searchSort"); // Phát ra sự kiện tìm kiếm
    },
    refresh() {
      console.log("getData");
      this.getData();
    },
    toggleSort() {
      this.$emit("update:isSortingAsc", !this.isSortingAsc);
      this.$emit("searchSort", this.isSortingAsc ? "desc" : "asc");
    },
  },
  mounted() {
    window.addEventListener("keyup", (e) => {
      if (e.key === "F10") this.exit();
    });
  },
};
