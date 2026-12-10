<template>
  <div>
    <div style="font-size: 16px; font-weight: bold" class="mb-4">
      III. CHẨN ĐOÁN
    </div>
    <el-form>
      <v-row>
        <v-col cols="12">
          <div style="border: 1px solid #d6dbdf" class="pa-4 pb-8">
            <v-row class="mt-0">
              <v-col cols="12" class="padding-cols mb-2">
                <div style="font-weight: 600" class="pb-1">
                  CHẨN ĐOÁN
                </div>
                <hr />
              </v-col>
              <v-col cols="12" class="padding-cols">
                <b>Nơi chuyển đến</b>
              </v-col>
              <v-col class="padding-cols" cols="12" xs="12" sm="12" md="12" lg="12" xl="12">
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhNoiChuyenDenYhhd"
                    :label="(item) => `${item.maBenh} - ${item.tenBenh}`" keyValue="maBenh" :apiFunc="getChanDoanBenh"
                    placeholder="" style="width: 100%" size="small" @get-item="getTenBenhNoiChuyenDenYhhd" clearable>
                  </base-select-async>
                </el-form-item>
              </v-col>
              <v-col cols="12" xs="12" sm="12" md="12" lg="12" xl="12" class="padding-cols">
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhNoiChuyenDenYhhd" size="small" placeholder="Tên bệnh"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="mt-3">
                <b>Chẩn đoán KKB/cấp cứu</b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKkbyhhd" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable
                    size="small" @get-item="getTenBenhKkbyhhd">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKkbyhhd" size="small" placeholder="Tên bệnh"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Vào khoa điều trị - bệnh chính</b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhChinhVv" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable
                    size="small" @get-item="getTenBenhChinhVv" :firstEmitGetItem="false">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhChinhVv" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Vào khoa điều trị - Bệnh kèm theo 1</b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKemVv1" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable
                    size="small" @get-item="getTenBenhKem1Vv" @change="onChangeBenhKem">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKemVv1" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Vào khoa điều trị - Bệnh kèm theo 2</b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKemVv2" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable
                    size="small" @get-item="getTenBenhKem2Vv" @change="onChangeBenhKem">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKemVv2" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Vào khoa điều trị - Bệnh kèm theo 3</b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKemVv3" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" clearable placeholder="" style="width: 100%"
                    size="small" @get-item="getTenBenhKem3Vv" @change="onChangeBenhKem">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKemVv3" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Vào khoa điều trị - Bệnh kèm theo 4</b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKemVv4" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" clearable placeholder="" style="width: 100%"
                    size="small" @get-item="getTenBenhKem4Vv" @change="onChangeBenhKem">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKemVv4" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Vào khoa điều trị - Bệnh kèm theo 5</b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKemVv5" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" clearable placeholder="" style="width: 100%"
                    size="small" @get-item="getTenBenhKem5Vv" @change="onChangeBenhKem">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKemVv5" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Vào khoa điều trị - Bệnh kèm theo 6</b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKemVv6" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" clearable placeholder="" style="width: 100%"
                    size="small" @get-item="getTenBenhKem6Vv" @change="onChangeBenhKem">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKemVv6" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Vào khoa điều trị - Bệnh kèm theo 7</b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKemVv7" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" clearable placeholder="" style="width: 100%"
                    size="small" @get-item="getTenBenhKem7Vv" @change="onChangeBenhKem">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKemVv7" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Vào khoa điều trị - Bệnh kèm theo 8</b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKemVv8" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" clearable placeholder="" style="width: 100%"
                    size="small" @get-item="getTenBenhKem8Vv" @change="onChangeBenhKem">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKemVv8" size="small"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Vào khoa điều trị - Bệnh kèm theo 9</b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKemVv9" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" clearable placeholder="" style="width: 100%"
                    size="small" @get-item="getTenBenhKem9Vv" @change="onChangeBenhKem">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKemVv9" size="small"></el-input>
                </el-form-item>
              </v-col>
              <!-- <v-col cols="6" class="padding-cols">
                <el-form-item label="Ngày đẻ(mổ đẻ)">
                  <el-date-picker type="datetime" value-format="yyyy-MM-ddTHH:mm:ss" format="dd/MM/yyyy HH:mm" v-model="form.ngayDe"
                  size="small" style="width:100%"></el-date-picker>
                </el-form-item>
              </v-col> 
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Cách thức đẻ">
                  <el-input v-model="form.pPDe" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Kiểm soát tử cung">
                  <el-input v-model="form.cachKiemSoatTC" type="textarea"></el-input>
                </el-form-item>
              </v-col> -->
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Tai biến">
                  <el-radio-group v-model="form.taiBienYhhd" style="width: 100%">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Biến chứng">
                  <el-radio-group v-model="form.bienChungYhhd" style="width: 100%">
                    <el-radio :label="1">Có</el-radio>
                    <el-radio :label="2">Không</el-radio>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Ra viện - Bệnh chính</b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhChinhRv" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable
                    size="small" @get-item="getTenBenhChinhRv" :firstEmitGetItem="false">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhChinhRv" size="small" placeholder="Tên bệnh"></el-input>
                </el-form-item>
              </v-col>

              <v-col cols="12">
                <b>Ra viện - Bệnh kèm theo 1</b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKemRv1" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable
                    size="small" @get-item="getTenBenhKemRv1">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKemRv1" size="small" placeholder="Tên bệnh"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Ra viện - Bệnh kèm theo 2</b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKemRv2" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable
                    size="small" @get-item="getTenBenhKemRv2" @change="onChangeBenhKem">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKemRv2" size="small" placeholder="Tên bệnh"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Ra viện - Bệnh kèm theo 3 </b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKemRv3" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable
                    size="small" @get-item="getTenBenhKemRv3" @change="onChangeBenhKem">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKemRv3" size="small" placeholder="Tên bệnh"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Ra viện - Bệnh kèm theo 4 </b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKemRv4" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable
                    size="small" @get-item="getTenBenhKemRv4" @change="onChangeBenhKem">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKemRv4" size="small" placeholder="Tên bệnh"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Ra viện - Bệnh kèm theo 5 </b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKemRv5" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable
                    size="small" @get-item="getTenBenhKemRv5" @change="onChangeBenhKem">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKemRv5" size="small" placeholder="Tên bệnh"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Ra viện - Bệnh kèm theo 6 </b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKemRv6" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable
                    size="small" @get-item="getTenBenhKemRv6" @change="onChangeBenhKem">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKemRv6" size="small" placeholder="Tên bệnh"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Ra viện - Bệnh kèm theo 7 </b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKemRv7" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable
                    size="small" @get-item="getTenBenhKemRv7" @change="onChangeBenhKem">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKemRv7" size="small" placeholder="Tên bệnh"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Ra viện - Bệnh kèm theo 8 </b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKemRv8" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable
                    size="small" @get-item="getTenBenhKemRv8" @change="onChangeBenhKem">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKemRv8" size="small" placeholder="Tên bệnh"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12">
                <b>Ra viện - Bệnh kèm theo 9 </b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.maBenhKemRv9" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable
                    size="small" @get-item="getTenBenhKemRv9" @change="onChangeBenhKem">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenBenhKemRv9" size="small" placeholder="Tên bệnh"></el-input>
                </el-form-item>
              </v-col>



              <!-- <v-col cols="12" class="padding-cols">
                <el-form-item>
                  <br />
                  <el-checkbox @change="setModelFormCheckbox(BienChungSanKhoa)"
                    v-for="(item, index) in BienChungSanKhoa" :key="index" v-model="item.checkbox">{{ item.ten }}
                  </el-checkbox>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="mt-3">
                <b>Chẩn đoán trước phẫu thuật</b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.chuanDoanTruocPt"
                    :label="(item) => `${item.maBenh} - ${item.tenBenh}`" keyValue="maBenh" :apiFunc="getChanDoanBenh"
                    placeholder="" style="width: 100%" clearable size="small" @get-item="getTenChuanDoanTruocPt">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenChuanDoanTruocPt" size="small" placeholder="Tên bệnh"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="mt-3">
                <b>Chẩn đoán sau phẫu thuật</b>
                <el-form-item label="Mã bệnh">
                  <base-select-async v-model="form.chuanDoanSauPt" :label="(item) => `${item.maBenh} - ${item.tenBenh}`"
                    keyValue="maBenh" :apiFunc="getChanDoanBenh" placeholder="" style="width: 100%" clearable
                    size="small" @get-item="getTenChuanDoanSauPt">
                  </base-select-async>
                </el-form-item>
                <el-form-item label="Tên bệnh">
                  <el-input v-model="form.tenChuanDoanSauPt" size="small" placeholder="Tên bệnh"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="12" class="padding-cols">
                <el-form-item label="Phương pháp phẫu thuật">
                  <el-input v-model="form.phuongPhap" type="textarea"></el-input>
                </el-form-item>
              </v-col> -->
              <!-- <v-col cols="6" class="padding-cols">
                <el-form-item label="Trẻ sơ sinh" prop="donThai">
                  <el-radio-group v-model="form.donThai" style="width: 100%">
                    <div class="gender">
                      <el-radio :label="1">Đơn thai</el-radio>
                      <el-radio :label="2">Đa thai</el-radio>
                    </div>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Giới tính con" prop="gTCon">
                  <el-radio-group v-model="form.gTCon" style="width: 100%">
                    <div class="gender">
                      <el-radio :label="1">Trai</el-radio>
                      <el-radio :label="2">Gái</el-radio>
                    </div>
                  </el-radio-group>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Dị tật">
                  <el-input v-model="form.cuTheTatBamSinh" type="textarea"></el-input>
                </el-form-item>
              </v-col>
              <v-col cols="6" class="padding-cols">
                <el-form-item label="Cân nặng">
                  <el-input v-model="form.canNang" type="textarea"></el-input>
                </el-form-item>
              </v-col> -->
            </v-row>
          </div>
        </v-col>
      </v-row>
    </el-form>
  </div>
