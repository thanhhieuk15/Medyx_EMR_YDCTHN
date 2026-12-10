import request from "@/utils/request";
export function index(params) {
    return request({
        url: "/benh-an-phieu-gay-me-te-c",
        method: "get",
        params: {
            ...params,
        },
    });
}
export function addGayMeTeC(data) {
    return request({
      url: `/benh-an-phieu-gay-me-te-c/them-moi-gay-me-te-c`,
      method: "post",
      data
    });
  }
export function detailGayMeTeC(idba, stt) {
    return request({
        url: `/benh-an-phieu-gay-me-te-c/${idba}/chi-tiet/${stt}`,
        method: "get",
    });
}
export function updateGayMeTeC(maPhieu, stt, data) {
    return request({
        url: `/benh-an-phieu-gay-me-te-c/${maPhieu}/cap-nhat-benh-an-phieu-gay-me-c/${stt}`,
        method: "put",
        data
    });
}
export function detroyGayMeTeC(maPhieu, stt) {
    return request({
        url: `/benh-an-phieu-gay-me-te-c/${maPhieu}/xoa-benh-an-phieu-gay-me-c/${stt}`,
        method: "delete",
    });
}
export function GetDMThuoc(params) {
  return request({
    url: "/thuoc",
    method: "get",
    params,
  });
}