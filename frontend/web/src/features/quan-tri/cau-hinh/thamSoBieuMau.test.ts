// Bộ chuyển đổi biểu mẫu SCR-QT-08 (UI-Screens 7.8): hàm thuần, không cần màn hình.
import { describe, expect, it } from "vitest";
import type { ThamSoHeThong } from "./api";
import {
  THONG_DIEP_GIO_QUAY,
  TRUONG_SO_NGUYEN,
  chuaThietLapGioQuay,
  giaTriBieuMau,
  kiemTraGioQuay,
  yeuCauTuBieuMau,
} from "./thamSoBieuMau";

const THAM_SO: ThamSoHeThong = {
  soNgayKhoa: 3,
  thoiGianGiuChoPhut: 30,
  anHanPhut: 15,
  soGioGiaHanToiDa: 2,
  nguongViPham: 3,
  soLanDangNhapSaiToiDa: 5,
  gioMoCua: "07:30:00",
  gioDongCua: "17:00:00",
};

describe("giaTriBieuMau", () => {
  it("đổi số thành chuỗi và giờ HH:mm:ss thành HH:mm", () => {
    expect(giaTriBieuMau(THAM_SO)).toEqual({
      soNgayKhoa: "3",
      thoiGianGiuChoPhut: "30",
      anHanPhut: "15",
      soGioGiaHanToiDa: "2",
      nguongViPham: "3",
      soLanDangNhapSaiToiDa: "5",
      gioMoCua: "07:30",
      gioDongCua: "17:00",
    });
  });

  it("giờ null hoặc rỗng → ô trống, không điền mặc định", () => {
    const g = giaTriBieuMau({ ...THAM_SO, gioMoCua: null, gioDongCua: "" });
    expect(g.gioMoCua).toBe("");
    expect(g.gioDongCua).toBe("");
  });
});

describe("chuaThietLapGioQuay", () => {
  it("chỉ true khi cả hai giờ trống", () => {
    expect(
      chuaThietLapGioQuay({ ...THAM_SO, gioMoCua: null, gioDongCua: null }),
    ).toBe(true);
    expect(chuaThietLapGioQuay({ ...THAM_SO, gioMoCua: null })).toBe(false);
    expect(chuaThietLapGioQuay(THAM_SO)).toBe(false);
  });
});

describe("kiemTraGioQuay", () => {
  it("cùng trống hoặc cặp hợp lệ → không lỗi", () => {
    expect(kiemTraGioQuay("", "")).toEqual({});
    expect(kiemTraGioQuay("07:30", "17:00")).toEqual({});
  });

  it("giờ mở không nhỏ hơn giờ đóng → lỗi ở giờ đóng", () => {
    const loi = { gioDongCua: THONG_DIEP_GIO_QUAY.MO_KHONG_NHO_HON_DONG };
    expect(kiemTraGioQuay("17:00", "07:30")).toEqual(loi);
    expect(kiemTraGioQuay("07:30", "07:30")).toEqual(loi);
  });

  it("chỉ một trong hai giờ có giá trị → lỗi ở ô còn trống", () => {
    expect(kiemTraGioQuay("07:30", "")).toEqual({
      gioDongCua: THONG_DIEP_GIO_QUAY.THIEU_GIO_DONG,
    });
    expect(kiemTraGioQuay("", "17:00")).toEqual({
      gioMoCua: THONG_DIEP_GIO_QUAY.THIEU_GIO_MO,
    });
  });

  it("sai định dạng HH:mm → lỗi ở đúng ô", () => {
    expect(kiemTraGioQuay("7:30", "17:00")).toEqual({
      gioMoCua: THONG_DIEP_GIO_QUAY.SAI_DINH_DANG,
    });
    expect(kiemTraGioQuay("24:00", "17:00")).toEqual({
      gioMoCua: THONG_DIEP_GIO_QUAY.SAI_DINH_DANG,
    });
    expect(kiemTraGioQuay("07:30", "17:60")).toEqual({
      gioDongCua: THONG_DIEP_GIO_QUAY.SAI_DINH_DANG,
    });
  });
});

describe("yeuCauTuBieuMau", () => {
  const goc = giaTriBieuMau(THAM_SO);

  it("gửi đủ tám trường, số là number, giờ HH:mm", () => {
    expect(yeuCauTuBieuMau(goc)).toEqual({
      ...THAM_SO,
      gioMoCua: "07:30",
      gioDongCua: "17:00",
    });
  });

  it("cả hai giờ trống → gửi null", () => {
    expect(yeuCauTuBieuMau({ ...goc, gioMoCua: "", gioDongCua: "" })).toEqual({
      ...THAM_SO,
      gioMoCua: null,
      gioDongCua: null,
    });
  });

  it("số nguyên sai cú pháp (âm, thập phân, rỗng, đuôi chữ) → null", () => {
    expect(yeuCauTuBieuMau({ ...goc, soNgayKhoa: "-1" })).toBeNull();
    expect(yeuCauTuBieuMau({ ...goc, anHanPhut: "1.5" })).toBeNull();
    expect(yeuCauTuBieuMau({ ...goc, nguongViPham: "" })).toBeNull();
    expect(yeuCauTuBieuMau({ ...goc, soGioGiaHanToiDa: "2a" })).toBeNull();
  });

  it("cặp giờ sai → null", () => {
    expect(yeuCauTuBieuMau({ ...goc, gioMoCua: "18:00" })).toBeNull();
  });

  it("số 0 hợp lệ ở client (miền giá trị do máy chủ kiểm)", () => {
    expect(
      yeuCauTuBieuMau({ ...goc, thoiGianGiuChoPhut: "0" })?.thoiGianGiuChoPhut,
    ).toBe(0);
  });
});

describe("TRUONG_SO_NGUYEN", () => {
  it("đủ sáu trường theo thứ tự UI-Screens 7.8", () => {
    expect(TRUONG_SO_NGUYEN.map((t) => t.ten)).toEqual([
      "soNgayKhoa",
      "thoiGianGiuChoPhut",
      "anHanPhut",
      "soGioGiaHanToiDa",
      "nguongViPham",
      "soLanDangNhapSaiToiDa",
    ]);
  });
});
