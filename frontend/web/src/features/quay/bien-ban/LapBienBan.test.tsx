// @vitest-environment jsdom
// SCR-NV-10 Lập biên bản vi phạm bằng fixture HTTP (D20-T).
import { fireEvent, screen, waitFor, within } from "@testing-library/react";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import {
  ganBoChuyenDoi,
  matKetNoi,
  traVe,
  type BoChuyenDoi,
  type CauHinhYeuCau,
  type PhanHoiHttp,
} from "@/shared/api/giaLapHttp";
import { xoaPhien } from "@/shared/api/session/phien";
import type { BienBanViPham, DeXuatBienBan } from "@/shared/api/types";
import { hienThiVoiNguCanh } from "@/shared/testing/nguCanhKiemThu";
import { LapBienBanScreen } from "./LapBienBanScreen";

const dieuHuong = vi.hoisted(() => ({
  push: vi.fn<(tuyen: string) => void>(),
  replace: vi.fn<(tuyen: string) => void>(),
  thamSo: "maPhieu=PM-261130-000001",
}));
vi.mock("next/navigation", () => ({
  useRouter: () => dieuHuong,
  usePathname: () => "/nv/bien-ban/lap",
  useSearchParams: () => new URLSearchParams(dieuHuong.thamSo),
}));

const NHE = "019c0000-0000-7000-8000-0000000000f1";
const NANG = "019c0000-0000-7000-8000-0000000000f3";
const KHUNG = {
  tongSo: 3,
  trang: 1,
  kichThuoc: 100,
  danhSach: [
    { maKhung: NHE, tenKhung: "Nhẹ", tyLePhanTram: 15, dangSuDung: true },
    {
      maKhung: "019c0000-0000-7000-8000-0000000000f2",
      tenKhung: "Cũ",
      tyLePhanTram: 50,
      dangSuDung: false,
    },
    { maKhung: NANG, tenKhung: "Nặng", tyLePhanTram: 80, dangSuDung: true },
  ],
};

const DE_XUAT: DeXuatBienBan = {
  maPhieu: "PM-261130-000001",
  dsKhoan: [
    {
      maThietBi: "LT-001",
      tenThietBi: "Laptop 1",
      loaiViPham: "TRA_TRE",
      soNgayTre: 2,
      soTien: 20000,
      maKhungPhat: null,
    },
    {
      maThietBi: "LT-002",
      tenThietBi: "Laptop 2",
      loaiViPham: "HU_HONG",
      soNgayTre: null,
      soTien: 1500000,
      maKhungPhat: NHE,
    },
    {
      maThietBi: "LT-003",
      tenThietBi: "Laptop 3",
      loaiViPham: "MAT",
      soNgayTre: null,
      soTien: 10000000,
      maKhungPhat: null,
    },
  ],
  tongTien: 11520000,
};

const BIEN_BAN: BienBanViPham = {
  maBienBan: "BB-261130-000001",
  maPhieuMuon: "PM-261130-000001",
  maSV: "24520001",
  ngayLap: "2026-11-30T03:00:00Z",
  tongTien: 18020000,
  trangThai: "CHUA_NOP",
  thoiDiemNop: null,
  dsChiTiet: [
    {
      maThietBi: "LT-001",
      loaiViPham: "TRA_TRE",
      soNgayTre: 2,
      soTien: 20000,
      maKhungPhat: null,
    },
  ],
};

