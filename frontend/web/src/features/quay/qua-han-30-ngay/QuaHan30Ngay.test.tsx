// @vitest-environment jsdom
// SCR-NV-12 Phiếu chưa trả quá 30 ngày bằng fixture HTTP (D22-T).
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
import type { BienBanViPham, PhieuQuaHan30Ngay } from "@/shared/api/types";
import {
  hienThiVoiNguCanh,
  NHAN_VIEN_MAU,
} from "@/shared/testing/nguCanhKiemThu";
import { QuaHan30NgayScreen } from "./QuaHan30NgayScreen";

vi.mock("next/navigation", () => ({
  useRouter: () => ({ push: vi.fn(), replace: vi.fn() }),
  usePathname: () => "/nv/qua-han-30-ngay",
  useSearchParams: () => new URLSearchParams(),
}));

const URL_DS = "/quay/phieu-muon/qua-han-30-ngay";
const URL_LAP = "/quay/bien-ban-vi-pham";
const MA_PHONG_B2 = NHAN_VIEN_MAU.dsPhong[1]?.maPhong ?? "";

const TB_LT_002 = { maThietBi: "LT-002", tenThietBi: "Laptop Dell 5420" };

// Hạn trả chỉ là dữ liệu hiển thị; số ngày trễ lấy nguyên giá trị máy chủ (client không tính).
const PHIEU_A: PhieuQuaHan30Ngay = {
  maPhieu: "PM-261001-000001",
  sinhVien: { maSV: "24520001", hoTen: "Nguyễn Văn An", lop: "KTPM2024.1" },
  ngayGioHenTra: "2026-11-05T10:00:00Z",
  soNgayTre: 31,
  dsThietBiChuaTra: [
    { maThietBi: "LT-001", tenThietBi: "Laptop Dell 5420" },
    TB_LT_002,
  ],
};
const PHIEU_B: PhieuQuaHan30Ngay = {
  maPhieu: "PM-261002-000002",
  sinhVien: { maSV: "24520002", hoTen: "Trần Thị Bình", lop: null },
  ngayGioHenTra: "2026-11-01T10:00:00Z",
  soNgayTre: 35,
  dsThietBiChuaTra: [{ maThietBi: "MC-001", tenThietBi: "Máy chiếu Epson" }],
};

const BIEN_BAN: BienBanViPham = {
  maBienBan: "BB-000010",
  maPhieuMuon: PHIEU_A.maPhieu,
  maSV: "24520001",
  ngayLap: "2026-12-07T03:00:00Z",
  tongTien: 36000000,
  trangThai: "CHUA_NOP",
  thoiDiemNop: null,
  dsChiTiet: [],
};

const trang = (ds: PhieuQuaHan30Ngay[]) => ({
  tongSo: ds.length,
  trang: 1,
  kichThuoc: 20,
  danhSach: ds,
});

function mayChu(
  tuyChon: {
    dsLan?: PhieuQuaHan30Ngay[][];
    /** Ghi đè phản hồi danh sách theo cấu hình yêu cầu và lần gọi (tính từ 0). */
    ds?: (cfg: CauHinhYeuCau, lan: number) => Promise<PhanHoiHttp>;
    lap?: (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp>;
  } = {},
) {
  const dsLan = tuyChon.dsLan ?? [[PHIEU_A, PHIEU_B]];
  let lan = 0;
  const goi = vi.fn<BoChuyenDoi>((cfg) => {
    if (cfg.url === URL_DS && tuyChon.ds !== undefined) {
      lan += 1;
      return tuyChon.ds(cfg, lan - 1);
    }
    if (cfg.url === URL_DS) {
      const ds = dsLan[Math.min(lan, dsLan.length - 1)] ?? [];
      lan += 1;
      return traVe(cfg, 200, trang(ds));
    }
    if (cfg.url === URL_LAP && cfg.method === "post")
      return tuyChon.lap?.(cfg) ?? traVe(cfg, 201, BIEN_BAN);
    return traVe(cfg, 404, { status: 404, maLoi: "KHONG_TIM_THAY" });
  });
  ganBoChuyenDoi({ api: goi });
  return goi;
}

const goiDs = (goi: ReturnType<typeof mayChu>) =>
  goi.mock.calls.filter((c) => c[0].url === URL_DS);
const nutLap = () =>
  screen.getByRole<HTMLButtonElement>("button", { name: "Lập biên bản mất" });
const oTich = (ten: RegExp) => screen.getByRole("checkbox", { name: ten });

async function lapVaXacNhan() {
  fireEvent.click(nutLap());
  const hop = await screen.findByRole("dialog");
  fireEvent.click(
    within(hop).getByRole("button", { name: "Lập biên bản mất" }),
  );
  return hop;
}

beforeEach(() => {
  vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "https://api.test");
  xoaPhien();
});
afterEach(() => {
  vi.unstubAllEnvs();
});

