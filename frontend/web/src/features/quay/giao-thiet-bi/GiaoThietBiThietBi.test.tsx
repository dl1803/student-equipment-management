// @vitest-environment jsdom
// SCR-NV-06 Thêm thiết bị và ghi tình trạng ban đầu bằng fixture HTTP (D15-T).
import { fireEvent, screen, waitFor, within } from "@testing-library/react";
import { useEffect, type ReactNode } from "react";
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
  KetQuaKiemTraNguon,
  SinhVienTheInfo,
  ThietBiKiemTra,
} from "@/shared/api/types";
import { hienThiVoiNguCanh } from "@/shared/testing/nguCanhKiemThu";
import {
  kiemTraBanNhap,
  thanhThietBiGiao,
  type ThietBiNhap,
} from "./banNhapThietBi";
import { GiaoThietBiThietBiScreen } from "./GiaoThietBiThietBiScreen";
import {
  LuongGiaoThietBiProvider,
  useLuongGiaoThietBi,
} from "./LuongGiaoThietBi";

const dieuHuong = vi.hoisted(() => ({
  push: vi.fn<(tuyen: string) => void>(),
  replace: vi.fn<(tuyen: string) => void>(),
}));
vi.mock("next/navigation", () => ({
  useRouter: () => dieuHuong,
  usePathname: () => "/nv/giao-thiet-bi/thiet-bi",
}));

const PHONG = "019c0000-0000-7000-8000-00000000b001";
const LAPTOP = "019c0000-0000-7000-8000-00000000c001";
const MAY_CHIEU = "019c0000-0000-7000-8000-00000000c002";

const SV = {
  maSV: "24520001",
  hoTen: "Nguyễn Văn An",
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
} satisfies SinhVienTheInfo;

const KET_QUA_NGUON: KetQuaKiemTraNguon = {
  hopLe: true,
  dsLyDo: [],
  sinhVien: { maSV: SV.maSV, hoTen: SV.hoTen, lop: null },
  maPhong: PHONG,
  tenPhong: "Phòng thiết bị A1",
  dsLoaiVaSoLuong: [
    { maLoai: LAPTOP, tenLoai: "Laptop", soLuong: 2 },
    { maLoai: MAY_CHIEU, tenLoai: "Máy chiếu", soLuong: 1 },
  ],
  dsViTriLayHang: [
    {
      maLoai: LAPTOP,
      tenLoai: "Laptop",
      tenPhong: "Phòng thiết bị A1",
      viTriKe: "2",
      viTriTu: "3",
      soThietBiSanSang: 4,
    },
  ],
};

function thietBi(ma: string, maLoai = LAPTOP): ThietBiKiemTra {
  return {
    maThietBi: ma,
    tenThietBi: maLoai === LAPTOP ? "Laptop Dell 5420" : "Máy chiếu Epson",
    maLoai,
    tenLoai: maLoai === LAPTOP ? "Laptop" : "Máy chiếu",
    maPhong: PHONG,
    tenPhong: "Phòng thiết bị A1",
    viTriKe: "2",
    viTriTu: null,
  };
}

