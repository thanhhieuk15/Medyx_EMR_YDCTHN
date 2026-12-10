import request from "@/utils/request";
import axios from "axios";
export function index(idba, params) {
    return request({
        url: "/benh-an-phau-thuat",
        method: "get",
        params: {
            idba,
            ...params,
        },
    });
}

// Bệnh án duyệt mổ
export function addBenhAnDuyetMo(data) {
    return request({
      url: `/benh-an-phau-thuat-duyet-mo`,
      method: "post",
      data
    });
  }
export function detailBenhAnDuyetMo(idba, stt) {
    return request({
        url: `/benh-an-phau-thuat-duyet-mo/${idba}/chi-tiet/${stt}`,
        method: "get",
    });
}
export function updateBenhAnDuyetMo(idba, stt, data) {
    return request({
        url: `/benh-an-phau-thuat-duyet-mo/${idba}/chi-tiet/${stt}`,
        method: "put",
        data
    });
}
export function detroyBenhAnDuyetMo(idba, stt) {
    return request({
        url: `/benh-an-phau-thuat-duyet-mo/${idba}/chi-tiet/${stt}`,
        method: "delete",
    });
}

// Phiếu khám gây mê
export function addPhieuKhamGayMe(data) {
    return request({
      url: `/benh-an-phau-thuat-phieu-kham-gay-me-truoc-mo`,
      method: "post",
      data
    });
  }
export function detailPhieuKhamGayMe(idba, stt) {
    return request({
        url: `/benh-an-phau-thuat-phieu-kham-gay-me-truoc-mo/${idba}/chi-tiet/${stt}`,
        method: "get",
    });
}
export function updatePhieuKhamGayMe(idba, stt, data) {
    return request({
        url: `/benh-an-phau-thuat-phieu-kham-gay-me-truoc-mo/${idba}/chi-tiet/${stt}`,
        method: "put",
        data
    });
}
export function detroyPhieuKhamGayMe(idba, stt) {
    return request({
        url: `/benh-an-phau-thuat-phieu-kham-gay-me-truoc-mo/${idba}/chi-tiet/${stt}`,
        method: "delete",
    });
} 

//Phiếu phẫu thuật
export function addPhieuPhauThuat(data) {
    return request({
      url: `/benh-an-phau-thuat-phieu-pttt`,
      method: "post",
      data
    });
  }
  
export function detailPhieuPhauThuat(idba, stt) {
    return request({
        url: `/benh-an-phau-thuat-phieu-pttt/${idba}/chi-tiet/${stt}`,
        method: "get",
    });
}
export function getDeatilPhieuPhauThuat(id) {
    return request({
      url: "/benh-an-phau-thuat-phieu-pttt/" + id,
      method: "get",
    });
  }
export function updatePhieuPhauThuat(idba, stt, data) {
    return request({
        url: `/benh-an-phau-thuat-phieu-pttt/${idba}/chi-tiet/${stt}`,
        method: "put",
        data
    });
}
export function detroyPhieuPhauThuat(idba, stt) {
    return request({
        url: `/benh-an-phau-thuat-phieu-pttt/${idba}/chi-tiet/${stt}`,
        method: "delete",
    });
}
export function updatePhieuPhauThuatPttt(idba, stt, data) {
    return request({
        url: `/benh-an-phau-thuat-phieu-pttt/${idba}/chi-tiet-update/${stt}`,
        method: "put",
        data
    });
}

// Bảng kiểm trước phẫu thuật
export function addPhieuBangKiemTruocPT(data) {
    return request({
      url: `/bang-kiem-truoc-pt/PostBangKiemTruocPT`,
      method: "post",
      data
    });
  }
export function detailPhieuBangKiemTruocPT(idba, stt) {
    return request({
        url: `/bang-kiem-truoc-pt/${idba}/chi-tiet-update/${stt}`,
        method: "get",
    });
}
export function updatePhieuBangKiemTruocPT(idba, stt, data) {
    return request({
        url: `/bang-kiem-truoc-pt/${idba}/chi-tiet-update/${stt}`,
        method: "put",
        data
    });
}
export function detroyPhieuBangKiemTruocPT(idba, stt) {
    return request({
        url: `/bang-kiem-truoc-pt/${idba}/chi-tiet/${stt}`,
        method: "delete",
    });
} 
export async function printDigitalSig(idba, stt, sttkhoa,ngayYLenh) {
  const  paramsd= `${window.origin}/api/bang-kiem-truoc-pt/${idba}/${stt}/${sttkhoa}/${ngayYLenh}/print-ba-file/${stt}/BangKiemTruocPT.pdf`;
  return axios.get(`/DMTrangThaiKy/ShowFileDaKY?base64URL=${paramsd}`,{ responseType: 'blob'}); 
}

// Phiếu kiểm soát vật tư dùng trong phòng mổ
export function addPhieuKiemSoatVT(data) {
    return request({
      url: `/phau-thuat-phieu-kkdc/PostPhauThuatPhieuKKDC`,
      method: "post",
      data
    });
  }
export function detailPhieuKiemSoatVT(idba, stt, sttkhoa) {
    return request({
        url: `/phau-thuat-phieu-kkdc/${idba}/chi-tiet-update/${stt}/khoa/${sttkhoa}`,
        method: "get",
    });
}
export function updatePhieuKiemSoatVT(idba, stt,sttkhoa, data) {
    return request({
        url: `/phau-thuat-phieu-kkdc/${idba}/chi-tiet-update/${stt}/khoa/${sttkhoa}`,
        method: "put",
        data
    });
}
export function detroyPhieuKiemSoatVT(idba, stt) {
    return request({
        url: `/phau-thuat-phieu-kkdc/${idba}/chi-tiet/${stt}`,
        method: "delete",
    });
} 
export async function printPhieuKiemSoatVT(idba, stt, sttkhoa,ngayYLenh) {
  const  paramsd= `${window.origin}/api/phau-thuat-phieu-kkdc/${idba}/${stt}/${sttkhoa}/${ngayYLenh}/print-ba-file/${stt}/PhieuKiemSoatVT.pdf`;
  return axios.get(`/DMTrangThaiKy/ShowFileDaKY?base64URL=${paramsd}`,{ responseType: 'blob'}); 
}
// Bảng kiểm án toàn phẫu thuật
export function addBangKiemATPT(data) {
    return request({
      url: `/bang-kiem-atpt/PostBangKiemAnToanPT`,
      method: "post",
      data
    });
  }
export function detailBangKiemATPT(idba, stt, sttkhoa) {
    return request({
        url: `/bang-kiem-atpt/${idba}/chi-tiet-update/${stt}/khoa/${sttkhoa}`,
        method: "get",
    });
}
export function updateBangKiemATPT(idba, stt,sttkhoa, data) {
    return request({
        url: `/bang-kiem-atpt/${idba}/chi-tiet-update/${stt}/khoa/${sttkhoa}`,
        method: "put",
        data
    });
}
export function detroyBangKiemATPT(idba, stt) {
    return request({
        url: `/bang-kiem-atpt/${idba}/chi-tiet/${stt}`,
        method: "delete",
    });
} 
export async function printBangKiemATPT(idba, stt, sttkhoa,ngayYLenh) {
  const  paramsd= `${window.origin}/api/bang-kiem-atpt/${idba}/${stt}/${sttkhoa}/${ngayYLenh}/print-ba-file/${stt}/BangKiemATPT.pdf`;
  return axios.get(`/DMTrangThaiKy/ShowFileDaKY?base64URL=${paramsd}`,{ responseType: 'blob'}); 
}