describe("SCR-NV-12 Phiếu chưa trả quá 30 ngày", () => {
  it("hiển thị phiếu, SV, hạn trả, số ngày trễ do máy chủ trả và thiết bị chưa trả có ô tích", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<QuaHan30NgayScreen />);

    expect(await screen.findByText("PM-261001-000001")).toBeTruthy();
    expect(goiDs(goi)[0]?.[0].params).toEqual({ trang: 1, kichThuoc: 20 });
    expect(screen.getByText("24520001 · Nguyễn Văn An")).toBeTruthy();
    expect(screen.getByText("31 ngày")).toBeTruthy();
    expect(screen.getByText("35 ngày")).toBeTruthy();
    expect(oTich(/LT-001/)).toHaveProperty("checked", false);
    expect(nutLap().disabled).toBe(true);
    // TC-12: lý do vô hiệu hiển thị cạnh nút và là mô tả truy cập của nút.
    expect(nutLap().getAttribute("aria-describedby")).toBe(
      "ly-do-lap-bien-ban-mat",
    );
    expect(
      document.getElementById("ly-do-lap-bien-ban-mat")?.textContent,
    ).toMatch(/Chưa chọn thiết bị/);
  });

  it("rỗng → Không có phiếu chưa trả quá 30 ngày (A1)", async () => {
    mayChu({ dsLan: [[]] });
    hienThiVoiNguCanh(<QuaHan30NgayScreen />);
    expect(
      await screen.findByText("Không có phiếu chưa trả quá 30 ngày"),
    ).toBeTruthy();
  });

  it("NV chưa được cấp phòng → báo, không gọi danh sách", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<QuaHan30NgayScreen />, {
      nguoiDung: { ...NHAN_VIEN_MAU, dsPhong: [] },
    });
    expect(
      await screen.findByText(/chưa được cấp quyền phòng thiết bị nào/),
    ).toBeTruthy();
    expect(goiDs(goi)).toHaveLength(0);
  });

  it("chỉ chọn trong một phiếu: chọn sang phiếu khác bỏ chọn phiếu cũ và báo", async () => {
    mayChu();
    hienThiVoiNguCanh(<QuaHan30NgayScreen />);
    await screen.findByText("PM-261001-000001");

    fireEvent.click(oTich(/LT-001/));
    fireEvent.click(oTich(/LT-002/));
    expect(nutLap().disabled).toBe(false);
    expect(
      within(
        screen.getByRole("region", { name: "Thiết bị đã chọn" }),
      ).getByText(/Đã chọn 2 thiết bị/).textContent,
    ).toContain("Đã chọn 2 thiết bị");

    fireEvent.click(oTich(/MC-001/));
    expect(oTich(/LT-001/)).toHaveProperty("checked", false);
    expect(oTich(/LT-002/)).toHaveProperty("checked", false);
    expect(oTich(/MC-001/)).toHaveProperty("checked", true);
    expect(
      screen.getByText(/đã bỏ chọn thiết bị của phiếu PM-261001-000001/),
    ).toBeTruthy();

    fireEvent.click(oTich(/MC-001/));
    expect(nutLap().disabled).toBe(true);
  });

  it("đổi phòng → gửi maPhong, về trang 1 và bỏ chọn", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<QuaHan30NgayScreen />);
    await screen.findByText("PM-261001-000001");
    fireEvent.click(oTich(/LT-001/));

    fireEvent.change(screen.getByLabelText("Phòng"), {
      target: { value: MA_PHONG_B2 },
    });
    await waitFor(() =>
      expect(goiDs(goi).at(-1)?.[0].params).toEqual({
        trang: 1,
        kichThuoc: 20,
        maPhong: MA_PHONG_B2,
      }),
    );
    await waitFor(() => expect(nutLap().disabled).toBe(true));
  });

  it("lập biên bản mất: hộp nêu phiếu, SV, thiết bị, hệ quả; gửi khoản MAT không kèm tiền; kết quả dẫn SCR-NV-11", async () => {
    const goi = mayChu({ dsLan: [[PHIEU_A, PHIEU_B], [PHIEU_B]] });
    hienThiVoiNguCanh(<QuaHan30NgayScreen />);
    await screen.findByText("PM-261001-000001");
    fireEvent.click(oTich(/LT-001/));
    fireEvent.click(oTich(/LT-002/));

    fireEvent.click(nutLap());
    const hop = await screen.findByRole("dialog");
    expect(hop.textContent).toContain("PM-261001-000001");
    expect(hop.textContent).toContain("24520001");
    expect(hop.textContent).toContain("LT-001");
    expect(hop.textContent).toContain("LT-002");
    expect(hop.textContent).toContain("100% giá trị hiện hành");
    expect(hop.textContent).toContain("Đã báo mất");
    expect(hop.textContent).toContain("Tạm khóa");
    fireEvent.click(
      within(hop).getByRole("button", { name: "Lập biên bản mất" }),
    );

    expect(await screen.findByText("Đã lập biên bản mất")).toBeTruthy();
    const lap = goi.mock.calls.find((c) => c[0].url === URL_LAP);
    expect(JSON.parse(String(lap?.[0].data))).toEqual({
      maPhieuMuon: "PM-261001-000001",
      dsKhoan: [
        { maThietBi: "LT-001", loaiViPham: "MAT" },
        { maThietBi: "LT-002", loaiViPham: "MAT" },
      ],
    });
    expect(screen.getByText("BB-000010")).toBeTruthy();
    expect(screen.getByText(/36\.000\.000\sVNĐ/)).toBeTruthy();
    expect(screen.getAllByText("Chưa nộp").length).toBeGreaterThan(0);
    expect(
      screen
        .getByRole("link", { name: "Thu phạt và mở khóa" })
        .getAttribute("href"),
    ).toBe("/nv/bien-ban?maSV=24520001");
    // Danh sách tải lại: phiếu đã lập hết thiết bị không còn.
    await waitFor(() =>
      expect(screen.queryByText("PM-261001-000001")).toBeNull(),
    );
    expect(nutLap().disabled).toBe(true);
  });

  it.each([
    [422, "THIET_BI_KHONG_THUOC_PHIEU"],
    [409, "TRANG_THAI_KHONG_HOP_LE"],
  ])(
    "%i %s (thiết bị vừa được trả) → tải lại danh sách, bỏ chọn và báo trạng thái mới (E1)",
    async (status, maLoi) => {
      const PHIEU_A_DA_TRA_1: PhieuQuaHan30Ngay = {
        ...PHIEU_A,
        dsThietBiChuaTra: [TB_LT_002],
      };
      const goi = mayChu({
        dsLan: [
          [PHIEU_A, PHIEU_B],
          [PHIEU_A_DA_TRA_1, PHIEU_B],
        ],
        lap: (cfg) => traVe(cfg, status, { status, maLoi }),
      });
      hienThiVoiNguCanh(<QuaHan30NgayScreen />);
      await screen.findByText("PM-261001-000001");
      fireEvent.click(oTich(/LT-001/));
      await lapVaXacNhan();

      expect(await screen.findByText(/vừa thay đổi/)).toBeTruthy();
      expect(goiDs(goi).length).toBeGreaterThanOrEqual(2);
      await waitFor(() => expect(screen.queryByText(/LT-001/)).toBeNull());
      expect(oTich(/LT-002/)).toHaveProperty("checked", false);
      expect(nutLap().disabled).toBe(true);
    },
  );

  it("mất phản hồi → khóa lập tới khi tải lại danh sách thành công; không tự gửi lại", async () => {
    const goi = mayChu({ lap: (cfg) => matKetNoi(cfg) });
    hienThiVoiNguCanh(<QuaHan30NgayScreen />);
    await screen.findByText("PM-261001-000001");
    fireEvent.click(oTich(/LT-001/));
    await lapVaXacNhan();

    await screen.findByText(/biên bản mất đã được lập chưa/);
    expect(nutLap().disabled).toBe(true);
    expect(oTich(/LT-001/)).toHaveProperty("disabled", true);
    expect(goi.mock.calls.filter((c) => c[0].url === URL_LAP)).toHaveLength(1);

    fireEvent.click(screen.getByRole("button", { name: "Tải lại danh sách" }));
    await waitFor(() => expect(nutLap().disabled).toBe(false));
  });

  it("lựa chọn chỉ giữ thiết bị còn trong phiếu sau khi Làm mới", async () => {
    const PHIEU_A_CON_2: PhieuQuaHan30Ngay = {
      ...PHIEU_A,
      dsThietBiChuaTra: [TB_LT_002],
    };
    mayChu({
      dsLan: [
        [PHIEU_A, PHIEU_B],
        [PHIEU_A_CON_2, PHIEU_B],
      ],
    });
    hienThiVoiNguCanh(<QuaHan30NgayScreen />);
    await screen.findByText("PM-261001-000001");
    fireEvent.click(oTich(/LT-001/));
    fireEvent.click(oTich(/LT-002/));

    fireEvent.click(screen.getByRole("button", { name: "Làm mới" }));
    await waitFor(() => expect(screen.queryByText(/LT-001/)).toBeNull());
    expect(screen.getByText(/Đã chọn 1 thiết bị/)).toBeTruthy();
    expect(oTich(/LT-002/)).toHaveProperty("checked", true);
  });

  it("Làm mới (không chỉ nút trong banner) mở khóa sau mất phản hồi", async () => {
    mayChu({ lap: (cfg) => matKetNoi(cfg) });
    hienThiVoiNguCanh(<QuaHan30NgayScreen />);
    await screen.findByText("PM-261001-000001");
    fireEvent.click(oTich(/LT-001/));
    await lapVaXacNhan();
    await screen.findByText(/biên bản mất đã được lập chưa/);
    expect(nutLap().disabled).toBe(true);

    fireEvent.click(screen.getByRole("button", { name: "Làm mới" }));
    await waitFor(() => expect(nutLap().disabled).toBe(false));
    expect(screen.queryByText(/biên bản mất đã được lập chưa/)).toBeNull();
  });

  it("phiếu đang chọn biến mất khỏi chính trang vừa tải lại → bỏ chọn", async () => {
    mayChu({ dsLan: [[PHIEU_A, PHIEU_B], [PHIEU_B]] });
    hienThiVoiNguCanh(<QuaHan30NgayScreen />);
    await screen.findByText("PM-261001-000001");
    fireEvent.click(oTich(/LT-001/));
    expect(nutLap().disabled).toBe(false);

    fireEvent.click(screen.getByRole("button", { name: "Làm mới" }));
    await waitFor(() =>
      expect(screen.queryByText("PM-261001-000001")).toBeNull(),
    );
    expect(nutLap().disabled).toBe(true);
    expect(screen.getByText(/Chưa chọn thiết bị/)).toBeTruthy();
  });

  it("danh sách tải lại rỗng → bỏ chọn", async () => {
    mayChu({ dsLan: [[PHIEU_A], []] });
    hienThiVoiNguCanh(<QuaHan30NgayScreen />);
    await screen.findByText("PM-261001-000001");
    fireEvent.click(oTich(/LT-001/));

    fireEvent.click(screen.getByRole("button", { name: "Làm mới" }));
    await screen.findByText("Không có phiếu chưa trả quá 30 ngày");
    expect(nutLap().disabled).toBe(true);
  });

  it("đổi trang giữ lựa chọn của phiếu ở trang trước; thanh chọn nêu mã phiếu", async () => {
    const goi = mayChu({
      ds: (cfg) =>
        traVe(cfg, 200, {
          tongSo: 25,
          trang: cfg.params?.trang ?? 1,
          kichThuoc: 20,
          danhSach: cfg.params?.trang === 2 ? [PHIEU_B] : [PHIEU_A],
        }),
    });
    hienThiVoiNguCanh(<QuaHan30NgayScreen />);
    await screen.findByText("PM-261001-000001");
    fireEvent.click(oTich(/LT-001/));

    fireEvent.click(screen.getByRole("button", { name: "Sau" }));
    await screen.findByText("PM-261002-000002");
    expect(goiDs(goi).at(-1)?.[0].params).toMatchObject({ trang: 2 });
    expect(nutLap().disabled).toBe(false);
    expect(
      within(
        screen.getByRole("region", { name: "Thiết bị đã chọn" }),
      ).getByText("PM-261001-000001"),
    ).toBeTruthy();

    fireEvent.click(screen.getByRole("button", { name: "Trước" }));
    await waitFor(() =>
      expect(oTich(/LT-001/)).toHaveProperty("checked", true),
    );
  });

  it("đang ở trang 2 mà tổng số giảm còn một trang → lùi về trang 1", async () => {
    const goi = mayChu({
      ds: (cfg, lan) =>
        traVe(cfg, 200, {
          tongSo: lan === 0 ? 25 : lan === 1 ? 25 : 3,
          trang: cfg.params?.trang ?? 1,
          kichThuoc: 20,
          danhSach: cfg.params?.trang === 2 ? [PHIEU_B] : [PHIEU_A],
        }),
    });
    hienThiVoiNguCanh(<QuaHan30NgayScreen />);
    await screen.findByText("PM-261001-000001");
    fireEvent.click(screen.getByRole("button", { name: "Sau" }));
    await screen.findByText("PM-261002-000002");

    fireEvent.click(screen.getByRole("button", { name: "Làm mới" }));
    await waitFor(() =>
      expect(goiDs(goi).at(-1)?.[0].params).toMatchObject({ trang: 1 }),
    );
    expect(await screen.findByText("PM-261001-000001")).toBeTruthy();
  });

  it("409 rồi tải lại lỗi máy chủ → báo theo lỗi (không gán cứng lỗi mạng)", async () => {
    mayChu({
      ds: (cfg, lan) =>
        lan === 0
          ? traVe(cfg, 200, trang([PHIEU_A]))
          : traVe(cfg, 500, {
              status: 500,
              traceId: "trace-500",
            }),
      lap: (cfg) =>
        traVe(cfg, 409, { status: 409, maLoi: "TRANG_THAI_KHONG_HOP_LE" }),
    });
    hienThiVoiNguCanh(<QuaHan30NgayScreen />);
    await screen.findByText("PM-261001-000001");
    fireEvent.click(oTich(/LT-001/));
    await lapVaXacNhan();

    expect(await screen.findByText(/Đã xảy ra lỗi hệ thống/)).toBeTruthy();
    expect(screen.getByText(/trace-500/)).toBeTruthy();
    expect(screen.queryByText(/Không kết nối được/)).toBeNull();
  });

  it("đổi phòng xóa thẻ kết quả biên bản vừa lập", async () => {
    mayChu({ dsLan: [[PHIEU_A, PHIEU_B], [PHIEU_B]] });
    hienThiVoiNguCanh(<QuaHan30NgayScreen />);
    await screen.findByText("PM-261001-000001");
    fireEvent.click(oTich(/LT-001/));
    await lapVaXacNhan();
    await screen.findByText("Đã lập biên bản mất");

    fireEvent.change(screen.getByLabelText("Phòng"), {
      target: { value: MA_PHONG_B2 },
    });
    await waitFor(() =>
      expect(screen.queryByText("Đã lập biên bản mất")).toBeNull(),
    );
  });
});
