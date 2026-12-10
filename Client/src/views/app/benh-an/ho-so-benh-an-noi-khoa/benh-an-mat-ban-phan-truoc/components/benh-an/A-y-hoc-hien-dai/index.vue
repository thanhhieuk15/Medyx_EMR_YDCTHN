<template>
  <div>
    <el-form :model="form" :rules="rules" ref="form">
      <v-row>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="1. LÝ DO VÀO VIỆN">
            <el-input v-model="form.lyDoVv" type="textarea" rows="2"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="2.Bệnh sử">
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Thời gian xuất hiện bệnh">
            <el-input v-model="form.thoiDiemPhatHienTangHa" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Nguyên nhân(nếu có)">
            <el-input v-model="form.noiDieuTriTangHa" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Các phương pháp đã điều trị">
            <el-input v-model="form.dieuTriTangHathuongXuyen" type="textarea" rows="2"></el-input>
          </el-form-item>
        </v-col>

        <v-col cols="12" class="padding-cols">
          <el-form-item label="3.Tiền sử"></el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Bản Thân"></el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tại mắt">
            <el-input v-model="form.moTaTienSu" type="textarea" rows="2"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Toàn thân">
            <el-input v-model="form.tienSuBanThan" type="textarea" rows="2"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Gia đình">
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Bệnh mắt">
            <el-input v-model="form.tienSuGiaDinh" type="textarea" rows="2"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Bệnh toàn thân">
            <el-input v-model="form.dacDiemLienQuanBenh" type="textarea" rows="2"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="4. KHÁM BỆNH"></el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item>
            <div>
              <div style="font-weight: 500">4.1.Khám mắt</div>
            </div>
          </el-form-item>
        </v-col>
        <v-col cols="6">
          <div style="border: 1px solid #d6dbdf" class="pa-4 pb-8">
            <v-row class="mt-0">
              <v-col cols="12" class="padding-cols mb-2">
                <div style="font-weight: 600" class="pb-1">MẮT PHẢI</div>
                <hr />
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="1. Thị lực">
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Không kính">
                  <el-input v-model="form.khongKinhMP" type="text" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Qua lỗ">
                  <el-input v-model="form.coKinhMP" type="text" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Có chỉnh kính">
                  <el-input v-model="form.doMiPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Nhìn gần">
                  <el-input v-model="form.thiTruongMP" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="2.Nhãn áp">
                  <el-input v-model="form.nhanApMP" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="3.Lác và vận nhãn">
                  <el-input v-model="form.rachMiPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="4.Lệ đạo">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bơm lệ quản:">
                  <el-checkbox @change="setModelFormCheckboxLeDao(LeDao)" v-for="(item, index) in LeDao" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="5. Mi mắt">
                  <el-checkbox @change="setModelFormCheckbox(MiMat)" v-for="(item, index) in MiMat" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Khác ">
                  <el-input v-model="form.seoMiPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckbox(UMi)" v-for="(item, index) in UMi" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tinh chất u ">
                  <el-input v-model="form.thieuMauPhai" type="text" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Vị trí">
                  <el-input v-model="form.xuatHuyetPhai" type="text" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Kích thước">
                  <el-input v-model="form.rachKMPhai" type="text" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckbox(Quam)" v-for="(item, index) in Quam" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="+ Mi trên">
                  <el-checkbox @change="setModelFormCheckbox(MiTren)" v-for="(item, index) in MiTren" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="+ Mi dưới">
                  <el-checkbox @change="setModelFormCheckbox(MiDuoi)" v-for="(item, index) in MiDuoi" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckbox(HoMi)" v-for="(item, index) in HoMi" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckbox(TreMi)" v-for="(item, index) in TreMi" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Khuyết mi:">
                  <el-checkbox @change="setModelFormCheckbox(KhuyetMi)" v-for="(item, index) in KhuyetMi" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tuyến bờ mi:">
                  <el-checkbox @change="setModelFormCheckbox(TuyenBoMi)" v-for="(item, index) in TuyenBoMi" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckbox(ViemBoMi)" v-for="(item, index) in ViemBoMi" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác ">
                  <el-input v-model="form.tonThuongMiPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="6.Kết mạc">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Cương tụ:">
                  <el-checkbox @change="setModelFormCheckboxKetMac(CuongTu)" v-for="(item, index) in CuongTu"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxKetMac(KMNhanCau)" v-for="(item, index) in KMNhanCau"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxKetMac(PhuNe)" v-for="(item, index) in PhuNe" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxKetMac(KetMacNhu)" v-for="(item, index) in KetMacNhu"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxKetMac(TietToMu)" v-for="(item, index) in TietToMu"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxKetMac(BatMau)" v-for="(item, index) in BatMau" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="U kết mạc: ">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tính chất">
                  <el-input v-model="form.tonThuongKhacPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí">
                  <el-input v-model="form.tuaMatSauPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Kích thước">
                  <el-input v-model="form.diVatPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Cùng đồ:">
                  <el-checkbox @change="setModelFormCheckboxKetMac(CungDo)" v-for="(item, index) in CungDo" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="+ Chiều cao của cầu dính:">
                  <el-checkbox @change="setModelFormCheckboxKetMac(ChieuCaoCauDinh)"
                    v-for="(item, index) in ChieuCaoCauDinh" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="+ Độ rộng của cầu kính: ">
                  <el-checkbox @change="setModelFormCheckboxKetMac(DoRongCauDinh)"
                    v-for="(item, index) in DoRongCauDinh" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác:">
                  <el-input v-model="form.seoPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="7.Giác mạc">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mô tả">
                  <el-input v-model="form.bHRachPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Kích thước">
                  <el-checkbox @change="setModelFormCheckboxGiacMac(GiacMacKT)" v-for="(item, index) in GiacMacKT"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hình dạng">
                  <el-checkbox @change="setModelFormCheckboxGiacMac(GiacMacHD)" v-for="(item, index) in GiacMacHD"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Biểu mô:">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxGiacMac(BieuMoTonThuong)"
                    v-for="(item, index) in BieuMoTonThuong" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Phù bọng biểu mô">
                  <el-checkbox @change="setModelFormCheckboxGiacMac(PhuBongBieuMo)"
                    v-for="(item, index) in PhuBongBieuMo" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mất biểu mô">
                  <el-checkbox @change="setModelFormCheckboxGiacMac(MatBieuMo)" v-for="(item, index) in MatBieuMo"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxGiacMac(BoTTNhamNho)" v-for="(item, index) in BoTTNhamNho"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxGiacMac(ThoaiHoaDaiBang)"
                    v-for="(item, index) in ThoaiHoaDaiBang" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxGiacMac(LangDongThuoc)"
                    v-for="(item, index) in LangDongThuoc" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác:">
                  <el-input v-model="form.viTriRachPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="-Nhu mô">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="+Phù:">
                  <el-checkbox @change="setModelFormCheckboxGiacMac(NhuMoPhu)" v-for="(item, index) in NhuMoPhu"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="+Thẩm lậu">
                  <el-checkbox @change="setModelFormCheckboxGiacMac(ThamLau)" v-for="(item, index) in ThamLau"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tiêu mỏng">
                  <el-checkbox @change="setModelFormCheckboxGiacMac(TieuMong)" v-for="(item, index) in TieuMong"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.viTriCMPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Nội mô & Descemet">

                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Nếp gấp">
                  <el-checkbox @change="setModelFormCheckboxGiacMac(NoiMo)" v-for="(item, index) in NoiMo" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác ">
                  <el-input v-model="form.kichThuocRachPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxGiacMac(DoaThung)" v-for="(item, index) in DoaThung"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Thủng giác mạc:">
                  <el-checkbox @change="setModelFormCheckboxGiacMac(ThungGM)" v-for="(item, index) in ThungGM"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đường kính thủng(mm)">
                  <el-input v-model="form.mucDoPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Cảm giác giác mạc">
                  <el-checkbox @change="setModelFormCheckboxGiacMac(CamGiacGM)" v-for="(item, index) in CamGiacGM"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tâm mạch">
                  <el-checkbox @change="setModelFormCheckboxGiacMac(TamMach)" v-for="(item, index) in TamMach"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vùng rìa giác mạc">
                  <el-checkbox @change="setModelFormCheckboxGiacMac(VungRiaGiacMac)"
                    v-for="(item, index) in VungRiaGiacMac" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bất thường khác">
                  <el-input v-model="form.kichThuocCMPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="8.Củng mạc">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Viêm">
                  <el-checkbox @change="setModelFormCheckboxCungMac(CungMacViem)" v-for="(item, index) in CungMacViem"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxCungMac(ViemThuongCM)" v-for="(item, index) in ViemThuongCM"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxCungMac(GianLoi)" v-for="(item, index) in GianLoi"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Chi tiết khác">
                  <el-input v-model="form.rachCungMacPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="9. Tiền phòng (góc TP)">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxTienPhong(TienPhong)" v-for="(item, index) in TienPhong"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mủ(mm)">
                  <el-input v-model="form.soLuongPhai" type="text" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxTienPhong(Tyndal)" v-for="(item, index) in Tyndal"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxTienPhong(MangXuatTiet)"
                    v-for="(item, index) in MangXuatTiet" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Máu(mm)">
                  <el-input v-model="form.rachVongMacPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.tonThuongTPPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="10. Mống mắt">
                  <el-checkbox @change="setModelFormCheckboxMongMat(MongMat)" v-for="(item, index) in MongMat"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="11.Đồng tử:">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đường kính: (mm)">
                  <el-input v-model="form.dutChanMongMatPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxDongTu(DongTuBPT)" v-for="(item, index) in DongTuBPT"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí dính:">
                  <el-input v-model="form.matMongMatPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Phản xạ:">
                  <el-checkbox @change="setModelFormCheckboxDongTu(PhanXaDT)" v-for="(item, index) in PhanXaDT"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.viTriDongTu" type="textarea"></el-input>
                </el-form-item>
              </v-col>

              <v-col cols="12" class="padding-cols">
                <el-form-item label="12. Thế thuỷ tinh">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxTTT(ThuyTinhTheBPT)" v-for="(item, index) in ThuyTinhTheBPT"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hình thái đục">
                  <el-input v-model="form.daDatIOLPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxTTT(LechTTT)" v-for="(item, index) in LechTTT" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="IOL">
                  <el-checkbox @change="setModelFormCheckboxTTT(IOL)" v-for="(item, index) in IOL" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.tonThuongKhacTTTPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="13. Ánh đồng tử">
                  <el-checkbox @change="setModelFormCheckboxAnhDongTu(AnhDongTu)" v-for="(item, index) in AnhDongTu"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="14.Dịch kính">
                  <el-checkbox @change="setModelFormCheckboxDichKinh(DichKinh)" v-for="(item, index) in DichKinh"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox> </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.tonThuongDichKinhPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="15.Đáy mắt">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Gai thị">
                  <el-checkbox @change="setModelFormCheckboxDayMat(DayMat)" v-for="(item, index) in DayMat" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="C/D">
                  <el-input v-model="form.diaThiPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Võng mạc">
                  <el-input v-model="form.vongMacPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hệ mạch máu">
                  <el-input v-model="form.heMachPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.viTriVetRachVMPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
            </v-row>
          </div>
        </v-col>
        <v-col cols="6">
          <div style="border: 1px solid #d6dbdf" class="pa-4 pb-8">
            <v-row class="mt-0">
              <v-col cols="12" class="padding-cols mb-2">
                <div style="font-weight: 600" class="pb-1">MẮT TRÁi</div>
                <hr />
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="1. Thị lực">
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Không kính">
                  <el-input v-model="form.khongKinhMT" type="text" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Qua lỗ">
                  <el-input v-model="form.coKinhMT" type="text" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Có chỉnh kính">
                  <el-input v-model="form.doMiTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Nhìn gần">
                  <el-input v-model="form.thiTruongMT" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="2.Nhãn áp">
                  <el-input v-model="form.nhanAPMT" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="3.Lác và vận nhãn">
                  <el-input v-model="form.rachMiTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="4.Lệ đạo">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bơm lệ quản:">
                  <el-checkbox @change="setModelFormCheckboxLeDaoTrai(LeDaoTrai)" v-for="(item, index) in LeDaoTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="5. Mi mắt">
                  <el-checkbox @change="setModelFormCheckboxTrai(MiMatTrai)" v-for="(item, index) in MiMatTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Khác ">
                  <el-input v-model="form.seoMiTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxTrai(UMiTrai)" v-for="(item, index) in UMiTrai" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tinh chất u ">
                  <el-input v-model="form.thieuMauTrai" type="text" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Vị trí">
                  <el-input v-model="form.xuatHuyetTrai" type="text" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Kích thước">
                  <el-input v-model="form.rachKMTrai" type="text" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxTrai(QuamTrai)" v-for="(item, index) in QuamTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="+ Mi trên">
                  <el-checkbox @change="setModelFormCheckboxTrai(MiTrenTrai)" v-for="(item, index) in MiTrenTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="+ Mi dưới">
                  <el-checkbox @change="setModelFormCheckboxTrai(MiDuoiTrai)" v-for="(item, index) in MiDuoiTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxTrai(HoMiTrai)" v-for="(item, index) in HoMiTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxTrai(TreMiTrai)" v-for="(item, index) in TreMiTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Khuyết mi:">
                  <el-checkbox @change="setModelFormCheckboxTrai(KhuyetMiTrai)" v-for="(item, index) in KhuyetMiTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tuyến bờ mi:">
                  <el-checkbox @change="setModelFormCheckboxTrai(TuyenBoMiTrai)" v-for="(item, index) in TuyenBoMiTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxTrai(ViemBoMiTrai)" v-for="(item, index) in ViemBoMiTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác ">
                  <el-input v-model="form.tonThuongMiTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="6.Kết mạc">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Cương tụ:">
                  <el-checkbox @change="setModelFormCheckboxKetMacTrai(CuongTuTrai)"
                    v-for="(item, index) in CuongTuTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxKetMacTrai(KMNhanCauTrai)"
                    v-for="(item, index) in KMNhanCauTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxKetMacTrai(PhuNeTrai)" v-for="(item, index) in PhuNeTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxKetMacTrai(KetMacNhuTrai)"
                    v-for="(item, index) in KetMacNhuTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxKetMacTrai(TietToMuTrai)"
                    v-for="(item, index) in TietToMuTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxKetMacTrai(BatMauTrai)" v-for="(item, index) in BatMauTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="U kết mạc: ">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tính chất">
                  <el-input v-model="form.tonThuongKhacTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí">
                  <el-input v-model="form.tuaMatSauTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Kích thước">
                  <el-input v-model="form.diVatTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Cùng đồ:">
                  <el-checkbox @change="setModelFormCheckboxKetMacTrai(CungDoTrai)" v-for="(item, index) in CungDoTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="+ Chiều cao của cầu dính:">
                  <el-checkbox @change="setModelFormCheckboxKetMacTrai(ChieuCaoCauDinhTrai)"
                    v-for="(item, index) in ChieuCaoCauDinhTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="+ Độ rộng của cầu kính: ">
                  <el-checkbox @change="setModelFormCheckboxKetMacTrai(DoRongCauDinhTrai)"
                    v-for="(item, index) in DoRongCauDinhTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác:">
                  <el-input v-model="form.seoTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="7.Giác mạc">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mô tả">
                  <el-input v-model="form.bHRachTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Kích thước">
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(GiacMacKTTrai)"
                    v-for="(item, index) in GiacMacKTTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hình dạng">
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(GiacMacHDTrai)"
                    v-for="(item, index) in GiacMacHDTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Biểu mô:">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(BieuMoTonThuongTrai)"
                    v-for="(item, index) in BieuMoTonThuongTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Phù bọng biểu mô">
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(PhuBongBieuMoTrai)"
                    v-for="(item, index) in PhuBongBieuMoTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mất biểu mô">
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(MatBieuMoTrai)"
                    v-for="(item, index) in MatBieuMoTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(BoTTNhamNhoTrai)"
                    v-for="(item, index) in BoTTNhamNhoTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(ThoaiHoaDaiBangTrai)"
                    v-for="(item, index) in ThoaiHoaDaiBangTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(LangDongThuocTrai)"
                    v-for="(item, index) in LangDongThuocTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác:">
                  <el-input v-model="form.viTriRachTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="-Nhu mô">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="+Phù:">
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(NhuMoPhuTrai)"
                    v-for="(item, index) in NhuMoPhuTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="+Thẩm lậu">
                  <el-checkbox @change="setModelFormCheckboxGiacMac(ThamLauTrai)" v-for="(item, index) in ThamLauTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tiêu mỏng">
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(TieuMongTrai)"
                    v-for="(item, index) in TieuMongTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.viTriCMTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Nội mô & Descemet">

                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Nếp gấp">
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(NoiMoTrai)" v-for="(item, index) in NoiMoTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác ">
                  <el-input v-model="form.kichThuocRachTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(DoaThungTrai)"
                    v-for="(item, index) in DoaThungTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Thủng giác mạc:">
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(ThungGMTrai)"
                    v-for="(item, index) in ThungGMTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đường kính thủng(mm)">
                  <el-input v-model="form.mucDoTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Cảm giác giác mạc">
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(CamGiacGMTrai)"
                    v-for="(item, index) in CamGiacGMTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tâm mạch">
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(TamMachTrai)"
                    v-for="(item, index) in TamMachTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vùng rìa giác mạc">
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(VungRiaGiacMacTrai)"
                    v-for="(item, index) in VungRiaGiacMacTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bất thường khác">
                  <el-input v-model="form.kichThuocCMTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="8.Củng mạc">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Viêm">
                  <el-checkbox @change="setModelFormCheckboxCungMacTrai(CungMacViemTrai)"
                    v-for="(item, index) in CungMacViemTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxCungMacTrai(ViemThuongCMTrai)"
                    v-for="(item, index) in ViemThuongCMTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxCungMacTrai(GianLoiTrai)"
                    v-for="(item, index) in GianLoiTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Chi tiết khác">
                  <el-input v-model="form.rachCungMacTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="9. Tiền phòng (góc TP)">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxTienPhongTrai(TienPhongTrai)"
                    v-for="(item, index) in TienPhongTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mủ(mm)">
                  <el-input v-model="form.soLuongTrai" type="text" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxTienPhongTrai(TyndalTrai)"
                    v-for="(item, index) in TyndalTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxTienPhongTrai(MangXuatTietTrai)"
                    v-for="(item, index) in MangXuatTietTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Máu(mm)">
                  <el-input v-model="form.rachVongMacTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.tonThuongTPTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="10. Mống mắt">
                  <el-checkbox @change="setModelFormCheckboxMongMatTrai(MongMatTrai)"
                    v-for="(item, index) in MongMatTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="11.Đồng tử:">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đường kính: (mm)">
                  <el-input v-model="form.dutChanMongMatTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxDongTuTrai(DongTuBPTTrai)"
                    v-for="(item, index) in DongTuBPTTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí dính:">
                  <el-input v-model="form.matMongMatTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Phản xạ:">
                  <el-checkbox @change="setModelFormCheckboxDongTuTrai(PhanXaDTTrai)"
                    v-for="(item, index) in PhanXaDTTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.viTriDongTuTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>

              <v-col cols="12" class="padding-cols">
                <el-form-item label="12. Thế thuỷ tinh">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxTTTTrai(ThuyTinhTheBPTTrai)"
                    v-for="(item, index) in ThuyTinhTheBPTTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hình thái đục">
                  <el-input v-model="form.daDatIOLTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <el-checkbox @change="setModelFormCheckboxTTTTrai(LechTTTTrai)" v-for="(item, index) in LechTTTTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="IOL">
                  <el-checkbox @change="setModelFormCheckboxTTTTrai(IOLTrai)" v-for="(item, index) in IOLTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.tonThuongKhacTTTTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="13. Ánh đồng tử">
                  <el-checkbox @change="setModelFormCheckboxAnhDongTuTrai(AnhDongTuTrai)"
                    v-for="(item, index) in AnhDongTuTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="14.Dịch kính">
                  <el-checkbox @change="setModelFormCheckboxDichKinhTrai(DichKinhTrai)"
                    v-for="(item, index) in DichKinhTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox> </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.tonThuongDichKinhTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="15.Đáy mắt">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Gai thị">
                  <el-checkbox @change="setModelFormCheckboxDayMatTrai(DayMatTrai)" v-for="(item, index) in DayMatTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="C/D">
                  <el-input v-model="form.diaThiTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Võng mạc">
                  <el-input v-model="form.vongMacTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hệ mạch máu">
                  <el-input v-model="form.heMachTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.viTriVetRachVMTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
            </v-row>
          </div>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item>
            <div>
              <div style="font-weight: 500">4.2.Khám bệnh toàn thân</div>
            </div>
          </el-form-item>
        </v-col>
        <v-col cols="12">
          <v-row>
            <v-col cols="3" class="padding-cols">
              <el-form-item label="Mạch (lần/phút):" prop="mach">
                <el-input type="number" v-model="form.mach" size="mini" controls-position="right"
                  style="width: 100%"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="3" class="padding-cols">
              <el-form-item label="Nhiệt độ (℃):">
                <el-input type="number" v-model="form.nhietDo" size="mini" :step="0.01" controls-position="right"
                  style="width: 100%"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="3" class="padding-cols">
              <el-form-item label="Huyết áp (mmHg):">
                <el-input v-model="form.huyetAp" size="mini" style="width: 100%"></el-input>
              </el-form-item>
            </v-col>
            <!-- <v-col cols="3" class="padding-cols">
              <el-form-item label="Nhịp thở (lần/phút):">
                <el-input type="number" v-model="form.nhipTho" size="mini" controls-position="right"
                  style="width: 100%">
                </el-input>
              </el-form-item>
            </v-col>
            <v-col cols="3" class="padding-cols">
              <el-form-item label="Cân Nặng (kg):">
                <el-input type="number" v-model="form.canNang" size="mini" :step="0.01" controls-position="right"
                  style="width: 100%"></el-input>
              </el-form-item>
            </v-col> -->
          </v-row>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Nội tiết:">
            <el-input v-model="form.noiTietDd" type="textarea" rows="5"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tâm thần, thần kinh:">
            <el-input v-model="form.thanKinh" type="textarea" rows="5"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tuần hoàn:">
            <el-input v-model="form.tuanHoan" type="textarea" rows="5"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Hô hấp:">
            <el-input v-model="form.hoHap" type="textarea" rows="5"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tiêu hóa:">
            <el-input v-model="form.tieuHoa" type="textarea" rows="5"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Cơ xương khớp:">
            <el-input v-model="form.xuongKhop" type="textarea" rows="5"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tiết niệu, sinh dục:">
            <el-input v-model="form.thanTnieuSduc" type="textarea" rows="5"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Khác">
            <el-input v-model="form.taiMuiHong" type="textarea" rows="5"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="5. Xét nghiệm">
            <el-input v-model="form.canLamSang" type="textarea" rows="5"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="6. Kết luận"></el-form-item>
        </v-col>
        <v-col cols="6">
          <b>Bệnh chính</b>
          <el-form-item label="Mã bệnh">
            <base-select-async v-model="form.maBenhChinhVv" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable size="small"
              @get-item="getTenBenhChinhVv" :firstEmitGetItem="false">
            </base-select-async>
          </el-form-item>
          <el-form-item label="Tên bệnh">
            <el-input v-model="form.tenBenhChinhVv" size="small"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="6">
          <b>Bệnh kèm theo 1</b>
          <el-form-item label="Mã bệnh">
            <base-select-async v-model="form.maBenhKemVv1" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable size="small"
              @get-item="getTenBenhKem1Vv" @change="onChangeBenhKem">
            </base-select-async>
          </el-form-item>
          <el-form-item label="Tên bệnh">
            <el-input v-model="form.tenBenhKemVv1" size="small"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="6">
          <b>Bệnh kèm theo 2</b>
          <el-form-item label="Mã bệnh">
            <base-select-async v-model="form.maBenhKemVv2" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable size="small"
              @get-item="getTenBenhKem2Vv" @change="onChangeBenhKem">
            </base-select-async>
          </el-form-item>
          <el-form-item label="Tên bệnh">
            <el-input v-model="form.tenBenhKemVv2" size="small"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="6">
          <b>Bệnh kèm theo 3</b>
          <el-form-item label="Mã bệnh">
            <base-select-async v-model="form.maBenhKemVv3" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" clearable placeholder="" style="width: 100%" size="small"
              @get-item="getTenBenhKem3Vv" @change="onChangeBenhKem">
            </base-select-async>
          </el-form-item>
          <el-form-item label="Tên bệnh">
            <el-input v-model="form.tenBenhKemVv3" size="small"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="6">
          <b>Bệnh kèm theo 4</b>
          <el-form-item label="Mã bệnh">
            <base-select-async v-model="form.maBenhKemVv4" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" clearable placeholder="" style="width: 100%" size="small"
              @get-item="getTenBenhKem4Vv" @change="onChangeBenhKem">
            </base-select-async>
          </el-form-item>
          <el-form-item label="Tên bệnh">
            <el-input v-model="form.tenBenhKemVv4" size="small"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="6">
          <b>Bệnh kèm theo 5</b>
          <el-form-item label="Mã bệnh">
            <base-select-async v-model="form.maBenhKemVv5" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" clearable placeholder="" style="width: 100%" size="small"
              @get-item="getTenBenhKem5Vv" @change="onChangeBenhKem">
            </base-select-async>
          </el-form-item>
          <el-form-item label="Tên bệnh">
            <el-input v-model="form.tenBenhKemVv5" size="small"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="6">
          <b>Bệnh kèm theo 6</b>
          <el-form-item label="Mã bệnh">
            <base-select-async v-model="form.maBenhKemVv6" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" clearable placeholder="" style="width: 100%" size="small"
              @get-item="getTenBenhKem6Vv" @change="onChangeBenhKem">
            </base-select-async>
          </el-form-item>
          <el-form-item label="Tên bệnh">
            <el-input v-model="form.tenBenhKemVv6" size="small"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="6">
          <b>Bệnh kèm theo 7</b>
          <el-form-item label="Mã bệnh">
            <base-select-async v-model="form.maBenhKemVv7" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" clearable placeholder="" style="width: 100%" size="small"
              @get-item="getTenBenhKem7Vv" @change="onChangeBenhKem">
            </base-select-async>
          </el-form-item>
          <el-form-item label="Tên bệnh">
            <el-input v-model="form.tenBenhKemVv7" size="small"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="6">
          <b>Bệnh kèm theo 8</b>
          <el-form-item label="Mã bệnh">
            <base-select-async v-model="form.maBenhKemVv8" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" clearable placeholder="" style="width: 100%" size="small"
              @get-item="getTenBenhKem8Vv" @change="onChangeBenhKem">
            </base-select-async>
          </el-form-item>
          <el-form-item label="Tên bệnh">
            <el-input v-model="form.tenBenhKemVv8" size="small"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="6">
          <b>Bệnh kèm theo 9</b>
          <el-form-item label="Mã bệnh">
            <base-select-async v-model="form.maBenhKemVv9" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" clearable placeholder="" style="width: 100%" size="small"
              @get-item="getTenBenhKem9Vv" @change="onChangeBenhKem">
            </base-select-async>
          </el-form-item>
          <el-form-item label="Tên bệnh">
            <el-input v-model="form.tenBenhKemVv9" size="small"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Phân biệt:">
            <base-select-async v-model="form.tenBenhPhanBiet" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" size="small">
            </base-select-async>
          </el-form-item>
        </v-col>

      </v-row>
    </el-form>
  </div>
