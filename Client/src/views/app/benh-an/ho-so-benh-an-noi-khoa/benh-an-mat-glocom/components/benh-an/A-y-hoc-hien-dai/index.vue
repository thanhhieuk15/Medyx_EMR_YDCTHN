<template>
  <div>
    <el-form :model="form" :rules="rules" ref="form">
      <v-row>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="I. LÝ DO KHÁM">
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="1.Nhức mắt">
            <el-checkbox @change="setModelFormCheckboxNhucMat(NhucMat)" v-for="(item, index) in NhucMat" :key="index"
              v-model="item.checkbox">{{ item.ten }}
            </el-checkbox>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="2.Nhìn">
            <el-checkbox @change="setModelFormCheckboxNhin(Nhin)" v-for="(item, index) in Nhin" :key="index"
              v-model="item.checkbox">{{ item.ten }}
            </el-checkbox>
          </el-form-item>
        </v-col>
        <v-col cols="12">
          <el-form-item label="3.Sợ ánh sáng, chảy nước mắt">
            <el-radio-group v-model="form.diUng" style="width: 100%">
              <el-radio :label="1">Có</el-radio>
              <el-radio :label="2">Không</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="12">
          <el-form-item label="4.Đỏ mắt">
            <el-radio-group v-model="form.benhTangHa" style="width: 100%">
              <el-radio :label="1">Có</el-radio>
              <el-radio :label="2">Không</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="5.Toàn thân">
            <el-checkbox @change="setModelFormCheckboxToanThan(ToanThan)" v-for="(item, index) in ToanThan" :key="index"
              v-model="item.checkbox">{{ item.ten }}
            </el-checkbox>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="6. Các triệu chứng khác"></el-form-item>
          <el-input v-model="form.moTaTienSu" type="textarea"></el-input>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="II. Quá trình bệnh lý">
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="1.Thời gian xuất hiện bệnh">
            <el-input v-model="form.tienSuGiaDinh" type="text"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="2. Cơ sở y tế đã khám và điều trị">
            <el-radio-group v-model="form.thoiDiemPhatHienTangHa" style="width: 100%">
              <el-radio label="1">Huyện</el-radio>
              <el-radio label="2">Tỉnh</el-radio>
              <el-radio label="3">Trung ương</el-radio>
              <el-radio label="4">Khác</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="3. Phương pháp đã điều trị">
            <el-radio-group v-model="form.noiDieuTriTangHa" style="width: 100%">
              <el-radio label="1">Phẫu thuật</el-radio>
              <el-radio label="2">Thuốc</el-radio>
              <el-radio label="3">Laser</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="4. Phẫu thuật, thủ thuật đã thực hiện"></el-form-item>
        </v-col>
        <!-- Tạo bảng -->
        <v-col cols="12" class="padding-cols">
          <PhauThuatMat :loaiPT="'MP'" />
        </v-col>
        <v-col cols="12" class="padding-cols">
          <PhauThuatMat :loaiPT="'MT'" />
        </v-col>

        <v-col cols="12" class="padding-cols">
          <el-form-item label="5.Thuốc hạ nhãn đã dùng">
            <el-checkbox @change="setModelFormCheckboxThuocHa(ThuocHaNhan)" v-for="(item, index) in ThuocHaNhan"
              :key="index" v-model="item.checkbox">{{ item.ten }}
            </el-checkbox>
          </el-form-item>
        </v-col>
        <!-- Tạo bảng -->
        <v-col cols="12" class="padding-cols">
          <BenhAnMatThuoc />
        </v-col>

        <v-col cols="12" class="padding-cols">
          <el-form-item label="6.Các thuốc khác">
            <el-input v-model="form.dieuTriTangHathuongXuyen" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="7.Tiến trình điều trị">
            <el-input v-model="form.donDaTriLieuHa" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="III. Tiền sử các bệnh mắt khác">
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="">
            <el-checkbox @change="setModelFormCheckboxTienSuMat(TienSuMatKhac)" v-for="(item, index) in TienSuMatKhac"
              :key="index" v-model="item.checkbox">{{ item.ten }}
            </el-checkbox>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Đã PT mẳt">
            <el-input v-model="form.noiDieuTriDtd" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Bệnh khác">
            <el-input v-model="form.chiSoHamax" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tiền sử dùng corticosteroid kéo dài. Tên thuốc: ">
            <el-input v-model="form.dtdmax" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Thời gian sử dụng">
            <el-input v-model="form.benhPhoiHopBenhLyKhac" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Đường dùng">
            <el-checkbox @change="setModelFormCheckboxDuongCung(DuongCung)" v-for="(item, index) in DuongCung"
              :key="index" v-model="item.checkbox">{{ item.ten }}
            </el-checkbox>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="IV. Tiền sử bệnh toàn thân">
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="">
            <el-checkbox @change="setModelFormCheckboxTienSuToanThan(TienSuToanThan)"
              v-for="(item, index) in TienSuToanThan" :key="index" v-model="item.checkbox">{{ item.ten }}
            </el-checkbox>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Bệnh khác">
            <el-input v-model="form.tiemChungBenhKhac" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="V.Tiền sử bệnh glôcôm trong gia đình">
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="">
            <el-checkbox @change="setModelFormCheckboxTSBenhGlocom(TienSuBenhGlocom)"
              v-for="(item, index) in TienSuBenhGlocom" :key="index" v-model="item.checkbox">{{ item.ten }}
            </el-checkbox>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="VI.Khám bệnh">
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
                <el-form-item label="1.Thị lực vào viện:"></el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Không kính"></el-form-item>
                <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Có kính"></el-form-item>
                <el-input v-model="form.coKinhMP" type="textarea"></el-input>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="2.Nhãn áp:"></el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Maclakov, Goldmann (mmHg)">
                  <el-input v-model="form.nhanApMP" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="3. Mi mắt">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Sưng nề">
                  <el-radio-group v-model="form.miMatPhai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Khác ">
                  <el-input v-model="form.doMiPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="4. Kết mạc">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Cương tụ">
                  <el-radio-group v-model="form.ketMacPhai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Sẹo mổ cũ">
                  <el-radio-group v-model="form.xuatHuyetPhai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí">
                  <el-input v-model="form.rachKMPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bọng dò">
                  <el-checkbox @change="setModelFormCheckboxKetMac(KetMac)" v-for="(item, index) in KetMac" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="5.Giác mạc">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tình trạng trong suốt">
                  <el-checkbox @change="setModelFormCheckboxGiacMac(GiacMac)" v-for="(item, index) in GiacMac"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Phù nề, bọng biểu mô">
                  <el-radio-group v-model="form.rachMiPhai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="mức độ">
                  <el-input v-model="form.thieuMauPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Độ dày giác mạc">
                  <el-input v-model="form.seoMiPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tủa ( số lượng, vị trí)">
                  <el-input v-model="form.tuaMatSauPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đường kính giác mạc">
                  <el-input v-model="form.tonThuongKhacPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="6.Củng mạc">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Dãn lồi">
                  <el-radio-group v-model="form.cungMacPhai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Sẹo mổ">
                  <el-radio-group v-model="form.seoPhai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="vị trí">
                  <el-input v-model="form.bhRachPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="7. Tiền phòng">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Độ sâu (p.p Smith)">
                  <el-input v-model="form.tienPhongPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="8. Góc tiền phòng">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Dấu hiệu khác">
                  <el-input v-model="form.diVatPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="9. Mống mắt">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Màu sắc">
                  <el-input v-model="form.mongMatPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tình trạng thoái hoá">
                  <el-radio-group v-model="form.dutChanMongMatPhai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="mức độ">
                  <el-input v-model="form.thungMongMatPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tân mạch">
                  <el-radio-group v-model="form.kichThuocDTPhai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="10. Đồng tử">
                  <el-checkbox @change="setModelFormCheckboxDongTu(DongTu)" v-for="(item, index) in DongTu" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đường kính">
                  <el-input v-model="form.viTriDongTu" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Viền sắc tố">
                  <el-input v-model="form.anhDongTu" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Phản xạ">
                  <el-checkbox @change="setModelFormCheckboxDongTu(PhanXa)" v-for="(item, index) in PhanXa" :key="index"
                    v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="11. Thế thuỷ tinh">
                  <el-checkbox @change="setModelFormCheckboxTTT(TheThuyTinh)" v-for="(item, index) in TheThuyTinh"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="12. Dịch kính">
                  <el-input v-model="form.dichKinhPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="13.Đáy mắt"> </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Võng mạc">
                  <el-input v-model="form.tonThuongDichKinhPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hoàng điểm">
                  <el-input v-model="form.tonThuongKhacTTTPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tân mạch">
                  <el-radio-group v-model="form.vongMacPhai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Xuất huyết">
                  <el-radio-group v-model="form.heMachPhai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="14.Đĩa thị giác">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Viền thần kinh">
                  <el-checkbox @change="setModelFormCheckboxDiaThiGiac(DiaThiGiac)" v-for="(item, index) in DiaThiGiac"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Màu sắc">
                  <el-input v-model="form.phuPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="C/D">
                  <el-input v-model="form.xuatHuyetVMPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mạch máu">
                  <el-checkbox @change="setModelFormCheckboxDiaThiGiac(MachMau)" v-for="(item, index) in MachMau"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Xuất huyết">
                  <el-radio-group v-model="form.bongVongMacPhai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Teo cạnh gai">
                  <el-radio-group v-model="form.rachVongMacPhai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>

              <v-col cols="12" class="padding-cols">
                <el-form-item label="15.Vận nhãn, lác">
                  <el-input v-model="form.vanNhanPhai" type="text"></el-input>
                </el-form-item>
              </v-col>

              <v-col cols="12" class="padding-cols">
                <el-form-item label="16.Nhãn cầu">
                  <el-checkbox @change="setModelFormCheckboxNhanCau(NhanCau)" v-for="(item, index) in NhanCau"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="17.Hốc mắt">
                  <el-input v-model="form.hocMatPhai" type="text"></el-input>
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
                <el-form-item label="1.Thị lực vào viện:"></el-form-item>

              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Không kính"></el-form-item>
                <el-input v-model="form.khongKinhMT" type="textarea"></el-input>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Có kính"></el-form-item>
                <el-input v-model="form.coKinhMT" type="textarea"></el-input>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="2.Nhãn áp:"></el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Maclakov, Goldmann (mmHg)">
                  <el-input v-model="form.nhanAPMT" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="3. Mi mắt">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Sưng nề">
                  <el-radio-group v-model="form.miMatTrai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Khác ">
                  <el-input v-model="form.doMiTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="4. Kết mạc">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Cương tụ">
                  <el-radio-group v-model="form.ketMacTrai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Sẹo mổ cũ">
                  <el-radio-group v-model="form.xuatHuyetTrai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí">
                  <el-input v-model="form.rachKMTrai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bọng dò">
                  <el-checkbox @change="setModelFormCheckboxKetMacTrai(KetMacTrai)" v-for="(item, index) in KetMacTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="5.Giác mạc">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tình trạng trong suốt">
                  <el-checkbox @change="setModelFormCheckboxGiacMacTrai(GiacMacTrai)"
                    v-for="(item, index) in GiacMacTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Phù nề, bọng biểu mô">
                  <el-radio-group v-model="form.rachMiTrai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="mức độ">
                  <el-input v-model="form.thieuMauTrai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Độ dày giác mạc">
                  <el-input v-model="form.seoMiTrai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tủa ( số lượng, vị trí)">
                  <el-input v-model="form.tuaMatSauTrai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đường kính giác mạc">
                  <el-input v-model="form.tonThuongKhacTrai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="6.Củng mạc">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Dãn lồi">
                  <el-radio-group v-model="form.cungMacTrai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Sẹo mổ">
                  <el-radio-group v-model="form.seoTrai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="vị trí">
                  <el-input v-model="form.bhRachTrai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="7. Tiền phòng">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Độ sâu (p.p Smith)">
                  <el-input v-model="form.tienPhongTrai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="8. Góc tiền phòng">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Dấu hiệu khác">
                  <el-input v-model="form.diVatTrai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="9. Mống mắt">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Màu sắc">
                  <el-input v-model="form.mongMatTrai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tình trạng thoái hoá">
                  <el-radio-group v-model="form.dutChanMongMatTrai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="mức độ">
                  <el-input v-model="form.thungMongMatTrai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tân mạch">
                  <el-radio-group v-model="form.kichThuocDTTrai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="10. Đồng tử">
                  <el-checkbox @change="setModelFormCheckboxDongTuTrai(DongTuTrai)" v-for="(item, index) in DongTuTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đường kính">
                  <el-input v-model="form.viTriDongTuTrai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Viền sắc tố">
                  <el-input v-model="form.anhDTTrai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Phản xạ">
                  <el-checkbox @change="setModelFormCheckboxDongTuTrai(PhanXaTrai)" v-for="(item, index) in PhanXaTrai"
                    :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="11. Thế thuỷ tinh">
                  <el-checkbox @change="setModelFormCheckboxTTTTrai(TheThuyTinhTrai)"
                    v-for="(item, index) in TheThuyTinhTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="12. Dịch kính">
                  <el-input v-model="form.dichKinhTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="13.Đáy mắt"> </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Võng mạc">
                  <el-input v-model="form.tonThuongDichKinhTrai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hoàng điểm">
                  <el-input v-model="form.tonThuongTTTTrai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tân mạch">
                  <el-radio-group v-model="form.vongMacTrai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Xuất huyết">
                  <el-radio-group v-model="form.heMachTrai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="14.Đĩa thị giác">
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Viền thần kinh">
                  <el-checkbox @change="setModelFormCheckboxDiaThiGiacTrai(DiaThiGiacTrai)"
                    v-for="(item, index) in DiaThiGiacTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Màu sắc">
                  <el-input v-model="form.phuTrai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="C/D">
                  <el-input v-model="form.xuatHuyetVMTrai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mạch máu">
                  <el-checkbox @change="setModelFormCheckboxDiaThiTrai(MachMauTrai)"
                    v-for="(item, index) in MachMauTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Xuất huyết">
                  <el-radio-group v-model="form.bongVongMacTrai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Teo cạnh gai">
                  <el-radio-group v-model="form.rachVongMacTrai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>

              <v-col cols="12" class="padding-cols">
                <el-form-item label="15.Vận nhãn, lác">
                  <el-input v-model="form.vanNhanTrai" type="text"></el-input>
                </el-form-item>
              </v-col>

              <v-col cols="12" class="padding-cols">
                <el-form-item label="16.Nhãn cầu">
                  <el-checkbox @change="setModelFormCheckboxNhanCauTrai(NhanCauTrai)"
                    v-for="(item, index) in NhanCauTrai" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="17.Hốc mắt">
                  <el-input v-model="form.hocMatTrai" type="text"></el-input>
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
          <el-form-item label="IV. CÁC XÉT NGHIỆM CẦN LÀM: ">
            <el-input v-model="form.canLamSang" type="textarea" rows="5"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="VI. CHẨN ĐOÁN"></el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="1. Bệnh chính"></el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Mắt phải:">
            <base-select-async v-model="form.maBenhChinhVv" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" size="small">
            </base-select-async>
          </el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Mắt trái:">
            <base-select-async v-model="form.maBenhChinhVvyhct" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" size="small">
            </base-select-async>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="2. Bệnh kèm"></el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Mắt phải:">
            <base-select-async v-model="form.benhKem1.maBenh" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" size="small">
            </base-select-async>
          </el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Mắt trái:">
            <base-select-async v-model="form.benhKem2.maBenh" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" size="small">
            </base-select-async>
          </el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="3.Bệnh toàn thân:">
            <base-select-async v-model="form.tenBenhPhanBiet" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" size="small">
            </base-select-async>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="XI. Chỉ định điều trị:">
            <el-input v-model="form.huongDtyhhd" type="textarea" rows="5"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols mt-4 pt-2 mb-1">
          <label>X. TIÊN LƯỢNG</label>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item>
            <el-input v-model="form.tienLuong" type="textarea" rows="4"></el-input>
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
import PhauThuatMat from "./PhauThuatMat.vue"
import BenhAnMatThuoc from "./BenhAnMatThuoc.vue"
export default {
  components: {
    PhauThuatMat,
    BenhAnMatThuoc
  },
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
        maTienSu: null,
        moTaTienSu: null,
        tienSuGiaDinh: null,
        dacDiemLienQuanBenh: null,
        tienSuBanThan: null,
        diUng: null,
        benhTangHa: null,
        thoiDiemPhatHienTangHa: null,
        noiDieuTriTangHa: null,
        huongDtyhhd: null,
        dieuTriTangHathuongXuyen: null,
        donDaTriLieuHa: null,
        thoiDiemPhatHienDtd: null,
        noiDieuTriDtd: null,
        chiSoHamax: null,
        thangNoi: null,
        dtdmax: null,
        benhPhoiHopBenhLyKhac: null,
        benhSu: null,
        vaoNgayThu: null,
        loaiThuocDtd: null,
        yeuToNguyCoKhac: null,
        tiemChungBenhKhac: null,
        phatTrienTinhThan: null,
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
        bhRachPhai: null,
        kichThuocRachPhai: null,
        viTriRachPhai: null,
        tonThuongRachPhai: null,
        giacMacTrai: null,
        tuaMatSauTrai: null,
        diVatTrai: null,
        seoTrai: null,
        bhRachTrai: null,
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
        tienLuong: null,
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
        maBenhChinhVv: null,
        maBenhChinhVvyhct: null,
        maBenhKemVv1: null,
        maBenhKemVv2: null,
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
      NhucMat: [
        { ten: "Dữ dội", checkbox: false },
        { ten: "vừa", checkbox: false },
        { ten: "nhẹ", checkbox: false },
        { ten: "không", checkbox: false },
      ],
      Nhin: [
        { ten: "mờ đột ngột", checkbox: false },
        { ten: "mờ từng lúc", checkbox: false },
        { ten: "sương mù", checkbox: false },
        { ten: "không mờ", checkbox: false },
        { ten: "mờ tăng dần", checkbox: false },
        { ten: "nhìn thu hẹp", checkbox: false },
        { ten: "quầng tán sắc", checkbox: false },
      ],
      ToanThan: [
        { ten: "đau đầu", checkbox: false },
        { ten: "nôn", checkbox: false },
        { ten: "buồn nôn", checkbox: false },
        { ten: "không", checkbox: false },
      ],
      ThuocHaNhan: [
        { ten: "uống", checkbox: false },
        { ten: "tra mắt", checkbox: false },
        { ten: "tiêm", checkbox: false },
        { ten: "1 thuốc", checkbox: false },
        { ten: "2 thuốc", checkbox: false },
        { ten: "3 thuốc", checkbox: false },
        { ten: "4 thuốc", checkbox: false },
      ],
      TienSuMatKhac: [
        { ten: "Cận thị", checkbox: false },
        { ten: "Viễn thị", checkbox: false },
        { ten: "Chấn thương", checkbox: false },
        { ten: "Viêm màng bồ đào", checkbox: false },
        { ten: "Viêm phần trước nhãn cầu", checkbox: false },
        { ten: "Tắc TMTTVM", checkbox: false },
        { ten: "Đã PT mắt", checkbox: false },
        { ten: "Bênh khác", checkbox: false },
        { ten: "Tiền sử dùng corticosteroid kéo dài", checkbox: false },
      ],
      DuongCung: [
        { ten: "Tra mắt", checkbox: false },
        { ten: "Tiêm mắt", checkbox: false },
        { ten: "Toàn thân", checkbox: false },
        { ten: "Theo chỉ định bác sỹ", checkbox: false },
        { ten: "Bệnh nhân tự dùng thuốc", checkbox: false },
      ],
      TienSuToanThan: [
        { ten: "Tim mạch", checkbox: false },
        { ten: "Huyết áp(cao, thấp)", checkbox: false },
        { ten: "Đái đường", checkbox: false },
        { ten: "Rò động mạch cảnh - xoang hang", checkbox: false },
        { ten: "Bênh khác", checkbox: false },
      ],
      TienSuBenhGlocom: [
        { ten: "Ông, bà", checkbox: false },
        { ten: "bố, mẹ", checkbox: false },
        { ten: "anh, chị, em", checkbox: false },
        { ten: "cô, dì, chú, bác", checkbox: false },
      ],
      KetMac: [
        { ten: "Tốt", checkbox: false },
        { ten: "dẹp", checkbox: false },
        { ten: "sơ", checkbox: false },
        { ten: "mỏng", checkbox: false },
        { ten: "quá phát", checkbox: false },
      ],
      GiacMac: [
        { ten: "trong", checkbox: false },
        { ten: "sẹo", checkbox: false },
        { ten: "loạn dưỡng", checkbox: false },
      ],
      DongTu: [
        { ten: "trong", checkbox: false },
        { ten: "méo", checkbox: false },
      ],
      PhanXa: [
        { ten: "bình thường", checkbox: false },
        { ten: "giảm", checkbox: false },
        { ten: "mất", checkbox: false },
      ],
      TheThuyTinh: [
        { ten: "trong", checkbox: false },
        { ten: "đục", checkbox: false },
        { ten: "nhân", checkbox: false },
        { ten: "vỏ", checkbox: false },
        { ten: "dưới bao", checkbox: false },
        { ten: "toàn bộ", checkbox: false },
      ],
      DiaThiGiac: [
        { ten: "Bình thường", checkbox: false },
        { ten: "bất thường", checkbox: false },
        { ten: "dưới", checkbox: false },
        { ten: "trên", checkbox: false },
        { ten: "mũi", checkbox: false },
        { ten: "thái dương", checkbox: false },
      ],
      MachMau: [
        { ten: "bình thường", checkbox: false },
        { ten: "chuyển hướng", checkbox: false },
        { ten: "gập góc", checkbox: false },
      ],
      NhanCau: [
        { ten: "bình thường", checkbox: false },
        { ten: "dãn lồi", checkbox: false },
        { ten: "to", checkbox: false },
        { ten: "nhỏ", checkbox: false },
      ],
      KetMacTrai: [
        { ten: "Tốt", checkbox: false },
        { ten: "dẹp", checkbox: false },
        { ten: "sơ", checkbox: false },
        { ten: "mỏng", checkbox: false },
        { ten: "quá phát", checkbox: false },
      ],
      GiacMacTrai: [
        { ten: "trong", checkbox: false },
        { ten: "sẹo", checkbox: false },
        { ten: "loạn dưỡng", checkbox: false },
      ],
      DongTuTrai: [
        { ten: "trong", checkbox: false },
        { ten: "méo", checkbox: false },
      ],
      PhanXaTrai: [
        { ten: "bình thường", checkbox: false },
        { ten: "giảm", checkbox: false },
        { ten: "mất", checkbox: false },
      ],
      TheThuyTinhTrai: [
        { ten: "trong", checkbox: false },
        { ten: "đục", checkbox: false },
        { ten: "nhân", checkbox: false },
        { ten: "vỏ", checkbox: false },
        { ten: "dưới bao", checkbox: false },
        { ten: "toàn bộ", checkbox: false },
      ],
      DiaThiGiacTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "bất thường", checkbox: false },
        { ten: "dưới", checkbox: false },
        { ten: "trên", checkbox: false },
        { ten: "mũi", checkbox: false },
        { ten: "thái dương", checkbox: false },
      ],
      MachMauTrai: [
        { ten: "bình thường", checkbox: false },
        { ten: "chuyển hướng", checkbox: false },
        { ten: "gập góc", checkbox: false },
      ],
      NhanCauTrai: [
        { ten: "bình thường", checkbox: false },
        { ten: "dãn lồi", checkbox: false },
        { ten: "to", checkbox: false },
        { ten: "nhỏ", checkbox: false },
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
      data = await getTienSuBenh(id, { getModelNull: true });
      console.log(data);

      for (let key in this.form) {
        if (data && data.data && data.data.hasOwnProperty(key)) {
          this.form[key] = data.data[key];
        }
      }

      //mắt phải
      data = await getSelectBox({ MaParent: "275", TenParent: "KetMacGlocom" });
      this.KetMac = this.setCheckbox(this.form.leQuanPhai, data.data);
      data = await getSelectBox({ MaParent: "276", TenParent: "GiacMacGlocom" });
      this.GiacMac = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "277", TenParent: "DongTuGlocom" });
      this.DongTu = this.setCheckbox(this.form.dongTu, data.data);
      data = await getSelectBox({ MaParent: "277", TenParent: "PhanXaGlocom" });
      this.PhanXa = this.setCheckbox(this.form.dongTu, data.data);
      data = await getSelectBox({ MaParent: "278", TenParent: "TheThuyTinhGlocom" });
      this.TheThuyTinh = this.setCheckbox(this.form.theThuyTinhPhai, data.data);
      data = await getSelectBox({ MaParent: "279", TenParent: "DiaThiGiacGlocom" });
      this.DiaThiGiac = this.setCheckbox(this.form.diaThiPhai, data.data);
      data = await getSelectBox({ MaParent: "279", TenParent: "MachMauGlocom" });
      this.MachMau = this.setCheckbox(this.form.diaThiPhai, data.data);
      data = await getSelectBox({ MaParent: "280", TenParent: "NhanCauGlocom" });
      this.NhanCau = this.setCheckbox(this.form.nhanCauPhai, data.data);
      //Mât trái
      data = await getSelectBox({ MaParent: "275", TenParent: "KetMacGlocom" });
      this.KetMacTrai = this.setCheckbox(this.form.leQuanTrai, data.data);
      data = await getSelectBox({ MaParent: "276", TenParent: "GiacMacGlocom" });
      this.GiacMacTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "277", TenParent: "DongTuGlocom" });
      this.DongTuTrai = this.setCheckbox(this.form.dongTuTrai, data.data);
      data = await getSelectBox({ MaParent: "277", TenParent: "PhanXaGlocom" });
      this.PhanXaTrai = this.setCheckbox(this.form.dongTuTrai, data.data);
      data = await getSelectBox({ MaParent: "278", TenParent: "TheThuyTinhGlocom" });
      this.TheThuyTinhTrai = this.setCheckbox(this.form.theThuyTinhTrai, data.data);
      data = await getSelectBox({ MaParent: "279", TenParent: "DiaThiGiacGlocom" });
      this.DiaThiGiacTrai = this.setCheckbox(this.form.diaThiTrai, data.data);
      data = await getSelectBox({ MaParent: "279", TenParent: "MachMauGlocom" });
      this.MachMauTrai = this.setCheckbox(this.form.diaThiTrai, data.data);
      data = await getSelectBox({ MaParent: "280", TenParent: "NhanCauGlocom" });
      this.NhanCauTrai = this.setCheckbox(this.form.nhanCauTrai, data.data);
      //Tieenf suwr
      data = await getSelectBox({ MaParent: "267", TenParent: "NhucMat" });
      this.NhucMat = this.setCheckbox(this.form.tienSuBanThan, data.data);
      data = await getSelectBox({ MaParent: "268", TenParent: "Nhin" });
      this.Nhin = this.setCheckbox(this.form.maTienSu, data.data);
      data = await getSelectBox({ MaParent: "269", TenParent: "ToanThan" });
      this.ToanThan = this.setCheckbox(this.form.dacDiemLienQuanBenh, data.data);
      data = await getSelectBox({ MaParent: "270", TenParent: "ThuocHaNhan" });
      this.ThuocHaNhan = this.setCheckbox(this.form.thangNoi, data.data);
      data = await getSelectBox({ MaParent: "271", TenParent: "TienSuMatKhac" });
      this.TienSuMatKhac = this.setCheckbox(this.form.thoiDiemPhatHienDtd, data.data);
      data = await getSelectBox({ MaParent: "272", TenParent: "DuongCung" });
      this.DuongCung = this.setCheckbox(this.form.loaiThuocDtd, data.data);
      data = await getSelectBox({ MaParent: "273", TenParent: "TienSuToanThan" });
      this.TienSuToanThan = this.setCheckbox(this.form.yeuToNguyCoKhac, data.data);
      data = await getSelectBox({ MaParent: "274", TenParent: "TienSuBenhGlocom" });
      this.TienSuBenhGlocom = this.setCheckbox(this.form.phatTrienTinhThan, data.data);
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
    setModelFormCheckboxNhucMat(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach(item => {
        if (item.checkbox) {
          ma = ma + item.ma + ","
        }
      })
      this.form.tienSuBanThan = ma;
    },
    setModelFormCheckboxNhin(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach(item => {
        if (item.checkbox) {
          ma = ma + item.ma + ","
        }
      })
      this.form.maTienSu = ma;
    },
    setModelFormCheckboxToanThan(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach(item => {
        if (item.checkbox) {
          ma = ma + item.ma + ","
        }
      })
      this.form.dacDiemLienQuanBenh = ma;
    },
    setModelFormCheckboxThuocHa(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach(item => {
        if (item.checkbox) {
          ma = ma + item.ma + ","
        }
      })
      this.form.thangNoi = ma;
    },
    setModelFormCheckboxTienSuMat(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach(item => {
        if (item.checkbox) {
          ma = ma + item.ma + ","
        }
      })
      this.form.thoiDiemPhatHienDtd = ma;
    },
    setModelFormCheckboxDuongCung(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach(item => {
        if (item.checkbox) {
          ma = ma + item.ma + ","
        }
      })
      this.form.loaiThuocDtd = ma;
    },
    setModelFormCheckboxTienSuToanThan(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach(item => {
        if (item.checkbox) {
          ma = ma + item.ma + ","
        }
      })
      this.form.yeuToNguyCoKhac = ma;
    },
    setModelFormCheckboxTSBenhGlocom(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach(item => {
        if (item.checkbox) {
          ma = ma + item.ma + ","
        }
      })
      this.form.phatTrienTinhThan = ma;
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

    setModelFormCheckboxDiaThiGiac(arrCheckbox) {
      let ma = this.form.diaThiPhai == null ? "" : this.form.diaThiPhai;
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
      this.form.diaThiPhai = maArray.join(",");
    },
    setModelFormCheckboxNhanCau(arrCheckbox) {
      let ma = this.form.nhanCauPhai == null ? "" : this.form.nhanCauPhai;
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
      this.form.nhanCauPhai = maArray.join(",");
    },
    setModelFormCheckboxKetMacTrai(arrCheckbox) {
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
    setModelFormCheckboxDiaThiGiacTrai(arrCheckbox) {
      let ma = this.form.diaThiTrai == null ? "" : this.form.diaThiTrai;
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
      this.form.diaThiTrai = maArray.join(",");
    },
    setModelFormCheckboxNhanCauTrai(arrCheckbox) {
      let ma = this.form.nhanCauTrai == null ? "" : this.form.nhanCauTrai;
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
      this.form.nhanCauTrai = maArray.join(",");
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
