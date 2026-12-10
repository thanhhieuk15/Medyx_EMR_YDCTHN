import request from "@/utils/request";
export function index(idba, params) {
  return request({
    url: "/benh-gay-me-gay-te",
    method: "get",
    params: {
      idba,
      ...params,
    },
  });
}
export function addGayMeTe(data) {
  return request({
    url: `/benh-gay-me-gay-te/them-moi-benh-an-phieu-gay-me-te`,
    method: "post",
    data,
  });
}
export function detailGayMeTe(idba, stt, sttKhoa) {
  return request({
    url: `/benh-gay-me-gay-te/${idba}/chi-tiet-update/${stt}/${sttKhoa}`,
    method: "get",
  });
}
export function SelectNewMaPhieu() {
  return request({
    url: `/benh-gay-me-gay-te/SelectNewMaPhieu`,
    method: "get",
  });
}
export function updateGayMeTe(idba, stt,maPhieu, data) {
  return request({
    url: `/benh-gay-me-gay-te/${idba}/chi-tiet-update/${stt}/maPhieu/${maPhieu}`,
    method: "put",
    data,
  });
}
export function detroyGayMeTe(idba, stt) {
  return request({
    url: `/benh-gay-me-gay-te/${idba}/chi-tiet/${stt}/maPhieu/${maPhieu}`,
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
