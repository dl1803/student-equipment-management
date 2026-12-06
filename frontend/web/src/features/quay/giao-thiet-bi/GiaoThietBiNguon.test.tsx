// @vitest-environment jsdom
// SCR-NV-05 Chọn nguồn giao và kiểm tra nguồn bằng fixture HTTP (D14-T).
import { fireEvent, screen, waitFor, within } from "@testing-library/react";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import {
  ganBoChuyenDoi,
  traVe,
  type BoChuyenDoi,
  type CauHinhYeuCau,
  type PhanHoiHttp,
} from "@/shared/api/giaLapHttp";
import { xoaPhien } from "@/shared/api/session/phien";
import type {
  DangKyChoQuay,
  KetQuaKiemTraNguon,
  PhieuYeuCauMuonQuay,
  SinhVienTheInfo,
  TraCuuThietBiItem,
} from "@/shared/api/types";
import {
  hienThiVoiNguCanh,
  NHAN_VIEN_MAU,
} from "@/shared/testing/nguCanhKiemThu";
import { GiaoThietBiNguonScreen } from "./GiaoThietBiNguonScreen";
import {
  LuongGiaoThietBiContext,
  type GiaTriLuongGiaoThietBi,
} from "./LuongGiaoThietBi";

const dieuHuong = vi.hoisted(() => ({
  push: vi.fn<(tuyen: string) => void>(),
  replace: vi.fn<(tuyen: string) => void>(),
}));
vi.mock("next/navigation", () => ({
  useRouter: () => dieuHuong,
  usePathname: () => "/nv/giao-thiet-bi/nguon",
}));

const PHONG_A1 = NHAN_VIEN_MAU.dsPhong[0]?.maPhong ?? "";
const PHONG_B2 = NHAN_VIEN_MAU.dsPhong[1]?.maPhong ?? "";
const LOAI_LAPTOP = "019c0000-0000-7000-8000-00000000c001";
const LOAI_MAY_CHIEU = "019c0000-0000-7000-8000-00000000c002";

const SV: SinhVienTheInfo = {
  maSV: "24520001",
  hoTen: "Nguyễn Văn An",
  lop: "KTPM2024.1",
  khoa: "Công nghệ phần mềm",
  maNhom: "SV_THUONG",
  tenNhom: "Sinh viên thường",
  hanThe: "2028-08-31",
  trangThaiHoc: "DANG_HOC",
  trangThaiQuyenMuon: "BINH_THUONG",
  soThietBiDangMuon: 0,
  soThietBiToiDa: 3,
  dsBienBanChuaNop: [],
  hopLe: true,
  dsLyDoKhongHopLe: [],
};

function phieu(
  ma: string,
  sinhVien: { maSV: string; hoTen: string },
): PhieuYeuCauMuonQuay {
  return {
    maYeuCau: ma,
    maSV: sinhVien.maSV,
    maPhong: PHONG_A1,
    tenPhong: "Phòng thiết bị A1",
    thoiGianGui: "2026-11-28T01:00:00Z",
    thoiGianMuonDuKienGio: 4,
    trangThai: "DA_DUYET",
    lyDoTuChoi: null,
    thoiDiemDuyet: "2026-11-28T02:00:00Z",
    hanGiuCho: "2026-11-28T10:00:00Z",
    dsLoaiVaSoLuong: [{ maLoai: LOAI_LAPTOP, tenLoai: "Laptop", soLuong: 1 }],
    sinhVien: { ...sinhVien, lop: null },
  };
}

// Phiếu của SV khác đứng trước: danh sách KHÔNG lọc theo SV đang giao.
const DS_PHIEU = [
  phieu("YC-261128-000002", { maSV: "24529999", hoTen: "Trần Thị Bình" }),
  phieu("YC-261128-000001", { maSV: SV.maSV, hoTen: SV.hoTen }),
];

function dangKy(
  ma: string,
  trangThai: DangKyChoQuay["trangThai"],
  sinhVien: { maSV: string; hoTen: string },
): DangKyChoQuay {
  return {
    maDangKy: ma,
    maPhong: PHONG_A1,
    tenPhong: "Phòng thiết bị A1",
    maLoai: LOAI_LAPTOP,
    tenLoai: "Laptop",
    thoiDiemDangKy: "2026-11-27T01:00:00Z",
    soThuTuCho: trangThai === "DANG_CHO" ? 2 : null,
    trangThai,
    hanGiuCho: trangThai === "DA_THONG_BAO" ? "2026-11-28T10:00:00Z" : null,
    sinhVien: { ...sinhVien, lop: null },
  };
}

