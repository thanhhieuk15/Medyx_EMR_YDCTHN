import request from "@/utils/request";
import axios from "axios";
export function index(params) {
  return request({
    url: `/benh-an-tom-tat-mo`,
    method: "get",
    params,
  });
}
export function detail(idba, stt) {
  return request({
    url: `/benh-an-tom-tat-mo/${idba}/chi-tiet-update/${stt}`,
    method: "get",
  });
}
export function store(data) {
  return request({
    url: `/benh-an-tom-tat-mo/PostTomTatMo`,
    method: "post",
    data
  });
}
export function update(idba , stt , data) {
  return request({
    url: `/benh-an-tom-tat-mo/${idba}/chi-tiet-update/${stt}`,
    method: "put",
    data
  });
}
export function destroy(idba , stt) {
  return request({
    url: `/benh-an-tom-tat-mo/${idba}/chi-tiet/${stt}`,
    method: "delete",
  });
}
export async function printDigitalSig(idba, stt, sttkhoa) {
  const  paramsd= `${window.origin}/api/benh-an-tom-tat-mo/${idba}/${stt}/${sttkhoa}/${ngayYLenh}/print-ba-file/${stt}/TomTatThongQuaMo.pdf`;
  return axios.get(`/DMTrangThaiKy/ShowFileDaKY?base64URL=${paramsd}`,{ responseType: 'blob'}); 
}