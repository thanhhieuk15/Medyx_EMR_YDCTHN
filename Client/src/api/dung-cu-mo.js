import request from "@/utils/request";
export function index(idba, params) {
    return request({
        url: "/dung-cu-mo",
        method: "get",
        params: {
            idba,
            ...params,
        },
    });
}
export function addDungCuMo(data) {
    return request({
      url: `/dung-cu-mo/PostPhauThuatDungCuMo`,
      method: "post",
      data
    });
  }
export function detailDungCuMo(idba, stt) {
    return request({
        url: `/dung-cu-mo/${idba}/chi-tiet/${stt}`,
        method: "get",
    });
}
export function updateDungCuMo(idba, stt,sttkhoa, data) {
    return request({
        url: `/dung-cu-mo/${idba}/chi-tiet-update/${stt}/khoa/${sttkhoa}`,
        method: "put",
        data
    });
}
export function detroyDungCuMo(idba, stt, sttkhoa) {
    return request({
        url: `/dung-cu-mo/${idba}/chi-tiet/${stt}/khoa/${sttkhoa}`,
        method: "delete",
    });
}
export function getDMDungCu(params) {
    return request({
        url: "/dm-phau-thuat-dung-cu",
        method: "get",
        params
    });
}
export function getDmDonVi(params) {
    return request({
        url: "/doi-thuoc-don-vi-tinh",
        method: "get",
        params: {
          params,
        },
    });
}