</template>

<script>
import * as apiBenhTat from "@/api/benh-tat.js";
import * as apiBenhTatCT from "@/api/benh-tat-yhct.js";
import store from '@/store'
export default {
  props: ["benhAn", "benhAnKhoaDieuTri", "benhAnPhuSan"],
  data: () => ({
    form: {
      maBenhNoiChuyenDenYhct: null,
      maBenhNoiChuyenDenYhhd: null,
      maBenhKkbyhhd: null,
      tenBenhNoiChuyenDenYhhd: null,
      tenBenhKkbyhhd: null,
      maBenhChinhVv: null,
      tenBenhChinhVv: null,
      maBenhChinhRv: null,
      tenBenhChinhRv: null,
      maBenhKemRv1: null,
      maBenhKemRv2: null,
      maBenhKemRv3: null,
      maBenhKemRv4: null,
      maBenhKemRv5: null,
      maBenhKemRv6: null,
      maBenhKemRv7: null,
      maBenhKemRv8: null,
      maBenhKemRv9: null,
      tenBenhKemRv1: null,
      tenBenhKemRv2: null,
      tenBenhKemRv3: null,
      tenBenhKemRv4: null,
      tenBenhKemRv5: null,
      tenBenhKemRv6: null,
      tenBenhKemRv7: null,
      tenBenhKemRv8: null,
      tenBenhKemRv9: null,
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
      taiBienYhct: null,
      taiBienYhhd: null,
      bienChungYhhd: null,
      chuanDoanTruocPt: null,
      chuanDoanSauPt: null,
      tenChuanDoanTruocPt: null,
      tenChuanDoanSauPt: null,
      phuongPhap: null,
      donThai: null,
      gTCon: null,
      cuTheTatBamSinh: null,
      canNang: null,
      vaoBuongDe: null,
      ngayDe: null,
      ngoi: null,
      pPDe: null,
      cachKiemSoatTC: null,

    },
    chanDoan: [
      {
        maChanDoan: null,
        tenChanDoan: null,
      },
    ],
    BienChungSanKhoa: [
      { ten: "Do phẫu thuật", checkbox: false },
      { ten: "Do gây mê", checkbox: false },
      { ten: "Do nhiễm khuẩn", checkbox: false },
      { ten: "Khác", checkbox: false },
    ],
    isClickBenhKem: false
  }),
  watch: {
    benhAn: async function (val) {
      for (let key in this.form) {
        if (val && val.hasOwnProperty(key)) {
          this.form[key] = val[key];
        }
      }
      // const data = await getSelectBox({ MaParent: '208' });
      // this.BienChungSanKhoa = this.setCheckbox(this.form.taiBienYhct, data.data);
    },
    benhAnPhuSan: async function (val) {
      for (let key in this.form) {
        if (val && val.hasOwnProperty(key)) {
          this.form[key] = val[key];
        }
      }
    },
    benhAnKhoaDieuTri: async function (val) {
      for (let key in this.form) {
        if (val && val.hasOwnProperty(key)) {
          this.form[key] = val[key];
        }
      }
      // const data = await getSelectBox({ MaParent: '058' });
      // this.BienChungSanKhoa = this.setCheckbox(this.form.taiBienYhct, data.data);
    },
    form: {
      handler(val) {
        this.$emit('get-chanDoan', val)
        store.dispatch("hosobenhan/setChanDoan", val)
      },
      deep: true
    },
    CHANDOAN: {
      handler(val) {
        for (let key in this.form) {
          if (val && val.hasOwnProperty(key)) {
            this.form[key] = val[key]
          }
        }
      },
      deep: true
    },
    TONGKETRAVIEN: {
      handler(val) {
        for (let key in this.form) {
          if (val && val.hasOwnProperty(key)) {
            this.form[key] = val[key]
          }
        }
      },
      deep: true
    }
  },
  computed: {
    TONGKETRAVIEN() {
      return this.$store.state.hosobenhan.tongKetRaVien
    },
    CHANDOAN() {
      return this.$store.state.hosobenhan.chanDoanYHHD
    },

  },
  mounted() {

  },
  methods: {

    onChangeBenhKem() {
      this.isClickBenhKem = true;
    },
    async getChanDoanBenh(params) {
      return await apiBenhTat.index(params);
    },
    async getChanDoanBenhCT(params) {
      return await apiBenhTatCT.index(params);
    },

    setCheckbox(model, checkBoxArray) {
      if (model) {
        let arrModel = model.split(",")
        arrModel = arrModel.map(item => item = item.trim())
        return checkBoxArray.map(item => {
          item.checkbox = false;
          if (arrModel.includes(item.ma)) {
            item.checkbox = true;
          }
          return item
        })
      }
      return checkBoxArray
    },
    setModelFormCheckbox(arrCheckbox) {
      let ma = "";
      arrCheckbox.forEach(item => {
        if (item.checkbox) {
          ma = ma + item.ma + ","
        }
      })
      this.form.maTienSu = ma;
    },

    getTenBenhNoiChuyenDenYhhd(item) {
      if (item) {
        this.form.tenBenhNoiChuyenDenYhhd = item.tenBenh;
      }
      else {
        this.form.tenBenhNoiChuyenDenYhhd = null
      }
    },
    getTenBenhKkbyhhd(item) {
      if (item) {
        this.form.tenBenhKkbyhhd = item.tenBenh;
      }
      else {
        this.form.tenBenhKkbyhhd = null
      }
    },
    getTenBenhChinhVv(item) {
      if (item) {
        this.form.tenBenhChinhVv = item.tenBenh;
      }
      else {
        this.form.tenBenhChinhVv = null
      }
    },
    getTenBenhKem1Vv(item) {
      if (item) {
        this.form.tenBenhKemVv1 = item.tenBenh;

      } else {
        this.form.tenBenhKemVv1 = null;
      }
    },
    getTenBenhKem2Vv(item) {
      if (item) {
        this.form.tenBenhKemVv2 = item.tenBenh;

      } else {
        this.form.tenBenhKemVv2 = null;
      }
    },
    getTenBenhKem3Vv(item) {
      if (item) {
        this.form.tenBenhKemVv3 = item.tenBenh;

      } else {
        this.form.tenBenhKemVv3 = null;
      }
    },
    getTenBenhKem4Vv(item) {
      if (item) {
        this.form.tenBenhKemVv4 = item.tenBenh;

      } else {
        this.form.tenBenhKemVv4 = null;
      }
    },
    getTenBenhKem5Vv(item) {
      if (item) {
        this.form.tenBenhKemVv5 = item.tenBenh;

      } else {
        this.form.tenBenhKemVv5 = null;
      }
    },
    getTenBenhKem6Vv(item) {
      if (item) {
        this.form.tenBenhKemVv6 = item.tenBenh;

      } else {
        this.form.tenBenhKemVv6 = null;
      }
    },
    getTenBenhKem7Vv(item) {
      if (item) {
        this.form.tenBenhKemVv7 = item.tenBenh;

      } else {
        this.form.tenBenhKemVv7 = null;
      }
    },
    getTenBenhKem8Vv(item) {
      if (item) {
        this.form.tenBenhKemVv8 = item.tenBenh;

      } else {
        this.form.tenBenhKemVv8 = null;
      }
    },
    getTenBenhKem9Vv(item) {
      if (item) {
        this.form.tenBenhKemVv9 = item.tenBenh;

      } else {
        this.form.tenBenhKemVv9 = null;
      }
    },


    getTenBenhChinhRv(item) {
      if (item) {
        this.form.tenBenhChinhRv = item.tenBenh;
      }
      else {
        this.form.tenBenhChinhRv = null
      }
    },

    getTenBenhKemRv1(item) {
      if (item) {
        this.form.tenBenhKemRv1 = item.tenBenh;
      }
      else {
        this.form.tenBenhKemRv1 = null
      }
    },

    getTenBenhKemRv2(item) {
      if (item) {
        this.form.tenBenhKemRv2 = item.tenBenh;
      }
      else {
        this.form.tenBenhKemRv2 = null
      }
    },

    getTenBenhKemRv3(item) {
      if (item) {
        this.form.tenBenhKemRv3 = item.tenBenh;
      }
      else {
        this.form.tenBenhKemRv3 = null
      }
    },
    getTenBenhKemRv4(item) {
      if (item) {
        this.form.tenBenhKemRv4 = item.tenBenh;

      } else {
        this.form.tenBenhKemRv4 = null;
      }
    },
    getTenBenhKemRv5(item) {
      if (item) {
        this.form.tenBenhKemRv5 = item.tenBenh;

      } else {
        this.form.tenBenhKemRv5 = null;
      }
    },
    getTenBenhKemRv6(item) {
      if (item) {
        this.form.tenBenhKemRv6 = item.tenBenh;

      } else {
        this.form.tenBenhKemRv6 = null;
      }
    },
    getTenBenhKemRv7(item) {
      if (item) {
        this.form.tenBenhKemRv7 = item.tenBenh;

      } else {
        this.form.tenBenhKemRv7 = null;
      }
    },
    getTenBenhKemRv8(item) {
      if (item) {
        this.form.tenBenhKemRv8 = item.tenBenh;

      } else {
        this.form.tenBenhKemRv8 = null;
      }
    },
    getTenBenhKemRv9(item) {
      if (item) {
        this.form.tenBenhKemRv9 = item.tenBenh;

      } else {
        this.form.tenBenhKemRv9 = null;
      }
    },
  },
};
</script>

<style scoped>
.padding-cols {
  padding-bottom: 0px !important;
  padding-top: 0px !important;
}
</style>
