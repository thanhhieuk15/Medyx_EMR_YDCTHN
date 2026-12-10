<template>
  <app-wrapper :idba="id">
    <div class="ma-5">
      <div class="d-flex justify-space-between align-flex-end mb-3">
        <div class="d-flex">
          <v-btn fab small color="primary" depressed outlined @click="goBack()">
            <v-icon dark> mdi-arrow-left </v-icon>
          </v-btn>
          <div class="ml-3">
            <div style="font-size: 20px; font-weight: bold">
              {{
                edit
                  ? "Cập nhật phiếu theo dõi chăm sóc bệnh nhân"
                  : "Thêm mới phiếu theo dõi chăm sóc bệnh nhân"
              }}
            </div>
            <i>(<span style="color: red; font-weight: bold">*</span>) : Mục bắt buộc</i>
          </div>
        </div>
        <div>
          <div class="d-flex">
            <v-btn color="primary" @click="submit('form')" small
              :disabled="edit ? disableActions.create : disableActions.modify">
              <v-icon small left> mdi-pencil </v-icon>{{ edit ? "Cập nhật" : "Thêm mới" }}
            </v-btn>
          </div>
        </div>
      </div>
      <v-progress-linear color="primary" rounded value="100" height="2"></v-progress-linear>
      <el-form :model="form" :rules="rules" ref="form" class="px-2">
        <v-row class="mt-0">
          <v-col v-if="edit" cols="12">
            <el-checkbox v-model="form.huy" :disabled="disableActions.modify || form.idhis">Đã hủy</el-checkbox>
          </v-col>
          <!-- <v-col xl="3" lg="4" md="6" class="padding-cols">
            <el-form-item label="Bệnh khoa điều trị (Mã bệnh - tên bệnh)" prop="maBenh">
              <el-input size="small" v-model="form.maBenh" disabled></el-input>
            </el-form-item>
          </v-col> -->
          <!-- <v-col xl="12" lg="12" md="12" class="padding-cols">
            <el-form-item label="Chẩn đoán">
              <el-input size="small" v-model="form.diUngMota"></el-input>
            </el-form-item>
          </v-col> -->
          <v-row>
            <v-col xl="12" lg="12" md="12" class="padding-cols">
              <el-form-item label="Chẩn đoán 1" class="textStyle">
                <el-input size="small" v-model="form.cD1"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="6">
              <v-col xl="4" lg="4" md="4" class="padding-cols">
                <el-form-item label="Mục tiêu 1">
                  <el-radio-group style="width: 100%" size="small" v-model="form.hoHapSloxy">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col xl="8" lg="8" md="8" class="padding-cols">
                <el-form-item label="Mục tiêu 1">
                  <el-input size="small" v-model="form.phuTinhChat"></el-input>
                </el-form-item>
              </v-col>
            </v-col>
            <v-col cols="6">
              <v-col xl="4" lg="4" md="4" class="padding-cols">
                <el-form-item label=" Mục tiêu 2">
                  <el-radio-group style="width: 100%" size="small" v-model="form.soLanTieuChay">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col xl="8" lg="8" md="8" class="padding-cols">
                <el-form-item label="Mục tiêu 2">
                  <el-input size="small" v-model="form.mauSacTieuChay"></el-input>
                </el-form-item>
              </v-col>
            </v-col>
            <v-col xl="12" lg="12" md="12" class="padding-cols">
              <el-form-item label="Chẩn đoán 2" class="textStyle">
                <el-input size="small" v-model="form.cD2"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="6">
              <v-col xl="4" lg="4" md="4" class="padding-cols">
                <el-form-item label="Mục tiêu 1">
                  <el-radio-group style="width: 100%" size="small" v-model="form.tieuTienSoLuong">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col xl="8" lg="8" md="8" class="padding-cols">
                <el-form-item label="Mục tiêu 1">
                  <el-input size="small" v-model="form.tamThanKinhKhac"></el-input>
                </el-form-item>
              </v-col>
            </v-col>
            <v-col cols="6">
              <v-col xl="4" lg="4" md="4" class="padding-cols">
                <el-form-item label="Mục tiêu 2">
                  <el-radio-group style="width: 100%" size="small" v-model="form.nguThoiGian">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col xl="8" lg="8" md="8" class="padding-cols">
                <el-form-item label="Mục tiêu 2">
                  <el-input size="small" v-model="form.vetThuongViTri"></el-input>
                </el-form-item>
              </v-col>
            </v-col>
            <v-col xl="12" lg="12" md="12" class="padding-cols">
              <el-form-item label="Chẩn đoán 3" class="textStyle">
                <el-input size="small" v-model="form.cD3"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="6">
              <v-col xl="4" lg="4" md="4" class="padding-cols">
                <el-form-item label="Mục tiêu 1">
                  <el-radio-group style="width: 100%" size="small" v-model="form.huongDanNoiQuy">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col xl="8" lg="8" md="8" class="padding-cols">
                <el-form-item label="Mục tiêu 1">
                  <el-input size="small" v-model="form.nhanDinhKhac"></el-input>
                </el-form-item>
              </v-col>
            </v-col>
            <v-col cols="6">
              <v-col xl="4" lg="4" md="4" class="padding-cols">
                <el-form-item label="Mục tiêu 2">
                  <el-radio-group style="width: 100%" size="small" v-model="form.theoDoiDhst">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col xl="8" lg="8" md="8" class="padding-cols">
                <el-form-item label="Mục tiêu 2">
                  <el-input size="small" v-model="form.veSinhCaNhan"></el-input>
                </el-form-item>
              </v-col>
            </v-col>
            <v-col xl="12" lg="12" md="12" class="padding-cols">
              <el-form-item label="Chẩn đoán 4" class="textStyle">
                <el-input size="small" v-model="form.cD4"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="6">
              <v-col xl="4" lg="4" md="4" class="padding-cols">
                <el-form-item label="Mục tiêu 1">
                  <el-radio-group style="width: 100%" size="small" v-model="form.khiDungTanSo">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col xl="8" lg="8" md="8" class="padding-cols">
                <el-form-item label="Mục tiêu 1">
                  <el-input size="small" v-model="form.thuThuatDy"></el-input>
                </el-form-item>
              </v-col>
            </v-col>
            <v-col cols="6">
              <v-col xl="4" lg="4" md="4" class="padding-cols">
                <el-form-item label="Mục tiêu 2">
                  <el-radio-group style="width: 100%" size="small" v-model="form.testDhmmSoLan">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col xl="8" lg="8" md="8" class="padding-cols">
                <el-form-item label="Mục tiêu 2">
                  <el-input size="small" v-model="form.thuThuatDyVltl"></el-input>
                </el-form-item>
              </v-col>
            </v-col>
            <v-col xl="12" lg="12" md="12" class="padding-cols">
              <el-form-item label="Chẩn đoán 5" class="textStyle">
                <el-input size="small" v-model="form.cD5"></el-input>
              </el-form-item>
            </v-col>
            <v-col cols="6">
              <v-col xl="4" lg="4" md="4" class="padding-cols">
                <el-form-item label="Mục tiêu 1">
                  <el-radio-group style="width: 100%" size="small" v-model="form.mucTieu1">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col xl="8" lg="8" md="8" class="padding-cols">
                <el-form-item label="Mục tiêu 1">
                  <el-input size="small" v-model="form.thuThuatDyThuoc"></el-input>
                </el-form-item>
              </v-col>
            </v-col>
            <v-col cols="6">
              <v-col xl="4" lg="4" md="4" class="padding-cols">
                <el-form-item label="Mục tiêu 2">
                  <el-radio-group style="width: 100%" size="small" v-model="form.mucTieu2">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col xl="8" lg="8" md="8" class="padding-cols">
                <el-form-item label="Mục tiêu 2">
                  <el-input size="small" v-model="form.thuThuatTayY"></el-input>
                </el-form-item>
              </v-col>
            </v-col>
          </v-row>

          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Khoa chăm sóc">
              <base-select-async v-model="form.sttkhoa" placeholder="Tìm kiếm theo stt khoa điều trị"
                @get-item="getItemKhoaChamSoc" :label="(item) => `${item.maKhoa} - ${item.khoa.tenKhoa}`" keyValue="stt"
                :apiFunc="getKhoaDieuTri" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Ngày vào khoa">
              <el-date-picker size="small" style="width: 100%" v-model="ngayVaoKhoa" type="datetime" disabled
                format="dd/MM/yyyy HH:mm" value-format="yyyy-MM-ddTHH:mm:ss">
              </el-date-picker>
            </el-form-item>
          </v-col>

          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Ngày tháng">
              <el-date-picker type="datetime" value-format="yyyy-MM-ddTHH:mm:ss" format="dd/MM/yyyy HH:mm"
                v-model="form.ngayChamSocBd" size="small" style="width: 100%"></el-date-picker>
            </el-form-item>
          </v-col>
          <!-- <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Ngày kết thúc chăm sóc">
              <el-date-picker
                type="datetime"
                value-format="yyyy-MM-ddTHH:mm:ss"
                format="dd/MM/yyyy HH:mm"
                v-model="form.ngayChamSocKt"
                size="small"
                style="width: 100%"
              ></el-date-picker>
            </el-form-item>
          </v-col> -->
          <!-- <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Ngày chăm sóc thứ">
              <el-input-number
                style="width: 100%"
                v-model="form.ngayChamSocLan"
                :min="1"
                size="small"
              >
              </el-input-number>
            </el-form-item>
          </v-col> -->
          <!-- <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Ngày giờ chăm sóc" prop="ngayChamSoc">
              <el-date-picker
                type="datetime"
                value-format="yyyy-MM-ddTHH:mm:ss"
                format="dd/MM/yyyy HH:mm"
                v-model="form.ngayChamSoc"
                size="small"
                style="width: 100%"
              ></el-date-picker>
            </el-form-item>
          </v-col> -->
          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Tên Điều dưỡng thực hiện" prop="dieuDuong">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.dieuDuong"
                :label="(item) => `${item.hoTen}`" keyValue="maNv" :apiFunc="getNhanVien" style="width: 100%"
                size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Tiền sử dị ứng">
              <el-radio-group style="width: 100%" v-model="form.diUng">
                <el-radio :label="1">Có</el-radio>
                <el-radio :label="2">Không</el-radio>
              </el-radio-group>
            </el-form-item>
          </v-col>
          <v-col xl="6" lg="4" md="4" class="padding-cols">
            <el-form-item label="Dị ứng với">
              <el-input size="small" v-model="form.diUngMota"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="6" lg="4" md="4" class="padding-cols">
            <el-form-item label="tiền sử bệnh">
              <el-input size="small" v-model="form.tienSuGiaDinh"></el-input>
            </el-form-item>
          </v-col>

          <v-col xl="3" lg="4" md="4" class="padding-cols">
            <el-form-item label="Cấp chăm sóc">
              <el-select size="small" style="width: 100%" v-model="form.capCs" @change="changeCapCs">
                <el-option v-for="item in checkBoxData.CapCS" :key="item.ma" :label="item.ten" :value="item.ma">
                </el-option>
              </el-select>
            </el-form-item>
          </v-col>
          <v-col xl="2" lg="4" md="4" class="padding-cols">
            <el-form-item label="Mạch (nhịp/phút)">
              <el-input size="small" type="number" controls-position="right" v-model="form.mach"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="2" lg="4" md="4" class="padding-cols">
            <el-form-item label="Nhiệt độ (℃)" prop="nhietDo">
              <el-input size="small" v-model="form.nhietDo" type="number" step="0.1" controls-position="right">
              </el-input>
            </el-form-item>
          </v-col>
          <v-col xl="2" lg="3" md="3" class="padding-cols">
            <el-form-item label="Huyết áp (mmHg)">
              <el-input size="small" v-model="form.huyetAp"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="2" lg="3" md="3" class="padding-cols">
            <el-form-item label="Cân nặng (Kg)">
              <el-input size="small" type="number" :min="0" controls-position="right" step="0.1" v-model="form.canNang">
              </el-input>
            </el-form-item>
          </v-col>
          <v-col xl="2" lg="3" md="3" class="padding-cols">
            <el-form-item label="Nhịp thở (lần/phút)">
              <el-input size="small" type="number" controls-position="right" v-model="form.nhipTho">
              </el-input>
            </el-form-item>
          </v-col>
          <v-col xl="2" lg="3" md="3" class="padding-cols">
            <el-form-item label="SpO2">
              <el-input size="small" type="number" controls-position="right" step="0.1" v-model="form.spO2"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="2" lg="3" md="3" class="padding-cols">
            <el-form-item label="chiều cao">
              <el-input type="number" size="small" :min="0" :step="0.01" v-model="form.chieuCao"></el-input>
            </el-form-item>
          </v-col>

          <!-- <v-col xl="3" lg="3" md="4" class="padding-cols">
            <el-form-item label="Vị trí phù">
              <el-input size="small" v-model="form.phuVitri"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="3" lg="3" md="4" class="padding-cols">
            <el-form-item label="Tính chất phù">
              <el-input size="small" v-model="form.phuTinhChat"></el-input>
            </el-form-item>
          </v-col> -->

          <v-col xl="12" lg="12" md="12" class="padding-cols">
            <el-form-item label="Toàn thân" class="textStyle"> </el-form-item>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="daNiemMac" :items="getDanhMucChamSoc('DaNiemMac')" item-text="ten" item-value="ma"
              label="Da niêm mạc" multiple chips @change="setModelCheckBoxChamSoc('daNiemMac')"></v-combobox>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="dienBien" :items="getDanhMucChamSoc('TriGiac')" item-text="ten" item-value="ma"
              label="Tri giác/G" multiple chips @change="setModelCheckBoxChamSoc('dienBien')"></v-combobox>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="ylenh" :items="getDanhMucChamSoc('TheTrang')" item-text="ten" item-value="ma"
              label="Thể trạng" multiple chips @change="setModelCheckBoxChamSoc('ylenh')"></v-combobox>
          </v-col>

          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="phu" :items="getDanhMucChamSoc('Phu')" item-text="ten" item-value="ma" label="Phù"
              multiple chips @change="setModelCheckBoxChamSoc('phu')"></v-combobox>
          </v-col>
          <v-col xl="12" lg="12" md="12" class="padding-cols">
            <el-form-item label="Tuần hoàn" class="textStyle"> </el-form-item>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="phuVitri" :items="getDanhMucChamSoc('TinhChatMach')" item-text="ten" item-value="ma"
              label="Tính chất mạch" multiple chips @change="setModelCheckBoxChamSoc('phuVitri')"></v-combobox>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="tuanHoanTchatDauNguc" :items="getDanhMucChamSoc('DauNguc')" item-text="ten"
              item-value="ma" label="Đau ngực" multiple chips
              @change="setModelCheckBoxChamSoc('tuanHoanTchatDauNguc')"></v-combobox>
          </v-col>
          <v-col xl="12" lg="12" md="12" class="padding-cols">
            <el-form-item label="Hô hấp" class="textStyle"> </el-form-item>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="tuanHoan" :items="getDanhMucChamSoc('KieuTho')" item-text="ten" item-value="ma"
              label="Kiểu thở" multiple chips @change="setModelCheckBoxChamSoc('tuanHoan')"></v-combobox>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="hoHap" :items="getDanhMucChamSoc('Ho')" item-text="ten" item-value="ma" label="Ho"
              multiple chips @change="setModelCheckBoxChamSoc('hoHap')"></v-combobox>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="hoHapTchatDom" :items="getDanhMucChamSoc('Dom')" item-text="ten" item-value="ma"
              label="Đờm" multiple chips @change="setModelCheckBoxChamSoc('hoHapTchatDom')"></v-combobox>
          </v-col>
          <v-col xl="12" lg="12" md="12" class="padding-cols">
            <el-form-item label="Dinh dưỡng" class="textStyle"> </el-form-item>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="hoHapDanLuu" :items="getDanhMucChamSoc('TinhTrang')" item-text="ten" item-value="ma"
              label="Tình trạng" multiple chips @change="setModelCheckBoxChamSoc('hoHapDanLuu')"></v-combobox>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="tieuHoa" :items="getDanhMucChamSoc('CheDoAn')" item-text="ten" item-value="ma"
              label="Chế độ ăn" multiple chips @change="setModelCheckBoxChamSoc('tieuHoa')"></v-combobox>
          </v-col>
          <v-col xl="12" lg="12" md="12" class="padding-cols">
            <el-form-item label="Bài tiết" class="textStyle"> </el-form-item>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="daiTien" :items="getDanhMucChamSoc('DaiTien')" item-text="ten" item-value="ma"
              label="Đại tiện" multiple chips @change="setModelCheckBoxChamSoc('daiTien')"></v-combobox>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="tieuTien" :items="getDanhMucChamSoc('TieuTien')" item-text="ten" item-value="ma"
              label="Tiểu tiện" multiple chips @change="setModelCheckBoxChamSoc('tieuTien')"></v-combobox>
          </v-col>
          <coQuanKhac :stt="stt" :id="id"/>

          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="veSinhThanThe" :items="getDanhMucChamSoc('VSCN')" item-text="ten" item-value="ma"
              label="VSCN" multiple chips @change="setModelCheckBoxChamSoc('veSinhThanThe')"></v-combobox>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="ngu" :items="getDanhMucChamSoc('GiacNgu')" item-text="ten" item-value="ma"
              label="Giấc ngủ" multiple chips @change="setModelCheckBoxChamSoc('ngu')"></v-combobox>
          </v-col>
          <!-- <v-col
            v-if="capChamSoc == MA_CAP_II || capChamSoc == MA_CAP_III"
            xl="12"
            lg="12"
            md="12"
            class="padding-cols"
          >
            <el-form-item label="Thận, tiết niệu">
              <br />
              <el-checkbox
                class="width-checkbox"
                @change="setModelCheckBox"
                size="small"
                v-for="(item, index) in checkBoxData.TietNieuCSCapII"
                :key="index"
                v-model="item.checkbox"
              >
                {{ item.ten }}
              </el-checkbox>
            </el-form-item>
          </v-col> -->
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="tamThanKinh" :items="getDanhMucChamSoc('TinhThan')" item-text="ten" item-value="ma"
              label="Tinh thần" multiple chips @change="setModelCheckBoxChamSoc('tamThanKinh')"></v-combobox>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="vanDong" :items="getDanhMucChamSoc('VanDongPHCN')" item-text="ten" item-value="ma"
              label="Vận động, PHCN" multiple chips @change="setModelCheckBoxChamSoc('vanDong')"></v-combobox>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="vanDongTchatLiet" :items="getDanhMucChamSoc('NhuCauGDSK')" item-text="ten"
              item-value="ma" label="Nhu cầu GDSK" multiple chips
              @change="setModelCheckBoxChamSoc('vanDongTchatLiet')"></v-combobox>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="coXuongKhop" :items="getDanhMucChamSoc('NguyCoNga')" item-text="ten" item-value="ma"
              label="Nguy cơ ngã (Morse)" multiple chips @change="setModelCheckBoxChamSoc('coXuongKhop')"></v-combobox>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="vetThuong" :items="getDanhMucChamSoc('LoetDoTyDe')" item-text="ten" item-value="ma"
              label="Loét do tỳ đè (Braden)" multiple chips @change="setModelCheckBoxChamSoc('vetThuong')"></v-combobox>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="vetThuongKhac" :items="getDanhMucChamSoc('ViemTinhMach')" item-text="ten"
              item-value="ma" label="Viêm tĩnh mạch (Vipcore)" multiple chips
              @change="setModelCheckBoxChamSoc('vetThuongKhac')"></v-combobox>
          </v-col>
          <v-col xl="12" lg="12" md="12" class="padding-cols">
            <el-form-item label="Can thiệp điều dưỡng" class="textStyle"> </el-form-item>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="thuoc" :items="getDanhMucChamSoc('TCLS')" item-text="ten" item-value="ma"
              label="Thực hiện theo y lênh thuốc và CLS" multiple chips
              @change="setModelCheckBoxChamSoc('thuoc')"></v-combobox>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="chanDoanChamSoc" :items="getDanhMucChamSoc('CSCK')" item-text="ten" item-value="ma"
              label="Chăm sóc điều dưỡng" multiple chips
              @change="setModelCheckBoxChamSoc('chanDoanChamSoc')"></v-combobox>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="gdsk" :items="getDanhMucChamSoc('HD')" item-text="ten" item-value="ma"
              label="Tư vấn giáo dục sức khỏe" multiple chips @change="setModelCheckBoxChamSoc('gdsk')"></v-combobox>
          </v-col>
          <v-col xl="6" lg="6" md="6" class="padding-cols">
            <v-combobox v-model="thayBangViTriThay" :items="getDanhMucChamSoc('B')" item-text="ten" item-value="ma"
              label="Bàn giao" multiple chips @change="setModelCheckBoxChamSoc('thayBangViTriThay')"></v-combobox>
          </v-col>
        </v-row>
        <v-row v-if="edit">
          <v-col cols="12" class="pt-4">
            <div style="height: 450px; border: 1px solid #d5dbdb" class="pa-3">
              <div style="font-size: 14px; font-weight: bold">
                <v-icon>mdi-attachment</v-icon>
                Tệp đính kèm
              </div>
              <div>
                <div class="mt-4">
                  <input name="file" ref="upload-image" style="display: none" type="file" :multiple="!edit"
                    @change="handleUpload($event)" />
                  <v-tooltip bottom v-if="tienTrinhUpload == 0 || tienTrinhUpload == 100">
                    <template v-slot:activator="{ on, attrs }">
                      <div class="box-file d-flex align-center justify-center flex-column" v-bind="attrs" v-on="on"
                        @click="clickUpload" v-if="!loading">
                        <v-icon large color="#8c939d"> mdi-upload </v-icon>
                        <div style="font-size: 12px" class="mt-1">Tải lên tập tin</div>
                      </div>
                      <div class="box-file d-flex align-center justify-center mr-6 ml-2" v-bind="attrs" v-on="on"
                        v-else>
                        <v-progress-circular :rotate="-90" :size="50" :width="15" :value="tienTrinhUpload"
                          color="primary">
                          {{ tienTrinhUpload }}
                        </v-progress-circular>
                      </div>
                    </template>
                    <span>{{ !loading ? "Thêm tập tin" : "Đang tải lên..." }}</span>
                  </v-tooltip>
                </div>
                <div>
                  <div class="mb-2 mt-4">Danh sách file phi cấu trúc:</div>
                  <div v-if="files && files.length > 0" style="height: 250px; overflow-y: scroll">
                    <div v-for="(item, index) in files" :key="index" class="pl-3">
                      <div class="files" v-if="!item.huy">
                        <div class="d-flex align-center">
                          <div>{{ index + 1 }}</div>
                          <v-icon small class="mr-3 ml-3">mdi-file</v-icon>
                          <div style="width: 250px; overflow: hidden; font-size: 13px">
                            {{ item.name }}
                          </div>
                        </div>
                        <div class="d-flex align-center">
                          <v-tooltip bottom class="mr-4">
                            <template v-slot:activator="{ on, attrs }">
                              <i style="padding-right: 10px" color="rgba(0, 0, 0, 0.54)" dark v-bind="attrs" v-on="on"
                                @click="getDownloadFile(item.idba, item.stt, item.name)" class="el-icon-download">
                              </i>
                            </template>
                            <span>Tải xuống</span>
                          </v-tooltip>
                          <v-tooltip bottom class="mr-4">
                            <template v-slot:activator="{ on, attrs }">
                              <template>
                                <el-popconfirm title="Bạn có chắc muốn xóa không?" @confirm="removeFile(index, item)">
                                  <i slot="reference" size="medium" class="el-icon-close">
                                  </i>
                                </el-popconfirm>
                              </template>
                            </template>
                            <span>Hủy</span>
                          </v-tooltip>
                        </div>
                      </div>
                      <div class="files d-flex" v-else>
                        <div class="d-flex align-center" style="flex: 1">
                          <div>{{ index + 1 }}</div>
                          <v-icon class="mr-3 ml-3" small>mdi-file</v-icon>
                          <div style="
                              max-width: 250px;
                              overflow: hidden;
                              text-decoration: line-through;
                            ">
                            {{ item.name }}
                          </div>
                        </div>
                        <div>
                          <v-chip class="ma-2" color="red" text-color="white" small>
                            Đã hủy
                          </v-chip>
                        </div>
                      </div>
                      <div style="
                          border-bottom: 0.5px solid #d9d9d9;
                          width: 100%;
                          height: 0px;
                        "></div>
                    </div>
                  </div>
                  <div v-else style="height: 160px" class="d-flex align-center justify-center">
                    <div>
                      <v-icon large color="#8c939d" class="d-flex align-center justify-center mb-2">
                        mdi-file-find</v-icon>
                      <div style="font-size: 12px">Không có tệp đính kèm</div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </v-col>
        </v-row>
      </el-form>
    </div>
  </app-wrapper>
