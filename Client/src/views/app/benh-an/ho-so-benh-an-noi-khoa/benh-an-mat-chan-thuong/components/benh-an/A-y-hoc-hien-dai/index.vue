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
              1. Quá trình bệnh lý:(Nguyên nhân, thời gian chấn thương, các phương pháp đã
              điều trị, diễn biến sau điều trị)
            </div>
            <el-input v-model="form.benhSu" type="textarea" rows="2"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="2.Tiền sử bệnh"></el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Bản Thân"></el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Mắt">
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
                  <el-checkbox
                    @change="setModelFormCheckbox(MiMat)"
                    v-for="(item, index) in MiMat"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Độ ">
                  <el-input v-model="form.doMiPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Rách mi">
                  <el-checkbox
                    @change="setModelFormCheckboxRachMi(RachMi)"
                    v-for="(item, index) in RachMi"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Lệ quản">
                  <el-checkbox
                    @change="setModelFormCheckboxLeQuan(LeQuan)"
                    v-for="(item, index) in LeQuan"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Sẹo mi ">
                  <el-input v-model="form.seoMiPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Các tổn thương khác ">
                  <el-input v-model="form.tonThuongMiPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="2. Kết mạc">
                  <el-checkbox
                    @change="setModelFormCheckboxKetMac(KetMac)"
                    v-for="(item, index) in KetMac"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Xuât huyểt">
                  <el-input v-model="form.xuatHuyetPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Rách KM">
                  <el-input v-model="form.rachKMPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Thiếu máu">
                  <el-input v-model="form.thieuMauPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Các tổn thương khác ">
                  <el-input v-model="form.tonThuongKhacPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <div>Hình vẽ mô tả tổn thương khi vào viện</div>
                <v-row>
                  <v-col
                    cols="4"
                    class="padding-cols mt-4"
                    style="
                      display: flex;
                      flex-direction: column;
                      justify-content: flex-start;
                      align-items: flex-start;
                    "
                  >
                    <div style="font-size: 18px; font-weight: bold" class="mt-4">
                      <v-icon>mdi-attachment</v-icon>
                    </div>
                    <div class="ma-5">
                      <input
                        name="file"
                        ref="upload-image"
                        style="display: none"
                        type="file"
                        multiple
                        @change="handleUpload($event)"
                      />
                      <v-tooltip
                        bottom
                        v-if="tienTrinhUpload == 0 || tienTrinhUpload == 100"
                      >
                        <template v-slot:activator="{ on, attrs }">
                          <div
                            class="box-file d-flex align-center justify-center flex-column"
                            v-bind="attrs"
                            v-on="on"
                            @click="clickUpload"
                            v-if="!loading"
                          >
                            <v-icon large color="#8c939d"> mdi-upload </v-icon>
                            <div style="font-size: 12px" class="mt-1">
                              Tải lên tập tin
                            </div>
                          </div>
                          <div
                            class="box-file d-flex align-center justify-center mr-6 ml-2"
                            v-bind="attrs"
                            v-on="on"
                            v-else
                          >
                            <v-progress-circular
                              :rotate="-90"
                              :size="50"
                              :width="15"
                              :value="tienTrinhUpload"
                              color="primary"
                            >
                              {{ tienTrinhUpload }}
                            </v-progress-circular>
                          </div>
                        </template>
                        <span>{{ !loading ? "Thêm tập tin" : "Đang tải lên..." }}</span>
                      </v-tooltip>
                    </div>
                  </v-col>
                </v-row>
              </v-col>
              <v-col cols="12">
                <div class="mb-2 pl-4">Danh sách file phi cấu trúc:</div>
                <div v-for="(item, index) in files" :key="index" class="pl-3">
                  <div class="files" v-if="!item.huy">
                    <div class="d-flex align-center">
                      <div style="width: 20px">{{ index + 1 }}</div>
                      <v-icon class="mr-3 ml-3">mdi-file</v-icon>
                      {{ item.name }}
                    </div>
                    <div class="d-flex align-center">
                      <el-tooltip effect="dark" content="Tải xuống" placement="bottom">
                        <i
                          style="margin-right: 20px"
                          color="rgba(0, 0, 0, 0.54)"
                          dark
                          @click="getDownloadFile(item.idba, item.stt, item.name)"
                          class="el-icon-download"
                        >
                        </i>
                      </el-tooltip>
                      <el-tooltip effect="dark" content="Hủy" placement="bottom">
                        <el-popconfirm
                          title="Bạn có chắc muốn hủy không?"
                          @confirm="removeFile(item)"
                        >
                          <i slot="reference" size="medium" class="el-icon-close"> </i>
                        </el-popconfirm>
                      </el-tooltip>
                    </div>
                  </div>
                  <div class="files" v-else>
                    <div class="d-flex align-center">
                      <div style="width: 20px">{{ index + 1 }}</div>
                      <v-icon class="mr-3 ml-3">mdi-file</v-icon>
                      <div
                        style="
                          max-width: 250px;
                          overflow: hidden;
                          text-decoration: line-through;
                        "
                      >
                        {{ item.name }}
                      </div>
                    </div>
                    <div>
                      <v-chip class="ma-2" color="red" text-color="white" small>
                        Đã hủy
                      </v-chip>
                    </div>
                  </div>
                  <div
                    style="border-bottom: 0.5px solid #d9d9d9; width: 100%; height: 0px"
                  ></div>
                </div>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="3.Giác mạc">
                  <el-checkbox
                    @change="setModelFormCheckboxGiacMac(GiacMac)"
                    v-for="(item, index) in GiacMac"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Sẹo">
                  <el-input v-model="form.seoPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Di vật">
                  <el-input v-model="form.diVatPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tủa mặt sau giác mạc">
                  <el-checkbox
                    @change="setModelFormCheckboxTua(TuaGiacMac)"
                    v-for="(item, index) in TuaGiacMac"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Rách">
                  <el-checkbox
                    @change="setModelFormCheckboxRachGM(RachGiacMac)"
                    v-for="(item, index) in RachGiacMac"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Kích thước">
                  <el-input v-model="form.kichThuocRachPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí">
                  <el-input v-model="form.viTriRachPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Các tổn thương khác ">
                  <el-input v-model="form.tonThuongRachPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="4.Củng mạc">
                  <el-checkbox
                    @change="setModelFormCheckboxCungMac(CungMac)"
                    v-for="(item, index) in CungMac"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Rách">
                  <el-checkbox
                    @change="setModelFormCheckboxRachCM(RachCungMac)"
                    v-for="(item, index) in RachCungMac"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Kích thước">
                  <el-input v-model="form.kichThuocCMPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí">
                  <el-input v-model="form.viTriCMPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Các tổn thương khác ">
                  <el-input
                    v-model="form.tonThuongCungMacPhai"
                    type="textarea"
                  ></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="5. Tiền phòng">
                  <el-checkbox
                    @change="setModelFormCheckboxTienPhong(TienPhong)"
                    v-for="(item, index) in TienPhong"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mủ">
                  <el-input v-model="form.muTienPhongPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Xuất tiết">
                  <el-input v-model="form.xuatTietTPPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tyndall ">
                  <el-input v-model="form.tyndallPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Xuất huyết mức độ">
                  <el-input v-model="form.xuatHuyetTPPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Di vật">
                  <el-input v-model="form.diVatTPPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.tonThuongTPPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="6. Mống mắt">
                  <el-checkbox
                    @change="setModelFormCheckboxMongMat(MongMat)"
                    v-for="(item, index) in MongMat"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đứt chân mống mắt">
                  <el-input v-model="form.dutChanMongMatPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mất mống mắt">
                  <el-input v-model="form.matMongMatPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Thủng mống mắt">
                  <el-input v-model="form.thungMongMatPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đồng tử: Kích thước: (mm)">
                  <el-input v-model="form.kichThuocDTPhai" type="textarea"></el-input>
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
                <el-form-item label="Đồng tử">
                  <el-checkbox
                    @change="setModelFormCheckboxDongTu(DongTu)"
                    v-for="(item, index) in DongTu"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí">
                  <el-input v-model="form.viTriDongTu" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Ánh đồng tử">
                  <el-input v-model="form.anhDongTu" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="7. Thế thuỷ tinh">
                  <el-checkbox
                    @change="setModelFormCheckboxTTT(TheThuyTinh)"
                    v-for="(item, index) in TheThuyTinh"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đã đặt IOL ">
                  <el-input v-model="form.daDatIOLPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input
                    v-model="form.tonThuongKhacTTTPhai"
                    type="textarea"
                  ></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="8. Dịch kính">
                  <el-checkbox
                    @change="setModelFormCheckboxDichKinh(DichKinh)"
                    v-for="(item, index) in DichKinh"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input
                    v-model="form.tonThuongDichKinhPhai"
                    type="textarea"
                  ></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="9.Võng mạc"> </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hệ mạch">
                  <el-input v-model="form.heMachPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đĩa thị">
                  <el-input v-model="form.diaThiPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox
                    @change="setModelFormCheckboxVongMac(VongMac)"
                    v-for="(item, index) in VongMac"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Phù">
                  <el-input v-model="form.phuPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Xuất huyết">
                  <el-input v-model="form.xuatHuyetVMPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <el-form-item label="Bong võng mạc">
                  <el-radio-group v-model="form.bongVongMacPhai" style="width: 100%">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mực độ">
                  <el-input v-model="form.mucDoPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <el-form-item label="Rách võng mạc">
                  <el-radio-group v-model="form.rachVongMacPhai" style="width: 100%">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Số lượng ">
                  <el-input v-model="form.soLuongPhai" type="textarea"></el-input>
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
                <el-form-item label="Kích thước">
                  <el-input v-model="form.kichThuocVMPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí">
                  <el-input v-model="form.viTriVMPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.tonThuongVMPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="9.Hốc mắt">
                  <el-checkbox
                    @change="setModelFormCheckboxHocMat(HocMat)"
                    v-for="(item, index) in HocMat"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý">
                  <el-input v-model="form.benhLyPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Di vật">
                  <el-input v-model="form.diVatHMPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vận nhãn:">
                  <el-checkbox
                    @change="setModelFormCheckboxVanNhan(VanNhan)"
                    v-for="(item, index) in VanNhan"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý">
                  <el-input v-model="form.benhLyVNPhai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Nhãn cầu">
                  <el-checkbox
                    @change="setModelFormCheckboxNhanCau(NhanCau)"
                    v-for="(item, index) in NhanCau"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Độ lồi">
                  <el-input v-model="form.doLoiPhai" type="textarea"></el-input>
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
                  <el-checkbox
                    @change="setModelFormCheckboxMiMatTrai(MiMatTrai)"
                    v-for="(item, index) in MiMatTrai"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Độ ">
                  <el-input v-model="form.doMiTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Rách mi">
                  <el-checkbox
                    @change="setModelFormCheckboxRMTrai(RachMiTrai)"
                    v-for="(item, index) in RachMiTrai"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Lệ quản">
                  <el-checkbox
                    @change="setModelFormCheckboxLQTrai(LeQuanTrai)"
                    v-for="(item, index) in LeQuanTrai"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Sẹo mi ">
                  <el-input v-model="form.seoMiTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Các tổn thương khác ">
                  <el-input v-model="form.tonThuongMiTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="2. Kết mạc">
                  <el-checkbox
                    @change="setModelFormCheckboxKMTrai(KetMacTrai)"
                    v-for="(item, index) in KetMacTrai"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Xuât huyểt">
                  <el-input v-model="form.xuatHuyetTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Rách KM">
                  <el-input v-model="form.rachKMTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Thiếu máu">
                  <el-input v-model="form.thieuMauTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Các tổn thương khác ">
                  <el-input v-model="form.tonThuongKhacTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <div>Hình vẽ mô tả tổn thương khi vào viện</div>
                <v-row>
                  <v-col
                    cols="4"
                    class="padding-cols mt-4"
                    style="
                      display: flex;
                      flex-direction: column;
                      justify-content: flex-start;
                      align-items: flex-start;
                    "
                  >
                    <div style="font-size: 18px; font-weight: bold" class="mt-4">
                      <v-icon>mdi-attachment</v-icon>
                    </div>
                    <div class="ma-5">
                      <input
                        name="file"
                        ref="upload-image"
                        style="display: none"
                        type="file"
                        multiple
                        @change="handleUpload($event)"
                      />
                      <v-tooltip
                        bottom
                        v-if="tienTrinhUpload == 0 || tienTrinhUpload == 100"
                      >
                        <template v-slot:activator="{ on, attrs }">
                          <div
                            class="box-file d-flex align-center justify-center flex-column"
                            v-bind="attrs"
                            v-on="on"
                            @click="clickUpload"
                            v-if="!loading"
                          >
                            <v-icon large color="#8c939d"> mdi-upload </v-icon>
                            <div style="font-size: 12px" class="mt-1">
                              Tải lên tập tin
                            </div>
                          </div>
                          <div
                            class="box-file d-flex align-center justify-center mr-6 ml-2"
                            v-bind="attrs"
                            v-on="on"
                            v-else
                          >
                            <v-progress-circular
                              :rotate="-90"
                              :size="50"
                              :width="15"
                              :value="tienTrinhUpload"
                              color="primary"
                            >
                              {{ tienTrinhUpload }}
                            </v-progress-circular>
                          </div>
                        </template>
                        <span>{{ !loading ? "Thêm tập tin" : "Đang tải lên..." }}</span>
                      </v-tooltip>
                    </div>
                  </v-col>
                </v-row>
              </v-col>
              <v-col cols="12">
                <div class="mb-2 pl-4">Danh sách file phi cấu trúc:</div>
                <div v-for="(item, index) in files" :key="index" class="pl-3">
                  <div class="files" v-if="!item.huy">
                    <div class="d-flex align-center">
                      <div style="width: 20px">{{ index + 1 }}</div>
                      <v-icon class="mr-3 ml-3">mdi-file</v-icon>
                      {{ item.name }}
                    </div>
                    <div class="d-flex align-center">
                      <el-tooltip effect="dark" content="Tải xuống" placement="bottom">
                        <i
                          style="margin-right: 20px"
                          color="rgba(0, 0, 0, 0.54)"
                          dark
                          @click="getDownloadFile(item.idba, item.stt, item.name)"
                          class="el-icon-download"
                        >
                        </i>
                      </el-tooltip>
                      <el-tooltip effect="dark" content="Hủy" placement="bottom">
                        <el-popconfirm
                          title="Bạn có chắc muốn hủy không?"
                          @confirm="removeFile(item)"
                        >
                          <i slot="reference" size="medium" class="el-icon-close"> </i>
                        </el-popconfirm>
                      </el-tooltip>
                    </div>
                  </div>
                  <div class="files" v-else>
                    <div class="d-flex align-center">
                      <div style="width: 20px">{{ index + 1 }}</div>
                      <v-icon class="mr-3 ml-3">mdi-file</v-icon>
                      <div
                        style="
                          max-width: 250px;
                          overflow: hidden;
                          text-decoration: line-through;
                        "
                      >
                        {{ item.name }}
                      </div>
                    </div>
                    <div>
                      <v-chip class="ma-2" color="red" text-color="white" small>
                        Đã hủy
                      </v-chip>
                    </div>
                  </div>
                  <div
                    style="border-bottom: 0.5px solid #d9d9d9; width: 100%; height: 0px"
                  ></div>
                </div>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="3.Giác mạc">
                  <el-checkbox
                    @change="setModelFormCheckboxGMTrai(GiacMacTrai)"
                    v-for="(item, index) in GiacMacTrai"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Sẹo">
                  <el-input v-model="form.seoTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Di vật">
                  <el-input v-model="form.diVatTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tủa mặt sau giác mạc">
                  <el-checkbox
                    @change="setModelFormCheckboxTuaTrai(TuaGiacMacTrai)"
                    v-for="(item, index) in TuaGiacMacTrai"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Rách">
                  <el-checkbox
                    @change="setModelFormCheckboxRachGMTrai(RachGiacMacTrai)"
                    v-for="(item, index) in RachGiacMacTrai"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Kích thước">
                  <el-input v-model="form.kichThuocRachTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí">
                  <el-input v-model="form.viTriRachTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Các tổn thương khác ">
                  <el-input v-model="form.tonThuongRachTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="4.Củng mạc">
                  <el-checkbox
                    @change="setModelFormCheckboxCMTRai(CungMacTrai)"
                    v-for="(item, index) in CungMacTrai"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Rách">
                  <el-checkbox
                    @change="setModelFormCheckboxRachCMTrai(RachCungMacTrai)"
                    v-for="(item, index) in RachCungMacTrai"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Kích thước">
                  <el-input v-model="form.kichThuocCMTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí">
                  <el-input v-model="form.viTriCMTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Các tổn thương khác ">
                  <el-input
                    v-model="form.tonThuongCungMacTrai"
                    type="textarea"
                  ></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="5. Tiền phòng">
                  <el-checkbox
                    @change="setModelFormCheckboxTPTrai(TienPhongTrai)"
                    v-for="(item, index) in TienPhongTrai"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mủ">
                  <el-input v-model="form.muTPTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Xuất tiết">
                  <el-input v-model="form.xuatTietTPTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tyndall ">
                  <el-input v-model="form.tyndallTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Xuất huyết mức độ">
                  <el-input v-model="form.xuatHuyetTPTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Di vật">
                  <el-input v-model="form.diVatTPTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.tonThuongTPTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="6. Mống mắt">
                  <el-checkbox
                    @change="setModelFormCheckboxMongMatTrai(MongMatTrai)"
                    v-for="(item, index) in MongMatTrai"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đứt chân mống mắt">
                  <el-input v-model="form.dutChanMongMatTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mất mống mắt">
                  <el-input v-model="form.matMongMatTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Thủng mống mắt">
                  <el-input v-model="form.thungMongMatTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đồng tử: Kích thước: (mm)">
                  <el-input v-model="form.kichThuocDTTrai" type="textarea"></el-input>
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
                <el-form-item label="Đồng tử">
                  <el-checkbox
                    @change="setModelFormCheckboxDTTrai(DongTuTrai)"
                    v-for="(item, index) in DongTuTrai"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí">
                  <el-input v-model="form.viTriDongTuTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Ánh đồng tử">
                  <el-input v-model="form.anhDTTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="7. Thế thuỷ tinh">
                  <el-checkbox
                    @change="setModelFormCheckboxTTTTrai(TheThuyTinhTrai)"
                    v-for="(item, index) in TheThuyTinhTrai"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đã đặt IOL ">
                  <el-input v-model="form.daDatIOLTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.tonThuongTTTTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="8. Dịch kính">
                  <el-checkbox
                    @change="setModelFormCheckboxDKTrai(DichKinhTrai)"
                    v-for="(item, index) in DichKinhTrai"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input
                    v-model="form.tonThuongDichKinhTrai"
                    type="textarea"
                  ></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="9.Võng mạc"> </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Hệ mạch">
                  <el-input v-model="form.heMachTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Đĩa thị">
                  <el-input v-model="form.diaThiTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="">
                  <el-checkbox
                    @change="setModelFormCheckboxVMTrai(VongMacTrai)"
                    v-for="(item, index) in VongMacTrai"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Phù">
                  <el-input v-model="form.phuTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Xuất huyết">
                  <el-input v-model="form.xuatHuyetVMTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <el-form-item label="Bong võng mạc">
                  <el-radio-group v-model="form.bongVongMacTrai" style="width: 100%">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Mực độ">
                  <el-input v-model="form.mucDoTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <el-form-item label="Rách võng mạc">
                  <el-radio-group v-model="form.rachVongMacTrai" style="width: 100%">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Số lượng ">
                  <el-input v-model="form.soLuongTrai" type="textarea"></el-input>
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
                <el-form-item label="Kích thước">
                  <el-input v-model="form.kichThuocVMTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vị trí">
                  <el-input v-model="form.viTriVMTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Tổn thương khác">
                  <el-input v-model="form.tonThuongVMTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="9.Hốc mắt">
                  <el-checkbox
                    @change="setModelFormCheckboxHocMatTrai(HocMatTrai)"
                    v-for="(item, index) in HocMatTrai"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý">
                  <el-input v-model="form.benhLyTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Di vật">
                  <el-input v-model="form.diVatHMTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Vận nhãn:">
                  <el-checkbox
                    @change="setModelFormCheckboxVNTrai(VanNhanTrai)"
                    v-for="(item, index) in VanNhanTrai"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý">
                  <el-input v-model="form.benhLyVNTrai" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Nhãn cầu">
                  <el-checkbox
                    @change="setModelFormCheckboxNCTrai(NhanCauTrai)"
                    v-for="(item, index) in NhanCauTrai"
                    :key="index"
                    v-model="item.checkbox"
                    >{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Độ lồi">
                  <el-input v-model="form.doLoiTrai" type="textarea"></el-input>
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
                <el-input
                  type="number"
                  v-model="form.mach"
                  size="mini"
                  controls-position="right"
                  style="width: 100%"
                ></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="3" class="padding-cols">
              <el-form-item label="Nhiệt độ (℃):">
                <el-input
                  type="number"
                  v-model="form.nhietDo"
                  size="mini"
                  :step="0.01"
                  controls-position="right"
                  style="width: 100%"
                ></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="3" class="padding-cols">
              <el-form-item label="Huyết áp (mmHg):">
                <el-input
                  v-model="form.huyetAp"
                  size="mini"
                  style="width: 100%"
                ></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="3" class="padding-cols">
              <el-form-item label="Nhịp thở (lần/phút):">
                <el-input
                  type="number"
                  v-model="form.nhipTho"
                  size="mini"
                  controls-position="right"
                  style="width: 100%"
                >
                </el-input>
              </el-form-item>
            </v-col>
            <v-col cols="3" class="padding-cols">
              <el-form-item label="Cân Nặng (kg):">
                <el-input
                  type="number"
                  v-model="form.canNang"
                  size="mini"
                  :step="0.01"
                  controls-position="right"
                  style="width: 100%"
                ></el-input>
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
            <base-select-async
              v-model="form.maBenhChinhVv"
              :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh"
              :apiFunc="getChanDoanBenh"
              placeholder=""
              style="width: 100%"
              size="small"
            >
            </base-select-async>
          </el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Bệnh kèm theo 1(nếu có):">
            <base-select-async
              v-model="form.maBenhKemVv1"
              :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh"
              :apiFunc="getChanDoanBenh"
              placeholder=""
              style="width: 100%"
              size="small"
            >
            </base-select-async>
          </el-form-item>
        </v-col>
        <v-col cols="4" class="padding-cols">
          <el-form-item label="Bệnh phân biệt:">
            <base-select-async
              v-model="form.tenBenhPhanBiet"
              :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
              keyValue="maBenh"
              :apiFunc="getChanDoanBenh"
              placeholder=""
              style="width: 100%"
              size="small"
            >
            </base-select-async>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tiên Lượng">
            <el-input v-model="form.tienLuong" type="textarea"></el-input>
          </el-form-item>
        </v-col>

        <v-col cols="12" class="padding-cols">
          <el-form-item label="Hướng Dẫn điều trị">
            <el-input v-model="form.huongDtyhhd" type="textarea"></el-input>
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
        { ten: "Tụ Máu, sưng nề", checkbox: false },
        { ten: "Sụp mi", checkbox: false },
        { ten: "Độ", checkbox: false },
      ],
      RachMi: [
        { ten: "Lớp", checkbox: false },
        { ten: "Toàn bộ chiều đầy", checkbox: false },
        { ten: "Bơ mi", checkbox: false },
        { ten: "Mất tổ chức", checkbox: false },
        { ten: "Chưa khâu", checkbox: false },
        { ten: "Đã khâu", checkbox: false },
      ],
      LeQuan: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Đứt lệ quản", checkbox: false },
        { ten: "1/3 ngoài", checkbox: false },
        { ten: "1/3 giữa", checkbox: false },
        { ten: "1/3 trong", checkbox: false },
        { ten: "Đứt 2 lệ quản", checkbox: false },
      ],
      KetMac: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Cương tụ", checkbox: false },
        { ten: "Xuất huyết", checkbox: false },
        { ten: "Rách KM", checkbox: false },
        { ten: "Thiếu máu", checkbox: false },
      ],
      GiacMac: [
        { ten: "Trong", checkbox: false },
        { ten: "Phù", checkbox: false },
        { ten: "Sẹo", checkbox: false },
        { ten: "Di vật", checkbox: false },
      ],
      TuaGiacMac: [
        { ten: "Tủa mới", checkbox: false },
        { ten: "Tủa cũ", checkbox: false },
        { ten: "Ngấm máu", checkbox: false },
        { ten: "Abces", checkbox: false },
        { ten: "Trợt", checkbox: false },
        { ten: "Loét", checkbox: false },
      ],
      RachGiacMac: [
        { ten: "Rách gọn", checkbox: false },
        { ten: "Nham nhở", checkbox: false },
        { ten: "Mất tổ chức", checkbox: false },
        { ten: "Kẹt tổ chức nội nhãn", checkbox: false },
        { ten: "Đã khâu", checkbox: false },
        { ten: "Đúng giải phẫu", checkbox: false },
        { ten: "Không đúng giải phẫu", checkbox: false },
      ],
      CungMac: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Giãn lồi", checkbox: false },
      ],
      RachCungMac: [
        { ten: "Đã khâu", checkbox: false },
        { ten: "Chưa khâu", checkbox: false },
        { ten: "Kẹt tổ chức", checkbox: false },
      ],
      TienPhong: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Xẹp tiền phòng", checkbox: false },
        { ten: "Chất thể thuỷ tinh", checkbox: false },
        { ten: "Mủ", checkbox: false },
        { ten: "Xuất tiết", checkbox: false },
        { ten: "Xuất huyết ", checkbox: false },
        { ten: "Dị vật ", checkbox: false },
      ],
      MongMat: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Thoái hoá", checkbox: false },
        { ten: "Đứt chân mống mắt", checkbox: false },
        { ten: "Mất mống mắt", checkbox: false },
        { ten: "Thủng mống mắt", checkbox: false },
      ],
      DongTu: [
        { ten: "Tròn", checkbox: false },
        { ten: "Méo", checkbox: false },
        { ten: "Dính", checkbox: false },
        { ten: "Giãn liệt", checkbox: false },
        { ten: "Không quan sát được", checkbox: false },
      ],
      TheThuyTinh: [
        { ten: "Trong", checkbox: false },
        { ten: "Đục", checkbox: false },
        { ten: "Vỡ", checkbox: false },
        { ten: "Di vật", checkbox: false },
        { ten: "Sa lệch", checkbox: false },
        { ten: "Ra tiền phòng", checkbox: false },
        { ten: "Vào buồng dịch kính", checkbox: false },
        { ten: "Viêm mủ", checkbox: false },
        { ten: "Đã đạt IOL", checkbox: false },
      ],
      DichKinh: [
        { ten: "Đục dịch kính ", checkbox: false },
        { ten: "Viêm mủ", checkbox: false },
        { ten: "Xuất huyết dịch kính", checkbox: false },
        { ten: "Tổ chức hóa", checkbox: false },
        { ten: "Bong dịch kính sau", checkbox: false },
        { ten: "Dị vật", checkbox: false },
      ],
      VongMac: [
        { ten: "Phù", checkbox: false },
        { ten: "Xuất huyết", checkbox: false },
        { ten: "Dị vật", checkbox: false },
      ],
      HocMat: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Bệnh lý", checkbox: false },
        { ten: "Dị vật", checkbox: false },
      ],
      VanNhan: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Bệnh lý", checkbox: false },
      ],
      NhanCau: [
        { ten: "Teo", checkbox: false },
        { ten: "Lồi", checkbox: false },
      ],
      MiMatTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Tụ Máu, sưng nề", checkbox: false },
        { ten: "Sụp mi", checkbox: false },
        { ten: "Độ", checkbox: false },
      ],
      RachMiTrai: [
        { ten: "Lớp", checkbox: false },
        { ten: "Toàn bộ chiều đầy", checkbox: false },
        { ten: "Bơ mi", checkbox: false },
        { ten: "Mất tổ chức", checkbox: false },
        { ten: "Chưa khâu", checkbox: false },
        { ten: "Đã khâu", checkbox: false },
      ],
      LeQuanTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Đứt lệ quản", checkbox: false },
        { ten: "1/3 ngoài", checkbox: false },
        { ten: "1/3 giữa", checkbox: false },
        { ten: "1/3 trong", checkbox: false },
        { ten: "Đứt 2 lệ quản", checkbox: false },
      ],
      KetMacTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Cương tụ", checkbox: false },
        { ten: "Xuất huyết", checkbox: false },
        { ten: "Rách KM", checkbox: false },
        { ten: "Thiếu máu", checkbox: false },
      ],
      GiacMacTrai: [
        { ten: "Trong", checkbox: false },
        { ten: "Phù", checkbox: false },
        { ten: "Sẹo", checkbox: false },
        { ten: "Di vật", checkbox: false },
      ],
      TuaGiacMacTrai: [
        { ten: "Tủa mới", checkbox: false },
        { ten: "Tủa cũ", checkbox: false },
        { ten: "Ngấm máu", checkbox: false },
        { ten: "Abces", checkbox: false },
        { ten: "Trợt", checkbox: false },
        { ten: "Loét", checkbox: false },
      ],
      RachGiacMacTrai: [
        { ten: "Rách gọn", checkbox: false },
        { ten: "Nham nhở", checkbox: false },
        { ten: "Mất tổ chức", checkbox: false },
        { ten: "Kựt tổ chức nội nhãn", checkbox: false },
        { ten: "Đã khâu", checkbox: false },
        { ten: "Đúng giải phẫu", checkbox: false },
        { ten: "Không đúng giải phẫu", checkbox: false },
      ],
      CungMacTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Giãn lồi", checkbox: false },
      ],
      RachCungMacTrai: [
        { ten: "Đã khâu", checkbox: false },
        { ten: "Chưa khâu", checkbox: false },
        { ten: "Kẹt tổ chức", checkbox: false },
      ],
      TienPhongTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Xẹp tiền phòng", checkbox: false },
        { ten: "Chất thể thuỷ tinh", checkbox: false },
        { ten: "Mủ", checkbox: false },
        { ten: "Xuất tiết", checkbox: false },
        { ten: "Xuất huyết ", checkbox: false },
        { ten: "Dị vật ", checkbox: false },
      ],
      MongMatTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Thoái hoá", checkbox: false },
        { ten: "Đứt chân mống mắt", checkbox: false },
        { ten: "Mất mống mắt", checkbox: false },
        { ten: "Thủng mống mắt", checkbox: false },
      ],
      DongTuTrai: [
        { ten: "Tròn", checkbox: false },
        { ten: "Méo", checkbox: false },
        { ten: "Dính", checkbox: false },
        { ten: "Giãn liệt", checkbox: false },
        { ten: "Không quan sát được", checkbox: false },
      ],
      TheThuyTinhTrai: [
        { ten: "Trong", checkbox: false },
        { ten: "Đục", checkbox: false },
        { ten: "Vỡ", checkbox: false },
        { ten: "Di vật", checkbox: false },
        { ten: "Sa lệch", checkbox: false },
        { ten: "Ra tiền phòng", checkbox: false },
        { ten: "Vào buồng dịch kính", checkbox: false },
        { ten: "Viêm mủ", checkbox: false },
        { ten: "Đã đạt IOL", checkbox: false },
      ],
      DichKinhTrai: [
        { ten: "Đục dịch kính ", checkbox: false },
        { ten: "Viêm mủ", checkbox: false },
        { ten: "Xuất huyết dịch kính", checkbox: false },
        { ten: "Tổ chức hóa", checkbox: false },
        { ten: "Bong dịch kính sau", checkbox: false },
        { ten: "Dị vật", checkbox: false },
      ],
      VongMacTrai: [
        { ten: "Phù", checkbox: false },
        { ten: "Xuất huyết", checkbox: false },
        { ten: "Dị vật", checkbox: false },
      ],
      HocMatTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Bệnh lý", checkbox: false },
        { ten: "Dị vật", checkbox: false },
      ],
      VanNhanTrai: [
        { ten: "Bình thường", checkbox: false },
        { ten: "Bệnh lý", checkbox: false },
      ],
      NhanCauTrai: [
        { ten: "Teo", checkbox: false },
        { ten: "Lồi", checkbox: false },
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
      data = await getSelectBox({ MaParent: "219" });
      this.MiMat = this.setCheckbox(this.form.miMatPhai, data.data);
      data = await getSelectBox({ MaParent: "219" });
      this.MiMatTrai = this.setCheckbox(this.form.miMatTrai, data.data);
      data = await getSelectBox({ MaParent: "220" });
      this.RachMi = this.setCheckbox(this.form.rachMiPhai, data.data);
      data = await getSelectBox({ MaParent: "220" });
      this.RachMiTrai = this.setCheckbox(this.form.rachMiTrai, data.data);
      data = await getSelectBox({ MaParent: "221" });
      this.LeQuan = this.setCheckbox(this.form.leQuanPhai, data.data);
      data = await getSelectBox({ MaParent: "221" });
      this.LeQuanTrai = this.setCheckbox(this.form.leQuanTrai, data.data);
      data = await getSelectBox({ MaParent: "222" });
      this.KetMac = this.setCheckbox(this.form.ketMacPhai, data.data);
      data = await getSelectBox({ MaParent: "222" });
      this.KetMacTrai = this.setCheckbox(this.form.ketMacTrai, data.data);
      data = await getSelectBox({ MaParent: "223" });
      this.GiacMac = this.setCheckbox(this.form.giacMacPhai, data.data);
      data = await getSelectBox({ MaParent: "223" });
      this.GiacMacTrai = this.setCheckbox(this.form.giacMacTrai, data.data);
      data = await getSelectBox({ MaParent: "224" });
      this.TuaGiacMac = this.setCheckbox(this.form.tuaMatSauPhai, data.data);
      data = await getSelectBox({ MaParent: "224" });
      this.TuaGiacMacTrai = this.setCheckbox(this.form.tuaMatSauTrai, data.data);
      data = await getSelectBox({ MaParent: "225" });
      this.RachGiacMac = this.setCheckbox(this.form.bHRachPhai, data.data);
      data = await getSelectBox({ MaParent: "225" });
      this.RachGiacMacTrai = this.setCheckbox(this.form.bHRachTrai, data.data);
      data = await getSelectBox({ MaParent: "226" });
      this.CungMac = this.setCheckbox(this.form.cungMacPhai, data.data);
      data = await getSelectBox({ MaParent: "226" });
      this.CungMacTrai = this.setCheckbox(this.form.cungMacTrai, data.data);
      data = await getSelectBox({ MaParent: "227" });
      this.RachCungMac = this.setCheckbox(this.form.rachCungMacPhai, data.data);
      data = await getSelectBox({ MaParent: "227" });
      this.RachCungMacTrai = this.setCheckbox(this.form.rachCungMacTrai, data.data);
      data = await getSelectBox({ MaParent: "228" });
      this.TienPhong = this.setCheckbox(this.form.tienPhongPhai, data.data);
      data = await getSelectBox({ MaParent: "228" });
      this.TienPhongTrai = this.setCheckbox(this.form.tienPhongTrai, data.data);
      data = await getSelectBox({ MaParent: "229" });
      this.MongMat = this.setCheckbox(this.form.mongMatPhai, data.data);
      data = await getSelectBox({ MaParent: "229" });
      this.MongMatTrai = this.setCheckbox(this.form.mongMatTrai, data.data);
      data = await getSelectBox({ MaParent: "230" });
      this.DongTu = this.setCheckbox(this.form.dongTu, data.data);
      data = await getSelectBox({ MaParent: "230" });
      this.DongTuTrai = this.setCheckbox(this.form.dongTuTrai, data.data);
      data = await getSelectBox({ MaParent: "231" });
      this.TheThuyTinh = this.setCheckbox(this.form.theThuyTinhPhai, data.data);
      data = await getSelectBox({ MaParent: "231" });
      this.TheThuyTinhTrai = this.setCheckbox(this.form.theThuyTinhTrai, data.data);
      data = await getSelectBox({ MaParent: "232" });
      this.DichKinh = this.setCheckbox(this.form.dichKinhPhai, data.data);
      data = await getSelectBox({ MaParent: "232" });
      this.DichKinhTrai = this.setCheckbox(this.form.dichKinhTrai, data.data);
      data = await getSelectBox({ MaParent: "233" });
      this.VongMac = this.setCheckbox(this.form.vongMacPhai, data.data);
      data = await getSelectBox({ MaParent: "233" });
      this.VongMacTrai = this.setCheckbox(this.form.vongMacTrai, data.data);
      data = await getSelectBox({ MaParent: "234" });
      this.HocMat = this.setCheckbox(this.form.hocMatPhai, data.data);
      data = await getSelectBox({ MaParent: "234" });
      this.HocMatTrai = this.setCheckbox(this.form.hocMatTrai, data.data);
      data = await getSelectBox({ MaParent: "235" });
      this.VanNhan = this.setCheckbox(this.form.vanNhanPhai, data.data);
      data = await getSelectBox({ MaParent: "235" });
      this.VanNhanTrai = this.setCheckbox(this.form.vanNhanTrai, data.data);
      data = await getSelectBox({ MaParent: "236" });
      this.NhanCau = this.setCheckbox(this.form.nhanCauPhai, data.data);
      data = await getSelectBox({ MaParent: "236" });
      this.NhanCauTrai = this.setCheckbox(this.form.nhanCauTrai, data.data);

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
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      console.log(ma);

      this.form.miMatPhai = ma;
    },
    setModelFormCheckboxRachMi(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.rachMiPhai = ma;
    },
    setModelFormCheckboxLeQuan(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.leQuanPhai = ma;
    },
    setModelFormCheckboxKetMac(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.ketMacPhai = ma;
    },
    setModelFormCheckboxGiacMac(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.giacMacPhai = ma;
    },
    setModelFormCheckboxTua(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.tuaMatSauPhai = ma;
    },
    setModelFormCheckboxRachGM(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.bHRachPhai = ma;
    },
    setModelFormCheckboxCungMac(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.cungMacPhai = ma;
    },
    setModelFormCheckboxRachCM(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.rachCungMacPhai = ma;
    },
    setModelFormCheckboxTienPhong(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.tienPhongPhai = ma;
    },
    setModelFormCheckboxMongMat(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.mongMatPhai = ma;
    },
    setModelFormCheckboxDongTu(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.dongTu = ma;
    },
    setModelFormCheckboxTTT(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.theThuyTinhPhai = ma;
    },
    setModelFormCheckboxDichKinh(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.dichKinhPhai = ma;
    },

    setModelFormCheckboxVongMac(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.vongMacPhai = ma;
    },
    setModelFormCheckboxHocMat(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.hocMatPhai = ma;
    },
    setModelFormCheckboxVanNhan(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.vanNhanPhai = ma;
    },

    setModelFormCheckboxNhanCau(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.nhanCauPhai = ma;
    },

    setModelFormCheckboxMiMatTrai(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.miMatTrai = ma;
    },
    setModelFormCheckboxRMTrai(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.rachMiTrai = ma;
    },
    setModelFormCheckboxLQTrai(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.leQuanTrai = ma;
    },
    setModelFormCheckboxKMTrai(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.ketMacTrai = ma;
    },

    setModelFormCheckboxGMTrai(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.giacMacTrai = ma;
    },
    setModelFormCheckboxTuaTrai(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.tuaMatSauTrai = ma;
    },
    setModelFormCheckboxRachGMTrai(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.bHRachTrai = ma;
    },
    setModelFormCheckboxCMTRai(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.cungMacTrai = ma;
    },

    setModelFormCheckboxRachCMTrai(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.rachCungMacTrai = ma;
    },

    setModelFormCheckboxTPTrai(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.tienPhongTrai = ma;
    },

    setModelFormCheckboxMongMatTrai(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.mongMatTrai = ma;
    },
    setModelFormCheckboxDTTrai(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.dongTuTrai = ma;
    },

    setModelFormCheckboxTTTTrai(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.theThuyTinhTrai = ma;
    },

    setModelFormCheckboxDKTrai(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.dichKinhTrai = ma;
    },
    setModelFormCheckboxVMTrai(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.vongMacTrai = ma;
    },
    setModelFormCheckboxHocMatTrai(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.hocMatTrai = ma;
    },

    setModelFormCheckboxVNTrai(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.vanNhanTrai = ma;
    },

    setModelFormCheckboxNCTrai(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach((item) => {
        if (item.checkbox) {
          ma = ma + item.ma + ",";
        }
      });
      this.form.nhanCauTrai = ma;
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