function mayChu(
  traLoi: (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp> = (cfg) => {
    const than: unknown = JSON.parse(String(cfg.data));
    const lay = (k: string): string => {
      const v: unknown =
        typeof than === "object" && than !== null ? Reflect.get(than, k) : "";
      return typeof v === "string" ? v : "";
    };
    return traVe(cfg, 200, thietBi(lay("maThietBi"), lay("maLoai")));
  },
) {
  const goi = vi.fn<BoChuyenDoi>((cfg) => traLoi(cfg));
  ganBoChuyenDoi({ api: goi });
  return goi;
}

/** Dựng ngữ cảnh thật đã có SV và nguồn (như sau bước 2) rồi mới vẽ màn hình. */
function KhoiTao({ children }: { children: ReactNode }) {
  const { ghiNhanSinhVien, ghiNhanNguon, nguon } = useLuongGiaoThietBi();
  useEffect(() => {
    ghiNhanSinhVien(SV);
    ghiNhanNguon({
      yeuCau: { nguon: "PHIEU_YEU_CAU", maYeuCau: "YC-261128-000001" },
      ketQua: KET_QUA_NGUON,
    });
  }, [ghiNhanSinhVien, ghiNhanNguon]);
  return nguon !== null ? children : null;
}

function hienThi() {
  return hienThiVoiNguCanh(
    <LuongGiaoThietBiProvider>
      <KhoiTao>
        <GiaoThietBiThietBiScreen />
      </KhoiTao>
    </LuongGiaoThietBiProvider>,
  );
}

function oMa(): HTMLInputElement {
  const o = screen.getByLabelText("Mã thiết bị");
  if (!(o instanceof HTMLInputElement)) throw new Error("Không phải input");
  return o;
}

function quet(ma: string) {
  fireEvent.change(oMa(), { target: { value: ma } });
  fireEvent.keyDown(oMa(), { key: "Enter" });
}

function dongLoai(ten: string): HTMLElement {
  const bang = screen.getByRole("table", {
    name: "Loại cần giao, số đã thêm và vị trí lấy hàng",
  });
  const dong = within(bang).getByText(ten).closest("tr");
  if (dong === null) throw new Error("Không thấy dòng");
  return dong;
}

beforeEach(() => {
  vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "https://api.test");
  xoaPhien();
  dieuHuong.replace.mockClear();
});
afterEach(() => {
  vi.unstubAllEnvs();
});

