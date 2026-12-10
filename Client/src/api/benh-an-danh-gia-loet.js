import request from "@/utils/request";
import axios from "axios";
export function index(params) {
  return request({
    url: `/danh-gia-loet`,
    method: "get",
    params,
  });
}
export function detail(idba, stt) {
  return request({
    url: `/danh-gia-loet/${idba}/chi-tiet-update/${stt}`,
    method: "get",
  });
}
export function store(data) {
  return request({
    url: `/danh-gia-loet/them-moi-danh-gia-loet`,
    method: "post",
    data
  });
}
export function update(idba , stt , data) {
  return request({
    url: `/danh-gia-loet/${idba}/chi-tiet-update/${stt}`,
    method: "put",
    data
  });
}
export function destroy(idba , stt) {
  return request({
    url: `/danh-gia-loet/${idba}/chi-tiet/${stt}`,
    method: "delete",
  });
}
export async function printDigitalSig(idba, stt, sttkhoa) {
  const  paramsd= `${window.origin}/api/danh-gia-loet/${idba}/${stt}/${sttkhoa}/${ngayYLenh}/print-ba-file/${stt}/PhieuDanhGiaLoet.pdf`;
  return axios.get(`/DMTrangThaiKy/ShowFileDaKY?base64URL=${paramsd}`,{ responseType: 'blob'}); 
}