type GhiDe = {
  /** Trả lời GET đề xuất theo lần gọi (1, 2…); mặc định 200 DE_XUAT. */
  deXuatLan?: (cfg: CauHinhYeuCau, lan: number) => Promise<PhanHoiHttp>;
  khung?: (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp>;
};

function mayChu(
  lap: (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp> = (cfg) =>
    traVe(cfg, 201, BIEN_BAN),
  deXuat: DeXuatBienBan = DE_XUAT,
  ghiDe: GhiDe = {},
) {
  let lanDeXuat = 0;
  const goi = vi.fn<BoChuyenDoi>((cfg) => {
    if (cfg.url === "/quay/khung-phat")
      return ghiDe.khung?.(cfg) ?? traVe(cfg, 200, KHUNG);
    if (cfg.url === "/quay/phieu-muon/PM-261130-000001/de-xuat-bien-ban") {
      lanDeXuat += 1;
      return ghiDe.deXuatLan?.(cfg, lanDeXuat) ?? traVe(cfg, 200, deXuat);
    }
    if (cfg.url === "/quay/bien-ban-vi-pham") return lap(cfg);
    return traVe(cfg, 404, { status: 404, maLoi: "KHONG_TIM_THAY" });
  });
  ganBoChuyenDoi({ api: goi });
  return goi;
}

const soLanLap = (goi: ReturnType<typeof mayChu>) =>
  goi.mock.calls.filter((c) => c[0].url === "/quay/bien-ban-vi-pham").length;
const soLanDeXuat = (goi: ReturnType<typeof mayChu>) =>
  goi.mock.calls.filter((c) => c[0].url?.endsWith("/de-xuat-bien-ban")).length;

function nutLap(): HTMLButtonElement {
  const n = screen.getByRole("button", { name: "Lập biên bản" });
  if (!(n instanceof HTMLButtonElement)) throw new Error("Không phải nút");
  return n;
}

async function moHopVaXacNhan(bamHaiLan = false) {
  fireEvent.click(nutLap());
  const hop = await screen.findByRole("dialog");
  const xn = within(hop).getByRole("button", { name: "Lập biên bản" });
  fireEvent.click(xn);
  if (bamHaiLan) fireEvent.click(xn);
  return hop;
}

beforeEach(() => {
  vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "https://api.test");
  xoaPhien();
  dieuHuong.push.mockClear();
  dieuHuong.replace.mockClear();
  dieuHuong.thamSo = "maPhieu=PM-261130-000001";
});
afterEach(() => {
  vi.unstubAllEnvs();
});

describe("SCR-NV-10 Lập biên bản vi phạm", () => {
  it("thiếu maPhieu → về SCR-NV-08", () => {
    mayChu();
    dieuHuong.thamSo = "";
    hienThiVoiNguCanh(<LapBienBanScreen />);
    expect(dieuHuong.replace).toHaveBeenCalledWith("/nv/nhan-tra");
  });

  it("không có khoản → báo, không có nút Lập biên bản", async () => {
    mayChu(undefined, { ...DE_XUAT, dsKhoan: [], tongTien: 0 });
    hienThiVoiNguCanh(<LapBienBanScreen />);
    expect(await screen.findByText(/không có khoản vi phạm/)).toBeTruthy();
    expect(screen.queryByRole("button", { name: "Lập biên bản" })).toBeNull();
  });

  it("hiển thị khoản và tổng do máy chủ tính; khung Hư hỏng chọn sẵn đề xuất; không có ô sửa số tiền", async () => {
    mayChu();
    hienThiVoiNguCanh(<LapBienBanScreen />);
    await screen.findByText("Laptop 2", { exact: false });

    expect(screen.getByText("20.000 VNĐ")).toBeTruthy();
    expect(screen.getByText("11.520.000 VNĐ")).toBeTruthy();
    const khung = await screen.findByLabelText("Khung phạt của LT-002");
    await waitFor(() => expect(khung).toHaveProperty("value", NHE));
    expect(within(khung).queryByText(/Cũ/)).toBeNull();
    expect(screen.queryByRole("textbox")).toBeNull();
    expect(screen.queryByRole("spinbutton")).toBeNull();
    expect(screen.queryByText("Tạm tính")).toBeNull();
  });

  it("đổi khung → nhãn Tạm tính ở khoản và tổng (không tự tính lại); xác nhận gửi khung mới, bấm đúp một POST; kết quả dẫn thu phạt theo mã SV", async () => {
    const goi = mayChu(
      (cfg) =>
        new Promise((r) => setTimeout(() => r(traVe(cfg, 201, BIEN_BAN)), 10)),
    );
    hienThiVoiNguCanh(<LapBienBanScreen />);
    const khung = await screen.findByLabelText("Khung phạt của LT-002");
    await waitFor(() => expect(khung).toHaveProperty("value", NHE));

    fireEvent.change(khung, { target: { value: NANG } });
    expect(screen.getAllByText("Tạm tính")).toHaveLength(2);
    // Số tiền vẫn là số máy chủ trả.
    expect(screen.getByText("1.500.000 VNĐ")).toBeTruthy();

    const hop = await moHopVaXacNhan(true);
    expect(hop.textContent).toContain("không đổi sau khi lập");
    expect(hop.textContent).toContain("Tạm khóa");

    await screen.findByText("Đã lập biên bản BB-261130-000001");
    expect(soLanLap(goi)).toBe(1);
    const than: unknown = JSON.parse(
      String(
        goi.mock.calls.find((c) => c[0].url === "/quay/bien-ban-vi-pham")?.[0]
          .data,
      ),
    );
    expect(than).toEqual({
      maPhieuMuon: "PM-261130-000001",
      dsKhoan: [
        { maThietBi: "LT-001", loaiViPham: "TRA_TRE" },
        { maThietBi: "LT-002", loaiViPham: "HU_HONG", maKhungPhat: NANG },
        { maThietBi: "LT-003", loaiViPham: "MAT" },
      ],
    });
    // Số chính thức sau khi lập lấy từ phản hồi.
    expect(screen.getByText("18.020.000 VNĐ")).toBeTruthy();
    fireEvent.click(
      screen.getByRole("button", { name: "Thu phạt và mở khóa" }),
    );
    expect(dieuHuong.push).toHaveBeenCalledWith("/nv/bien-ban?maSV=24520001");
  });

  it("khoản Hư hỏng chưa có khung đề xuất → nút vô hiệu và nêu thiết bị thiếu khung", async () => {
    mayChu(undefined, {
      ...DE_XUAT,
      dsKhoan: DE_XUAT.dsKhoan.map((k) =>
        k.loaiViPham === "HU_HONG" ? { ...k, maKhungPhat: null } : k,
      ),
    });
    hienThiVoiNguCanh(<LapBienBanScreen />);
    expect(await screen.findByText(/chưa có khung phạt: LT-002/)).toBeTruthy();
    expect(nutLap().disabled).toBe(true);
  });

  it("422 THIEU_MO_TA_HOAC_KHUNG_PHAT → báo; giữ khung đã chọn", async () => {
    mayChu((cfg) =>
      traVe(cfg, 422, { status: 422, maLoi: "THIEU_MO_TA_HOAC_KHUNG_PHAT" }),
    );
    hienThiVoiNguCanh(<LapBienBanScreen />);
    const khung = await screen.findByLabelText("Khung phạt của LT-002");
    await waitFor(() => expect(khung).toHaveProperty("value", NHE));
    fireEvent.change(khung, { target: { value: NANG } });

    await moHopVaXacNhan();

    expect(
      await screen.findByText(/Khoản Hư hỏng còn thiếu khung phạt/),
    ).toBeTruthy();
    expect(screen.getByLabelText("Khung phạt của LT-002")).toHaveProperty(
      "value",
      NANG,
    );
  });

  it("409 đề xuất đã cũ → báo và tải lại đề xuất", async () => {
    const goi = mayChu((cfg) =>
      traVe(cfg, 409, { status: 409, maLoi: "TRANG_THAI_KHONG_HOP_LE" }),
    );
    hienThiVoiNguCanh(<LapBienBanScreen />);
    await screen.findByLabelText("Khung phạt của LT-002");
    const truoc = soLanDeXuat(goi);

    await moHopVaXacNhan();

    await waitFor(() => expect(soLanDeXuat(goi)).toBeGreaterThan(truoc));
    expect(screen.getByText(/Đề xuất đã được tải lại/)).toBeTruthy();
  });

  it("mất phản hồi → khóa lập lại tới khi tải lại đề xuất", async () => {
    mayChu((cfg) => matKetNoi(cfg));
    hienThiVoiNguCanh(<LapBienBanScreen />);
    await screen.findByLabelText("Khung phạt của LT-002");
    await moHopVaXacNhan();

    await screen.findByText(/biên bản có thể đã được lập/);
    expect(nutLap().disabled).toBe(true);
    fireEvent.click(screen.getByRole("button", { name: "Tải lại đề xuất" }));
    await waitFor(() =>
      expect(
        screen.getByRole("button", { name: "Lập biên bản" }),
      ).toHaveProperty("disabled", false),
    );
  });

  it.each<[string, number, Record<string, unknown>, RegExp]>([
    ["404", 404, { maLoi: "KHONG_TIM_THAY" }, /Không tìm thấy phiếu mượn/],
    [
      "403 phòng",
      403,
      { maLoi: "PHONG_CHUA_CAP_QUYEN" },
      /Phòng này chưa được cấp quyền/,
    ],
    ["500", 500, { traceId: "trace-dx" }, /trace-dx/],
  ])("lỗi tải đề xuất %s → báo đúng", async (_ten, status, than, chu) => {
    mayChu(undefined, DE_XUAT, {
      deXuatLan: (cfg) => traVe(cfg, status, { status, ...than }),
    });
    hienThiVoiNguCanh(<LapBienBanScreen />);
    expect(await screen.findByText(chu)).toBeTruthy();
  });

  it("lỗi mạng khi tải đề xuất → khối mất kết nối có Thử lại", async () => {
    mayChu(undefined, DE_XUAT, { deXuatLan: (cfg) => matKetNoi(cfg) });
    hienThiVoiNguCanh(<LapBienBanScreen />);
    expect(await screen.findByRole("button", { name: "Thử lại" })).toBeTruthy();
  });

  it("không có khoản Hư hỏng → không gọi API khung phạt", async () => {
    const goi = mayChu(undefined, {
      ...DE_XUAT,
      dsKhoan: DE_XUAT.dsKhoan.filter((k) => k.loaiViPham !== "HU_HONG"),
    });
    hienThiVoiNguCanh(<LapBienBanScreen />);
    await screen.findByText("Laptop 1", { exact: false });
    expect(goi.mock.calls.some((c) => c[0].url === "/quay/khung-phat")).toBe(
      false,
    );
  });

  it("lỗi tải khung phạt → ô chọn báo lỗi kèm Thử lại", async () => {
    let lan = 0;
    const goi = mayChu(undefined, DE_XUAT, {
      khung: (cfg) =>
        ++lan === 1 ? traVe(cfg, 500, { status: 500 }) : traVe(cfg, 200, KHUNG),
    });
    hienThiVoiNguCanh(<LapBienBanScreen />);
    fireEvent.click(await screen.findByRole("button", { name: "Thử lại" }));
    await waitFor(() =>
      expect(
        goi.mock.calls.filter((c) => c[0].url === "/quay/khung-phat"),
      ).toHaveLength(2),
    );
  });

  it("khung đề xuất đã ngưng dùng → vẫn hiện (đánh dấu) để ô chọn khớp đề xuất", async () => {
    const CU = KHUNG.danhSach[1]?.maKhung ?? "";
    mayChu(undefined, {
      ...DE_XUAT,
      dsKhoan: DE_XUAT.dsKhoan.map((k) =>
        k.loaiViPham === "HU_HONG" ? { ...k, maKhungPhat: CU } : k,
      ),
    });
    hienThiVoiNguCanh(<LapBienBanScreen />);
    const khung = await screen.findByLabelText("Khung phạt của LT-002");
    await waitFor(() => expect(khung).toHaveProperty("value", CU));
    expect(within(khung).getByText(/ngưng dùng/)).toBeTruthy();
  });

  it("409 mà tải lại đề xuất thất bại → không báo 'đã tải lại', báo chưa tải lại được", async () => {
    mayChu(
      (cfg) =>
        traVe(cfg, 409, { status: 409, maLoi: "TRANG_THAI_KHONG_HOP_LE" }),
      DE_XUAT,
      {
        deXuatLan: (cfg, lan) =>
          lan === 1 ? traVe(cfg, 200, DE_XUAT) : matKetNoi(cfg),
      },
    );
    hienThiVoiNguCanh(<LapBienBanScreen />);
    await screen.findByLabelText("Khung phạt của LT-002");
    await moHopVaXacNhan();

    expect(await screen.findByText(/Chưa tải lại được đề xuất/)).toBeTruthy();
    expect(screen.queryByText(/Đề xuất đã được tải lại/)).toBeNull();
  });

  it("mất phản hồi, tải lại đề xuất thất bại → vẫn khóa lập lại", async () => {
    mayChu((cfg) => matKetNoi(cfg), DE_XUAT, {
      deXuatLan: (cfg, lan) =>
        lan === 1 ? traVe(cfg, 200, DE_XUAT) : matKetNoi(cfg),
    });
    hienThiVoiNguCanh(<LapBienBanScreen />);
    await screen.findByLabelText("Khung phạt của LT-002");
    await moHopVaXacNhan();
    fireEvent.click(
      await screen.findByRole("button", { name: "Tải lại đề xuất" }),
    );

    expect(await screen.findByText(/Chưa tải lại được đề xuất/)).toBeTruthy();
    expect(nutLap().disabled).toBe(true);
  });
});
