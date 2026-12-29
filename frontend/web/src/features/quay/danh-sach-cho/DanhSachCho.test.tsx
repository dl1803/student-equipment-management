// @vitest-environment jsdom
// SCR-NV-13 Danh sách chờ của phòng bằng fixture HTTP (D23-T).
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
import type { DangKyChoQuay } from "@/shared/api/types";
import {
  hienThiVoiNguCanh,
  NHAN_VIEN_MAU,
} from "@/shared/testing/nguCanhKiemThu";
import { DanhSachChoScreen } from "./DanhSachChoScreen";

vi.mock("next/navigation", () => ({
  useRouter: () => ({ push: vi.fn(), replace: vi.fn() }),
  usePathname: () => "/nv/danh-sach-cho",
  useSearchParams: () => new URLSearchParams(),
}));

const URL_DS = "/quay/danh-sach-cho";
const URL_LOAI = "/quay/loai-thiet-bi";
const MA_PHONG_A1 = NHAN_VIEN_MAU.dsPhong[0]?.maPhong ?? "";
const LOAI_LAPTOP = "019c0000-0000-7000-8000-00000000c001";
const LOAI_MAY_CHIEU = "019c0000-0000-7000-8000-00000000c002";

function dk(ma: string, thayDoi: Partial<DangKyChoQuay> = {}): DangKyChoQuay {
  return {
    maDangKy: ma,
    maPhong: MA_PHONG_A1,
    tenPhong: "Phòng thiết bị A1",
    maLoai: LOAI_LAPTOP,
    tenLoai: "Laptop",
    thoiDiemDangKy: "2026-12-01T01:00:00Z",
    soThuTuCho: null,
    trangThai: "DANG_CHO",
    hanGiuCho: null,
    sinhVien: { maSV: "24520001", hoTen: "Nguyễn Văn An", lop: null },
    ...thayDoi,
  };
}

// Máy chủ trả theo thời điểm đăng ký; client không sắp lại.
const DK_THONG_BAO = dk("DK-001", {
  trangThai: "DA_THONG_BAO",
  hanGiuCho: "2026-12-07T10:00:00Z",
});
const DK_CHO_1 = dk("DK-002", {
  soThuTuCho: 1,
  thoiDiemDangKy: "2026-12-01T02:00:00Z",
  sinhVien: { maSV: "24520002", hoTen: "Trần Thị Bình", lop: null },
});
const DK_CHO_2 = dk("DK-003", {
  soThuTuCho: 2,
  thoiDiemDangKy: "2026-12-01T03:00:00Z",
  sinhVien: { maSV: "24520003", hoTen: "Lê Văn Cường", lop: null },
});

const LOAI = [
  { maLoai: LOAI_LAPTOP, tenLoai: "Laptop", maPhong: MA_PHONG_A1 },
  { maLoai: LOAI_LAPTOP, tenLoai: "Laptop", maPhong: "khac" },
  { maLoai: LOAI_MAY_CHIEU, tenLoai: "Máy chiếu", maPhong: MA_PHONG_A1 },
];

const trang = <T,>(ds: T[]) => ({
  tongSo: ds.length,
  trang: 1,
  kichThuoc: 20,
  danhSach: ds,
});

function mayChu(
  tuyChon: {
    dsLan?: DangKyChoQuay[][];
    chuyen?: (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp>;
    /** Ghi đè phản hồi danh sách chờ theo yêu cầu và lần gọi (tính từ 0). */
    ds?: (cfg: CauHinhYeuCau, lan: number) => Promise<PhanHoiHttp>;
    loai?: (cfg: CauHinhYeuCau, lan: number) => Promise<PhanHoiHttp>;
  } = {},
) {
  const dsLan = tuyChon.dsLan ?? [[DK_THONG_BAO, DK_CHO_1, DK_CHO_2]];
  let lan = 0;
  let lanLoai = 0;
  const goi = vi.fn<BoChuyenDoi>((cfg) => {
    if (cfg.url === URL_DS && tuyChon.ds !== undefined) {
      lan += 1;
      return tuyChon.ds(cfg, lan - 1);
    }
    if (cfg.url === URL_LOAI && tuyChon.loai !== undefined) {
      lanLoai += 1;
      return tuyChon.loai(cfg, lanLoai - 1);
    }
    if (cfg.url === URL_DS) {
      const ds = dsLan[Math.min(lan, dsLan.length - 1)] ?? [];
      lan += 1;
      return traVe(cfg, 200, trang(ds));
    }
    if (cfg.url === URL_LOAI) return traVe(cfg, 200, trang(LOAI));
    if (cfg.url?.endsWith("/chuyen-luot"))
      return (
        tuyChon.chuyen?.(cfg) ??
        traVe(cfg, 200, { ...DK_THONG_BAO, trangThai: "DA_HUY" })
      );
    return traVe(cfg, 404, { status: 404, maLoi: "KHONG_TIM_THAY" });
  });
  ganBoChuyenDoi({ api: goi });
  return goi;
}

const goiDs = (goi: ReturnType<typeof mayChu>) =>
  goi.mock.calls.filter((c) => c[0].url === URL_DS);

async function chuyenLuotVaXacNhan() {
  fireEvent.click(await screen.findByRole("button", { name: "Chuyển lượt" }));
  const hop = await screen.findByRole("dialog");
  fireEvent.click(within(hop).getByRole("button", { name: "Chuyển lượt" }));
  return hop;
}

beforeEach(() => {
  vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "https://api.test");
  xoaPhien();
});
afterEach(() => {
  vi.unstubAllEnvs();
});