const DS_DANG_KY = [
  dangKy("DK-261127-000001", "DA_THONG_BAO", {
    maSV: SV.maSV,
    hoTen: SV.hoTen,
  }),
  dangKy("DK-261127-000002", "DANG_CHO", {
    maSV: "24529999",
    hoTen: "Trần Thị Bình",
  }),
];

function loai(
  ma: string,
  ten: string,
  soLuongKhaDung: number,
): TraCuuThietBiItem {
  return {
    maLoai: ma,
    tenLoai: ten,
    hangSanXuat: null,
    maPhong: PHONG_A1,
    tenPhong: "Phòng thiết bị A1",
    coSo: "Cơ sở Linh Trung",
    soLuongKhaDung,
  };
}

const DS_LOAI = [
  loai(LOAI_LAPTOP, "Laptop", 5),
  loai(LOAI_MAY_CHIEU, "Máy chiếu", 0),
];

function ketQua(thayDoi: Partial<KetQuaKiemTraNguon> = {}): KetQuaKiemTraNguon {
  return {
    hopLe: true,
    dsLyDo: [],
    sinhVien: { maSV: SV.maSV, hoTen: SV.hoTen, lop: SV.lop ?? null },
    maPhong: PHONG_A1,
    tenPhong: "Phòng thiết bị A1",
    dsLoaiVaSoLuong: [{ maLoai: LOAI_LAPTOP, tenLoai: "Laptop", soLuong: 1 }],
    dsViTriLayHang: [
      {
        maLoai: LOAI_LAPTOP,
        tenLoai: "Laptop",
        tenPhong: "Phòng thiết bị A1",
        viTriKe: "2",
        viTriTu: "3",
        soThietBiSanSang: 4,
      },
      {
        maLoai: LOAI_LAPTOP,
        tenLoai: "Laptop",
        tenPhong: "Phòng thiết bị A1",
        viTriKe: null,
        viTriTu: null,
        soThietBiSanSang: 1,
      },
    ],
    ...thayDoi,
  };
}

function trang<T>(danhSach: ReadonlyArray<T>) {
  return { tongSo: danhSach.length, trang: 1, kichThuoc: 20, danhSach };
}

function mayChu(
  kiemTraNguon: (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp> = (cfg) =>
    traVe(cfg, 200, ketQua()),
) {
  const goi = vi.fn<BoChuyenDoi>((cfg) => {
    const url = cfg.url ?? "";
    if (url === "/quay/phieu-yeu-cau-muon")
      return traVe(cfg, 200, trang(DS_PHIEU));
    if (url === "/quay/danh-sach-cho")
      return traVe(cfg, 200, trang(DS_DANG_KY));
    if (url === "/quay/loai-thiet-bi") return traVe(cfg, 200, trang(DS_LOAI));
    if (url === "/quay/phieu-muon/kiem-tra-nguon") return kiemTraNguon(cfg);
    return traVe(cfg, 404, { status: 404, maLoi: "KHONG_TIM_THAY" });
  });
  ganBoChuyenDoi({ api: goi });
  return goi;
}

function nguCanh(): GiaTriLuongGiaoThietBi {
  return {
    sinhVien: SV,
    nguon: null,
    dsThietBi: [],
    phieuDaLap: null,
    ghiNhanSinhVien: vi.fn(),
    ghiNhanNguon: vi.fn(),
    ghiNhanPhieuDaLap: vi.fn(),
    themThietBi: vi.fn(),
    capNhatThietBi: vi.fn(),
    xoaThietBi: vi.fn(),
    datLai: vi.fn(),
    danhDauQuayLai: vi.fn(),
  };
}

function hienThi() {
  const giaTri = nguCanh();
  hienThiVoiNguCanh(
    <LuongGiaoThietBiContext.Provider value={giaTri}>
      <GiaoThietBiNguonScreen />
    </LuongGiaoThietBiContext.Provider>,
  );
  return giaTri;
}

function nut(ten: string): HTMLButtonElement {
  const n = screen.getByRole("button", { name: ten });
  if (!(n instanceof HTMLButtonElement)) throw new Error("Không phải nút");
  return n;
}

function oChon(ten: string): HTMLInputElement {
  const o = screen.getByRole("radio", { name: ten });
  if (!(o instanceof HTMLInputElement)) throw new Error("Không phải radio");
  return o;
}

function thanGuiKiemTra(goi: ReturnType<typeof mayChu>): unknown {
  const lan = goi.mock.calls.find(
    (c) => c[0].url === "/quay/phieu-muon/kiem-tra-nguon",
  );
  return JSON.parse(String(lan?.[0].data));
}

function soLanGet(goi: ReturnType<typeof mayChu>, url: string): number {
  return goi.mock.calls.filter((c) => c[0].url === url).length;
}

beforeEach(() => {
  vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "https://api.test");
  xoaPhien();
  dieuHuong.push.mockClear();
  dieuHuong.replace.mockClear();
});
afterEach(() => {
  vi.unstubAllEnvs();
});

