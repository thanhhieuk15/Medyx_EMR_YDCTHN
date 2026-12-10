import request from "@/utils/request";
import axios from "axios";
export function index(params) {
  return request({
    url: `/benh-an-danh-gia-ttdd`,
    method: "get",
    params,
  });
}
export function detail(idba, stt,sttKhoa) {
  return request({
    url: `/benh-an-danh-gia-ttdd/${idba}/chi-tiet-update/${stt}/khoa/${sttKhoa}`,
    method: "get",
  });
}
export function store(data) {
  return request({
    url: `/benh-an-danh-gia-ttdd/PostPhieuDinhDuong`,
    method: "post",
    data
  });
}
export function update(idba , stt,sttKhoa , data) {
  return request({
    url: `/benh-an-danh-gia-ttdd/${idba}/chi-tiet-update/${stt}/khoa/${sttKhoa}`,
    method: "put",
    data
  });
}
export function destroy(idba , stt, sttkhoa) {
  return request({
    url: `/benh-an-danh-gia-ttdd/${idba}/chi-tiet/${stt}/khoa/${sttkhoa}`,
    method: "delete",
  });
}
export function GetDMKetQuaTTDD(params) {
  return request({
    url: "/dm-ket-qua-ttdd",
    method: "get",
    params,
  });
}
export async function printDigitalSig(idba, stt, sttkhoa) {
  const  paramsd= `${window.origin}/api/benh-an-danh-gia-ttdd/${idba}/${stt}/${sttkhoa}/${ngayYLenh}/print-ba-file/${stt}/PhieuDinhDuong.pdf`;
  return axios.get(`/DMTrangThaiKy/ShowFileDaKY?base64URL=${paramsd}`,{ responseType: 'blob'}); 
}