describe("SCR-NV-13 Danh sách chờ của phòng", () => {
  it("bảng theo thứ tự máy chủ: số thứ tự chỉ ở Đang chờ, hạn giữ chỗ chỉ ở Đã thông báo", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<DanhSachChoScreen />);

    await screen.findByText("24520001 · Nguyễn Văn An");
    expect(goiDs(goi)[0]?.[0].params).toEqual({ trang: 1, kichThuoc: 20 });
    const dong = screen.getAllByRole("row").slice(1);
    expect(dong.map((d) => d.textContent)).toEqual([
      expect.stringContaining("24520001"),
      expect.stringContaining("24520002"),
      expect.stringContaining("24520003"),
    ]);
    expect(
      within(dong[0] as HTMLElement).getByText("Đã thông báo"),
    ).toBeTruthy();
    expect(within(dong[1] as HTMLElement).getByText("1")).toBeTruthy();
    expect(within(dong[1] as HTMLElement).getByText("Đang chờ")).toBeTruthy();
  });

  it("chỉ dòng Đã thông báo có Chuyển lượt; không có nút giao hay xóa trên dòng", async () => {
    mayChu();
    hienThiVoiNguCanh(<DanhSachChoScreen />);
    await screen.findByText("24520001 · Nguyễn Văn An");

    expect(screen.getAllByRole("button", { name: "Chuyển lượt" })).toHaveLength(
      1,
    );
    expect(screen.queryByRole("button", { name: /Giao|Xóa|Hủy/ })).toBeNull();
    expect(
      screen.getByRole("link", { name: "Giao thiết bị" }).getAttribute("href"),
    ).toBe("/nv/giao-thiet-bi/the");
  });

  it("rỗng → Không có đăng ký chờ", async () => {
    mayChu({ dsLan: [[]] });
    hienThiVoiNguCanh(<DanhSachChoScreen />);
    expect(await screen.findByText("Không có đăng ký chờ")).toBeTruthy();
  });

  it("NV chưa được cấp phòng → báo, không gọi API", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<DanhSachChoScreen />, {
      nguoiDung: { ...NHAN_VIEN_MAU, dsPhong: [] },
    });
    expect(
      await screen.findByText(/chưa được cấp quyền phòng thiết bị nào/),
    ).toBeTruthy();
    expect(goi).not.toHaveBeenCalled();
  });

  it("lọc phòng rồi loại: gửi maPhong, maLoai; loại gộp theo mã; đổi phòng bỏ loại", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<DanhSachChoScreen />);
    await screen.findByText("24520001 · Nguyễn Văn An");

    const oLoai = screen.getByLabelText("Loại thiết bị");
    await waitFor(() =>
      expect(within(oLoai).getAllByRole("option")).toHaveLength(3),
    );
    fireEvent.change(oLoai, { target: { value: LOAI_MAY_CHIEU } });
    await waitFor(() =>
      expect(goiDs(goi).at(-1)?.[0].params).toEqual({
        trang: 1,
        kichThuoc: 20,
        maLoai: LOAI_MAY_CHIEU,
      }),
    );

    fireEvent.change(screen.getByLabelText("Phòng"), {
      target: { value: MA_PHONG_A1 },
    });
    await waitFor(() =>
      expect(goiDs(goi).at(-1)?.[0].params).toEqual({
        trang: 1,
        kichThuoc: 20,
        maPhong: MA_PHONG_A1,
      }),
    );
    expect(
      goi.mock.calls.some(
        (c) => c[0].url === URL_LOAI && c[0].params?.maPhong === MA_PHONG_A1,
      ),
    ).toBe(true);
  });

  it("Chuyển lượt: hộp nêu SV, loại, Đã hủy, không tính vi phạm; POST; tải lại thấy SV kế tiếp được thông báo", async () => {
    const DK_CHO_1_THONG_BAO = {
      ...DK_CHO_1,
      trangThai: "DA_THONG_BAO" as const,
      soThuTuCho: null,
      hanGiuCho: "2026-12-07T11:00:00Z",
    };
    const goi = mayChu({
      dsLan: [
        [DK_THONG_BAO, DK_CHO_1, DK_CHO_2],
        [DK_CHO_1_THONG_BAO, { ...DK_CHO_2, soThuTuCho: 1 }],
      ],
    });
    hienThiVoiNguCanh(<DanhSachChoScreen />);
    await screen.findByText("24520001 · Nguyễn Văn An");

    const hop = await chuyenLuotVaXacNhan();
    expect(hop.textContent).toContain("24520001");
    expect(hop.textContent).toContain("Laptop");
    expect(hop.textContent).toContain("Đã hủy");
    expect(hop.textContent).toContain("không tính vi phạm");
    expect(hop.textContent).toContain("trở lại khả dụng");

    expect(await screen.findByText(/Đã chuyển lượt/)).toBeTruthy();
    expect(
      goi.mock.calls.filter(
        (c) => c[0].url === "/quay/danh-sach-cho/DK-001/chuyen-luot",
      ),
    ).toHaveLength(1);
    await waitFor(() =>
      expect(screen.queryByText("24520001 · Nguyễn Văn An")).toBeNull(),
    );
    const dong = screen
      .getByText("24520002 · Trần Thị Bình")
      .closest("tr") as HTMLElement;
    expect(within(dong).getByText("Đã thông báo")).toBeTruthy();
  });

  it("O-D32T-01 banner 'đã tải lại' chỉ hiện sau khi danh sách tải lại xong", async () => {
    let moTaiLai: () => void = () => {};
    const choTaiLai = new Promise<void>((r) => {
      moTaiLai = r;
    });
    mayChu({
      ds: (cfg, lan) =>
        lan === 0
          ? traVe(cfg, 200, trang([DK_THONG_BAO, DK_CHO_1]))
          : choTaiLai.then(() => traVe(cfg, 200, trang([DK_CHO_1]))),
    });
    hienThiVoiNguCanh(<DanhSachChoScreen />);
    await screen.findByText("24520001 · Nguyễn Văn An");

    await chuyenLuotVaXacNhan();
    // POST đã xong nhưng danh sách chưa tải lại: chưa báo, bảng còn dữ liệu cũ.
    await new Promise((r) => setTimeout(r, 50));
    expect(screen.queryByText(/Đã chuyển lượt/)).toBeNull();

    moTaiLai();
    expect(await screen.findByText(/Đã chuyển lượt/)).toBeTruthy();
    expect(screen.queryByText("24520001 · Nguyễn Văn An")).toBeNull();
  });

  it("chuyển lượt người cuối → hàng rỗng sau tải lại", async () => {
    mayChu({ dsLan: [[DK_THONG_BAO], []] });
    hienThiVoiNguCanh(<DanhSachChoScreen />);
    await chuyenLuotVaXacNhan();
    expect(await screen.findByText("Không có đăng ký chờ")).toBeTruthy();
  });

  it("409 TRANG_THAI_KHONG_HOP_LE → tải lại và báo trạng thái mới (E2)", async () => {
    const goi = mayChu({
      dsLan: [
        [DK_THONG_BAO, DK_CHO_1],
        [{ ...DK_THONG_BAO, trangThai: "HET_HAN" }, DK_CHO_1],
      ],
      chuyen: (cfg) =>
        traVe(cfg, 409, { status: 409, maLoi: "TRANG_THAI_KHONG_HOP_LE" }),
    });
    hienThiVoiNguCanh(<DanhSachChoScreen />);
    await chuyenLuotVaXacNhan();

    expect(
      await screen.findByText(/không còn ở trạng thái Đã thông báo/),
    ).toBeTruthy();
    expect(goiDs(goi).length).toBeGreaterThanOrEqual(2);
    await waitFor(() =>
      expect(screen.queryByRole("button", { name: "Chuyển lượt" })).toBeNull(),
    );
  });

  it("mất phản hồi → ẩn Chuyển lượt tới khi tải lại thành công; một POST", async () => {
    const goi = mayChu({ chuyen: (cfg) => matKetNoi(cfg) });
    hienThiVoiNguCanh(<DanhSachChoScreen />);
    await chuyenLuotVaXacNhan();

    await screen.findByText(/lượt đã được chuyển chưa/);
    expect(screen.queryByRole("button", { name: "Chuyển lượt" })).toBeNull();
    fireEvent.click(screen.getByRole("button", { name: "Tải lại danh sách" }));
    expect(
      await screen.findByRole("button", { name: "Chuyển lượt" }),
    ).toBeTruthy();
    expect(
      goi.mock.calls.filter((c) => c[0].url?.endsWith("/chuyen-luot")),
    ).toHaveLength(1);
  });

  it("nguồn Loại thiết bị tải đủ mọi trang (không chỉ trang 1)", async () => {
    const LOAI_TRANG_2 = {
      maLoai: "019c0000-0000-7000-8000-00000000c003",
      tenLoai: "Loa",
      maPhong: MA_PHONG_A1,
    };
    const goi = mayChu({
      loai: (cfg) =>
        traVe(cfg, 200, {
          tongSo: 101,
          trang: cfg.params?.trang ?? 1,
          kichThuoc: 100,
          danhSach: cfg.params?.trang === 2 ? [LOAI_TRANG_2] : LOAI,
        }),
    });
    hienThiVoiNguCanh(<DanhSachChoScreen />);
    const oLoai = await screen.findByLabelText("Loại thiết bị");
    await waitFor(() =>
      expect(within(oLoai).getByRole("option", { name: "Loa" })).toBeTruthy(),
    );
    expect(
      goi.mock.calls
        .filter((c) => c[0].url === URL_LOAI)
        .map((c) => c[0].params?.trang),
    ).toEqual([1, 2]);
  });

  it("lỗi tải nguồn Loại thiết bị → Thử lại tải lại", async () => {
    mayChu({
      loai: (cfg, lan) =>
        lan === 0 ? matKetNoi(cfg) : traVe(cfg, 200, trang(LOAI)),
    });
    hienThiVoiNguCanh(<DanhSachChoScreen />);
    fireEvent.click(await screen.findByRole("button", { name: "Thử lại" }));
    await waitFor(() =>
      expect(
        within(screen.getByLabelText("Loại thiết bị")).getByRole("option", {
          name: "Máy chiếu",
        }),
      ).toBeTruthy(),
    );
  });

  it("409 XUNG_DOT_CAP_NHAT → tải lại và báo như trạng thái đổi", async () => {
    const goi = mayChu({
      dsLan: [[DK_THONG_BAO, DK_CHO_1], [DK_CHO_1]],
      chuyen: (cfg) =>
        traVe(cfg, 409, { status: 409, maLoi: "XUNG_DOT_CAP_NHAT" }),
    });
    hienThiVoiNguCanh(<DanhSachChoScreen />);
    await chuyenLuotVaXacNhan();
    expect(
      await screen.findByText(/không còn ở trạng thái Đã thông báo/),
    ).toBeTruthy();
    expect(goiDs(goi).length).toBeGreaterThanOrEqual(2);
  });

  it("409 rồi tải lại lỗi máy chủ → báo theo lỗi, không gán cứng lỗi mạng", async () => {
    mayChu({
      ds: (cfg, lan) =>
        lan === 0
          ? traVe(cfg, 200, trang([DK_THONG_BAO]))
          : traVe(cfg, 500, { status: 500, traceId: "trace-500" }),
      chuyen: (cfg) =>
        traVe(cfg, 409, { status: 409, maLoi: "TRANG_THAI_KHONG_HOP_LE" }),
    });
    hienThiVoiNguCanh(<DanhSachChoScreen />);
    await chuyenLuotVaXacNhan();
    expect(await screen.findByText(/Đã xảy ra lỗi hệ thống/)).toBeTruthy();
    expect(screen.getByText("trace-500")).toBeTruthy();
    expect(screen.queryByText(/Không kết nối được/)).toBeNull();
  });

  it("Làm mới (không chỉ nút trong banner) mở khóa sau mất phản hồi", async () => {
    mayChu({ chuyen: (cfg) => matKetNoi(cfg) });
    hienThiVoiNguCanh(<DanhSachChoScreen />);
    await chuyenLuotVaXacNhan();
    await screen.findByText(/lượt đã được chuyển chưa/);

    fireEvent.click(screen.getByRole("button", { name: "Làm mới" }));
    expect(
      await screen.findByRole("button", { name: "Chuyển lượt" }),
    ).toBeTruthy();
    expect(screen.queryByText(/lượt đã được chuyển chưa/)).toBeNull();
  });

  it("đang ở trang 2 mà chuyển lượt làm tổng số còn một trang → lùi về trang 1", async () => {
    const goi = mayChu({
      ds: (cfg, lan) =>
        traVe(cfg, 200, {
          tongSo: lan < 2 ? 21 : 20,
          trang: cfg.params?.trang ?? 1,
          kichThuoc: 20,
          danhSach: cfg.params?.trang === 2 ? [DK_THONG_BAO] : [DK_CHO_1],
        }),
    });
    hienThiVoiNguCanh(<DanhSachChoScreen />);
    await screen.findByText("24520002 · Trần Thị Bình");
    fireEvent.click(screen.getByRole("button", { name: "Sau" }));
    await chuyenLuotVaXacNhan();

    await waitFor(() =>
      expect(goiDs(goi).at(-1)?.[0].params).toMatchObject({ trang: 1 }),
    );
    expect(await screen.findByText("24520002 · Trần Thị Bình")).toBeTruthy();
  });
});
