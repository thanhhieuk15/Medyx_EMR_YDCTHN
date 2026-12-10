<template>
  <div>
    <el-form :model="form" :rules="rules" ref="form">
      <v-row>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="I. LÝ DO VÀO VIỆN">
            <el-input v-model="form.lyDoVv" type="textarea" rows="2"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Vào ngày thứ của bệnh">
            <el-input v-model="form.vaoNgayThu" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="II. Hỏi bệnh">
            <div>
              1. Quá trình bệnh lý:
            </div>
            <el-input v-model="form.benhSu" type="textarea" rows="2"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="2.Tiền sử bệnh"></el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Bản Thân">
            <el-input v-model="form.tienSuBanThan" type="textarea" rows="2"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Gia đình">
            <el-input v-model="form.tienSuGiaDinh" type="textarea" rows="2"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="IV. KHÁM BỆNH"></el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item>
            <div>
              <div style="font-weight: 500">1.Khám chuyên khoa</div>
            </div>
          </el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Thị lực vào viện: Không kính: MP"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>

        <v-col cols="6" class="padding-cols">
          <el-form-item label="Thị lực vào viện: Không kính: MT"></el-form-item>
          <el-input v-model="form.khongKinhMT" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Thị lực vào viện: Có kính: MP"></el-form-item>
          <el-input v-model="form.coKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Thị lực vào viện: Có kính: MT"></el-form-item>
          <el-input v-model="form.coKinhMT" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Nhãn áp vào viện MP:"></el-form-item>
          <el-input v-model="form.nhanApMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Nhãn áp vào viện MT:"></el-form-item>
          <el-input v-model="form.nhanAPMT" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Thị trường MP:"></el-form-item>
          <el-input v-model="form.thiTruongMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Thị trường MT:"></el-form-item>
          <el-input v-model="form.thiTruongMT" type="textarea"></el-input>
        </v-col>
        <v-col cols="6">
          <div style="border: 1px solid #d6dbdf" class="pa-4 pb-8">
            <v-row class="mt-0">
              <v-col cols="12" class="padding-cols mb-2">
                <div style="font-weight: 600" class="pb-1">MẮT PHẢI</div>
                <hr />
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="1. Mi mắt">
                  <el-checkbox @change="setModelFormCheckbox(MiMat)" v-for="(item, index) in MiMat" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý khác ">
                  <el-input v-model="form.tonThuongMiPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="2. Kết mạc">
                  <el-checkbox @change="setModelFormCheckboxKetMac(KetMac)" v-for="(item, index) in KetMac" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxKetMac(XuatHuyetKetMac)"
                    v-for="(item, index) in XuatHuyetKetMac" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="">
                  <el-input v-model="form.xuatHuyetPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxKetMac(SeoKetMac)" v-for="(item, index) in SeoKetMac"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="">
                  <el-input v-model="form.seoMiPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý khác">
                  <el-input v-model="form.tonThuongKhacPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="3.Giác mạc">
                  <el-checkbox @change="setModelFormCheckboxGiacMac(GiacMac)" v-for="(item, index) in GiacMac"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tủa mặt sau giác mạc">
                  <el-checkbox @change="setModelFormCheckboxGiacMac(TuaGiacMac)" v-for="(item, index) in TuaGiacMac"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí tủa">
                  <el-input v-model="form.tuaMatSauPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxGiacMac(SeoGiacMac)" v-for="(item, index) in SeoGiacMac"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý khác">
                  <el-input v-model="form.tonThuongRachPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="4.Củng mạc">
                  <el-checkbox @change="setModelFormCheckboxCungMac(CungMac)" v-for="(item, index) in CungMac"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý khác">
                  <el-input v-model="form.tonThuongCungMacPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="5. Tiền phòng">
                  <el-checkbox @change="setModelFormCheckboxTienPhong(TienPhong)" v-for="(item, index) in TienPhong"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Độ">
                  <el-input v-model="form.xuatTietTPPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxTienPhong(TienPhongMu)" v-for="(item, index) in TienPhongMu"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mức độ">
                  <el-input v-model="form.xuatHuyetTPPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxTienPhong(TienPhongTyndall)"
                    v-for="(item, index) in TienPhongTyndall" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Độ ">
                  <el-input v-model="form.tyndallPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Góc tiền phòng">
                  <el-checkbox @change="setModelFormCheckboxTienPhong(GocTienPhong)"
                    v-for="(item, index) in GocTienPhong" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.tonThuongTPPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="6. Mống mắt">
                  <el-checkbox @change="setModelFormCheckboxMongMat(MongMat)" v-for="(item, index) in MongMat"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tâm mạch mống mắt">
                  <el-input v-model="form.dutChanMongMatPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxMongMat(MongMatHatKoeppi)"
                    v-for="(item, index) in MongMatHatKoeppi" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hạt Koeppi">
                  <el-input v-model="form.matMongMatPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxMongMat(MongMatHatBusaca)"
                    v-for="(item, index) in MongMatHatBusaca" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hạt Busaca ">
                  <el-input v-model="form.thungMongMatPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đồng tử: Ánh đồng tử">
                  <el-input v-model="form.anhDongTu" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Kích thước: (mm)">
                  <el-input v-model="form.kichThuocDTPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxMongMat(DongTu)" v-for="(item, index) in DongTu" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>

              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí">
                  <el-input v-model="form.viTriDongTu" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <el-form-item label="PXĐT">
                  <el-radio-group v-model="form.pXDTPhai" style="width: 100%">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxMongMat(DongTuGianLiet)"
                    v-for="(item, index) in DongTuGianLiet" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý khác">
                  <el-input v-model="form.diVatTPPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="7. Thế thuỷ tinh">
                  <el-checkbox @change="setModelFormCheckboxTTT(TheThuyTinh)" v-for="(item, index) in TheThuyTinh"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.tonThuongKhacTTTPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="8. Dịch kính">
                  <el-checkbox @change="setModelFormCheckboxDichKinh(DichKinh)" v-for="(item, index) in DichKinh"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Độ">
                  <el-input v-model="form.daDatIOLPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxDichKinh(DichKinhVM)" v-for="(item, index) in DichKinhVM"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="">
                  <el-input v-model="form.muTienPhongPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxDichKinh(DichKinhXH)" v-for="(item, index) in DichKinhXH"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.tonThuongDichKinhPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="9.Võng mạc"> </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hệ mạch">
                  <el-checkbox @change="setModelFormCheckboxVongMac(VongMacHeMach)"
                    v-for="(item, index) in VongMacHeMach" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tắc ĐM">
                  <el-checkbox @change="setModelFormCheckboxVongMac(VongMacTacDM)" v-for="(item, index) in VongMacTacDM"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tắc TM">
                  <el-checkbox @change="setModelFormCheckboxVongMac(VongMacTacTM)" v-for="(item, index) in VongMacTacTM"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tân mạch hắc mạc:">
                  <el-checkbox @change="setModelFormCheckboxVongMac(VongMacTanMachHacMac)"
                    v-for="(item, index) in VongMacTanMachHacMac" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đĩa thị:">
                  <el-checkbox @change="setModelFormCheckboxVongMac(VongMacDiaThi)"
                    v-for="(item, index) in VongMacDiaThi" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hoàng điểm:">
                  <el-checkbox @change="setModelFormCheckboxVongMac(VongMacHoangDiem)"
                    v-for="(item, index) in VongMacHoangDiem" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Phù:">
                  <el-checkbox @change="setModelFormCheckboxVongMac(VongMacPhu)" v-for="(item, index) in VongMacPhu"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Lỗ:Độ">
                  <el-input v-model="form.leQuanPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxVongMac(VongMacLo)" v-for="(item, index) in VongMacLo"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <el-form-item label="Sẹo HĐ">
                  <el-radio-group v-model="form.rachVongMacPhai" style="width: 100%">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Thoái hóa VM:">
                  <el-checkbox @change="setModelFormCheckboxVongMac(VongMacThoaiHoa)"
                    v-for="(item, index) in VongMacThoaiHoa" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hình thái thoái hóa">
                  <el-input v-model="form.rachMiPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Xuất huyết:">
                  <el-checkbox @change="setModelFormCheckboxVongMac(VongMacXuatHuyet)"
                    v-for="(item, index) in VongMacXuatHuyet" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Xuất tiết:">
                  <el-checkbox @change="setModelFormCheckboxVongMac(VongMacXuatTiet)"
                    v-for="(item, index) in VongMacXuatTiet" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Ô viêm hắc mạc:">
                  <el-checkbox @change="setModelFormCheckboxVongMac(VongMacOViemHacMac)"
                    v-for="(item, index) in VongMacOViemHacMac" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Số lượng">
                  <el-input v-model="form.soLuongPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí">
                  <el-input v-model="form.viTriVMPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxVongMac(VongMacBongVM)"
                    v-for="(item, index) in VongMacBongVM" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mưc độ ">
                  <el-input v-model="form.mucDoPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxVongMac(VongMacRachVm)"
                    v-for="(item, index) in VongMacRachVm" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Số lượng">
                  <el-input v-model="form.doMiPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí vết rách">
                  <el-input v-model="form.viTriVetRachVMPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hình thái">
                  <el-input v-model="form.hinhThaiVMPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương phối hợp">
                  <el-input v-model="form.tonThuongVMPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý khác">
                  <el-input v-model="form.thieuMauPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="9.Hốc mắt">
                  <el-checkbox @change="setModelFormCheckboxHocMat(HocMat)" v-for="(item, index) in HocMat" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mô tả">
                  <el-input v-model="form.benhLyPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vận nhãn">
                  <el-checkbox @change="setModelFormCheckboxVanNhan(VanNhan)" v-for="(item, index) in VanNhan"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mô tả">
                  <el-input v-model="form.diVatHMPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
            </v-row>
          </div>
        </v-col>
        <v-col cols="6">
          <div style="border: 1px solid #d6dbdf" class="pa-4 pb-8">
            <v-row class="mt-0">
              <v-col cols="12" class="padding-cols mb-2">
                <div style="font-weight: 600" class="pb-1">MẮT TRÁI</div>
                <hr />
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="1. Mi mắt">
                  <el-checkbox @change="setModelFormCheckboxTrai(MiMatTrai)" v-for="(item, index) in MiMatTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý khác ">
                  <el-input v-model="form.tonThuongMiTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="2. Kết mạc">
                  <el-checkbox @change="setModelFormCheckboxKetMacTrai(KetMacTrai)" v-for="(item, index) in KetMacTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxKetMac(XuatHuyetKetMacTrai)"
                    v-for="(item, index) in XuatHuyetKetMacTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="">
                  <el-input v-model="form.xuatHuyetTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxKetMac(SeoKetMacTrai)"
                    v-for="(item, index) in SeoKetMacTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="">
                  <el-input v-model="form.seoMiTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý khác">
                  <el-input v-model="form.tonThuongKhacTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="3.Giác mạc">
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(GiacMacTrai)"
                    v-for="(item, index) in GiacMacTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tủa mặt sau giác mạc">
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(TuaGiacMacTrai)"
                    v-for="(item, index) in TuaGiacMacTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí tủa">
                  <el-input v-model="form.tuaMatSauTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(SeoGiacMacTrai)"
                    v-for="(item, index) in SeoGiacMacTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý khác">
                  <el-input v-model="form.tonThuongRachTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="4.Củng mạc">
                  <el-checkbox @change="setModelFormCheckboxCungMacTrai(CungMacTrai)"
                    v-for="(item, index) in CungMacTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý khác">
                  <el-input v-model="form.tonThuongCungMacTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="5. Tiền phòng">
                  <el-checkbox @change="setModelFormCheckboxTienPhongTrai(TienPhongTrai)"
                    v-for="(item, index) in TienPhongTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Độ">
                  <el-input v-model="form.xuatTietTPTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxTienPhongTrai(TienPhongMuTrai)"
                    v-for="(item, index) in TienPhongMuTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mức độ">
                  <el-input v-model="form.xuatHuyetTPTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxTienPhongTrai(TienPhongTyndallTrai)"
                    v-for="(item, index) in TienPhongTyndallTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Độ ">
                  <el-input v-model="form.tyndallTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Góc tiền phòng">
                  <el-checkbox @change="setModelFormCheckboxTienPhongTrai(GocTienPhongTrai)"
                    v-for="(item, index) in GocTienPhongTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.tonThuongTPTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="6. Mống mắt">
                  <el-checkbox @change="setModelFormCheckboxMongMatTrai(MongMatTrai)"
                    v-for="(item, index) in MongMatTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tâm mạch mống mắt">
                  <el-input v-model="form.dutChanMongMatTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxMongMatTrai(MongMatHatKoeppiTrai)"
                    v-for="(item, index) in MongMatHatKoeppiTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hạt Koeppi">
                  <el-input v-model="form.matMongMatTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxMongMatTrai(MongMatHatBusacaTrai)"
                    v-for="(item, index) in MongMatHatBusacaTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hạt Busaca ">
                  <el-input v-model="form.thungMongMatTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đồng tử: Ánh đồng tử">
                  <el-input v-model="form.anhDTTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Kích thước: (mm)">
                  <el-input v-model="form.kichThuocDTTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxMongMatTrai(DongTuTrai)" v-for="(item, index) in DongTuTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>

              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí">
                  <el-input v-model="form.viTriDongTuTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <el-form-item label="PXĐT">
                  <el-radio-group v-model="form.pXDTTrai" style="width: 100%">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxMongMatTrai(DongTuGianLietTrai)"
                    v-for="(item, index) in DongTuGianLietTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý khác">
                  <el-input v-model="form.diVatTPTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="7. Thế thuỷ tinh">
                  <el-checkbox @change="setModelFormCheckboxTTTTrai(TheThuyTinhTrai)"
                    v-for="(item, index) in TheThuyTinhTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.tonThuongTTTTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="8. Dịch kính">
                  <el-checkbox @change="setModelFormCheckboxDichKinhTrai(DichKinhTrai)"
                    v-for="(item, index) in DichKinhTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Độ">
                  <el-input v-model="form.daDatIOLTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxDichKinhTrai(DichKinhVMTrai)"
                    v-for="(item, index) in DichKinhVMTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="">
                  <el-input v-model="form.muTienPhongTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxDichKinhTrai(DichKinhXHTrai)"
                    v-for="(item, index) in DichKinhXHTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.tonThuongDichKinhTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="9.Võng mạc"> </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hệ mạch">
                  <el-checkbox @change="setModelFormCheckboxVongMacTrai(VongMacHeMachTrai)"
                    v-for="(item, index) in VongMacHeMachTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tắc ĐM">
                  <el-checkbox @change="setModelFormCheckboxVongMacTrai(VongMacTacDMTrai)"
                    v-for="(item, index) in VongMacTacDMTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tắc TM">
                  <el-checkbox @change="setModelFormCheckboxVongMacTrai(VongMacTacTMTrai)"
                    v-for="(item, index) in VongMacTacTMTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tân mạch hắc mạc:">
                  <el-checkbox @change="setModelFormCheckboxVongMacTrai(VongMacTanMachHacMacTrai)"
                    v-for="(item, index) in VongMacTanMachHacMacTrai" :key="index" v-model="item.checkbox">{{ item.ten
                    }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đĩa thị:">
                  <el-checkbox @change="setModelFormCheckboxVongMacTrai(VongMacDiaThiTrai)"
                    v-for="(item, index) in VongMacDiaThiTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hoàng điểm:">
                  <el-checkbox @change="setModelFormCheckboxVongMacTrai(VongMacHoangDiemTrai)"
                    v-for="(item, index) in VongMacHoangDiemTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Phù:">
                  <el-checkbox @change="setModelFormCheckboxVongMacTrai(VongMacPhuTrai)"
                    v-for="(item, index) in VongMacPhuTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Lỗ:Độ">
                  <el-input v-model="form.leQuanTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxVongMacTrai(VongMacLoTrai)"
                    v-for="(item, index) in VongMacLoTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <el-form-item label="Sẹo HĐ">
                  <el-radio-group v-model="form.rachVongMacTrai" style="width: 100%">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Thoái hóa VM:">
                  <el-checkbox @change="setModelFormCheckboxVongMacTrai(VongMacThoaiHoaTrai)"
                    v-for="(item, index) in VongMacThoaiHoaTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hình thái thoái hóa">
                  <el-input v-model="form.rachMiTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Xuất huyết:">
                  <el-checkbox @change="setModelFormCheckboxVongMacTrai(VongMacXuatHuyetTrai)"
                    v-for="(item, index) in VongMacXuatHuyetTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Xuất tiết:">
                  <el-checkbox @change="setModelFormCheckboxVongMacTrai(VongMacXuatTietTrai)"
                    v-for="(item, index) in VongMacXuatTietTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Ô viêm hắc mạc:">
                  <el-checkbox @change="setModelFormCheckboxVongMacTrai(VongMacOViemHacMacTrai)"
                    v-for="(item, index) in VongMacOViemHacMacTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Số lượng">
                  <el-input v-model="form.soLuongTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí">
                  <el-input v-model="form.viTriVMTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxVongMacTrai(VongMacBongVMTrai)"
                    v-for="(item, index) in VongMacBongVMTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mưc độ ">
                  <el-input v-model="form.mucDoTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox @change="setModelFormCheckboxVongMacTrai(VongMacRachVmTrai)"
                    v-for="(item, index) in VongMacRachVmTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Số lượng">
                  <el-input v-model="form.doMiTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí vết rách">
                  <el-input v-model="form.viTriVetRachVMTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hình thái">
                  <el-input v-model="form.hinhThaiVMTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương phối hợp">
                  <el-input v-model="form.tonThuongVMTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý khác">
                  <el-input v-model="form.thieuMauTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="9.Hốc mắt">
                  <el-checkbox @change="setModelFormCheckboxHocMatTrai(HocMatTrai)" v-for="(item, index) in HocMatTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mô tả">
                  <el-input v-model="form.benhLyTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vận nhãn">
                  <el-checkbox @change="setModelFormCheckboxVanNhanTrai(VanNhanTrai)"
                    v-for="(item, index) in VanNhanTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mô tả">
                  <el-input v-model="form.diVatHMTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
            </v-row>
          </div>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item>
            <div>
              <div style="font-weight: 500">2.Toàn thân</div>
            </div>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Chưa có biểu hiện bệnh lý:"></el-form-item>
          <el-input v-model="form.toanThan" type="textarea"></el-input>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Bệnh lý"></el-form-item>
          <el-input v-model="form.tuanHoan" type="textarea"></el-input>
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
            <v-col cols="3" class="padding-cols">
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
            </v-col>
          </v-row>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="IV. CÁC XÉT NGHIỆM CẦN LÀM: ">
            <el-input v-model="form.canLamSang" type="textarea" rows="5"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="V. TÓM TẮT : ">
            <el-input v-model="form.tomTatBenhAn" type="textarea" rows="6"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="VI. CHẨN ĐOÁN"></el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Bệnh chính:">
            <base-select-async v-model="form.maBenhChinhVv" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" size="small">
            </base-select-async>
          </el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Bệnh kèm theo 1(nếu có):">
            <base-select-async v-model="form.maBenhKemVv1" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" size="small">
            </base-select-async>
          </el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Bệnh phân biệt:">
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
        maBenhChinhVv: null,
        maBenhKemVv1: null,
        benhChinh: {
          maBenh: null,
          tenBenh: null,
        },
        benhKem1: {
          maBenh: null,
          tenBenh: null,
        },
        benhKem2: {
          maBenh: null,
          tenBenh: null,
        },
        benhKem3: {
          maBenh: null,
          tenBenh: null,
        },
      },
      benh_khac: [
        {
          ten_benh: null,
          ma_benh: null,
        },
      ],
      MiMat: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Phù nề", checkbox: false },
        { ten: "Phản ứng thể mi", checkbox: false },
      ],
      KetMac: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Cương tụ nông", checkbox: false },
        { ten: "Cương tụ sâu", checkbox: false },
      ],
      XuatHuyetKetMac: [
        { ten: "Xuất huyết", checkbox: false },
      ],
      SeoKetMac: [
        { ten: "Sẹo KM", checkbox: false },
      ],
      GiacMac: [
        { ten: "Trong", checkbox: false },
        { ten: "Sẹo", checkbox: false },
        { ten: "Phù", checkbox: false },
      ],
      TuaGiacMac: [
        { ten: "Tủa mới", checkbox: false },
        { ten: "Tủa mỡ cừu", checkbox: false },
        { ten: "Tủa sắc tố", checkbox: false },
        { ten: "Tủa cũ", checkbox: false },
      ],
      SeoGiacMac: [
        { ten: "Sẹo GM", checkbox: false },
      ],
      CungMac: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Sẹo CM", checkbox: false },
      ],
      TienPhong: [
        { ten: "Sâu sạch", checkbox: false },
        { ten: "Xẹp tiền phòng", checkbox: false },
        { ten: "Xuất huyết ", checkbox: false },
      ],
      TienPhongMu: [
        { ten: "Mủ, xuất tiết", checkbox: false },
      ],
      TienPhongTyndall: [
        { ten: "Tyndall", checkbox: false },
      ],
      GocTienPhong: [
        { ten: "Dính", checkbox: false },
        { ten: "Sắc tố", checkbox: false },
        { ten: "Tân mạch", checkbox: false },
      ],
      MongMat: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Thoái hoá", checkbox: false },
        { ten: "Tân mạch mống mắt ", checkbox: false },
      ],
      MongMatHatKoeppi: [
        { ten: "Hạt Koeppi", checkbox: false },
      ],
      MongMatHatBusaca: [
        { ten: "Hạt Busaca", checkbox: false },
      ],
      DongTu: [
        { ten: "Tròn", checkbox: false },
        { ten: "Méo", checkbox: false },
        { ten: "Dính", checkbox: false },
      ],
      DongTuGianLiet: [
        { ten: "Giãn liệt", checkbox: false },
      ],
      TheThuyTinh: [
        { ten: "Trong", checkbox: false },
        { ten: "Đục", checkbox: false },
        { ten: "Đục vỡ T3", checkbox: false },
        { ten: "Sa lệch", checkbox: false },
        { ten: "Ra tiền phòng", checkbox: false },
        { ten: "Vào buồng dịch kính", checkbox: false },
        { ten: "Dính sắc tố mặt trước thể thủy tinh ", checkbox: false },
        { ten: "Viêm mủ", checkbox: false },

      ],
      DichKinh: [
        { ten: "Sạch", checkbox: false },
        { ten: "Tyndall", checkbox: false },
      ],
      DichKinhVM: [
        { ten: "Viêm mủ", checkbox: false },
      ],
      DichKinhXH: [
        { ten: "Xuất huyết ", checkbox: false },
        { ten: "Tổ chức hóa", checkbox: false },
        { ten: "Bong dịch kính sau", checkbox: false },
      ],
      VongMacHeMach: [
        { ten: "Bình thường", checkbox: false },
      ],
      VongMacTacDM: [
        { ten: "trung tâm", checkbox: false },
        { ten: "nhánh", checkbox: false },
        { ten: "mi VM", checkbox: false },
      ],
      VongMacTacTM: [
        { ten: "trung tâm", checkbox: false },
        { ten: "nhánh", checkbox: false },
        { ten: "phù", checkbox: false },
        { ten: "thiếu máu", checkbox: false },
        { ten: "hỗn hợp", checkbox: false },
        { ten: "Viêm mao mạch", checkbox: false },
        { ten: "Tân mạch võng mạc", checkbox: false },
      ],
      VongMacTanMachHacMac: [
        { ten: "dưới HĐ", checkbox: false },
        { ten: "ngoài HĐ", checkbox: false },
      ],
      VongMacDiaThi: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Phù", checkbox: false },
        { ten: "Teo", checkbox: false },
        { ten: "Bạc màu", checkbox: false },
        { ten: "Tân mạch gai", checkbox: false },
        { ten: "<1/4 gai", checkbox: false },
        { ten: "1/4 -1/2gai", checkbox: false },
        { ten: "> 1/2 gai ", checkbox: false },
      ],
      VongMacHoangDiem: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Mất ánh HĐ", checkbox: false },
      ],
      VongMacPhu: [
        { ten: "Khu trú", checkbox: false },
        { ten: "Tỏa lan", checkbox: false },
      ],
      VongMacLo: [
        { ten: "lỗ lớp", checkbox: false },
        { ten: "giả lỗ", checkbox: false },
      ],
      VongMacThoaiHoa: [
        { ten: "chu biên", checkbox: false },
        { ten: "trung tâm", checkbox: false },
      ],
      VongMacXuatHuyet: [
        { ten: "VM nông", checkbox: false },
        { ten: "VM sâu", checkbox: false },
        { ten: "Hắc mạc", checkbox: false },
      ],
      VongMacXuatTiet: [
        { ten: "Cứng ", checkbox: false },
        { ten: "Dạng bông", checkbox: false },
        { ten: "Bong thanh dịch", checkbox: false },
        { ten: "Bong BMST", checkbox: false },
      ],
      VongMacOViemHacMac: [
        { ten: "Hoạt tính ", checkbox: false },
        { ten: "Sẹo", checkbox: false },
      ],
      VongMacBongVM: [
        { ten: "Bong võng mạc ", checkbox: false },
      ],
      VongMacRachVm: [
        { ten: "Rách võng mạc ", checkbox: false },
      ],
      HocMat: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Bệnh lý", checkbox: false },
      ],
      VanNhan: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Bệnh lý", checkbox: false },
      ],

      MiMatTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Phù nề", checkbox: false },
        { ten: "Phản ứng thể mi", checkbox: false },
      ],
      KetMacTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Cương tụ nông", checkbox: false },
        { ten: "Cương tụ sâu", checkbox: false },
      ],
      XuatHuyetKetMacTrai: [
        { ten: "Xuất huyết", checkbox: false },
      ],
      SeoKetMactrai: [
        { ten: "Sẹo KM", checkbox: false },
      ],
      GiacMacTrai: [
        { ten: "Trong", checkbox: false },
        { ten: "Sẹo", checkbox: false },
        { ten: "Phù", checkbox: false },
      ],
      TuaGiacMacTrai: [
        { ten: "Tủa mới", checkbox: false },
        { ten: "Tủa mỡ cừu", checkbox: false },
        { ten: "Tủa sắc tố", checkbox: false },
        { ten: "Tủa cũ", checkbox: false },
      ],
      SeoGiacMacTrai: [
        { ten: "Sẹo GM", checkbox: false },
      ],
      CungMacTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Sẹo CM", checkbox: false },
      ],
      TienPhongTrai: [
        { ten: "Sâu sạch", checkbox: false },
        { ten: "Xẹp tiền phòng", checkbox: false },
        { ten: "Xuất huyết ", checkbox: false },
      ],
      TienPhongMuTrai: [
        { ten: "Mủ, xuất tiết", checkbox: false },
      ],
      TienPhongTyndallTrai: [
        { ten: "Tyndall", checkbox: false },
      ],
      GocTienPhongTrai: [
        { ten: "Dính", checkbox: false },
        { ten: "Sắc tố", checkbox: false },
        { ten: "Tân mạch", checkbox: false },
      ],
      MongMatTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Thoái hoá", checkbox: false },
        { ten: "Tân mạch mống mắt ", checkbox: false },
        { ten: "Hạt Koeppi", checkbox: false },
        { ten: "Hạt Busaca", checkbox: false },
      ],
      DongTuTrai: [
        { ten: "Tròn", checkbox: false },
        { ten: "Méo", checkbox: false },
        { ten: "Dính", checkbox: false },
      ],
      DongTuGianLietTrai: [
        { ten: "Giãn liệt", checkbox: false },
      ],
      TheThuyTinhTrai: [
        { ten: "Trong", checkbox: false },
        { ten: "Đục", checkbox: false },
        { ten: "Đục vỡ T3", checkbox: false },
        { ten: "Sa lệch", checkbox: false },
        { ten: "Ra tiền phòng", checkbox: false },
        { ten: "Vào buồng dịch kính", checkbox: false },
        { ten: "Dính sắc tố mặt trước thể thủy tinh ", checkbox: false },
        { ten: "Viêm mủ", checkbox: false },

      ],
      DichKinhTrai: [
        { ten: "Sạch", checkbox: false },
        { ten: "Tyndall", checkbox: false },
      ],
      DichKinhVMTrai: [
        { ten: "Viêm mủ", checkbox: false },
      ],
      DichKinhXHTrai: [
        { ten: "Xuất huyết ", checkbox: false },
        { ten: "Tổ chức hóa", checkbox: false },
        { ten: "Bong dịch kính sau", checkbox: false },
      ],
      VongMacHeMachTrai: [
        { ten: "Bình thường", checkbox: false },
      ],
      VongMacTacDMTrai: [
        { ten: "trung tâm", checkbox: false },
        { ten: "nhánh", checkbox: false },
        { ten: "mi VM", checkbox: false },
      ],
      VongMacTacTMTrai: [
        { ten: "trung tâm", checkbox: false },
        { ten: "nhánh", checkbox: false },
        { ten: "phù", checkbox: false },
        { ten: "thiếu máu", checkbox: false },
        { ten: "hỗn hợp", checkbox: false },
        { ten: "Viêm mao mạch", checkbox: false },
        { ten: "Tân mạch võng mạc", checkbox: false },
      ],
      VongMacTanMachHacMacTrai: [
        { ten: "dưới HĐ", checkbox: false },
        { ten: "ngoài HĐ", checkbox: false },
      ],
      VongMacDiaThiTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Phù", checkbox: false },
        { ten: "Teo", checkbox: false },
        { ten: "Bạc màu", checkbox: false },
        { ten: "Tân mạch gai", checkbox: false },
        { ten: "<1/4 gai", checkbox: false },
        { ten: "1/4 -1/2gai", checkbox: false },
        { ten: "> 1/2 gai ", checkbox: false },
      ],
      VongMacHoangDiemTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Mất ánh HĐ", checkbox: false },
      ],
      VongMacPhuTrai: [
        { ten: "Khu trú", checkbox: false },
        { ten: "Tỏa lan", checkbox: false },
      ],
      VongMacLoTrai: [
        { ten: "lỗ lớp", checkbox: false },
        { ten: "giả lỗ", checkbox: false },
      ],
      VongMacThoaiHoaTrai: [
        { ten: "chu biên", checkbox: false },
        { ten: "trung tâm", checkbox: false },
      ],
      VongMacXuatHuyetTrai: [
        { ten: "VM nông", checkbox: false },
        { ten: "VM sâu", checkbox: false },
        { ten: "Hắc mạc", checkbox: false },
      ],
      VongMacXuatTietTrai: [
        { ten: "Cứng ", checkbox: false },
        { ten: "Dạng bông", checkbox: false },
        { ten: "Bong thanh dịch", checkbox: false },
        { ten: "Bong BMST", checkbox: false },
      ],
      VongMacOViemHacMacTrai: [
        { ten: "Hoạt tính ", checkbox: false },
        { ten: "Sẹo", checkbox: false },
      ],
      VongMacBongVMTrai: [
        { ten: "Bong võng mạc ", checkbox: false },
      ],
      VongMacRachVmTrai: [
        { ten: "Rách võng mạc ", checkbox: false },
      ],
      HocMatTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Bệnh lý", checkbox: false },
      ],
      VanNhanTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Bệnh lý", checkbox: false },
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
      data = await getSelectBox({ MaParent: "257", TenParent: "MiMatDayMat" });
      this.MiMat = this.setCheckbox(this.form.miMatPhai, data.data);
      data = await getSelectBox({ MaParent: "258", TenParent: "KetMacDM" });
      this.KetMac = this.setCheckbox(this.form.ketMacPhai, data.data);
      data = await getSelectBox({ MaParent: "258", TenParent: "XuatHuyetKetMac" });
      this.XuatHuyetKetMac = this.setCheckbox(this.form.ketMacPhai, data.data);
      data = await getSelectBox({ MaParent: "258", TenParent: "SeoKetMac" });
      this.SeoKetMac = this.setCheckbox(this.form.ketMacPhai, data.data);
      data = await getSelectBox({ MaParent: "259", TenParent: "GiacMacDM" });
      this.GiacMac = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "259", TenParent: "TuaGiacMacDM" });
      this.TuaGiacMac = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "259", TenParent: "SeoGiacMacDM" });
      this.SeoGiacMac = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "260", TenParent: "CungMacDM" });
      this.CungMac = this.setCheckbox(this.form.cungMacPhai, data.data);
      data = await getSelectBox({ MaParent: "261", TenParent: "GocTienPhong" });
      this.GocTienPhong = this.setCheckbox(this.form.tienPhongPhai, data.data);
      data = await getSelectBox({ MaParent: "261", TenParent: "TienPhongTyndall" });
      this.TienPhongTyndall = this.setCheckbox(this.form.tienPhongPhai, data.data);
      data = await getSelectBox({ MaParent: "261", TenParent: "TienPhongMuDM" });
      this.TienPhongMu = this.setCheckbox(this.form.tienPhongPhai, data.data);
      data = await getSelectBox({ MaParent: "261", TenParent: "TienPhongDM" });
      this.TienPhong = this.setCheckbox(this.form.tienPhongPhai, data.data);
      data = await getSelectBox({ MaParent: "262", TenParent: "PXDTDM" });
      this.DongTuGianLiet = this.setCheckbox(this.form.mongMatPhai, data.data);
      data = await getSelectBox({ MaParent: "262", TenParent: "DongTuDM" });
      this.DongTu = this.setCheckbox(this.form.mongMatPhai, data.data);
      data = await getSelectBox({ MaParent: "262", TenParent: "MongMatHatBusaca" });
      this.MongMatHatBusaca = this.setCheckbox(this.form.mongMatPhai, data.data);
      data = await getSelectBox({ MaParent: "262", TenParent: "MongMatHatKoeppi" });
      this.MongMatHatKoeppi = this.setCheckbox(this.form.mongMatPhai, data.data);
      data = await getSelectBox({ MaParent: "262", TenParent: "MongMatDM" });
      this.MongMat = this.setCheckbox(this.form.mongMatPhai, data.data);
      data = await getSelectBox({ MaParent: "263", TenParent: "TheThuyTinhDM" });
      this.TheThuyTinh = this.setCheckbox(this.form.theThuyTinhPhai, data.data);
      data = await getSelectBox({ MaParent: "264", TenParent: "DichKinhXH" });
      this.DichKinhXH = this.setCheckbox(this.form.dichKinhPhai, data.data);
      data = await getSelectBox({ MaParent: "264", TenParent: "DichKinhVM" });
      this.DichKinhVM = this.setCheckbox(this.form.dichKinhPhai, data.data);
      data = await getSelectBox({ MaParent: "264", TenParent: "DichKinhDM" });
      this.DichKinh = this.setCheckbox(this.form.dichKinhPhai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "OViemHacMac" });
      this.VongMacOViemHacMac = this.setCheckbox(this.form.vongMacPhai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "XuatTietVM" });
      this.VongMacXuatTiet = this.setCheckbox(this.form.vongMacPhai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "XuatHuyetVM" });
      this.VongMacXuatHuyet = this.setCheckbox(this.form.vongMacPhai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "ThoaiHoa" });
      this.VongMacThoaiHoa = this.setCheckbox(this.form.vongMacPhai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "HoangDiemLo" });
      this.VongMacLo = this.setCheckbox(this.form.vongMacPhai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "HoangDiem" });
      this.VongMacHoangDiem = this.setCheckbox(this.form.vongMacPhai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "HoangDiemPhu" });
      this.VongMacPhu = this.setCheckbox(this.form.vongMacPhai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "DiaThi" });
      this.VongMacDiaThi = this.setCheckbox(this.form.vongMacPhai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "TanMachHacMac" });
      this.VongMacTanMachHacMac = this.setCheckbox(this.form.vongMacPhai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "TacTM" });
      this.VongMacTacTM = this.setCheckbox(this.form.vongMacPhai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "TacDM" });
      this.VongMacTacDM = this.setCheckbox(this.form.vongMacPhai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "VongMacHeMach" });
      this.VongMacHeMach = this.setCheckbox(this.form.vongMacPhai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "RachVM" });
      this.VongMacRachVm = this.setCheckbox(this.form.vongMacPhai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "BongVM" });
      this.VongMacBongVM = this.setCheckbox(this.form.vongMacPhai, data.data);
      data = await getSelectBox({ MaParent: "266", TenParent: "HocMatDM" });
      this.HocMat = this.setCheckbox(this.form.hocMatPhai, data.data);
      data = await getSelectBox({ MaParent: "235", TenParent: "VanNhan" });
      this.VanNhan = this.setCheckbox(this.form.vanNhanPhai, data.data);

      //Mât trái
        data = await getSelectBox({ MaParent: "257", TenParent: "MiMatDayMat" });
      this.MiMatTrai = this.setCheckbox(this.form.miMatTrai, data.data);
      data = await getSelectBox({ MaParent: "258", TenParent: "KetMacDM" });
      this.KetMacTrai = this.setCheckbox(this.form.ketMacTrai, data.data);
      data = await getSelectBox({ MaParent: "258", TenParent: "XuatHuyetKetMac" });
      this.XuatHuyetKetMacTrai = this.setCheckbox(this.form.ketMacTrai, data.data);
      data = await getSelectBox({ MaParent: "258", TenParent: "SeoKetMac" });
      this.SeoKetMacTrai = this.setCheckbox(this.form.ketMacTrai, data.data);
      data = await getSelectBox({ MaParent: "259", TenParent: "GiacMacDM" });
      this.GiacMacTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "259", TenParent: "TuaGiacMacDM" });
      this.TuaGiacMacTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "259", TenParent: "SeoGiacMacDM" });
      this.SeoGiacMacTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "260", TenParent: "CungMacDM" });
      this.CungMacTrai = this.setCheckbox(this.form.cungMacTrai, data.data);
      data = await getSelectBox({ MaParent: "261", TenParent: "GocTienPhong" });
      this.GocTienPhongTrai = this.setCheckbox(this.form.tienPhongTrai, data.data);
      data = await getSelectBox({ MaParent: "261", TenParent: "TienPhongTyndall" });
      this.TienPhongTyndallTrai = this.setCheckbox(this.form.tienPhongTrai, data.data);
      data = await getSelectBox({ MaParent: "261", TenParent: "TienPhongMuDM" });
      this.TienPhongMuTrai = this.setCheckbox(this.form.tienPhongTrai, data.data);
      data = await getSelectBox({ MaParent: "261", TenParent: "TienPhongDM" });
      this.TienPhongTrai = this.setCheckbox(this.form.tienPhongTrai, data.data);
      data = await getSelectBox({ MaParent: "262", TenParent: "PXDTDM" });
      this.DongTuGianLietTrai = this.setCheckbox(this.form.mongMatTrai, data.data);
      data = await getSelectBox({ MaParent: "262", TenParent: "DongTuDM" });
      this.DongTuTrai = this.setCheckbox(this.form.mongMatTrai, data.data);
      data = await getSelectBox({ MaParent: "262", TenParent: "MongMatHatBusaca" });
      this.MongMatHatBusacaTrai = this.setCheckbox(this.form.mongMatTrai, data.data);
      data = await getSelectBox({ MaParent: "262", TenParent: "MongMatHatKoeppi" });
      this.MongMatHatKoeppiTrai = this.setCheckbox(this.form.mongMatTrai, data.data);
      data = await getSelectBox({ MaParent: "262", TenParent: "MongMatDM" });
      this.MongMatTrai = this.setCheckbox(this.form.mongMatTrai, data.data);
      data = await getSelectBox({ MaParent: "263", TenParent: "TheThuyTinhDM" });
      this.TheThuyTinhTrai = this.setCheckbox(this.form.theThuyTinhTrai, data.data);
      data = await getSelectBox({ MaParent: "264", TenParent: "DichKinhXH" });
      this.DichKinhXHTrai = this.setCheckbox(this.form.dichKinhTrai, data.data);
      data = await getSelectBox({ MaParent: "264", TenParent: "DichKinhVM" });
      this.DichKinhVMTrai = this.setCheckbox(this.form.dichKinhTrai, data.data);
      data = await getSelectBox({ MaParent: "264", TenParent: "DichKinhDM" });
      this.DichKinhTrai = this.setCheckbox(this.form.dichKinhTrai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "OViemHacMac" });
      this.VongMacOViemHacMacTrai = this.setCheckbox(this.form.vongMacTrai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "XuatTietVM" });
      this.VongMacXuatTietTrai = this.setCheckbox(this.form.vongMacTrai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "XuatHuyetVM" });
      this.VongMacXuatHuyetTrai = this.setCheckbox(this.form.vongMacTrai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "ThoaiHoa" });
      this.VongMacThoaiHoaTrai = this.setCheckbox(this.form.vongMacTrai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "HoangDiemLo" });
      this.VongMacLoTrai = this.setCheckbox(this.form.vongMacTrai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "HoangDiem" });
      this.VongMacHoangDiemTrai = this.setCheckbox(this.form.vongMacTrai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "HoangDiemPhu" });
      this.VongMacPhuTrai = this.setCheckbox(this.form.vongMacTrai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "DiaThi" });
      this.VongMacDiaThiTrai = this.setCheckbox(this.form.vongMacTrai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "TanMachHacMac" });
      this.VongMacTanMachHacMacTrai = this.setCheckbox(this.form.vongMacTrai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "TacTM" });
      this.VongMacTacTMTrai = this.setCheckbox(this.form.vongMacTrai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "TacDM" });
      this.VongMacTacDMTrai = this.setCheckbox(this.form.vongMacTrai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "VongMacHeMach" });
      this.VongMacHeMachTrai = this.setCheckbox(this.form.vongMacTrai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "RachVM" });
      this.VongMacRachVmTrai = this.setCheckbox(this.form.vongMacTrai, data.data);
      data = await getSelectBox({ MaParent: "265", TenParent: "BongVM" });
      this.VongMacBongVMTrai = this.setCheckbox(this.form.vongMacTrai, data.data);
      data = await getSelectBox({ MaParent: "266", TenParent: "HocMatDM" });
      this.HocMatTrai = this.setCheckbox(this.form.hocMatTrai, data.data);
      data = await getSelectBox({ MaParent: "235", TenParent: "VanNhan" });
      this.VanNhanTrai = this.setCheckbox(this.form.vanNhanTrai, data.data);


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
    setModelFormCheckboxVongMac(arrCheckbox) {
      let ma = this.form.vongMacPhai == null ? "" : this.form.vongMacPhai;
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
      this.form.vongMacPhai = maArray.join(",");
    },

    setModelFormCheckboxHocMat(arrCheckbox) {
      let ma = this.form.hocMatPhai == null ? "" : this.form.hocMatPhai;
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
      this.form.hocMatPhai = maArray.join(",");
    },
   setModelFormCheckboxVanNhan(arrCheckbox) {
      let ma = this.form.vanNhanPhai == null ? "" : this.form.vanNhanPhai;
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
      this.form.vanNhanPhai = maArray.join(",");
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
    setModelFormCheckboxVongMacTrai(arrCheckbox) {
      let ma = this.form.vongMacTrai == null ? "" : this.form.vongMacTrai;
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
      this.form.vongMacTrai = maArray.join(",");
    },

    setModelFormCheckboxHocMatTrai(arrCheckbox) {
      let ma = this.form.hocMatTrai == null ? "" : this.form.hocMatTrai;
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
      this.form.hocMatTrai = maArray.join(",");
    },
   setModelFormCheckboxVanNhanTrai(arrCheckbox) {
      let ma = this.form.vanNhanTrai == null ? "" : this.form.vanNhanTrai;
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
      this.form.vanNhanTrai = maArray.join(",");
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