describe("SCR-NV-06 Thêm thiết bị và ghi tình trạng ban đầu", () => {
  it("danh sách cần giao từ kết quả nguồn: số cần giao, đã thêm, vị trí; loại đầu là đích; ghi chú G2", async () => {
    mayChu();
    hienThi();

    const laptop = await waitFor(() => dongLoai("Laptop"));
    expect(laptop.textContent).toContain("Phòng thiết bị A1 · Kệ 2 · Tủ 3");
    expect(
      within(laptop).getByRole("radio", {
        name: "Nhận thiết bị cho loại Laptop",
      }),
    ).toHaveProperty("checked", true);
    expect(dongLoai("Máy chiếu").textContent).toContain("—");
    expect(screen.getByText(/Quy định giao thiếu hoặc thừa/)).toBeTruthy();
    expect(
      screen.getByText(/Quét hoặc nhập mã thiết bị của loại đang chọn/),
    ).toBeTruthy();
  });

  it("quét mã đạt → gửi maPhong của nguồn và maLoai đang chọn; thêm thẻ, tăng số đã thêm, ô trống lại", async () => {
    const goi = mayChu();
    hienThi();
    await waitFor(() => dongLoai("Laptop"));

    quet(" LT-001 ");

    await screen.findByText("LT-001");
    expect(JSON.parse(String(goi.mock.calls[0]?.[0].data))).toEqual({
      maThietBi: "LT-001",
      maPhong: PHONG,
      maLoai: LAPTOP,
    });
    expect(goi.mock.calls[0]?.[0].url).toBe(
      "/quay/phieu-muon/kiem-tra-thiet-bi",
    );
    expect(within(dongLoai("Laptop")).getAllByText("1").length).toBeGreaterThan(
      0,
    );
    expect(screen.getByLabelText(/Mô tả tình trạng ban đầu/)).toBeTruthy();
    await waitFor(() => expect(oMa().value).toBe(""));
  });

  it("đổi loại đích → mã sau gửi maLoai mới", async () => {
    const goi = mayChu();
    hienThi();
    await waitFor(() => dongLoai("Máy chiếu"));

    fireEvent.click(
      screen.getByRole("radio", { name: "Nhận thiết bị cho loại Máy chiếu" }),
    );
    quet("MC-001");

    await screen.findByText("MC-001");
    expect(JSON.parse(String(goi.mock.calls[0]?.[0].data))).toMatchObject({
      maLoai: MAY_CHIEU,
    });
  });

  it.each([
    ["THIET_BI_KHONG_SAN_SANG", 422, "Thiết bị không ở tình trạng Sẵn sàng"],
    ["THIET_BI_SAI_PHONG", 422, "Thiết bị không thuộc phòng giao"],
    ["THIET_BI_SAI_LOAI", 422, "Thiết bị không đúng loại đang chọn"],
    ["KHONG_TIM_THAY", 404, "Không tìm thấy thiết bị"],
  ])(
    "A3 %s → nêu lý do dưới ô, giữ mã, không thêm thẻ",
    async (maLoi, status, chu) => {
      mayChu((cfg) => traVe(cfg, status, { status, maLoi }));
      hienThi();
      await waitFor(() => dongLoai("Laptop"));

      quet("LT-404");

      const loi = await screen.findByText(chu);
      expect(loi.closest("[role=alert]")).not.toBeNull();
      expect(oMa().value).toBe("LT-404");
      expect(screen.queryByLabelText(/Mô tả tình trạng ban đầu/)).toBeNull();
    },
  );

  it("mã đã có trong bản nháp → báo ngay, không gọi API lần hai, không thêm thẻ trùng", async () => {
    const goi = mayChu();
    hienThi();
    await waitFor(() => dongLoai("Laptop"));
    quet("LT-001");
    await screen.findByText("LT-001");
    await waitFor(() => expect(oMa().value).toBe(""));

    quet("LT-001");

    expect(
      await screen.findByText("Thiết bị đã có trong danh sách giao"),
    ).toBeTruthy();
    expect(goi).toHaveBeenCalledTimes(1);
    expect(screen.getAllByLabelText(/Mô tả tình trạng ban đầu/)).toHaveLength(
      1,
    );
  });

  it("nhập mô tả giữ trong bản nháp; Xóa bỏ thẻ và giảm số đã thêm", async () => {
    mayChu();
    hienThi();
    await waitFor(() => dongLoai("Laptop"));
    quet("LT-001");
    await screen.findByText("LT-001");

    const moTa = screen.getByLabelText(/Mô tả tình trạng ban đầu/);
    fireEvent.change(moTa, { target: { value: "Trầy nhẹ nắp" } });
    expect(moTa).toHaveProperty("value", "Trầy nhẹ nắp");

    fireEvent.click(screen.getByRole("button", { name: "Xóa" }));
    expect(screen.queryByText("LT-001")).toBeNull();
    expect(
      screen.getByText(/Quét hoặc nhập mã thiết bị của loại đang chọn/),
    ).toBeTruthy();
  });
});

describe("banNhapThietBi", () => {
  const tb = (ma: string, moTa: string, anhXong = true): ThietBiNhap => ({
    thietBi: thietBi(ma),
    moTa,
    dsMaAnh: [],
    anhXong,
  });

  it("kiemTraBanNhap: rỗng, thiếu mô tả (kể cả chỉ khoảng trắng), ảnh lỗi/đang tải chưa xong; không xét số lượng (G2)", () => {
    expect(kiemTraBanNhap([]).coThietBi).toBe(false);
    const kq = kiemTraBanNhap([
      tb("A", "ok"),
      tb("B", "   "),
      tb("C", "ok", false),
    ]);
    expect(kq).toEqual({
      coThietBi: true,
      dsThieuMoTa: ["B"],
      dsAnhChuaXong: ["C"],
    });
  });

  it("thanhThietBiGiao: cắt khoảng trắng mô tả; không gửi dsMaAnh rỗng", () => {
    expect(thanhThietBiGiao(tb("A", "  Trầy  "))).toEqual({
      maThietBi: "A",
      moTa: "Trầy",
    });
    expect(
      thanhThietBiGiao({ ...tb("A", "x"), dsMaAnh: ["019c-anh"] }),
    ).toEqual({ maThietBi: "A", moTa: "x", dsMaAnh: ["019c-anh"] });
  });
});
