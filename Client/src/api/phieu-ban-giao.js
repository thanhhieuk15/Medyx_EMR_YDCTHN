import request from "@/utils/request";
import axios from "axios";
export function index(params) {
  return request({
    url: `/benh-an-phieu-ban-giao-benh-nhan-chuyen-khoa`,
    method: "get",
    params,
  });
}
export function detail(idba, stt,maPhieuBG) {
  return request({
    url: `/benh-an-phieu-ban-giao-benh-nhan-chuyen-khoa/${idba}/chi-tiet-update/${stt}/ma/${maPhieuBG}`,
    method: "get",
  });
}
export function store(data) {
  return request({
    url: `/benh-an-phieu-ban-giao-benh-nhan-chuyen-khoa/PostPhieuBanGiaBN`,
    method: "post",
    data
  });
}
export function update(idba , stt ,maPhieuBG, data) {
  return request({
    url: `/benh-an-phieu-ban-giao-benh-nhan-chuyen-khoa/${idba}/chi-tiet-update/${stt}/ma/${maPhieuBG}`,
    method: "put",
    data
  });
}
export function destroy(idba , stt) {
  return request({
    url: `/benh-an-phieu-ban-giao-benh-nhan-chuyen-khoa/${idba}/chi-tiet/${stt}`,
    method: "delete",
  });
}
export async function printDigitalSig(idba, stt, sttkhoa) {
  const  paramsd= `${window.origin}/api/benh-an-phieu-ban-giao-benh-nhan-chuyen-khoa/${idba}/${stt}/${sttkhoa}/${ngayYLenh}/print-ba-file/${stt}/PhieuBanGiaoBenhNhan.pdf`;
  return axios.get(`/DMTrangThaiKy/ShowFileDaKY?base64URL=${paramsd}`,{ responseType: 'blob'}); 
}