describe("SCR-NV-05 Chọn nguồn giao và kiểm tra nguồn", () => {
  it("mặc định: nhắc lại SV, phòng đầu tiên, nguồn Phiếu yêu cầu Đã duyệt của phòng; không lọc theo SV, dòng của SV đang giao được làm nổi bật", async () => {
    const goi = mayChu();
    hienThi();

    expect(screen.getByText(SV.maSV)).toBeTruthy();
    const phong = screen.getByLabelText("Phòng");
    if (!(phong instanceof HTMLSelectElement))
      throw new Error("Không phải select");
    expect(phong.value).toBe(PHONG_A1);
    expect(
      screen
        .getByRole("radio", { name: "Phiếu yêu cầu" })
        .getAttribute("aria-checked"),
    ).toBe("true");

    await screen.findByText("YC-261128-000002");
    const cauHinh = goi.mock.calls.find(
      (c) => c[0].url === "/quay/phieu-yeu-cau-muon",
    )?.[0];
    expect(cauHinh?.params).toMatchObject({
      trangThai: "DA_DUYET",
      maPhong: PHONG_A1,
    });
    expect(cauHinh?.params).not.toHaveProperty("maSV");

    const dongCuaSV = screen.getByText("YC-261128-000001").closest("tr");
    expect(dongCuaSV?.textContent).toContain("sinh viên đang giao");
    expect(dongCuaSV?.className).toContain("bg-surface-selected");
    const dongKhac = screen.getByText("YC-261128-000002").closest("tr");
    expect(dongKhac?.textContent).not.toContain("sinh viên đang giao");
    expect(nut("Kiểm tra nguồn").disabled).toBe(true);
    expect(nut("Tiếp tục").disabled).toBe(true);
  });

  it("Phiếu yêu cầu hợp lệ, cùng SV → gửi đúng biến thể; hiển thị kết quả và vị trí; Tiếp tục ghi nguồn vào ngữ cảnh rồi sang bước 3", async () => {
    const goi = mayChu();
    const giaTri = hienThi();
    await screen.findByText("YC-261128-000001");

    fireEvent.click(oChon("Chọn phiếu YC-261128-000001"));
    fireEvent.click(nut("Kiểm tra nguồn"));

    await screen.findByText("Hợp lệ");
    expect(thanGuiKiemTra(goi)).toEqual({
      nguon: "PHIEU_YEU_CAU",
      maYeuCau: "YC-261128-000001",
    });
    expect(
      screen.getByText("24520001 · Nguyễn Văn An · KTPM2024.1"),
    ).toBeTruthy();
    const theKetQua = screen.getByText("Kết quả kiểm tra nguồn").parentElement;
    if (theKetQua === null) throw new Error("Không thấy thẻ kết quả");
    expect(within(theKetQua).getByText("Laptop × 1")).toBeTruthy();
    expect(screen.getByText("Kệ 2 · Tủ 3")).toBeTruthy();
    expect(screen.getByText("Chưa ghi vị trí")).toBeTruthy();
    expect(
      screen.queryByText("Sinh viên của nguồn khác với thẻ đã quét"),
    ).toBeNull();

    expect(nut("Tiếp tục").disabled).toBe(false);
    fireEvent.click(nut("Tiếp tục"));
    expect(giaTri.ghiNhanNguon).toHaveBeenCalledWith({
      yeuCau: { nguon: "PHIEU_YEU_CAU", maYeuCau: "YC-261128-000001" },
      ketQua: ketQua(),
    });
    expect(dieuHuong.push).toHaveBeenCalledWith("/nv/giao-thiet-bi/thiet-bi");
  });

  it("G1 (ĐX-UI-14): SV của nguồn khác thẻ đã quét → cảnh báo; Tiếp tục vô hiệu dù hopLe = true", async () => {
    mayChu((cfg) =>
      traVe(
        cfg,
        200,
        ketQua({
          sinhVien: { maSV: "24529999", hoTen: "Trần Thị Bình", lop: null },
        }),
      ),
    );
    const giaTri = hienThi();
    await screen.findByText("YC-261128-000002");

    fireEvent.click(oChon("Chọn phiếu YC-261128-000002"));
    fireEvent.click(nut("Kiểm tra nguồn"));

    const canhBao = await screen.findByText(
      "Sinh viên của nguồn khác với thẻ đã quét",
    );
    expect(canhBao.closest("[data-tong]")?.getAttribute("data-tong")).toBe(
      "warning",
    );
    expect(screen.getByText(/Chưa có quy định giao thiết bị/)).toBeTruthy();
    expect(screen.getByText("Hợp lệ")).toBeTruthy();
    expect(nut("Tiếp tục").disabled).toBe(true);
    fireEvent.click(nut("Tiếp tục"));
    expect(giaTri.ghiNhanNguon).not.toHaveBeenCalled();
  });

  it("E2: hopLe = false có GIU_CHO_HET_HAN → lý do, Tiếp tục vô hiệu, tải lại danh sách nguồn", async () => {
    const goi = mayChu((cfg) =>
      traVe(
        cfg,
        200,
        ketQua({
          hopLe: false,
          dsLyDo: [
            { maLoi: "GIU_CHO_HET_HAN", thongDiep: "Giữ chỗ đã hết hạn" },
          ],
        }),
      ),
    );
    hienThi();
    await screen.findByText("YC-261128-000001");
    const truoc = soLanGet(goi, "/quay/phieu-yeu-cau-muon");

    fireEvent.click(oChon("Chọn phiếu YC-261128-000001"));
    fireEvent.click(nut("Kiểm tra nguồn"));

    await screen.findByText("Không hợp lệ");
    expect(screen.getByText("Giữ chỗ đã hết hạn")).toBeTruthy();
    expect(screen.getByText(/Giữ chỗ của nguồn này đã hết hạn/)).toBeTruthy();
    expect(nut("Tiếp tục").disabled).toBe(true);
    // Bỏ dòng đã hết giữ chỗ: không gửi lại mã cũ.
    expect(oChon("Chọn phiếu YC-261128-000001").checked).toBe(false);
    expect(nut("Kiểm tra nguồn").disabled).toBe(true);
    await waitFor(() =>
      expect(soLanGet(goi, "/quay/phieu-yeu-cau-muon")).toBeGreaterThan(truoc),
    );
  });

  it("Danh sách chờ: chỉ dòng Đã thông báo chọn được; gửi biến thể DANG_KY_CHO", async () => {
    const goi = mayChu();
    hienThi();

    fireEvent.click(screen.getByRole("radio", { name: "Danh sách chờ" }));
    await screen.findByText("Trần Thị Bình", { exact: false });

    expect(
      oChon("Chọn đăng ký DK-261127-000002 của Trần Thị Bình").disabled,
    ).toBe(true);
    const daThongBao = oChon("Chọn đăng ký DK-261127-000001 của Nguyễn Văn An");
    expect(daThongBao.disabled).toBe(false);
    fireEvent.click(daThongBao);
    fireEvent.click(nut("Kiểm tra nguồn"));

    await screen.findByText("Hợp lệ");
    expect(thanGuiKiemTra(goi)).toEqual({
      nguon: "DANG_KY_CHO",
      maDangKy: "DK-261127-000001",
    });
  });

  it("Danh sách chờ: đổi bộ lọc loại → bỏ dòng đã chọn, Kiểm tra nguồn vô hiệu (không gửi dòng đã khuất)", async () => {
    mayChu();
    hienThi();
    fireEvent.click(screen.getByRole("radio", { name: "Danh sách chờ" }));
    await screen.findByText("Trần Thị Bình", { exact: false });
    fireEvent.click(oChon("Chọn đăng ký DK-261127-000001 của Nguyễn Văn An"));
    expect(nut("Kiểm tra nguồn").disabled).toBe(false);

    fireEvent.change(screen.getByLabelText("Loại thiết bị"), {
      target: { value: LOAI_MAY_CHIEU },
    });

    expect(nut("Kiểm tra nguồn").disabled).toBe(true);
  });

  it("Mượn trực tiếp: loại hết hàng không chọn được; số lượng 1..khả dụng; gửi biến thể TRUC_TIEP với maSV, maPhong", async () => {
    const goi = mayChu();
    hienThi();

    fireEvent.click(screen.getByRole("radio", { name: "Mượn trực tiếp" }));
    await screen.findByText("Máy chiếu");
    expect(oChon("Chọn loại Máy chiếu").disabled).toBe(true);
    expect(screen.getByText("Hết hàng")).toBeTruthy();

    fireEvent.click(oChon("Chọn loại Laptop"));
    const soLuong = screen.getByLabelText(/Số lượng Laptop/);
    fireEvent.change(soLuong, { target: { value: "6" } });
    expect(screen.getByText("Tối đa 5")).toBeTruthy();
    expect(nut("Kiểm tra nguồn").disabled).toBe(true);
    fireEvent.change(soLuong, { target: { value: "0" } });
    expect(screen.getByText("Nhập số nguyên từ 1")).toBeTruthy();

    fireEvent.change(soLuong, { target: { value: "2" } });
    fireEvent.click(nut("Kiểm tra nguồn"));
    await screen.findByText("Hợp lệ");
    expect(thanGuiKiemTra(goi)).toEqual({
      nguon: "TRUC_TIEP",
      maSV: SV.maSV,
      maPhong: PHONG_A1,
      dsLoaiVaSoLuong: [{ maLoai: LOAI_LAPTOP, soLuong: 2 }],
    });
  });

  it("403 PHONG_CHUA_CAP_QUYEN → báo phòng chưa được cấp quyền; Tiếp tục vô hiệu", async () => {
    mayChu((cfg) =>
      traVe(cfg, 403, { status: 403, maLoi: "PHONG_CHUA_CAP_QUYEN" }),
    );
    hienThi();
    await screen.findByText("YC-261128-000001");

    fireEvent.click(oChon("Chọn phiếu YC-261128-000001"));
    fireEvent.click(nut("Kiểm tra nguồn"));

    const tb = await screen.findByText("Phòng này chưa được cấp quyền cho bạn");
    expect(tb.closest("[data-tong]")?.getAttribute("data-tong")).toBe("danger");
    expect(nut("Tiếp tục").disabled).toBe(true);
  });

  it("404 → nguồn không còn: bỏ dòng đã chọn, báo và tải lại danh sách", async () => {
    const goi = mayChu((cfg) =>
      traVe(cfg, 404, { status: 404, maLoi: "KHONG_TIM_THAY" }),
    );
    hienThi();
    await screen.findByText("YC-261128-000001");
    const truoc = soLanGet(goi, "/quay/phieu-yeu-cau-muon");

    fireEvent.click(oChon("Chọn phiếu YC-261128-000001"));
    fireEvent.click(nut("Kiểm tra nguồn"));

    await screen.findByText(/Nguồn này không còn tồn tại/);
    expect(oChon("Chọn phiếu YC-261128-000001").checked).toBe(false);
    expect(nut("Kiểm tra nguồn").disabled).toBe(true);
    await waitFor(() =>
      expect(soLanGet(goi, "/quay/phieu-yeu-cau-muon")).toBeGreaterThan(truoc),
    );
  });

  it("đổi phòng → bỏ kết quả kiểm tra và dòng đã chọn, tải danh sách của phòng mới", async () => {
    const goi = mayChu();
    hienThi();
    await screen.findByText("YC-261128-000001");
    fireEvent.click(oChon("Chọn phiếu YC-261128-000001"));
    fireEvent.click(nut("Kiểm tra nguồn"));
    await screen.findByText("Hợp lệ");

    fireEvent.change(screen.getByLabelText("Phòng"), {
      target: { value: PHONG_B2 },
    });

    expect(screen.queryByText("Hợp lệ")).toBeNull();
    expect(nut("Tiếp tục").disabled).toBe(true);
    await waitFor(() =>
      expect(
        goi.mock.calls.some(
          (c) =>
            c[0].url === "/quay/phieu-yeu-cau-muon" &&
            c[0].params?.maPhong === PHONG_B2,
        ),
      ).toBe(true),
    );
    const bang = screen.getByRole("table", {
      name: "Phiếu yêu cầu Đã duyệt của phòng",
    });
    expect(
      within(bang).queryAllByRole("radio", { checked: true }),
    ).toHaveLength(0);
  });
});
