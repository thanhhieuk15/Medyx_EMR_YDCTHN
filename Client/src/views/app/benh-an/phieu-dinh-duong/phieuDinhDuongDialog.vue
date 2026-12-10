<template>
    <div>
        <v-dialog v-model="show_dialog" scrollable max-width="1000px">
            <el-form :model="form" :rules="rules" ref="form">
                <v-card>
                    <v-card-title>Thêm Phiếu đánh giá dinh dưỡng</v-card-title>
                    <v-card-text class="mt-4">
                        <v-container>
                            <v-row class="" v-if="loaiBA == 12">

                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khoa">
                                        <base-select-async v-model="form.sttKhoa"
                                            placeholder="Tìm kiếm theo stt khoa điều trị" @get-item="getItemKhoaChamSoc"
                                            :label="(item) => `${item.maKhoa} - ${item.khoa.tenKhoa}`" keyValue="stt"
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
                                        <el-date-picker v-model="form.ngayDG" type="datetime" size="small"
                                            placeholder="dd/mm/yyyy hh:mm" style="width: 100%" format="dd/MM/yyyy HH:mm"
                                            value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Bác sĩ điều trị">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.bsDieuTri"
                                            :label="(item) =>
                                                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                                " keyValue="maNv" :apiFunc="getDanhDSNhanVien" style="width: 100%"
                                            size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Cân nặng trước mang thai(kg)">
                                        <el-input v-model="form.canNangTruocMangThai" size="small"
                                            type="text"></el-input>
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
                                            " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDD" style="width: 100%"
                                            size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Lượng ăn">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.luongAn"
                                            :label="(item) =>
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
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.tocDoTangCan"
                                            :label="(item) =>
                                                `${item.maKQ} - ${item.tenKQ}`
                                                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDTocDoTangCan"
                                            style="width: 100%" size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Có giảm cân trong 6 tháng gần đây
                                    ">
                                        <input type="checkbox" v-model="form.giamCan6Thang" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Có ăn uống kém trong 3 tháng gần đây">
                                        <input type="checkbox" v-model="form.anKem3Thang" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Chỉ số cân nặng theo tuổi hoặc BMI theo tuối">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.mucDoTTDDBMI"
                                            :label="(item) =>
                                                `${item.maKQ} - ${item.tenKQ}`
                                                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDBMI" style="width: 100%"
                                            size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Nguy cơ dinh dưỡng(BN phủ)">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.phu" :label="(item) =>
                                            `${item.maKQ} - ${item.tenKQ}`
                                            " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDBNPhu" style="width: 100%"
                                            size="small"></base-select-async>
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
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.duongNuoiAn"
                                            :label="(item) =>
                                                `${item.maKQ} - ${item.tenKQ}`
                                                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDDuongNuoiCon"
                                            style="width: 100%" size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols" style="margin-top: 45px;">
                                    <el-form-item label="Mời hội chẩn dinh dưỡng">
                                        <input type="checkbox" v-model="form.hoiChanDD" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Chế độ ăn kiêng:1">
                                        <el-input v-model="form.kqdgttddAlbumin" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                            </v-row>
                            <v-row class="" v-else-if="loaiBA == 7">
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khoa">
                                        <base-select-async v-model="form.sttKhoa"
                                            placeholder="Tìm kiếm theo stt khoa điều trị" @get-item="getItemKhoaChamSoc"
                                            :label="(item) => `${item.maKhoa} - ${item.khoa.tenKhoa}`" keyValue="stt"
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
                                        <el-date-picker v-model="form.ngayDG" type="datetime" size="small"
                                            placeholder="dd/mm/yyyy hh:mm" style="width: 100%" format="dd/MM/yyyy HH:mm"
                                            value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Bác sĩ điều trị">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.bsDieuTri"
                                            :label="(item) =>
                                                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                                " keyValue="maNv" :apiFunc="getDanhDSNhanVien" style="width: 100%"
                                            size="small"></base-select-async>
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
                                            " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDD" style="width: 100%"
                                            size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Lượng ăn">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.luongAn"
                                            :label="(item) =>
                                                `${item.maKQ} - ${item.tenKQ}`
                                                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDLuongAn" style="width: 100%"
                                            size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Bệnh lý">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.benhLy" :label="(item) =>
                                            `${item.maKQ} - ${item.tenKQ}`
                                            " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDBenhLy" style="width: 100%"
                                            size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Tốc độ tăng cân">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.tocDoTangCan"
                                            :label="(item) =>
                                                `${item.maKQ} - ${item.tenKQ}`
                                                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDTocDoTangCan"
                                            style="width: 100%" size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Có giảm cân trong 6 tháng gần đây
                                    ">
                                        <input type="checkbox" v-model="form.giamCan6Thang" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Có ăn uống kém trong 3 tháng gần đây">
                                        <input type="checkbox" v-model="form.anKem3Thang" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Đánh giá TTDD trẻ em theo SD:">
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Teo cơ">
                                        <input type="checkbox" v-model="form.teoCo" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.ketLuanTTDD"
                                            :label="(item) =>
                                                `${item.maKQ} - ${item.tenKQ}`
                                                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDKL" style="width: 100%"
                                            size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>

                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Chỉ số cân nặng theo tuổi hoặc BMI theo tuối">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.mucDoTTDDBMI"
                                            :label="(item) =>
                                                `${item.maKQ} - ${item.tenKQ}`
                                                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDBMI" style="width: 100%"
                                            size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Nguy cơ dinh dưỡng(BN phủ)">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.phu" :label="(item) =>
                                            `${item.maKQ} - ${item.tenKQ}`
                                            " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDBNPhu" style="width: 100%"
                                            size="small"></base-select-async>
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
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.duongNuoiAn"
                                            :label="(item) =>
                                                `${item.maKQ} - ${item.tenKQ}`
                                                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDDuongNuoiCon"
                                            style="width: 100%" size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols" style="margin-top: 45px;">
                                    <el-form-item label="Mời hội chẩn dinh dưỡng">
                                        <input type="checkbox" v-model="form.hoiChanDD" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Chế độ ăn kiêng:1">
                                        <el-input v-model="form.kqdgttddAlbumin" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                            </v-row>
                            <v-row class="" v-else>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Khoa">
                                        <base-select-async v-model="form.sttKhoa"
                                            placeholder="Tìm kiếm theo stt khoa điều trị" @get-item="getItemKhoaChamSoc"
                                            :label="(item) => `${item.maKhoa} - ${item.khoa.tenKhoa}`" keyValue="stt"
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
                                        <el-date-picker v-model="form.ngayDG" type="datetime" size="small"
                                            placeholder="dd/mm/yyyy hh:mm" style="width: 100%" format="dd/MM/yyyy HH:mm"
                                            value-format="yyyy-MM-ddTHH:mm:ss"></el-date-picker>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Bác sĩ điều trị">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.bsDieuTri"
                                            :label="(item) =>
                                                `${item.maNv} - ${item.hoTen} - ${item.khoa.tenKhoa}`
                                                " keyValue="maNv" :apiFunc="getDanhDSNhanVien" style="width: 100%"
                                            size="small"></base-select-async>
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
                                            " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDD" style="width: 100%"
                                            size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="4" sm="4" class="padding-cols">
                                    <el-form-item label="Lượng ăn">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.luongAn"
                                            :label="(item) =>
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
                                        <input type="checkbox" v-model="form.giamCan6Thang" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Có ăn uống kém trong 3 tháng gần đây">
                                        <input type="checkbox" v-model="form.anKem3Thang" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>

                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Chỉ số cân nặng theo tuổi hoặc BMI theo tuối">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.mucDoTTDDBMI"
                                            :label="(item) =>
                                                `${item.maKQ} - ${item.tenKQ}`
                                                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDBMI" style="width: 100%"
                                            size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="6" sm="6" class="padding-cols">
                                    <el-form-item label="Nguy cơ dinh dưỡng(BN phủ)">
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.phu" :label="(item) =>
                                            `${item.maKQ} - ${item.tenKQ}`
                                            " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDBNPhu" style="width: 100%"
                                            size="small"></base-select-async>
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
                                        <base-select-async placeholder="Tìm kiếm theo tên" v-model="form.duongNuoiAn"
                                            :label="(item) =>
                                                `${item.maKQ} - ${item.tenKQ}`
                                                " keyValue="maKQ" :apiFunc="GetDMKetQuaTTDDDuongNuoiCon"
                                            style="width: 100%" size="small"></base-select-async>
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols" style="margin-top: 45px;">
                                    <el-form-item label="Mời hội chẩn dinh dưỡng">
                                        <input type="checkbox" v-model="form.hoiChanDD" :true-value="true"
                                            :false-value="false">
                                    </el-form-item>
                                </v-col>
                                <v-col cols="3" sm="3" class="padding-cols">
                                    <el-form-item label="Chế độ ăn kiêng:1">
                                        <el-input v-model="form.kqdgttddAlbumin" size="small" type="text"></el-input>
                                    </el-form-item>
                                </v-col>
                            </v-row>
                        </v-container>
                    </v-card-text>
                    <v-card-actions>
                        <v-spacer></v-spacer>
                        <v-btn color="blue darken-1" text @click="close()"> Hủy </v-btn>
                        <v-btn color="blue darken-1" text @click="save()"> {{ isEdit ? 'Cập nhật' : 'Lưu' }}</v-btn>
                    </v-card-actions>
                </v-card>
            </el-form>
        </v-dialog>
    </div>
