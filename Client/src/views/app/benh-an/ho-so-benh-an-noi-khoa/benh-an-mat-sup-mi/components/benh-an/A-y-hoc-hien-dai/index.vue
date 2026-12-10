<template>
  <div>
    <el-form :model="form" :rules="rules" ref="form">
      <v-row>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="I. Lý do vào viện">
            <el-checkbox @change="setModelFormCheckboxLyDoVV(NhucMat)" v-for="(item, index) in NhucMat" :key="index"
              v-model="item.checkbox">{{ item.ten }}
            </el-checkbox>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="II. Hỏi bệnh">
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="1.Quá trình bệnh lý">
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Nguyên nhân">
            <el-radio-group v-model="form.thoiDiemPhatHienTangHa" style="width: 100%">
              <el-radio label="1">Bẩm sinh</el-radio>
              <el-radio label="2">Mắc phải</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Từ bao giờ">
            <el-input v-model="form.dieuTriTangHathuongXuyen" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Triệu chứng chính">
            <el-checkbox @change="setModelFormCheckboxTrieuChung(ThuocHaNhan)" v-for="(item, index) in ThuocHaNhan"
              :key="index" v-model="item.checkbox">{{ item.ten }}
            </el-checkbox>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Khác">
            <el-input v-model="form.dieuTriTangHathuongXuyen" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Đã điều trị:Tập nhược thị">
            <el-radio-group v-model="form.noiDieuTriTangHa" style="width: 100%">
              <el-radio label="1">Có</el-radio>
              <el-radio label="2">Không</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Phương pháp">
            <el-input v-model="form.dieuTriTangHathuongXuyen" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Kết quả">
            <el-checkbox @change="setModelFormCheckboxTrieuChung(ThuocHaNhan)" v-for="(item, index) in ThuocHaNhan"
              :key="index" v-model="item.checkbox">{{ item.ten }}
            </el-checkbox>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Phẫu thuật">
            <el-radio-group v-model="form.noiDieuTriTangHa" style="width: 100%">
              <el-radio label="1">Có</el-radio>
              <el-radio label="2">Không</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Phương pháp">
            <el-input v-model="form.dieuTriTangHathuongXuyen" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Kết quả">
            <el-checkbox @change="setModelFormCheckboxTrieuChung(ThuocHaNhan)" v-for="(item, index) in ThuocHaNhan"
              :key="index" v-model="item.checkbox">{{ item.ten }}
            </el-checkbox>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Mổ non">
            <el-input v-model="form.dieuTriTangHathuongXuyen" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Mổ già">
            <el-input v-model="form.dieuTriTangHathuongXuyen" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="4. Tiền sử bệnh"></el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Bản thân">
            <el-radio-group v-model="form.noiDieuTriTangHa" style="width: 100%">
              <el-radio label="1">Bình thường</el-radio>
              <el-radio label="2">Bệnh lý</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Bệnh lý">
            <el-input v-model="form.dieuTriTangHathuongXuyen" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Gia đình">
            <el-radio-group v-model="form.noiDieuTriTangHa" style="width: 100%">
              <el-radio label="1">Không</el-radio>
              <el-radio label="2">Có</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Có">
            <el-input v-model="form.dieuTriTangHathuongXuyen" type="textarea"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="II.Khám bệnh">
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="1.Bệnh chuyên khoa">
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Thị lực vào viện:"></el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Không kính:MP"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="MT"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Có kính:MP"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="MT"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Khúc xạ máy:"></el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Trước Atropine:MP"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="MT"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Sau Atropine:MP"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="MT"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Soi bóng đồng tử:"></el-form-item>
        </v-col>
        <v-col cols="12">
          <div>Sau Atropine</div>
          <v-row>
            <v-col cols="6" class="padding-cols mt-4" style="display: flex;
    flex-direction: column;
    justify-content: flex-start;
    align-items: flex-start;">
              <div style="font-size: 18px; font-weight: bold" class="mt-4">
                <v-icon>mdi-attachment</v-icon>
                MP
              </div>
              <div class="ma-5">
                <input name="file" ref="upload-image" style="display: none" type="file" multiple
                  @change="handleUpload($event)" />
                <v-tooltip bottom v-if="tienTrinhUpload == 0 || tienTrinhUpload == 100">
                  <template v-slot:activator="{ on, attrs }">
                    <div class="box-file d-flex align-center justify-center flex-column" v-bind="attrs" v-on="on"
                      @click="clickUpload" v-if="!loading">
                      <v-icon large color="#8c939d"> mdi-upload </v-icon>
                      <div style="font-size: 12px" class="mt-1">Tải lên tập tin</div>
                    </div>
                    <div class="box-file d-flex align-center justify-center mr-6 ml-2" v-bind="attrs" v-on="on" v-else>
                      <v-progress-circular :rotate="-90" :size="50" :width="15" :value="tienTrinhUpload"
                        color="primary">
                        {{ tienTrinhUpload }}
                      </v-progress-circular>
                    </div>
                  </template>
                  <span>{{ !loading ? "Thêm tập tin" : "Đang tải lên..." }}</span>
                </v-tooltip>
              </div>
            </v-col>
            <v-col cols="6" class="padding-cols mt-4" style="display: flex;
    flex-direction: column;
    justify-content: flex-start;
    align-items: flex-start;">
              <div style="font-size: 18px; font-weight: bold" class="mt-4">
                <v-icon>mdi-attachment</v-icon>
                MT
              </div>
              <div class="ma-5">
                <input name="file" ref="upload-image" style="display: none" type="file" multiple
                  @change="handleUpload($event)" />
                <v-tooltip bottom v-if="tienTrinhUpload == 0 || tienTrinhUpload == 100">
                  <template v-slot:activator="{ on, attrs }">
                    <div class="box-file d-flex align-center justify-center flex-column" v-bind="attrs" v-on="on"
                      @click="clickUpload" v-if="!loading">
                      <v-icon large color="#8c939d"> mdi-upload </v-icon>
                      <div style="font-size: 12px" class="mt-1">Tải lên tập tin</div>
                    </div>
                    <div class="box-file d-flex align-center justify-center mr-6 ml-2" v-bind="attrs" v-on="on" v-else>
                      <v-progress-circular :rotate="-90" :size="50" :width="15" :value="tienTrinhUpload"
                        color="primary">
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
                  <i style="margin-right: 20px" color="rgba(0, 0, 0, 0.54)" dark
                    @click="getDownloadFile(item.idba, item.stt, item.name)" class="el-icon-download">
                  </i>
                </el-tooltip>
                <el-tooltip effect="dark" content="Hủy" placement="bottom">
                  <el-popconfirm title="Bạn có chắc muốn hủy không?" @confirm="removeFile(item)">
                    <i slot="reference" size="medium" class="el-icon-close">
                    </i>
                  </el-popconfirm>
                </el-tooltip>
              </div>
            </div>
            <div class="files" v-else>
              <div class="d-flex align-center">
                <div style="width: 20px">{{ index + 1 }}</div>
                <v-icon class="mr-3 ml-3">mdi-file</v-icon>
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
            <div style="border-bottom: 0.5px solid #d9d9d9; width: 100%; height: 0px"></div>
          </div>
        </v-col>
        <v-col cols="12">
          <div>Vận nhãn ngoại lai:</div>
          <v-row>
            <v-col cols="6" class="padding-cols mt-4" style="display: flex;
    flex-direction: column;
    justify-content: flex-start;
    align-items: flex-start;">
              <div style="font-size: 18px; font-weight: bold" class="mt-4">
                <v-icon>mdi-attachment</v-icon>
                Gia tăng (+) (++) (+++)
              </div>
              <div class="ma-5">
                <input name="file" ref="upload-image" style="display: none" type="file" multiple
                  @change="handleUpload($event)" />
                <v-tooltip bottom v-if="tienTrinhUpload == 0 || tienTrinhUpload == 100">
                  <template v-slot:activator="{ on, attrs }">
                    <div class="box-file d-flex align-center justify-center flex-column" v-bind="attrs" v-on="on"
                      @click="clickUpload" v-if="!loading">
                      <v-icon large color="#8c939d"> mdi-upload </v-icon>
                      <div style="font-size: 12px" class="mt-1">Tải lên tập tin</div>
                    </div>
                    <div class="box-file d-flex align-center justify-center mr-6 ml-2" v-bind="attrs" v-on="on" v-else>
                      <v-progress-circular :rotate="-90" :size="50" :width="15" :value="tienTrinhUpload"
                        color="primary">
                        {{ tienTrinhUpload }}
                      </v-progress-circular>
                    </div>
                  </template>
                  <span>{{ !loading ? "Thêm tập tin" : "Đang tải lên..." }}</span>
                </v-tooltip>
              </div>
            </v-col>
            <v-col cols="6" class="padding-cols mt-4" style="display: flex;
    flex-direction: column;
    justify-content: flex-start;
    align-items: flex-start;">
              <div style="font-size: 18px; font-weight: bold" class="mt-4">
                <v-icon>mdi-attachment</v-icon>
                Hạn chế (-) (- -) ( )
              </div>
              <div class="ma-5">
                <input name="file" ref="upload-image" style="display: none" type="file" multiple
                  @change="handleUpload($event)" />
                <v-tooltip bottom v-if="tienTrinhUpload == 0 || tienTrinhUpload == 100">
                  <template v-slot:activator="{ on, attrs }">
                    <div class="box-file d-flex align-center justify-center flex-column" v-bind="attrs" v-on="on"
                      @click="clickUpload" v-if="!loading">
                      <v-icon large color="#8c939d"> mdi-upload </v-icon>
                      <div style="font-size: 12px" class="mt-1">Tải lên tập tin</div>
                    </div>
                    <div class="box-file d-flex align-center justify-center mr-6 ml-2" v-bind="attrs" v-on="on" v-else>
                      <v-progress-circular :rotate="-90" :size="50" :width="15" :value="tienTrinhUpload"
                        color="primary">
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
                  <i style="margin-right: 20px" color="rgba(0, 0, 0, 0.54)" dark
                    @click="getDownloadFile(item.idba, item.stt, item.name)" class="el-icon-download">
                  </i>
                </el-tooltip>
                <el-tooltip effect="dark" content="Hủy" placement="bottom">
                  <el-popconfirm title="Bạn có chắc muốn hủy không?" @confirm="removeFile(item)">
                    <i slot="reference" size="medium" class="el-icon-close">
                    </i>
                  </el-popconfirm>
                </el-tooltip>
              </div>
            </div>
            <div class="files" v-else>
              <div class="d-flex align-center">
                <div style="width: 20px">{{ index + 1 }}</div>
                <v-icon class="mr-3 ml-3">mdi-file</v-icon>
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
            <div style="border-bottom: 0.5px solid #d9d9d9; width: 100%; height: 0px"></div>
          </div>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Vận nhãn nội tại:MP">
            <el-radio-group v-model="form.miMatPhai" style="width: 100%">
              <el-radio :label="'1'">Bình thường</el-radio>
              <el-radio :label="'2'">Bệnh lý</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Bệnh lý"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Vận nhãn nội tại:MT">
            <el-radio-group v-model="form.miMatPhai" style="width: 100%">
              <el-radio :label="'1'">Bình thường</el-radio>
              <el-radio :label="'2'">Bệnh lý</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Bệnh lý"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Điểm cận qui tụ">
            <el-radio-group v-model="form.miMatPhai" style="width: 100%">
              <el-radio :label="'1'">Bình thường 6-8 cm</el-radio>
              <el-radio :label="'2'">Bệnh lý</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Bệnh lý"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>

        <v-col cols="6" class="padding-cols">
          <el-form-item label="Rung giật nhãn cầu">
            <el-radio-group v-model="form.miMatPhai" style="width: 100%">
              <el-radio :label="'1'">Không</el-radio>
              <el-radio :label="'2'">Có</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Có"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Kiểu RGNC"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Góc hãm">
            <el-radio-group v-model="form.miMatPhai" style="width: 100%">
              <el-radio :label="'1'">Không</el-radio>
              <el-radio :label="'2'">Có</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Thử nghiệm che mắt">
            <el-radio-group v-model="form.miMatPhai" style="width: 100%">
              <el-radio :label="'1'">Trả trong ra</el-radio>
              <el-radio :label="'2'">Trả ngoài ra</el-radio>
              <el-radio :label="'3'">Trả chéo</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Hình thái và tính chất lác:"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Độ lác:Hirschberg:	Trước atropine"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Sau atropine"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Lăng kính:	Trước atropine"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Sau atropine"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Nhìn gần"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Nhìn xa"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Nhìn lên"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Nhìn xuống"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Hội chứng"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Synoptophore : Khách quan"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Chủ quan"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tình trạng thị giác 2 mắt:">
            <el-radio-group v-model="form.miMatPhai" style="width: 100%">
              <el-radio :label="'1'">Đồng thị</el-radio>
              <el-radio :label="'2'">Hợp thị</el-radio>
              <el-radio :label="'3'">Phù thị</el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Biên độ hợp thị"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Tương ứng võng mạc:">
            <el-radio-group v-model="form.miMatPhai" style="width: 100%">
              <el-radio :label="'1'">Bình thường</el-radio>
              <el-radio :label="'2'">Bất bình thường </el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Song thị:">
            <el-radio-group v-model="form.miMatPhai" style="width: 100%">
              <el-radio :label="'1'">Không</el-radio>
              <el-radio :label="'2'">Có </el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Có"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Tư thế bù trừ:">
            <el-radio-group v-model="form.miMatPhai" style="width: 100%">
              <el-radio :label="'1'">Không</el-radio>
              <el-radio :label="'2'">Có </el-radio>
            </el-radio-group>
          </el-form-item>
        </v-col>
        <v-col cols="6" class="padding-cols">
          <el-form-item label="Có"></el-form-item>
          <el-input v-model="form.khongKinhMP" type="textarea"></el-input>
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
              <v-col cols="12" class="padding-cols">
                <el-form-item label="1. Mi mắt">
                  <el-radio-group v-model="form.miMatPhai" style="width: 100%">
                    <el-radio :label="'1'">Bình thường</el-radio>
                    <el-radio :label="'2'">Bệnh lý</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Sụp mi: mức độ">
                  <el-radio-group v-model="form.miMatPhai" style="width: 100%">
                    <el-radio :label="'1'">Độ 1</el-radio>
                    <el-radio :label="'2'">Độ 2</el-radio>
                    <el-radio :label="'3'">Độ 3</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Epicanthus">
                  <el-radio-group v-model="form.miMatPhai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Chức năng cơ nâng mi">
                  <el-radio-group v-model="form.miMatPhai" style="width: 100%">
                    <el-radio :label="'1'">Tốt</el-radio>
                    <el-radio :label="'2'">Trung bình</el-radio>
                    <el-radio :label="'3'">Kém</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Marcus gunn">
                  <el-radio-group v-model="form.miMatPhai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Dấu hiệu Bell">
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
                <el-form-item label="2. Kết mạc">
                  <el-radio-group v-model="form.ketMacPhai" style="width: 100%">
                    <el-radio :label="'1'">Bình thường</el-radio>
                    <el-radio :label="'2'">Bệnh lý</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý">
                  <el-input v-model="form.rachKMPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="3.Phần trước nhãn cầu">
                  <el-radio-group v-model="form.rachMiPhai" style="width: 100%">
                    <el-radio :label="'1'">Bình thường</el-radio>
                    <el-radio :label="'2'">Bệnh lý</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý">
                  <el-input v-model="form.rachKMPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="4. Phần sau nhãn cầu và đáy mắt">
                  <el-radio-group v-model="form.rachMiPhai" style="width: 100%">
                    <el-radio :label="'1'">Bình thường</el-radio>
                    <el-radio :label="'2'">Bệnh lý</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý">
                  <el-input v-model="form.rachKMPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Định thị">
                  <el-radio-group v-model="form.rachMiPhai" style="width: 100%">
                    <el-radio :label="'1'">Trung tâm</el-radio>
                    <el-radio :label="'2'">Cạnh tâm</el-radio>
                    <el-radio :label="'3'">Ngoại tâm</el-radio>
                  </el-radio-group>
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
              <v-col cols="12" class="padding-cols">
                <el-form-item label="1. Mi mắt">
                  <el-radio-group v-model="form.miMatPhai" style="width: 100%">
                    <el-radio :label="'1'">Bình thường</el-radio>
                    <el-radio :label="'2'">Bệnh lý</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Sụp mi: mức độ">
                  <el-radio-group v-model="form.miMatPhai" style="width: 100%">
                    <el-radio :label="'1'">Độ 1</el-radio>
                    <el-radio :label="'2'">Độ 2</el-radio>
                    <el-radio :label="'3'">Độ 3</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Epicanthus">
                  <el-radio-group v-model="form.miMatPhai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Chức năng cơ nâng mi">
                  <el-radio-group v-model="form.miMatPhai" style="width: 100%">
                    <el-radio :label="'1'">Tốt</el-radio>
                    <el-radio :label="'2'">Trung bình</el-radio>
                    <el-radio :label="'3'">Kém</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Marcus gunn">
                  <el-radio-group v-model="form.miMatPhai" style="width: 100%">
                    <el-radio :label="'1'">Có</el-radio>
                    <el-radio :label="'2'">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Dấu hiệu Bell">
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
                <el-form-item label="2. Kết mạc">
                  <el-radio-group v-model="form.ketMacPhai" style="width: 100%">
                    <el-radio :label="'1'">Bình thường</el-radio>
                    <el-radio :label="'2'">Bệnh lý</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý">
                  <el-input v-model="form.rachKMPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="3.Phần trước nhãn cầu">
                  <el-radio-group v-model="form.rachMiPhai" style="width: 100%">
                    <el-radio :label="'1'">Bình thường</el-radio>
                    <el-radio :label="'2'">Bệnh lý</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý">
                  <el-input v-model="form.rachKMPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="4. Phần sau nhãn cầu và đáy mắt">
                  <el-radio-group v-model="form.rachMiPhai" style="width: 100%">
                    <el-radio :label="'1'">Bình thường</el-radio>
                    <el-radio :label="'2'">Bệnh lý</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Bệnh lý">
                  <el-input v-model="form.rachKMPhai" type="text"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Định thị">
                  <el-radio-group v-model="form.rachMiPhai" style="width: 100%">
                    <el-radio :label="'1'">Trung tâm</el-radio>
                    <el-radio :label="'2'">Cạnh tâm</el-radio>
                    <el-radio :label="'3'">Ngoại tâm</el-radio>
                  </el-radio-group>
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
          <el-form-item label="IV. Các xét nghiệm cần làm: ">
            <el-input v-model="form.canLamSang" type="textarea" rows="5"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="VI. CHẨN ĐOÁN"></el-form-item>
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
        <v-col cols="12" class="padding-cols">
          <el-form-item label="VI.	Điều trị:">
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Phương pháp chính:">
            <el-input v-model="form.huongDtyhhd" type="textarea" rows="5"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Chế độ ăn uống:">
            <el-input v-model="form.huongDtyhhd" type="textarea" rows="5"></el-input>
          </el-form-item>
        </v-col>
        <v-col cols="12" class="padding-cols">
          <el-form-item label="Chế độ chăm sóc:">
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
export default {
  components: {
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
        maBenhChinhVvyhct: null,
        maBenhChinhVv: null,
        tenBenhChinhVv: null,
        maBenhKemVv1: null,
        tenBenhKemVv1: null,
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
        let data = await downloadFile(idba, stt)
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
