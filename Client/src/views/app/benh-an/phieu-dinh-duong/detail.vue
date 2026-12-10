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
                  ? "Chi tiết phiếu đánh giá và can thiệp té ngã"
                  : "Thêm mới phiếu đánh giá và can thiệp té ngã"

              }}
            </div>
            <i>(<span style="color: red; font-weight: bold">*</span>) : Mục bắt
              buộc</i>
          </div>
        </div>
        <div>
          <div class="d-flex">
            <v-btn color="primary" @click="submit('form')" small class="mr-4">
              <v-icon small left> mdi-pencil </v-icon>{{ edit ? 'Cập nhật' : 'Thêm mới' }}
            </v-btn>
            <!-- <v-btn color="primary" @click="handleSign" small>
                            <v-icon small left> mdi-printer </v-icon>In Phiếu
                        </v-btn> -->
          </div>
        </div>
      </div>
      <v-progress-linear color="primary" rounded value="100" height="2"></v-progress-linear>
      <br />
      <el-form :model="form" :rules="rules" ref="form" class="px-2">
        <v-row class="mt-0" v-if="loaiBA == 12">
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Khoa">
              <base-select-async v-model="form.sttKhoa" placeholder="Tìm kiếm theo stt khoa điều trị"
                @get-item="getItemKhoaChamSoc" :label="(item) => `${item.maKhoa} - ${item.khoa.tenKhoa}`" keyValue="stt"
                :apiFunc="getKhoaDieuTri" style="width: 100%" size="small">
              </base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Lần đánh giá">
              <el-input v-model="form.lanDanhGia" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Ngày đánh giá">
              <el-date-picker v-model="form.ngayDG" type="datetime" size="small" placeholder="dd/mm/yyyy hh:mm"
                style="width: 100%" format="dd/MM/yyyy HH:mm" value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Bác sĩ điều trị">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.bsDieuTri" :label="(item) =>
                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                " keyValue="maNv" :apiFunc="getDanhDSNhanVien" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Cân nặng trước mang thai(kg)">
              <el-input v-model="form.canNangTruocMangThai" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>

          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="BMI trước mang thai">
              <el-input v-model="form.bmiTruocMangThai" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Tuổi thai(tuần)">
              <el-input v-model="form.tuoiThaiTheo" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Cân nặng vào viện(kg)">
              <el-input v-model="form.canNangTruoc" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>

          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Cân nặng ra viện(kg)">
              <el-input v-model="form.canNangSau" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Chiều cao (cm)">
              <el-input v-model="form.chieuCao" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="BMI">
              <el-input v-model="form.bmi" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col xl="6" lg="6" md="6" sm="6" class="padding-cols">
            <el-form-item label="Theo">
              <el-radio-group v-model="form.kinhCuoi" style="width:100%">
                <el-radio :label="true">Kinh cuối</el-radio>
                <el-radio :label="false">Siêu âm 3 tháng đầu kỳ</el-radio>
              </el-radio-group>
            </el-form-item>
          </v-col>

          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Sụt cân">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.sutCan" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDD" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Lượng ăn">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.luongAn" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDLuongAn" style="width: 100%"
                size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Bệnh lý">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.benhLy" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDBenhLy" style="width: 100%"
                size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Chu vi vòng cánh tay(cm)">
              <el-input v-model="form.chuViVongCanhTay" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Tốc độ tăng cân">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.tocDoTangCan" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDTocDoTangCan" style="width: 100%"
                size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Có giảm cân trong 6 tháng gần đây
                                    ">
              <input type="checkbox" v-model="form.giamCan6Thang" :true-value="true" :false-value="false">
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Có ăn uống kém trong 3 tháng gần đây">
              <input type="checkbox" v-model="form.anKem3Thang" :true-value="true" :false-value="false">
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Chỉ số cân nặng theo tuổi hoặc BMI theo tuối">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.mucDoTTDDBMI" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDBMI" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Nguy cơ dinh dưỡng(BN phủ)">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.phu" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDBNPhu" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="12" sm="12" class="padding-cols">
            <div style="font-weight: 500">Kế hoạch can thiệp</div>
            <el-form-item label="Chỉ định chế độ ăn">
            </el-form-item>
          </v-col>

          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Mã số">
              <el-input v-model="form.maCDAn" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Đường nuôi ăn">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.duongNuoiAn" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDDuongNuoiCon" style="width: 100%"
                size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols" style="margin-top: 25px;">
            <el-form-item label="Mời hội chẩn dinh dưỡng">
              <input type="checkbox" v-model="form.hoiChanDD" :true-value="true" :false-value="false">
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Chế độ ăn kiêng:1">
              <el-input v-model="form.kqdgttddAlbumin" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
        </v-row>
        <v-row class="mt-0" v-else-if="loaiBA == 7">
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Khoa">
              <base-select-async v-model="form.sttKhoa" placeholder="Tìm kiếm theo stt khoa điều trị"
                @get-item="getItemKhoaChamSoc" :label="(item) => `${item.maKhoa} - ${item.khoa.tenKhoa}`" keyValue="stt"
                :apiFunc="getKhoaDieuTri" style="width: 100%" size="small">
              </base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Lần đánh giá">
              <el-input v-model="form.lanDanhGia" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Ngày đánh giá">
              <el-date-picker v-model="form.ngayDG" type="datetime" size="small" placeholder="dd/mm/yyyy hh:mm"
                style="width: 100%" format="dd/MM/yyyy HH:mm" value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Bác sĩ điều trị">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.bsDieuTri" :label="(item) =>
                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                " keyValue="maNv" :apiFunc="getDanhDSNhanVien" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Cân nặng vào viện(kg)">
              <el-input v-model="form.canNangTruoc" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>

          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Cân nặng ra viện(kg)">
              <el-input v-model="form.canNangSau" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Chiều cao (cm)">
              <el-input v-model="form.chieuCao" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="BMI">
              <el-input v-model="form.bmi" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Sụt cân">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.sutCan" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDD" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Lượng ăn">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.luongAn" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDLuongAn" style="width: 100%"
                size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Bệnh lý">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.benhLy" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDBenhLy" style="width: 100%"
                size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Tốc độ tăng cân">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.tocDoTangCan" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDTocDoTangCan" style="width: 100%"
                size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Có giảm cân trong 6 tháng gần đây
                                    ">
              <input type="checkbox" v-model="form.giamCan6Thang" :true-value="true" :false-value="false">
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Có ăn uống kém trong 3 tháng gần đây">
              <input type="checkbox" v-model="form.anKem3Thang" :true-value="true" :false-value="false">
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Đánh giá TTDD trẻ em theo SD:">
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Teo cơ">
              <input type="checkbox" v-model="form.teoCo" :true-value="true" :false-value="false">
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.ketLuanTTDD" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDKL" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>

          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Chỉ số cân nặng theo tuổi hoặc BMI theo tuối">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.mucDoTTDDBMI" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDBMI" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Nguy cơ dinh dưỡng(BN phủ)">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.phu" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDBNPhu" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="12" sm="12" class="padding-cols">
            <div style="font-weight: 500">Kế hoạch can thiệp</div>
            <el-form-item label="Chỉ định chế độ ăn">
            </el-form-item>
          </v-col>

          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Mã số">
              <el-input v-model="form.maCDAn" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Đường nuôi ăn">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.duongNuoiAn" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDDuongNuoiCon" style="width: 100%"
                size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols" style="margin-top: 25px;">
            <el-form-item label="Mời hội chẩn dinh dưỡng">
              <input type="checkbox" v-model="form.hoiChanDD" :true-value="true" :false-value="false">
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Chế độ ăn kiêng:1">
              <el-input v-model="form.kqdgttddAlbumin" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
        </v-row>
        <v-row class="mt-0" v-else>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Khoa">
              <base-select-async v-model="form.sttKhoa" placeholder="Tìm kiếm theo stt khoa điều trị"
                @get-item="getItemKhoaChamSoc" :label="(item) => `${item.maKhoa} - ${item.khoa.tenKhoa}`" keyValue="stt"
                :apiFunc="getKhoaDieuTri" style="width: 100%" size="small">
              </base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Lần đánh giá">
              <el-input v-model="form.lanDanhGia" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Ngày đánh giá">
              <el-date-picker v-model="form.ngayDG" type="datetime" size="small" placeholder="dd/mm/yyyy hh:mm"
                style="width: 100%" format="dd/MM/yyyy HH:mm" value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Bác sĩ điều trị">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.bsDieuTri" :label="(item) =>
                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                " keyValue="maNv" :apiFunc="getDanhDSNhanVien" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Cân nặng vào viện(kg)">
              <el-input v-model="form.canNangTruoc" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>

          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Cân nặng ra viện(kg)">
              <el-input v-model="form.canNangSau" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Chiều cao (cm)">
              <el-input v-model="form.chieuCao" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="BMI">
              <el-input v-model="form.bmi" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Sụt cân">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.sutCan" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDD" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Lượng ăn">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.luongAn" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDLuongAn" style="width: 100%"
                size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="4" sm="4" class="padding-cols">
            <el-form-item label="Bệnh lý">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.benhLy" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDBenhLy" style="width: 100%"
                size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Có giảm cân trong 6 tháng gần đây
                                    ">
              <input type="checkbox" v-model="form.giamCan6Thang" :true-value="true" :false-value="false">
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Có ăn uống kém trong 3 tháng gần đây">
              <input type="checkbox" v-model="form.anKem3Thang" :true-value="true" :false-value="false">
            </el-form-item>
          </v-col>

          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Chỉ số cân nặng theo tuổi hoặc BMI theo tuối">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.mucDoTTDDBMI" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDBMI" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="6" sm="6" class="padding-cols">
            <el-form-item label="Nguy cơ dinh dưỡng(BN phủ)">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.phu" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDBNPhu" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="12" sm="12" class="padding-cols">
            <div style="font-weight: 500">Kế hoạch can thiệp</div>
            <el-form-item label="Chỉ định chế độ ăn">
            </el-form-item>
          </v-col>

          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Mã số">
              <el-input v-model="form.maCDAn" size="small" type="text"></el-input>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
                <el-form-item label="Đường nuôi ăn">
              <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.duongNuoiAn" :label="(item) =>
                `${item.maKQ} - ${item.tenKQ}`
                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDDuongNuoiCon" style="width: 100%" size="small"></base-select-async>
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols" style="margin-top: 20px;">
            <el-form-item label="Mời hội chẩn dinh dưỡng">
              <input type="checkbox" v-model="form.hoiChanDD" :true-value="true" :false-value="false">
            </el-form-item>
          </v-col>
          <v-col cols="3" sm="3" class="padding-cols">
            <el-form-item label="Chế độ ăn kiêng:1">
              <el-input v-model="form.kqdgttddAlbumin" size="small" type="text"></el-input>
            </el-form-item>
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
import { detail, update, GetDMKetQuaTTDD } from "@/api/phieu-dinh-duong";
import { saveAs } from "file-saver";
import { getDichVu, GetMaGayMe } from "@/api/danh-muc";
import {
  chiTietToBenhAn,
} from "@/api/benh-an.js";
export default {
  props: ["id", "stt", "sttKhoa"],
  data() {
    return {
      visible: false,
      tienTrinhUpload: 0,
      loading: false,
      files: null,
      edit: true,
      form: {
        idba: null,
        sttKhoa: null,
        chieuCao: null,
        canNangTruoc: null,
        canNangSau: null,
        chuViVongCanhTay: null,
        albumin: null,
        protein: null,
        sutCan: null,
        luongAn: null,
        benhLy: null,
        duongNuoiAn: null,
        hoiChanDD: null,
        taiDanhGia: null,
        kQDGTTDDBMI: null,
        mucDoTTDDBMI: null,
        kQDGTTDDCanNangChieuCao: null,
        mucDoTTDDCanNangChieuCao: null,
        kQDGTTDDChieuCaoTuoi: null,
        mucDoTTDDChieuCaoTuoi: null,
        kQDGTTDDCanNangTuoi: null,
        mucDoTTDDCanNangTuoi: null,
        kqdgttddAlbumin: null,
        mucDoTTDDAlbumin: null,
        kQDGTTDDProtein: null,
        mucDoTTDDProtein: null,
        ketLuanTTDD: null,
        lanDanhGia: null,
        deNghiCanThiep: null,
        tocDoTangCan: null,
        bsDieuTri: null,
        maKhoa: null,
        ghiChu: null,
        chanDoan: null,
        maCDAn: null,
        canNangTruocMangThai: null,
        cSTuNgay: null,
        cSDenNgay: null,
        ngayDG: null,
        tuoiThaiTheo: null,
        cannang: null,
        phu: null,
        teoCo: null,
        nhi: null,
        giamCan6Thang: null,
        anKem3Thang: null,
        kinhCuoi: null,
        sieuAm: null,
        bmi: 0,
        bmiTruocMangThai: null
      },
      dialogVisible: false,
      formDataBa: null,
      rules: {
        sttKhoa: [
          { required: true, message: "Phải chọn khoa", trigger: "change" },
        ],

      },
    };
  },
  created() {
    this.edit = this.stt ? true : false;

  },
  mounted() {
    this.getData();
  },
  watch: {
    'form.chieuCao': 'tinhBMI',
    'form.cannang': 'tinhBMI',
    'form.canNangTruoc': 'tinhBMI',
    'form.canNangTruocMangThai': 'tinhBMI',
    'loaiBA': 'tinhBMI',
  },
  methods: {
    goBack() {
      window.location = "/HSBADS/PhieuKhamBenhVaoVien/" + this.id;
    },
    async GetDMKetQuaTTDD(params) {
      return await GetDMKetQuaTTDD({ Loai: 12 });
    },
    async GetDMKetQuaTTDDLuongAn(params) {
      return await GetDMKetQuaTTDD({ ...params, Loai: 13 });
    },
    async GetDMKetQuaTTDDBenhLy(params) {
      return await GetDMKetQuaTTDD({ ...params, Loai: 14 });
    },
    async GetDMKetQuaTTDDTocDoTangCan(params) {
      return await GetDMKetQuaTTDD({ ...params, Loai: 10});
    },
    async GetDMKetQuaTTDDBMI(params) {
      return await GetDMKetQuaTTDD({ ...params, Loai: 6 });
    },
    async GetDMKetQuaTTDDBNPhu(params) {
      return await GetDMKetQuaTTDD({ ...params, Loai: 16 });
    },
    async GetDMKetQuaTTDDDuongNuoiCon(params) {
      return await GetDMKetQuaTTDD({ ...params, Loai: 8 });
    },
    async GetDMKetQuaTTDDKL(params) {
      return await GetDMKetQuaTTDD({ ...params, Loai: 17 });
    },
    getItemKhoaChamSoc(item) {
      this.form.maKhoa = item.maKhoa
    },
    resetForm() {
      this.form = {
        idba: this.id,
        sttKhoa: this.sttKhoa,
        chieuCao: null,
        canNangTruoc: null,
        canNangSau: null,
        chuViVongCanhTay: null,
        albumin: null,
        protein: null,
        sutCan: null,
        luongAn: null,
        benhLy: null,
        duongNuoiAn: null,
        hoiChanDD: null,
        taiDanhGia: null,
        kQDGTTDDBMI: null,
        mucDoTTDDBMI: null,
        kQDGTTDDCanNangChieuCao: null,
        mucDoTTDDCanNangChieuCao: null,
        kQDGTTDDChieuCaoTuoi: null,
        mucDoTTDDChieuCaoTuoi: null,
        kQDGTTDDCanNangTuoi: null,
        mucDoTTDDCanNangTuoi: null,
        kqdgttddAlbumin: null,
        mucDoTTDDAlbumin: null,
        kQDGTTDDProtein: null,
        mucDoTTDDProtein: null,
        ketLuanTTDD: null,
        lanDanhGia: null,
        deNghiCanThiep: null,
        tocDoTangCan: null,
        bsDieuTri: null,
        maKhoa: null,
        ghiChu: null,
        chanDoan: null,
        maCDAn: null,
        canNangTruocMangThai: null,
        cSTuNgay: null,
        cSDenNgay: null,
        ngayDG: null,
        tuoiThaiTheo: null,
        cannang: null,
        phu: null,
        teoCo: null,
        nhi: null,
        giamCan6Thang: null,
        anKem3Thang: null,
        kinhCuoi: null,
        sieuAm: null,
        bmi: 0,
        bmiTruocMangThai: null
      };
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
      return await getDichVu({ ...params, MaChungLoai: 1 });
    },
    async GetMaGayMe(params) {
      return await GetMaGayMe({ ...params });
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
        const sttkhoa = window.location.href.split("/").at(-1);
        await update(this.id, this.stt, sttkhoa, this.form)
        this.$message({
          message: "Cập nhật thành công.",
          type: "success",
        });
        this.getData();
      } catch {
        this.$message({
          message: "Cập nhật không thành công",
          type: "error",
        });
      }
    },
    async addData() {
      try {
        this.addToFormData();
        await add(this.formDataBa)
        this.resetForm();
        this.$message({
          message: "Thêm mới thành công.",
          type: "success",
        });
      } catch (error) { }
    },
    tinhBMI() {
      if (this.form.chieuCao && this.form.chieuCao > 0) {
        const chieuCaoM = this.form.chieuCao / 100;

        if (this.loaiBA == 12) {
          this.form.bmi = (this.form.cannang && this.form.cannang > 0)
            ? (this.form.cannang / (chieuCaoM * chieuCaoM)).toFixed(2)
            : '';
          this.form.bmiTruocMangThai = (this.form.canNangTruocMangThai && this.form.canNangTruocMangThai > 0)
            ? (this.form.canNangTruocMangThai / (chieuCaoM * chieuCaoM)).toFixed(2)
            : '';
        } else {
          this.form.bmi = (this.form.canNangTruoc && this.form.canNangTruoc > 0)
            ? (this.form.canNangTruoc / (chieuCaoM * chieuCaoM)).toFixed(2)
            : '';
        }
      } else {
        this.form.bmi = '';
        this.form.bmiTruocMangThai = '';
      }
    },
    async getData() {
      const sttkhoa = window.location.href.split("/").at(-1);
      if (this.stt) {
        let data = await detail(this.id, this.stt, sttkhoa);
        
        for (let key in this.form) {
          if (data && data.data && data.data.hasOwnProperty(key)) {
            this.form[key] = data.data[key];
          }
        }
      }
      let datas = await chiTietToBenhAn(this.id);
      this.loaiBA = datas.data.loaiBA
      this.tinhBMI();
    },
    async handleSign() {
      const host = `${window.location.protocol}//${window.location.hostname}${window.location.port ? ":" + window.location.port : ""
        }`;

      try {
        this.isLoading2 = true
        const fileSignUrl = `${host}/api/benh-an-ndbdvv/${this.id}/print-ba-file/${this.stt}_${this.form.sttKhoa}.pdf`;
        window.open(fileSignUrl);
        this.isLoading2 = false
      } catch (error) {
        console.log(error);
        this.isLoading2 = false
      }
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
</style>