</template>
<script>
import { getKhoa, getNhanVien } from "@/api/phieu-kham-benh-vao-vien";
import * as apiKhoaDT from "@/api/khoa-dieu-tri.js";
import { store, GetDMKetQuaTTDD } from "@/api/phieu-dinh-duong";
export default {
    props: {
        id: {
            type: [Number, Array],
            required: true,
        },
        loaiBA: {
            type: [String, Array],
            required: true,
        },
        isEdit: Boolean,

    },
    data: () => ({
        idba: null,
        show_dialog: false,
        show: false,
        khoaDieuTri: null,
        loaiBA: null,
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
        rules: {
            sttKhoa: [
                { required: true, message: "Phải chọn khoa", trigger: "change" },
            ],

        },
        data: [],

    }),
    mounted() {
        this.$on('set-id', (id) => {
            this.idba = id;
            this.getKhoaDieuTri();
        });
        this.$on('set-loaiBA', (loaiBA) => {
            this.loaiBA = loaiBA;
            console.log( this.loaiBA);
            
            this.getKhoaDieuTri();
        });
        this.getDanhDSNhanVien();
        this.getKhoaDieuTri();
        this.getData();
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
    watch: {
        id(newValue) {
            this.idba = newValue
            this.getKhoaDieuTri();

        },
        loaiBA(newValue) {
            this.loaiBA = newValue
            this.getKhoaDieuTri();

        },
        'form.chieuCao': 'tinhBMI',
        'form.cannang': 'tinhBMI',
        'form.canNangTruoc': 'tinhBMI',
        'form.canNangTruocMangThai': 'tinhBMI',
        'loaiBA': 'tinhBMI',
    },
    methods: {
        async GetDMKetQuaTTDD(params) {
            return await GetDMKetQuaTTDD({ ...params, Loai: '12' });
        },
        async GetDMKetQuaTTDDLuongAn(params) {
            return await GetDMKetQuaTTDD({ ...params, Loai: '13' });
        },
        async GetDMKetQuaTTDDBenhLy(params) {
            return await GetDMKetQuaTTDD({ ...params, Loai: '14' });
        },
        async GetDMKetQuaTTDDTocDoTangCan(params) {
            return await GetDMKetQuaTTDD({ ...params, Loai: '10' });
        },
        async GetDMKetQuaTTDDBMI(params) {
            return await GetDMKetQuaTTDD({ ...params, Loai: '6' });
        },
        async GetDMKetQuaTTDDBNPhu(params) {
            return await GetDMKetQuaTTDD({ ...params, Loai: '16' });
        },
        async GetDMKetQuaTTDDDuongNuoiCon(params) {
            return await GetDMKetQuaTTDD({ ...params, Loai: '8' });
        },
        async GetDMKetQuaTTDDKL(params) {
            return await GetDMKetQuaTTDD({ ...params, Loai: '17' });
        },
        async getKhoaDieuTri(params) {
            return await apiKhoaDT.index(this.idba, params);
        },
        async getDanhDSNhanVien() {
            return await getNhanVien();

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
        getItemKhoaChamSoc(item) {
            this.form.maKhoa = item.maKhoa
        },
        open() {
            this.show_dialog = true; // Mở dialog

        },
        close() {
            this.show_dialog = false; // Đóng dialog
        },
        async getData() {
            // let data = await chiTietToBenhAn(this.id);
            // this.loaiBA = data.data.loaiBA
            this.tinhBMI();
        },
        async save() {
            if (this.isEdit) {
                this.$emit('reset', { ...this.form, idba: this.form.idba });
            } else {
                try {
                    this.form.idba = this.id
                    const response = await store(this.form);
                    this.$message({
                        message: response.message,
                        type: "success",
                    });
                    this.$emit('reset');
                    this.close();
                } catch (error) {
                    this.$message.error("thất bại");
                }
            }

        },
    },
};
</script>
<style scoped>
.title-field {
    font-size: 16px;
    color: black;
}

.padding-cols {
    padding-bottom: 10px !important;
    padding-top: 5px !important;
}

.red-dot {
    color: red;
    font-size: 18px;
    font-weight: bold;
}

.el-select {
    width: 100%;
}
</style>