</template>

<script>
import * as apiBenhTat from "@/api/benh-tat.js";
import store from "@/store";
import { getSelectBox } from "@/api/danh-muc.js";
import {
  chiTietToBenhAn,
  getTienSuBenh,
  getKhamYhhd,
  getTongKetBenhAn,
  getKhoaDieuTri,
  getKhamYhct,
  getBenhAnMat,
} from "@/api/benh-an.js";
import { getChiTietPhieuKhamVaoVien } from "@/api/phieu-kham-benh-vao-vien";
import {
  uploadFile,
  getListFile,
  downloadFile,
  deleteFile,
} from "@/api/file-phi-cau-truc.js";
import { saveAs } from "file-saver";
export default {
  data() {
    var checkMach = (rule, value, callback) => {
      if (!value) {
        return callback(new Error("Phải nhập mạch"));
      }
      setTimeout(() => {
        if (value > 226 || value < 0) {
          callback(new Error("Giá trị nhập lớn hơn 0 và nhỏ hơn 226"));
        } else {
          callback();
        }
      }, 1000);
    };
    return {
      tienTrinhUpload: 0,
      loading: false,
      files: null,
      form: {
        khongKinhMP: null,
        khongKinhMT: null,
        coKinhMP: null,
        coKinhMT: null,
        nhanApMP: null,
        nhanAPMT: null,
        thiTruongMP: null,
        thiTruongMT: null,
        doMiPhai: null,
        miMatPhai: null,
        rachMiPhai: null,
        leQuanPhai: null,
        seoMiPhai: null,
        tonThuongMiPhai: null,
        doMiTrai: null,
        miMatTrai: null,
        rachMiTrai: null,
        leQuanTrai: null,
        seoMiTrai: null,
        tonThuongMiTrai: null,
        ketMacPhai: null,
        xuatHuyetPhai: null,
        rachKMPhai: null,
        thieuMauPhai: null,
        tonThuongKhacPhai: null,
        ketMacTrai: null,
        xuatHuyetTrai: null,
        rachKMTrai: null,
        thieuMauTrai: null,
        tonThuongKhacTrai: null,
        giacMacPhai: null,
        tuaMatSauPhai: null,
        diVatPhai: null,
        seoPhai: null,
        bHRachPhai: null,
        kichThuocRachPhai: null,
        viTriRachPhai: null,
        tonThuongRachPhai: null,
        giacMacTrai: null,
        tuaMatSauTrai: null,
        diVatTrai: null,
        seoTrai: null,
        bHRachTrai: null,
        kichThuocRachTrai: null,
        viTriRachTrai: null,
        tonThuongRachTrai: null,
        cungMacPhai: null,
        viTriCMPhai: null,
        kichThuocCMPhai: null,
        rachCungMacPhai: null,
        tonThuongCungMacPhai: null,
        cungMacTrai: null,
        viTriCMTrai: null,
        kichThuocCMTrai: null,
        rachCungMacTrai: null,
        tonThuongCungMacTrai: null,
        tienPhongPhai: null,
        muTienPhongPhai: null,
        xuatTietTPPhai: null,
        xuatHuyetTPPhai: null,
        tyndallPhai: null,
        diVatTPPhai: null,
        tonThuongTPPhai: null,
        tienPhongTrai: null,
        muTPTrai: null,
        xuatTietTPTrai: null,
        xuatHuyetTPTrai: null,
        tyndallTrai: null,
        diVatTPTrai: null,
        tonThuongTPTrai: null,
        mongMatPhai: null,
        dutChanMongMatPhai: null,
        matMongMatPhai: null,
        thungMongMatPhai: null,
        kichThuocDTPhai: null,
        pXDTPhai: null,
        dongTu: null,
        viTriDongTu: null,
        anhDongTu: null,
        mongMatTrai: null,
        dutChanMongMatTrai: null,
        matMongMatTrai: null,
        thungMongMatTrai: null,
        kichThuocDTTrai: null,
        pXDTTrai: null,
        dongTuTrai: null,
        viTriDongTuTrai: null,
        anhDTTrai: null,
        daDatIOLPhai: null,
        theThuyTinhPhai: null,
        tonThuongKhacTTTPhai: null,
        theThuyTinhTrai: null,
        daDatIOLTrai: null,
        tonThuongTTTTrai: null,
        dichKinhPhai: null,
        tonThuongDichKinhPhai: null,
        dichKinhTrai: null,
        tonThuongDichKinhTrai: null,
        vongMacPhai: null,
        heMachPhai: null,
        diaThiPhai: null,
        phuPhai: null,
        xuatHuyetVMPhai: null,
        bongVongMacPhai: null,
        mucDoPhai: null,
        vongMacTrai: null,
        heMachTrai: null,
        diaThiTrai: null,
        phuTrai: null,
        xuatHuyetVMTrai: null,
        bongVongMacTrai: null,
        mucDoTrai: null,
        rachVongMacPhai: null,
        rachVongMacTrai: null,
        soLuongPhai: null,
        soLuongTrai: null,
        viTriVetRachVMPhai: null,
        viTriVetRachVMTrai: null,
        hinhThaiVMPhai: null,
        hinhThaiVMTrai: null,
        diVatVMPhai: null,
        diVatVMTrai: null,
        kichThuocVMPhai: null,
        kichThuocVMTrai: null,
        viTriVMPhai: null,
        viTriVMTrai: null,
        tonThuongVMPhai: null,
        tonThuongVMTrai: null,
        hocMatPhai: null,
        benhLyPhai: null,
        diVatHMPhai: null,
        vanNhanPhai: null,
        benhLyVNPhai: null,
        nhanCauPhai: null,
        doLoiPhai: null,
        hocMatTrai: null,
        benhLyTrai: null,
        diVatHMTrai: null,
        vanNhanTrai: null,
        benhLyVNTrai: null,
        nhanCauTrai: null,
        doLoiTrai: null,
        huongDtyhhd: null,
        tienLuong: null,
        benhSu: null,
        vaoNgayThu: null,
        spO2: null,
        bmi: null,
        canLamSang: null,
        canNang: null,
        cdchamSoc: null,
        cddinhDuong: null,
        chieuCao: null,
        dtketHopYhhd: null,
        hoHap: null,
        huyetAp: null,
        idba: null,
        kqcdha: null,
        kqdt: null,
        kqxnmau: null,
        kqxnnuocTieu: null,
        lyDoVv: null,
        mach: null,
        mat: null,
        nhietDo: null,
        nhipTho: null,
        noiTietDd: null,
        rangHamMat: null,
        taiMuiHong: null,
        tenBenhPhanBiet: null,
        thanKinh: null,
        thanTnieuSduc: null,
        tieuHoa: null,
        toanThan: null,
        tomTatBenhAn: null,
        tuanHoan: null,
        benhNgoaikhoa: null,
        xuongKhop: null,
        maTienSu: null,
        moTaTienSu: null,
        tienSuBanThan: null,
        tienSuGiaDinh: null,
        dacDiemLienQuanBenh: null,
        thoiDiemPhatHienTangHa: null,
        noiDieuTriTangHa: null,
        dieuTriTangHathuongXuyen: null,
        maBenhChinhVv: null,
        tenBenhChinhVv: null,
        maBenhKemVv1: null,
        tenBenhKemVv1: null,
        maBenhKemVv1: null,
        tenBenhKemVv2: null,
        maBenhKemVv2: null,
        tenBenhKemVv3: null,
        maBenhKemVv3: null,
        maBenhKemVv4: null,
        tenBenhKemVv4: null,
        maBenhKemVv5: null,
        tenBenhKemVv5: null,
        maBenhKemVv6: null,
        tenBenhKemVv6: null,
        maBenhKemVv7: null,
        tenBenhKemVv7: null,
        maBenhKemVv8: null,
        tenBenhKemVv8: null,
        maBenhKemVv9: null,
        tenBenhKemVv9: null,
        isClickBenhKem: false
      },
      benh_khac: [
        {
          ten_benh: null,
          ma_benh: null,
        },
      ],
      LeDao: [
        { ten: "Bơm lệ quản: Nước thoát tốt", checkbox: false },
        { ten: "Trào lệ quản đối diên", checkbox: false },
        { ten: "Trào tại chỗ", checkbox: false },
      ],
      MiMat: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Phù", checkbox: false },
        { ten: "Chắp", checkbox: false },
        { ten: "Lẹo", checkbox: false },
        { ten: "Sẹo da mi", checkbox: false },
        { ten: "Sụp mi", checkbox: false },

      ],
      UMi: [
        { ten: "U mi", checkbox: false },
      ],
      Quam: [
        { ten: "Quặm", checkbox: false },
      ],
      HoMi: [
        { ten: "Hở mi", checkbox: false },
      ],
      TreMi: [
        { ten: "Trễ mi", checkbox: false },
      ],
      MiTren: [
        { ten: "1/3 trong", checkbox: false },
        { ten: "1/3 giữa", checkbox: false },
        { ten: "1/3 ngoài", checkbox: false },
        { ten: "Toàn bộ", checkbox: false },
      ],
      MiDuoi: [
        { ten: "1/3 trong", checkbox: false },
        { ten: "1/3 giữa", checkbox: false },
        { ten: "1/3 ngoài", checkbox: false },
        { ten: "Toàn bộ", checkbox: false },
      ],
      KhuyetMi: [
        { ten: "1/3 trong", checkbox: false },
        { ten: "1/3 giữa", checkbox: false },
        { ten: "1/3 ngoài", checkbox: false },
      ],
      TuyenBoMi: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Viêm tắc nhẹ", checkbox: false },
        { ten: "Vừa", checkbox: false },
        { ten: "Nặng", checkbox: false },

      ],
      ViemBoMi: [
        { ten: "Viêm bờ mi (chân lông mi)", checkbox: false },
      ],
      CuongTu: [
        { ten: "Tỏa lan", checkbox: false },
        { ten: "Rìa", checkbox: false },
      ],
      KMNhanCau: [
        { ten: "Ở KM nhãn cầu", checkbox: false },
        { ten: "Ở rìa", checkbox: false },
        { ten: "Toàn bộ", checkbox: false },
      ],
      PhuNe: [
        { ten: "Phù nề", checkbox: false },
        { ten: "Xuất huyết", checkbox: false },
        { ten: "Sừng hóa", checkbox: false },
      ],
      KetMacNhu: [
        { ten: "Nhú", checkbox: false },
        { ten: "Hột", checkbox: false },
        { ten: "Sẹo", checkbox: false },
      ],
      TietToMu: [
        { ten: "Tiết tố mủ", checkbox: false },
        { ten: "Tiết tố trong", checkbox: false },
        { ten: "Giả mạc", checkbox: false },
      ],
      BatMau: [
        { ten: "Bắt màu fluor", checkbox: false },
      ],
      CungDo: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Cạn", checkbox: false },
        { ten: "Dính", checkbox: false },
      ],
      ChieuCaoCauDinh: [
        { ten: "Dính ở cùng đồ, chưa vào sụn", checkbox: false },
        { ten: "Dính cùng đồ, vào sụn nhưng chưa hết chiều cao sụn", checkbox: false },
        { ten: "Dính hết chiều cao sụn mi", checkbox: false },
        { ten: "Dính cả bờ mi hoặc điểm lệ", checkbox: false },
      ],
      DoRongCauDinh: [
        { ten: "<= 1/3 chiều dài", checkbox: false },
        { ten: "1/3 - 2/3 chiều dài mi", checkbox: false },
        { ten: ">= chiều dài mi", checkbox: false },
      ],
      GiacMacKT: [
        { ten: "Bình thường", checkbox: false },
        { ten: "To", checkbox: false },
        { ten: "Nhỏ", checkbox: false },
      ],
      GiacMacHD: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Nón", checkbox: false },
        { ten: "Cầu", checkbox: false },
      ],
      BieuMoTonThuong: [
        { ten: "Tổn thương dạng chấm", checkbox: false }
      ],
      PhuBongBieuMo: [
        { ten: "Nhẹ", checkbox: false },
        { ten: "Vừa", checkbox: false },
        { ten: "Nặng", checkbox: false },
      ],
      MatBieuMo: [
        { ten: "<1/3 diện tích", checkbox: false },
        { ten: "1/3 - 1/2 diện tích", checkbox: false },
        { ten: "> 1/2 diện tích", checkbox: false },
        { ten: "Trung tâm", checkbox: false },
        { ten: "Lệch tâm", checkbox: false },
        { ten: "Sát rìa", checkbox: false },
      ],
      BoTTNhamNho: [
        { ten: "Nham nhở", checkbox: false },
        { ten: "Trơn nhẵn", checkbox: false },
        { ten: "Đào rãnh", checkbox: false },
      ],
      ThoaiHoaDaiBang: [
        { ten: "Thoái hoá dải băng", checkbox: false },
      ],
      LangDongThuoc: [
        { ten: "Lắng đọng thuốc", checkbox: false },
      ],
      NhuMoPhu: [
        { ten: "Nhẹ", checkbox: false },
        { ten: "Vừa", checkbox: false },
        { ten: "Nặng", checkbox: false },
      ],
      ThamLau: [
        { ten: "Nông", checkbox: false },
        { ten: "Sâu", checkbox: false },
        { ten: "Rất sâu", checkbox: false },
        { ten: "Khu trú", checkbox: false },
        { ten: "Lan tỏa", checkbox: false },
        { ten: "Nhiều ổ vệ tinh", checkbox: false },
      ],
      TieuMong: [
        { ten: "< 1/2 chiều dày", checkbox: false },
        { ten: "> 1/2 chiều dày", checkbox: false },
        { ten: "Ở rìa", checkbox: false },
        { ten: "Lệch tâm", checkbox: false },
        { ten: "Ở trung tâm", checkbox: false },
      ],
      NoiMo: [
        { ten: "Nhẹ", checkbox: false },
        { ten: "Vừa", checkbox: false },
        { ten: "Nặng", checkbox: false },
        { ten: "Tủa sắc tố mặt sau GM", checkbox: false },
        { ten: "Mủ mặt sau", checkbox: false },
        { ten: "Xuất tiết mặt sau ", checkbox: false },
        { ten: "Guttata ", checkbox: false },
        { ten: "Rạn màng Descemet ", checkbox: false },
        { ten: "Cuộn Descemet ", checkbox: false },
      ],
      DoaThung: [
        { ten: "Dọa thủng", checkbox: false },
        { ten: "Kẹt mống mắt", checkbox: false },
      ],
      ThungGM: [
        { ten: "Trung tâm", checkbox: false },
        { ten: "Lệch tâm", checkbox: false },
        { ten: "Sát rìa", checkbox: false },
        { ten: "Seidel", checkbox: false },
        { ten: "Thủng bít", checkbox: false },
        { ten: "Không bít", checkbox: false },
      ],
      CamGiacGM: [
        { ten: "Mất", checkbox: false },
        { ten: "Giảm", checkbox: false },
        { ten: "Bình thường", checkbox: false },
      ],
      TamMach: [
        { ten: "Nông, hướng tâm", checkbox: false },
        { ten: "Ly tâm", checkbox: false },
        { ten: "Sâu", checkbox: false },
        { ten: "Mức độ <= 1/3 chu vi", checkbox: false },
        { ten: "1/3 - 2/3 chu vi", checkbox: false },
        { ten: ">= 2/3 chu vi", checkbox: false },
      ],
      VungRiaGiacMac: [
        { ten: "Suy tế bào nguồn", checkbox: false },
        { ten: "Thoái hóa già", checkbox: false },
        { ten: "Lắng đọng canxi, san hô", checkbox: false },
      ],
      CungMacViem: [
        { ten: "Nốt ", checkbox: false },
        { ten: "Lan tỏa", checkbox: false },
        { ten: "Áp xe", checkbox: false },
        { ten: "Nông", checkbox: false },
        { ten: "Sâu", checkbox: false },
      ],
      ViemThuongCM: [
        { ten: "Viêm thượng củng mạc ", checkbox: false },

      ],
      GianLoi: [
        { ten: "Giãn lồi", checkbox: false },
        { ten: "Tiêu mỏng", checkbox: false },
        { ten: "Hoại tử", checkbox: false },
      ],
      TienPhong: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Nông", checkbox: false },
        { ten: "Mất TP", checkbox: false },
        { ten: "Sâu", checkbox: false },
      ],
      Tyndal: [
        { ten: "Tyndal(+)", checkbox: false },
      ],
      MangXuatTiet: [
        { ten: "Màng xuất tiết", checkbox: false },
      ],
      MongMat: [
        { ten: "Nâu xốp", checkbox: false },
        { ten: "Xơ teo", checkbox: false },
        { ten: "Cương tụ", checkbox: false },
        { ten: "Tân mạch", checkbox: false },
        { ten: "Phòi", checkbox: false },
        { ten: "Kẹt", checkbox: false },
      ],
      DongTuBPT: [
        { ten: "Tròn", checkbox: false },
        { ten: "Méo", checkbox: false },
        { ten: "Dính", checkbox: false },
      ],
      PhanXaDT: [
        { ten: "Tốt", checkbox: false },
        { ten: "Kém", checkbox: false },
        { ten: "Mất", checkbox: false },
      ],
      ThuyTinhTheBPT: [
        { ten: "Bình thường", checkbox: false },
      ],
      LechTTT: [
        { ten: "Lệch", checkbox: false },
      ],
      IOL: [
        { ten: "Cân", checkbox: false },
        { ten: "Lệch", checkbox: false },
        { ten: "Đục bao sau", checkbox: false },
        { ten: "Trong TP", checkbox: false },
        { ten: "Trong HP", checkbox: false },
      ],
      AnhDongTu: [
        { ten: "Hồng", checkbox: false },
        { ten: "Xám", checkbox: false },
        { ten: "Không soi được", checkbox: false },
      ],
      DichKinh: [
        { ten: "Sạch", checkbox: false },
        { ten: "Đục", checkbox: false },
        { ten: "Xuất huyết", checkbox: false },
      ],
      DayMat: [
        { ten: "Không soi được", checkbox: false },
        { ten: "Bình thường", checkbox: false },
        { ten: "Lõm teo gai", checkbox: false },
        { ten: "Phù gai", checkbox: false },
        { ten: "Bạc màu gai thi", checkbox: false },
      ],
      LeDaoTrai: [
        { ten: "Bơm lệ quản: Nước thoát tốt", checkbox: false },
        { ten: "Trào lệ quản đối diên", checkbox: false },
        { ten: "Trào tại chỗ", checkbox: false },
      ],
      MiMatTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Phù", checkbox: false },
        { ten: "Chắp", checkbox: false },
        { ten: "Lẹo", checkbox: false },
        { ten: "Sẹo da mi", checkbox: false },
        { ten: "Sụp mi", checkbox: false },

      ],
      ViemThuongCMTrai: [
        { ten: "Viêm thượng củng mạc ", checkbox: false },

      ],
      UMiTrai: [
        { ten: "U mi", checkbox: false },
      ],
      QuamTrai: [
        { ten: "Quặm", checkbox: false },
      ],
      HoMiTrai: [
        { ten: "Hở mi", checkbox: false },
      ],
      TreMiTrai: [
        { ten: "Trễ mi", checkbox: false },
      ],
      MiTrenTrai: [
        { ten: "1/3 trong", checkbox: false },
        { ten: "1/3 giữa", checkbox: false },
        { ten: "1/3 ngoài", checkbox: false },
        { ten: "Toàn bộ", checkbox: false },
      ],
      MiDuoiTrai: [
        { ten: "1/3 trong", checkbox: false },
        { ten: "1/3 giữa", checkbox: false },
        { ten: "1/3 ngoài", checkbox: false },
        { ten: "Toàn bộ", checkbox: false },
      ],
      KhuyetMiTrai: [
        { ten: "1/3 trong", checkbox: false },
        { ten: "1/3 giữa", checkbox: false },
        { ten: "1/3 ngoài", checkbox: false },
      ],
      TuyenBoMiTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Viêm tắc nhẹ", checkbox: false },
        { ten: "Vừa", checkbox: false },
        { ten: "Nặng", checkbox: false },

      ],
      ViemBoMiTrai: [
        { ten: "Viêm bờ mi (chân lông mi)", checkbox: false },
      ],
      CuongTuTrai: [
        { ten: "Tỏa lan", checkbox: false },
        { ten: "Rìa", checkbox: false },
      ],
      KMNhanCauTrai: [
        { ten: "Ở KM nhãn cầu", checkbox: false },
        { ten: "Ở rìa", checkbox: false },
        { ten: "Toàn bộ", checkbox: false },
      ],
      PhuNeTrai: [
        { ten: "Phù nề", checkbox: false },
        { ten: "Xuất huyết", checkbox: false },
        { ten: "Sừng hóa", checkbox: false },
      ],
      KetMacNhuTrai: [
        { ten: "Nhú", checkbox: false },
        { ten: "Hột", checkbox: false },
        { ten: "Sẹo", checkbox: false },
      ],
      TietToMuTrai: [
        { ten: "Tiết tố mủ", checkbox: false },
        { ten: "Tiết tố trong", checkbox: false },
        { ten: "Giả mạc", checkbox: false },
      ],
      BatMauTrai: [
        { ten: "Bắt màu fluor", checkbox: false },
      ],
      CungDoTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Cạn", checkbox: false },
        { ten: "Dính", checkbox: false },
      ],
      ChieuCaoCauDinhTrai: [
        { ten: "Dính ở cùng đồ, chưa vào sụn", checkbox: false },
        { ten: "Dính cùng đồ, vào sụn nhưng chưa hết chiều cao sụn", checkbox: false },
        { ten: "Dính hết chiều cao sụn mi", checkbox: false },
        { ten: "Dính cả bờ mi hoặc điểm lệ", checkbox: false },
      ],
      DoRongCauDinhTrai: [
        { ten: "<= 1/3 chiều dài", checkbox: false },
        { ten: "1/3 - 2/3 chiều dài mi", checkbox: false },
        { ten: ">= chiều dài mi", checkbox: false },
      ],
      GiacMacKTTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "To", checkbox: false },
        { ten: "Nhỏ", checkbox: false },
      ],
      GiacMacHDTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Nón", checkbox: false },
        { ten: "Cầu", checkbox: false },
      ],
      BieuMoTonThuongTrai: [
        { ten: "Tổn thương dạng chấm", checkbox: false }
      ],
      PhuBongBieuMoTrai: [
        { ten: "Nhẹ", checkbox: false },
        { ten: "Vừa", checkbox: false },
        { ten: "Nặng", checkbox: false },
      ],
      MatBieuMoTrai: [
        { ten: "<1/3 diện tích", checkbox: false },
        { ten: "1/3 - 1/2 diện tích", checkbox: false },
        { ten: "> 1/2 diện tích", checkbox: false },
        { ten: "Trung tâm", checkbox: false },
        { ten: "Lệch tâm", checkbox: false },
        { ten: "Sát rìa", checkbox: false },
      ],
      BoTTNhamNhoTrai: [
        { ten: "Nham nhở", checkbox: false },
        { ten: "Trơn nhẵn", checkbox: false },
        { ten: "Đào rãnh", checkbox: false },
      ],
      ThoaiHoaDaiBangTrai: [
        { ten: "Thoái hoá dải băng", checkbox: false },
      ],
      LangDongThuocTrai: [
        { ten: "Lắng đọng thuốc", checkbox: false },
      ],
      NhuMoPhuTrai: [
        { ten: "Nhẹ", checkbox: false },
        { ten: "Vừa", checkbox: false },
        { ten: "Nặng", checkbox: false },
      ],
      ThamLauTrai: [
        { ten: "Nông", checkbox: false },
        { ten: "Sâu", checkbox: false },
        { ten: "Rất sâu", checkbox: false },
        { ten: "Khu trú", checkbox: false },
        { ten: "Lan tỏa", checkbox: false },
        { ten: "Nhiều ổ vệ tinh", checkbox: false },
      ],
      TieuMongTrai: [
        { ten: "< 1/2 chiều dày", checkbox: false },
        { ten: "> 1/2 chiều dày", checkbox: false },
        { ten: "Ở rìa", checkbox: false },
        { ten: "Lệch tâm", checkbox: false },
        { ten: "Ở trung tâm", checkbox: false },
      ],
      NoiMoTrai: [
        { ten: "Nhẹ", checkbox: false },
        { ten: "Vừa", checkbox: false },
        { ten: "Nặng", checkbox: false },
        { ten: "Tủa sắc tố mặt sau GM", checkbox: false },
        { ten: "Mủ mặt sau", checkbox: false },
        { ten: "Xuất tiết mặt sau ", checkbox: false },
        { ten: "Guttata ", checkbox: false },
        { ten: "Rạn màng Descemet ", checkbox: false },
        { ten: "Cuộn Descemet ", checkbox: false },
      ],
      DoaThungTrai: [
        { ten: "Dọa thủng", checkbox: false },
        { ten: "Kẹt mống mắt", checkbox: false },
      ],
      ThungGMTrai: [
        { ten: "Trung tâm", checkbox: false },
        { ten: "Lệch tâm", checkbox: false },
        { ten: "Sát rìa", checkbox: false },
        { ten: "Seidel", checkbox: false },
        { ten: "Thủng bít", checkbox: false },
        { ten: "Không bít", checkbox: false },
      ],
      CamGiacGMTrai: [
        { ten: "Mất", checkbox: false },
        { ten: "Giảm", checkbox: false },
        { ten: "Bình thường", checkbox: false },
      ],
      TamMachTrai: [
        { ten: "Nông, hướng tâm", checkbox: false },
        { ten: "Ly tâm", checkbox: false },
        { ten: "Sâu", checkbox: false },
        { ten: "Mức độ <= 1/3 chu vi", checkbox: false },
        { ten: "1/3 - 2/3 chu vi", checkbox: false },
        { ten: ">= 2/3 chu vi", checkbox: false },
      ],
      VungRiaGiacMacTrai: [
        { ten: "Suy tế bào nguồn", checkbox: false },
        { ten: "Thoái hóa già", checkbox: false },
        { ten: "Lắng đọng canxi, san hô", checkbox: false },
      ],
      CungMacViemTrai: [
        { ten: "Nốt ", checkbox: false },
        { ten: "Lan tỏa", checkbox: false },
        { ten: "Áp xe", checkbox: false },
        { ten: "Nông", checkbox: false },
        { ten: "Sâu", checkbox: false },
      ],
      GianLoiTrai: [
        { ten: "Giãn lồi", checkbox: false },
        { ten: "Tiêu mỏng", checkbox: false },
        { ten: "Hoại tử", checkbox: false },
      ],
      TienPhongTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Nông", checkbox: false },
        { ten: "Mất TP", checkbox: false },
        { ten: "Sâu", checkbox: false },
      ],
      TyndalTrai: [
        { ten: "Tyndal(+)", checkbox: false },
      ],
      MangXuatTietTrai: [
        { ten: "Màng xuất tiết", checkbox: false },
      ],
      MongMatTrai: [
        { ten: "Nâu xốp", checkbox: false },
        { ten: "Xơ teo", checkbox: false },
        { ten: "Cương tụ", checkbox: false },
        { ten: "Tân mạch", checkbox: false },
        { ten: "Phòi", checkbox: false },
        { ten: "Kẹt", checkbox: false },
      ],
      DongTuBPTTrai: [
        { ten: "Tròn", checkbox: false },
        { ten: "Méo", checkbox: false },
        { ten: "Dính", checkbox: false },
      ],
      PhanXaDTTrai: [
        { ten: "Tốt", checkbox: false },
        { ten: "Kém", checkbox: false },
        { ten: "Mất", checkbox: false },
      ],
      ThuyTinhTheBPTTrai: [
        { ten: "Bình thường", checkbox: false },
      ],
      LechTTTTrai: [
        { ten: "Lệch", checkbox: false },
      ],
      IOLTrai: [
        { ten: "Cân", checkbox: false },
        { ten: "Lệch", checkbox: false },
        { ten: "Đục bao sau", checkbox: false },
        { ten: "Trong TP", checkbox: false },
        { ten: "Trong HP", checkbox: false },
      ],
      AnhDongTuTrai: [
        { ten: "Hồng", checkbox: false },
        { ten: "Xám", checkbox: false },
        { ten: "Không soi được", checkbox: false },
      ],
      DichKinhTrai: [
        { ten: "Sạch", checkbox: false },
        { ten: "Đục", checkbox: false },
        { ten: "Xuất huyết", checkbox: false },
      ],
      DayMatTrai: [
        { ten: "Không soi được", checkbox: false },
        { ten: "Bình thường", checkbox: false },
        { ten: "Lõm teo gai", checkbox: false },
        { ten: "Phù gai", checkbox: false },
        { ten: "Bạc màu gai thi", checkbox: false },
      ],
      rules: {
        mach: [
          {
            validator: checkMach,
            trigger: "blur",
          },
        ],
      },
    };
  },
  mounted() {
    this.getData();
    this.getDsFile();
  },
  watch: {
    form: {
      handler(val) {
        this.$emit("get-phanA", val);
        store.dispatch("hosobenhan/setChanDoanYHHD", val);
      },
      deep: true,
    },
    "form.canNang": function (val) {
      if (val && this.form.chieuCao) {
        this.form.bmi = (
          val /
          ((this.form.chieuCao / 100) * (this.form.chieuCao / 100))
        ).toFixed(2);
      }
    },
    "form.chieuCao": function (val) {
      if (this.form.canNang && val) {
        this.form.bmi = (this.form.canNang / ((val / 100) * (val / 100))).toFixed(2);
      }
    },
    CHANDOAN: {
      handler(val) {
        // console.log(22222, val)
        for (let key in this.form) {
          if (val && val.hasOwnProperty(key)) {
            this.form[key] = val[key];
          }
        }
      },
      deep: true,
    },
  },
  computed: {
    CHANDOAN() {
      return this.$store.state.hosobenhan.dataChanDoan;
    },
  },
  methods: {
    async getChanDoanBenh(params) {
      return await apiBenhTat.index(params);
    },
    onChangeBenhKem() {
      this.isClickBenhKem = true;
    },
    async getData() {
      const id = window.location.href.split("/").at(-1);
      let data = await getKhamYhhd(id);
      for (let key in this.form) {
        if (data && data.data && data.data.hasOwnProperty(key)) {
          this.form[key] = data.data[key];
        }
      }
      data = await getBenhAnMat(id, { getModelNull: true });
      for (let key in this.form) {
        if (data && data.data && data.data.hasOwnProperty(key)) {
          this.form[key] = data.data[key];
        }
      }
      //mắt phải
      data = await getSelectBox({ MaParent: "239", TenParent: "LeDao" });
      this.LeDao = this.setCheckbox(this.form.leQuanPhai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "MiMatBPT" });
      this.MiMat = this.setCheckbox(this.form.miMatPhai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "MiTren" });
      this.MiTren = this.setCheckbox(this.form.miMatPhai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "MiDuoi" });
      this.MiDuoi = this.setCheckbox(this.form.miMatPhai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "UMi" });
      this.UMi = this.setCheckbox(this.form.miMatPhai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "Quam" });
      this.Quam = this.setCheckbox(this.form.miMatPhai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "HoMi" });
      this.HoMi = this.setCheckbox(this.form.miMatPhai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "TreMi" });
      this.TreMi = this.setCheckbox(this.form.miMatPhai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "KhuyetMi" });
      this.KhuyetMi = this.setCheckbox(this.form.miMatPhai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "TuyenBoMi" });
      this.TuyenBoMi = this.setCheckbox(this.form.miMatPhai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "ViemBoMi" });
      this.ViemBoMi = this.setCheckbox(this.form.miMatPhai, data.data);
      data = await getSelectBox({ MaParent: "238", TenParent: "CuongTu" });
      this.CuongTu = this.setCheckbox(this.form.ketMacPhai, data.data);
      data = await getSelectBox({ MaParent: "238", TenParent: "KMNhanCau" });
      this.KMNhanCau = this.setCheckbox(this.form.ketMacPhai, data.data);
      data = await getSelectBox({ MaParent: "238", TenParent: "PhuNe" });
      this.PhuNe = this.setCheckbox(this.form.ketMacPhai, data.data);
      data = await getSelectBox({ MaParent: "238", TenParent: "KetMacNhu" });
      this.KetMacNhu = this.setCheckbox(this.form.ketMacPhai, data.data);
      data = await getSelectBox({ MaParent: "238", TenParent: "TietToMu" });
      this.TietToMu = this.setCheckbox(this.form.ketMacPhai, data.data);
      data = await getSelectBox({ MaParent: "238", TenParent: "BatMau" });
      this.BatMau = this.setCheckbox(this.form.ketMacPhai, data.data);
      data = await getSelectBox({ MaParent: "238", TenParent: "CungDo" });
      this.CungDo = this.setCheckbox(this.form.ketMacPhai, data.data);
      data = await getSelectBox({ MaParent: "238", TenParent: "ChieuCaoCauDinh" });
      this.ChieuCaoCauDinh = this.setCheckbox(this.form.ketMacPhai, data.data);
      data = await getSelectBox({ MaParent: "238", TenParent: "DoRongCauDinh" });
      this.DoRongCauDinh = this.setCheckbox(this.form.ketMacPhai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "GiacMacKT" });
      this.GiacMacKT = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "GiacMacHD" });
      this.GiacMacHD = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "BieuMoTonThuong" });
      this.BieuMoTonThuong = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "PhuBongBieuMo" });
      this.PhuBongBieuMo = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "MatBieuMo" });
      this.MatBieuMo = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "BoTTNhamNho" });
      this.BoTTNhamNho = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "ThoaiHoaDaiBang" });
      this.ThoaiHoaDaiBang = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "LangDongThuoc" });
      this.LangDongThuoc = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "NhuMoPhu" });
      this.NhuMoPhu = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "ThamLau" });
      this.ThamLau = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "TieuMong" });
      this.TieuMong = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "NoiMo" });
      this.NoiMo = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "DoaThung" });
      this.DoaThung = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "ThungGM" });
      this.ThungGM = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "CamGiacGM" });
      this.CamGiacGM = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "TamMach" });
      this.TamMach = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "VungRiaGiacMac" });
      this.VungRiaGiacMac = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "241", TenParent: "CungMacViem" });
      this.CungMacViem = this.setCheckbox(this.form.cungMacPhai, data.data);
      data = await getSelectBox({ MaParent: "241", TenParent: "ViemThuongCM" });
      this.ViemThuongCM = this.setCheckbox(this.form.cungMacPhai, data.data);
      data = await getSelectBox({ MaParent: "241", TenParent: "GianLoi" });
      this.GianLoi = this.setCheckbox(this.form.cungMacPhai, data.data);
      data = await getSelectBox({ MaParent: "242", TenParent: "TienPhongBPT" });
      this.TienPhong = this.setCheckbox(this.form.tienPhongPhai, data.data);
      data = await getSelectBox({ MaParent: "242", TenParent: "Tyndal" });
      this.Tyndal = this.setCheckbox(this.form.tienPhongPhai, data.data);
      data = await getSelectBox({ MaParent: "242", TenParent: "MangXuatTiet" });
      this.MangXuatTiet = this.setCheckbox(this.form.tienPhongPhai, data.data);
      data = await getSelectBox({ MaParent: "243", TenParent: "MongMat" });
      this.MongMat = this.setCheckbox(this.form.mongMatPhai, data.data);
      data = await getSelectBox({ MaParent: "244", TenParent: "DongTuBPT" });
      this.DongTuBPT = this.setCheckbox(this.form.dongTu, data.data);
      data = await getSelectBox({ MaParent: "244", TenParent: "PhanXaDT" });
      this.PhanXaDT = this.setCheckbox(this.form.dongTu, data.data);
      data = await getSelectBox({ MaParent: "245", TenParent: "ThuyTinhTheBPT" });
      this.ThuyTinhTheBPT = this.setCheckbox(this.form.theThuyTinhPhai, data.data);
      data = await getSelectBox({ MaParent: "245", TenParent: "LechTTT" });
      this.LechTTT = this.setCheckbox(this.form.theThuyTinhPhai, data.data);
      data = await getSelectBox({ MaParent: "245", TenParent: "IOL" });
      this.IOL = this.setCheckbox(this.form.theThuyTinhPhai, data.data);
      data = await getSelectBox({ MaParent: "246", TenParent: "AnhDongTu" });
      this.AnhDongTu = this.setCheckbox(this.form.anhDongTu, data.data);
      data = await getSelectBox({ MaParent: "247", TenParent: "DichKinh" });
      this.DichKinh = this.setCheckbox(this.form.dichKinhPhai, data.data);
      data = await getSelectBox({ MaParent: "248", TenParent: "DayMat" });
      this.DayMat = this.setCheckbox(this.form.xuatHuyetVMPhai, data.data);
      //Mât trái
      data = await getSelectBox({ MaParent: "239", TenParent: "LeDao" });
      this.LeDaoTrai = this.setCheckbox(this.form.leQuanTrai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "MiMatBPT" });
      this.MiMatTrai = this.setCheckbox(this.form.miMatTrai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "MiTren" });
      this.MiTrenTrai = this.setCheckbox(this.form.miMatTrai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "MiDuoi" });
      this.MiDuoiTrai = this.setCheckbox(this.form.miMatTrai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "UMi" });
      this.UMiTrai = this.setCheckbox(this.form.miMatTrai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "Quam" });
      this.QuamTrai = this.setCheckbox(this.form.miMatTrai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "HoMi" });
      this.HoMiTrai = this.setCheckbox(this.form.miMatTrai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "TreMi" });
      this.TreMiTrai = this.setCheckbox(this.form.miMatTrai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "KhuyetMi" });
      this.KhuyetMiTrai = this.setCheckbox(this.form.miMatTrai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "TuyenBoMi" });
      this.TuyenBoMiTrai = this.setCheckbox(this.form.miMatTrai, data.data);
      data = await getSelectBox({ MaParent: "237", TenParent: "ViemBoMi" });
      this.ViemBoMiTrai = this.setCheckbox(this.form.miMatTrai, data.data);
      data = await getSelectBox({ MaParent: "238", TenParent: "CuongTu" });
      this.CuongTuTrai = this.setCheckbox(this.form.ketMacTrai, data.data);
      data = await getSelectBox({ MaParent: "238", TenParent: "KMNhanCau" });
      this.KMNhanCauTrai = this.setCheckbox(this.form.ketMacTrai, data.data);
      data = await getSelectBox({ MaParent: "238", TenParent: "PhuNe" });
      this.PhuNeTrai = this.setCheckbox(this.form.ketMacTrai, data.data);
      data = await getSelectBox({ MaParent: "238", TenParent: "KetMacNhu" });
      this.KetMacNhuTrai = this.setCheckbox(this.form.ketMacTrai, data.data);
      data = await getSelectBox({ MaParent: "238", TenParent: "TietToMu" });
      this.TietToMuTrai = this.setCheckbox(this.form.ketMacTrai, data.data);
      data = await getSelectBox({ MaParent: "238", TenParent: "BatMau" });
      this.BatMauTrai = this.setCheckbox(this.form.ketMacTrai, data.data);
      data = await getSelectBox({ MaParent: "238", TenParent: "CungDo" });
      this.CungDoTrai = this.setCheckbox(this.form.ketMacTrai, data.data);
      data = await getSelectBox({ MaParent: "238", TenParent: "ChieuCaoCauDinh" });
      this.ChieuCaoCauDinhTrai = this.setCheckbox(this.form.ketMacTrai, data.data);
      data = await getSelectBox({ MaParent: "238", TenParent: "DoRongCauDinh" });
      this.DoRongCauDinhTrai = this.setCheckbox(this.form.ketMacTrai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "GiacMacKT" });
      this.GiacMacKTTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "GiacMacHD" });
      this.GiacMacHDTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "BieuMoTonThuong" });
      this.BieuMoTonThuongTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "PhuBongBieuMo" });
      this.PhuBongBieuMoTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "MatBieuMo" });
      this.MatBieuMoTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "BoTTNhamNho" });
      this.BoTTNhamNhoTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "ThoaiHoaDaiBang" });
      this.ThoaiHoaDaiBangTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "LangDongThuoc" });
      this.LangDongThuocTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "NhuMoPhu" });
      this.NhuMoPhuTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "ThamLau" });
      this.ThamLauTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "TieuMong" });
      this.TieuMongTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "NoiMo" });
      this.NoiMoTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "DoaThung" });
      this.DoaThungTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "ThungGM" });
      this.ThungGMTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "CamGiacGM" });
      this.CamGiacGMTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "TamMach" });
      this.TamMachTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "240", TenParent: "VungRiaGiacMac" });
      this.VungRiaGiacMacTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "241", TenParent: "CungMacViem" });
      this.CungMacViemTrai = this.setCheckbox(this.form.cungMacTrai, data.data);
      data = await getSelectBox({ MaParent: "241", TenParent: "ViemThuongCM" });
      this.ViemThuongCMTrai = this.setCheckbox(this.form.cungMacTrai, data.data);
      data = await getSelectBox({ MaParent: "241", TenParent: "GianLoi" });
      this.GianLoiTrai = this.setCheckbox(this.form.cungMacTrai, data.data);
      data = await getSelectBox({ MaParent: "242", TenParent: "TienPhongBPT" });
      this.TienPhongTrai = this.setCheckbox(this.form.tienPhongTrai, data.data);
      data = await getSelectBox({ MaParent: "242", TenParent: "Tyndal" });
      this.TyndalTrai = this.setCheckbox(this.form.tienPhongTrai, data.data);
      data = await getSelectBox({ MaParent: "242", TenParent: "MangXuatTiet" });
      this.MangXuatTietTrai = this.setCheckbox(this.form.tienPhongTrai, data.data);
      data = await getSelectBox({ MaParent: "243", TenParent: "MongMat" });
      this.MongMatTrai = this.setCheckbox(this.form.mongMatTrai, data.data);
      data = await getSelectBox({ MaParent: "244", TenParent: "DongTuBPT" });
      this.DongTuBPTTrai = this.setCheckbox(this.form.dongTuTrai, data.data);
      data = await getSelectBox({ MaParent: "244", TenParent: "PhanXaDT" });
      this.PhanXaDTTrai = this.setCheckbox(this.form.dongTuTrai, data.data);
      data = await getSelectBox({ MaParent: "245", TenParent: "ThuyTinhTheBPT" });
      this.ThuyTinhTheBPTTrai = this.setCheckbox(this.form.theThuyTinhTrai, data.data);
      data = await getSelectBox({ MaParent: "245", TenParent: "LechTTT" });
      this.LechTTTTrai = this.setCheckbox(this.form.theThuyTinhTrai, data.data);
      data = await getSelectBox({ MaParent: "245", TenParent: "IOL" });
      this.IOLTrai = this.setCheckbox(this.form.theThuyTinhTrai, data.data);
      data = await getSelectBox({ MaParent: "246", TenParent: "AnhDongTu" });
      this.AnhDongTuTrai = this.setCheckbox(this.form.anhDTTrai, data.data);
      data = await getSelectBox({ MaParent: "247", TenParent: "DichKinh" });
      this.DichKinhTrai = this.setCheckbox(this.form.dichKinhTrai, data.data);
      data = await getSelectBox({ MaParent: "248", TenParent: "DayMat" });
      this.DayMatTrai = this.setCheckbox(this.form.xuatHuyetVMTrai, data.data);
      data = await getTienSuBenh(id, { getModelNull: true });
      for (let key in this.form) {
        if (data && data.data && data.data.hasOwnProperty(key)) {
          this.form[key] = data.data[key];
        }
      }
      data = await getSelectBox({ MaParent: "017" });
      this.tienSuBenhAnNew = this.setCheckbox(this.form.maTienSu, data.data);
      if (this.form.canNang && this.form.chieuCao) {
        this.form.bmi = (
          this.form.canNang /
          ((this.form.chieuCao / 100) * (this.form.chieuCao / 100))
        ).toFixed(2);
      }
      data = await getChiTietPhieuKhamVaoVien(id);
      if (this.form.lyDoVv == null) {
        this.form.lyDoVv = data.data.lyDoVv;
      }
      if (this.form.canLamSang == null) {
        this.form.canLamSang = data.data.tomTatKqcls;
      }
    },
    setCheckbox(model, checkBoxArray) {
      if (model) {
        let arrModel = model.split(",");
        arrModel = arrModel.map((item) => (item = item.trim()));
        return checkBoxArray.map((item) => {
          item.checkbox = false;
          if (arrModel.includes(item.ma)) {
            item.checkbox = true;
          }
          return item;
        });
      }
      return checkBoxArray;
    },
    setModelFormCheckbox(arrCheckbox) {
      let ma = this.form.miMatPhai == null ? "" : this.form.miMatPhai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.miMatPhai = maArray.join(",");
    },
    // setModelFormCheckbox(arrCheckbox) {
    //   let ma = this.form.miMatPhai == null ? " " : this.form.miMatPhai;
    //   arrCheckbox.forEach((item) => {
    //     if (item.checkbox) {
    //       ma = ma + item.ma + ",";
    //     }
    //   });
    //   console.log(ma);

    //   this.form.miMatPhai = ma;
    // },
    setModelFormCheckboxKetMac(arrCheckbox) {
      let ma = this.form.ketMacPhai == null ? "" : this.form.ketMacPhai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.ketMacPhai = maArray.join(",");
      console.log(this.form.ketMacPhai);
      
    },
    setModelFormCheckboxGiacMac(arrCheckbox) {
      let ma = this.form.giacMacPhai == null ? "" : this.form.giacMacPhai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.giacMacPhai = maArray.join(",");
    },
    setModelFormCheckboxCungMac(arrCheckbox) {
      let ma = this.form.cungMacPhai == null ? "" : this.form.cungMacPhai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.cungMacPhai = maArray.join(",");
    },
    setModelFormCheckboxTienPhong(arrCheckbox) {
      let ma = this.form.tienPhongPhai == null ? "" : this.form.tienPhongPhai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.tienPhongPhai = maArray.join(",");
    },
    setModelFormCheckboxMongMat(arrCheckbox) {
      let ma = this.form.mongMatPhai == null ? "" : this.form.mongMatPhai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.mongMatPhai = maArray.join(",");
    },
    setModelFormCheckboxDongTu(arrCheckbox) {
      let ma = this.form.dongTu == null ? "" : this.form.dongTu;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.dongTu = maArray.join(",");
    },
    setModelFormCheckboxTTT(arrCheckbox) {
      let ma = this.form.theThuyTinhPhai == null ? "" : this.form.theThuyTinhPhai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.theThuyTinhPhai = maArray.join(",");
    },
    setModelFormCheckboxAnhDongTu(arrCheckbox) {
      let ma = this.form.anhDongTu == null ? "" : this.form.anhDongTu;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.anhDongTu = maArray.join(",");
    },
    setModelFormCheckboxDichKinh(arrCheckbox) {
      let ma = this.form.dichKinhPhai == null ? "" : this.form.dichKinhPhai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.dichKinhPhai = maArray.join(",");
    },
    setModelFormCheckboxDayMat(arrCheckbox) {
      let ma = this.form.xuatHuyetVMPhai == null ? "" : this.form.xuatHuyetVMPhai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.xuatHuyetVMPhai = maArray.join(",");
    },
    setModelFormCheckboxTrai(arrCheckbox) {
      let ma = this.form.miMatTrai == null ? "" : this.form.miMatTrai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.miMatTrai = maArray.join(",");
    },
    setModelFormCheckboxKetMacTrai(arrCheckbox) {
      let ma = this.form.ketMacTrai == null ? "" : this.form.ketMacTrai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.ketMacTrai = maArray.join(",");
    },
    setModelFormCheckboxGiacMacTrai(arrCheckbox) {
      let ma = this.form.giacMacTrai == null ? "" : this.form.giacMacTrai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.giacMacTrai = maArray.join(",");
    },
    setModelFormCheckboxCungMacTrai(arrCheckbox) {
      let ma = this.form.cungMacTrai == null ? "" : this.form.cungMacTrai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.cungMacTrai = maArray.join(",");
    },
    setModelFormCheckboxTienPhongTrai(arrCheckbox) {
      let ma = this.form.tienPhongTrai == null ? "" : this.form.tienPhongTrai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.tienPhongTrai = maArray.join(",");
    },
    setModelFormCheckboxMongMatTrai(arrCheckbox) {
      let ma = this.form.mongMatTrai == null ? "" : this.form.mongMatTrai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.mongMatTrai = maArray.join(",");
    },
    setModelFormCheckboxDongTuTrai(arrCheckbox) {
      let ma = this.form.dongTuTrai == null ? "" : this.form.dongTuTrai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.dongTuTrai = maArray.join(",");
    },
    setModelFormCheckboxTTTTrai(arrCheckbox) {
      let ma = this.form.theThuyTinhTrai == null ? "" : this.form.theThuyTinhTrai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.theThuyTinhTrai = maArray.join(",");
    },
    setModelFormCheckboxAnhDongTuTrai(arrCheckbox) {
      let ma = this.form.anhDTTrai == null ? "" : this.form.anhDTTrai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.anhDTTrai = maArray.join(",");
    },
    setModelFormCheckboxDichKinhTrai(arrCheckbox) {
      let ma = this.form.dichKinhTrai == null ? "" : this.form.dichKinhTrai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.dichKinhTrai = maArray.join(",");
    },
    setModelFormCheckboxDayMatTrai(arrCheckbox) {
      let ma = this.form.xuatHuyetVMTrai == null ? "" : this.form.xuatHuyetVMTrai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.xuatHuyetVMTrai = maArray.join(",");
    },
    setModelFormCheckboxLeDao(arrCheckbox) {
      let ma = this.form.leQuanPhai == null ? "" : this.form.leQuanPhai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.leQuanPhai = maArray.join(",");
    },
    setModelFormCheckboxLeDaoTrai(arrCheckbox) {
      let ma = this.form.leQuanTrai == null ? "" : this.form.leQuanTrai;
      let maArray = ma.split(",").filter(item => item !== "");
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          if (!maArray.includes(item.ma)) {
            maArray.push(item.ma);
          }
        } else {
          const index = maArray.indexOf(item.ma);
          if (index !== -1) {
            maArray.splice(index, 1);
          }
        }
      });
      this.form.leQuanTrai = maArray.join(",");
    },
    getTenBenhChinhVv(item) {
      if (item) {
        this.form.benhChinh.tenBenh = item.tenBenh;
      }
      else {
        this.form.benhChinh.tenBenh = null
      }
    },
    getTenBenhKem1Vv(item) {
      if (item) {
        if (!this.form.tenBenhKemVv1) {
          this.form.tenBenhKemVv1 = item.tenBenh;
        } else if (this.isClickBenhKem) {
          this.form.tenBenhKemVv1 = item.tenBenh;
        }
      } else {
        this.form.tenBenhKemVv1 = null;
      }
    },
    getTenBenhKem2Vv(item) {
      if (item) {
        if (!this.form.tenBenhKemVv2) {
          this.form.tenBenhKemVv2 = item.tenBenh;
        } else if (this.isClickBenhKem) {
          this.form.tenBenhKemVv2 = item.tenBenh;
        }
      } else {
        this.form.tenBenhKemVv2 = null;
      }
    },
    getTenBenhKem3Vv(item) {
      if (item) {
        if (!this.form.tenBenhKemVv3) {
          this.form.tenBenhKemVv3 = item.tenBenh;
        } else if (this.isClickBenhKem) {
          this.form.tenBenhKemVv3 = item.tenBenh;
        }
      } else {
        this.form.tenBenhKemVv3 = null;
      }
    },
    getTenBenhKem4Vv(item) {
      if (item) {
        if (!this.form.tenBenhKemVv4) {
          this.form.tenBenhKemVv4 = item.tenBenh;
        } else if (this.isClickBenhKem) {
          this.form.tenBenhKemVv4 = item.tenBenh;
        }
      } else {
        this.form.tenBenhKemVv4 = null;
      }
    },
    getTenBenhKem5Vv(item) {
      if (item) {
        if (!this.form.tenBenhKemVv5) {
          this.form.tenBenhKemVv5 = item.tenBenh;
        } else if (this.isClickBenhKem) {
          this.form.tenBenhKemVv5 = item.tenBenh;
        }
      } else {
        this.form.tenBenhKemVv5 = null;
      }
    },
    getTenBenhKem6Vv(item) {
      if (item) {
        if (!this.form.tenBenhKemVv6) {
          this.form.tenBenhKemVv6 = item.tenBenh;
        } else if (this.isClickBenhKem) {
          this.form.tenBenhKemVv6 = item.tenBenh;
        }
      } else {
        this.form.tenBenhKemVv6 = null;
      }
    },
    getTenBenhKem7Vv(item) {
      if (item) {
        if (!this.form.tenBenhKemVv7) {
          this.form.tenBenhKemVv7 = item.tenBenh;
        } else if (this.isClickBenhKem) {
          this.form.tenBenhKemVv7 = item.tenBenh;
        }
      } else {
        this.form.tenBenhKemVv7 = null;
      }
    },
    getTenBenhKem8Vv(item) {
      if (item) {
        if (!this.form.tenBenhKemVv8) {
          this.form.tenBenhKemVv8 = item.tenBenh;
        } else if (this.isClickBenhKem) {
          this.form.tenBenhKemVv8 = item.tenBenh;
        }
      } else {
        this.form.tenBenhKemVv8 = null;
      }
    },
    getTenBenhKem9Vv(item) {
      if (item) {
        if (!this.form.tenBenhKemVv9) {
          this.form.tenBenhKemVv9 = item.tenBenh;
        } else if (this.isClickBenhKem) {
          this.form.tenBenhKemVv9 = item.tenBenh;
        }
      } else {
        this.form.tenBenhKemVv9 = null;
      }
    },
    clickUpload() {
      this.$refs["upload-image"].click();
    },
    async getDsFile() {
      const id = window.location.href.split("/").at(-1);
      let data = await getListFile({
        idba: id,
        loaiTaiLieu: 40,
      });
      this.files = data.data;
      this.files.forEach((item) => {
        item.name = item.taiLiieuDinhKem?.split("\\").at(-1) || '';

      });
      this.$emit("get-total-files", this.files ? this.files.length : 0);
    },
    async handleUpload(e) {
      this.loading = true;
      const idba = window.location.href.split("/").at(-1);
      this.tienTrinhUpload = 0;
      let file = e.target.files;
      var isValidate = true;
      let data = new FormData();
      if (this.file) {
        return;
      }
      data.append("file", file[0]);
      data.append("idba", idba);
      data.append("loaiTaiLieu", 40);

      if (!isValidate) return;

      try {
        await uploadFile(data, (e) => {
          this.tienTrinhUpload = e;
          this.loading = false;
        });
        this.$message({
          message: "Tải lên thành công",
          type: "success",
        });
        this.getDsFile();
      } catch (error) {
        console.log(error);
        this.$message({
          message: "Tải lên không thành công",
          type: "error",
        });
      }
      this.$refs["upload-image"].value = null;
    },
    async getDownloadFile(idba, stt, name) {
      try {
        let data = await downloadFile(idba, stt);
        var blob = new Blob([data]);
        saveAs.saveAs(blob, `${name}`);
      } catch (error) {
        console.log(error);
      }
    },
    async removeFile(item) {
      var loaiTaiLieu = 1;
      await deleteFile(item.idba, item.stt, loaiTaiLieu);
      this.getDsFile();
    },
  },
};
</script>
<style scoped>
.padding-cols {
  padding-bottom: 0px !important;
  padding-top: 0px !important;
}

.files {
  padding: 10px;
  width: 100%;
  color: rgb(88, 88, 88);
  display: flex;
  align-items: center;
  justify-content: space-between;
  cursor: pointer;
}

.files:hover {
  background: rgba(231, 231, 231, 0.616);
  font-weight: 500;
}

.box-file {
  cursor: pointer;
  border: 2px dashed #d9d9d9;
  width: 100px;
  height: 100px;
}

.box-file:hover {
  border: 2px dashed #2874a6;
  width: 100px;
  height: 100px;
}
</style>