</template>
<script>
import * as apiNhanVien from "@/api/nhan-vien.js";
import * as apiKhoa from "@/api/khoa.js";
import * as apiKhoaDT from "@/api/khoa-dieu-tri.js";
import * as apiBenhTat from "@/api/benh-tat";
import {
  form,
  dataChecBox,
  danhMucCheckBox,
  dataCheckBoxAsyn,
  MA_CAP_I,
  MA_CAP_II,
  MA_CAP_III,
} from "./helperData.js";
import { getSelectBox } from "@/api/danh-muc.js";
import * as apiChamSoc from "@/api/benh-an-phieu-cham-soc.js";
import coQuanKhac from "./coQuanKhac.vue";
import {
  uploadFile,
  getListFile,
  downloadFile,
  deleteFile,
} from "@/api/file-phi-cau-truc.js";
import { saveAs } from "file-saver";
import { getDichVu, getSelectBoxChamSoc } from "@/api/danh-muc";

export default {
  components: {
    coQuanKhac,
  },
  props: {
    id: {
      type: Number,
    },
    stt: {
      type: Number,
    },
    permission: {
      type: Array,
      default: () => [],
    },
  },
  data(vm) {
    return {
      disableActions: {
        modify: !vm.permission.find(
          (e) => e.ActionDetailsName == "/HSBA/TheoDoiVaChamSoc/modify"
        ),
        create: !vm.permission.find(
          (e) => e.ActionDetailsName == "/HSBA/TheoDoiVaChamSoc/create"
        ),
        export: !vm.permission.find(
          (e) => e.ActionDetailsName == "/HSBA/TheoDoiVaChamSoc/export"
        ),
      },
      visible: false,
      tienTrinhUpload: 0,
      loading: false,
      files: null,
      ngayVaoKhoa: null,
      edit: false,
      daNiemMac: null,
      dienBien: null,
      ylenh: null,
      phu: null,
      phuVitri: null,
      tuanHoanTchatDauNguc: null,
      tuanHoan: null,
      hoHap: null,
      hoHapTchatDom: null,
      hoHapDanLuu: null,
      tieuHoa: null,
      daiTien: null,
      tieuTien: null,
      veSinhThanThe: null,
      ngu: null,
      tamThanKinh: null,
      vanDong: null,
      vanDong: null,
      coXuongKhop: null,
      vetThuong: null,
      vetThuongKhac: null,
      thuoc: null,
      chanDoanChamSoc: null,
      gdsk: null,
      thayBangViTriThay: null,
      form,
      dialogVisible: false,
      formDataBa: null,
      capChamSoc: MA_CAP_I,
      danhMucMap: {},
      rules: {
        sttkhoa: [{ required: true, message: "Phải chọn khoa", trigger: "change" }],
        maKhoaThucHien: [
          { required: true, message: "Phải chọn khoa", trigger: "change" },
        ],
        ketLuan: [{ required: true, message: "Mục phải điền", trigger: "change" }],
      },
      checkBoxData: {
        ...dataCheckBoxAsyn,
        ...dataChecBox,
      },
      rules: {
        thayBangViTriThay: [
          { required: true, message: "Mục bắt buộc", trigger: "change" },
        ],
        dieuDuong: [{ required: true, message: "Mục bắt buộc", trigger: "change" }],
        maBenh: [{ required: true, message: "Mục bắt buộc", trigger: "change" }],
        ngayChamSoc: [{ required: true, message: "Mục bắt buộc", trigger: "change" }],
       
        nhietDo: [{ required: true, message: "Mục bắt buộc", trigger: "change" }],
        // huyetAp: [
        //   { required: true, message: 'Mục bắt buộc', trigger: 'change' },
        // ],
        // nhipTho: [
        //   { required: true, message: 'Mục bắt buộc', trigger: 'change' },
        // ],
      },
    };
  },
  computed: {
    MA_CAP_I() {
      return MA_CAP_I;
    },
    MA_CAP_II() {
      return MA_CAP_II;
    },
    MA_CAP_III() {
      return MA_CAP_III;
    },
  },
  created() {
    this.edit = this.stt ? true : false;
  },
  watch: {},
  mounted() {
    if (this.edit) {
      this.getDsFile();
      this.getData();
    } else {
      this.getDanhMuc();
    }
    this.getDanhMucChamSocs();
    this.getBenhKhoaDieuTri();
  },
  methods: {
    changeCapCs() {
      this.capChamSoc = this.form.capCs;
    },
    setModelCheckBox() {
      danhMucCheckBox.forEach((el) => {
        this.form[el.model] = "";
        this.checkBoxData[el.tenParent].forEach((it) => {
          if (it.checkbox) {
            this.form[el.model] = this.form[el.model] + "," + it.ma;

          
          }
        });
        this.form.phu = "";
        this.checkBoxData.phu.forEach((it) => {
          if (it.checkbox) {
            this.form.phu = this.form.phu + "," + it.ma;
          }
        });
        this.form.ythuc = "";
        this.checkBoxData.YThucCSCapI.forEach((it) => {
          if (it.checkbox) {
            this.form.ythuc = this.form.ythuc + "," + it.ma;
          }
        });
        this.checkBoxData.YThucCSCapII.forEach((it) => {
          if (it.checkbox) {
            this.form.ythuc = this.form.ythuc + "," + it.ma;
          }
        });
      });
    },
    setModelCheckBoxChamSoc(fieldName) {
      if (Array.isArray(this[fieldName]) && this[fieldName].length > 0) {
        let ma = "";
        this[fieldName].forEach((item) => {
          ma = ma + item.ma + ",";
        });
        this.form[fieldName] = ma;
      } else {
        this.form[fieldName] = "";
      }
    },
    async getDanhMuc() {
      let arrPromis = [];
      danhMucCheckBox.forEach((item) => {
        arrPromis.push(getSelectBox({ MaParent: item.maParent }));
      }),
        Promise.all(arrPromis).then((values) => {
          danhMucCheckBox.forEach((item, index) => {
            this.checkBoxData[item.tenParent] = this.setCheckbox(
              this.form[item.model],
              values[index].data
            );
          });
        });
    },
    async getDanhMucChamSocs() {
      const arrPromises = danhMucCheckBox.map(async (item) => {
        const res = await getSelectBoxChamSoc({ MaParent: item.maParent });
        const data = res.data || [];
        // Lưu vào map
        this.$set(this.danhMucMap, item.maParent, data);
        // Đồng thời chuyển string → array object hiển thị lên combobox
        const str = this.form[item.model];
        if (str) {
          let maArr = str.split(",");
          maArr = maArr.map((item) => (item = item.trim()));
          this[item.model] = maArr
            .map((ma) => {
              const found = data.find((d) => d.ma === ma);
              return found ? { ma: found.ma, ten: found.ten } : null;
            })
            .filter(Boolean);
        } else {
          this[item.model] = [];
        }
        return true;
        // return {
        //   key: item.maParent,
        //   data: res.data || [],
        // };
      });
      await Promise.all(arrPromises);
      // const results = await Promise.all(arrPromises);
      // results.forEach((result) => {
      //   this.$set(this.danhMucMap, result.key, result.data);
      // });
    },

    setCheckbox(model, checkBoxArray) {
      if (model) {
        model = model.trim();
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
      return checkBoxArray.map((el) => {
        el.checkbox = false;
        return el;
      });
    },

    goBack() {
      window.location = "/HSBADS/ThongTinTheoDoiVaChamSocNguoiBenh/" + this.id;
    },
    clickUpload() {
      this.$refs["upload-image"].click();
    },
    clickUploadImage(item) {
      this.$refs[`upload-image-${item}`][0].click();
    },
    resetForm() {
      const id = window.location.href.split("/").at(-1);
    },
    async getBenhKhoaDieuTri(params) {
      let data = await apiKhoaDT.index(this.id, params);
      let khoaDt = data.data.find((el) => el.stt == 1);
      this.form.maBenh =
        khoaDt && khoaDt.benhChinh
          ? `${khoaDt.benhChinh.maBenh} - ${khoaDt.benhChinh.tenBenh}`
          : null;
    },
    async getBenhTat(params) {
      return await apiBenhTat.index(params);
    },
    getItemKhoaChamSoc(item) {
      this.ngayVaoKhoa = item.ngayVaoKhoa;
    },
    async getNhanVien(params) {
      return await apiNhanVien.index(params);
    },
    async getKhoa(params) {
      return await apiKhoa.index(params);
    },
    async getKhoaDieuTri(params) {
      return await apiKhoaDT.index(this.id, params);
    },
    async getDSDichVu(params) {
      return await getDichVu({ ...params, MaChungLoai: 4 });
    },
    getDanhMucChamSoc(maParent) {
      return this.danhMucMap[maParent] || [];
      //return await getSelectBoxChamSoc(params);
    },
    submit(formName) {
      this.$refs[formName].validate((valid) => {
        if (valid) {
          if (this.edit) {
            this.updateData();
          } else this.addData();
        } else {
          console.log("error submit!!");
          return false;
        }
      });
    },
    async updateData() {
      try {
        await apiChamSoc.updatePhieuChamSoc(this.id, this.stt, this.form);
        this.$message({
          message: "Cập nhật thành công.",
          type: "success",
        });
        this.getData();
      } catch {
        console.log(error);
        this.$message({
          message: "Cập nhật không thành công",
          type: "error",
        });
      }
    },
    methods: {
      // Hàm xử lý dữ liệu trước khi gửi lên server
    },

    async addData() {
      this.form.idba = this.id;
      try {
        await apiChamSoc.addPhieuChamSoc(this.form);
        this.$message({
          message: "Thêm mới thành công.",
          type: "success",
        });
        this.goBack();
      } catch (error) { }
    },
    async getDsFile() {
      let data = await getListFile({
        idba: this.id,
        loaiTaiLieu: 19,
        sttDv: this.stt,
      });
      this.files = data.data;
      this.files.forEach((item) => {
        item.name = item.taiLiieuDinhKem?.split("\\").at(-1) || '';

      });
    },
    async handleUpload(e) {
      this.tienTrinhUpload = 0;
      var isValidate = true;
      let files = e.target.files;
      if (this.edit) {
        this.loading = true;
        var isValidate = true;
        let data = new FormData();
        if (this.file) {
          return;
        }
        data.append("file", files[0]);
        data.append("idba", this.id);
        data.append("loaiTaiLieu", 19);
        data.append("sttDv", this.stt);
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
      } else {
        this.files = this.files ? this.files : [];
        for (let el of files) {
          this.files.push(el);
        }
      }
      this.$refs["upload-image"].value = null;
    },
    async removeFile(index, item) {
      if (!this.edit) {
        this.files.splice(index, 1);
      } else {
        var loaiTaiLieu = 19;
        await deleteFile(item.idba, item.stt, loaiTaiLieu);
        this.getDsFile();
      }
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
    async getData() {
      let data = await apiChamSoc.chiTietPhieuChamSoc(this.id, this.stt);
      for (let key in this.form) {
        if (data && data.data && data.data.hasOwnProperty(key)) {
          this.form[key] = data.data[key];
        }
      }
      this.form.dieuDuong = data.data.dieuDuong.maNv;
      this.getDanhMuc();
      this.getDanhMucChamSocs();
      data = await apiKhoaDT.index(this.id);
      data.data.forEach((item) => {
        if (this.form.sttkhoa == item.stt) {
          this.ngayVaoKhoa = item.ngayVaoKhoa;
        }
      });
    },
  },
};
</script>
<style>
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
  width: 100%;
  height: 90px;
}

.box-file:hover {
  border: 2px dashed #2874a6;
}

.padding-cols {
  padding-bottom: 0px !important;
  padding-top: 0px !important;
}

label {
  margin-bottom: -8px !important;
}

.el-form-item {
  margin-bottom: 0px !important;
}

.el-form-item__label {
  font-size: 13px;
}

.el-form-item__content {
  line-height: 35px;
}

.el-dialog__body {
  padding-top: 0px;
}

.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}

.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}

.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 178px;
  height: 178px;
  line-height: 178px;
  text-align: center;
}

.image-ba {
  width: 178px;
  height: 178px;
  display: block;
}

.el-upload__input {
  display: none !important;
}

.el-checkbox__label {
  font-weight: 400;
}

.el-radio__label {
  font-weight: 400;
}

.width-checkbox {
  width: 100px;
}

.width-checkbox-long {
  width: 170px;
}

.textStyle>.el-form-item__label {
  font-weight: bold;
  font-size: 16px;
  /* color: black; */
}
</style>
