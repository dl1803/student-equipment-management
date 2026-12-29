// @vitest-environment jsdom
// SCR-NV-11 Biên bản và thu phạt bằng fixture HTTP (D21-T).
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
  BienBanViPham,
  SinhVienTheInfo,
  XacNhanNhanDuResponse,
} from "@/shared/api/types";
import { hienThiVoiNguCanh } from "@/shared/testing/nguCanhKiemThu";
import { BienBanThuPhatScreen } from "./BienBanThuPhatScreen";

const dieuHuong = vi.hoisted(() => ({
  push: vi.fn<(tuyen: string) => void>(),
  replace: vi.fn<(tuyen: string) => void>(),
  thamSo: "maSV=24520001",
}));
vi.mock("next/navigation", () => ({
  useRouter: () => dieuHuong,
  usePathname: () => "/nv/bien-ban",
  useSearchParams: () => new URLSearchParams(dieuHuong.thamSo),
}));

const SV: SinhVienTheInfo = {
  maSV: "24520001",
  hoTen: "Nguyễn Văn An",
  lop: "KTPM2024.1",
  khoa: null,
  maNhom: "SV_THUONG",
  tenNhom: "Sinh viên thường",
  hanThe: "2028-08-31",
  trangThaiHoc: "DANG_HOC",
  trangThaiQuyenMuon: "TAM_KHOA",
  soThietBiDangMuon: 1,
  soThietBiToiDa: 3,
  dsBienBanChuaNop: [],
  hopLe: false,
  dsLyDoKhongHopLe: [],
};

function bb(ma: string, trangThai: BienBanViPham["trangThai"]): BienBanViPham {
  return {
    maBienBan: ma,
    maPhieuMuon: "PM-261130-000001",
    maSV: SV.maSV,
    ngayLap: "2026-11-30T03:00:00Z",
    tongTien: 240000,
    trangThai,
    thoiDiemNop: trangThai === "DA_NOP" ? "2026-12-01T03:00:00Z" : null,
    dsChiTiet: [
      {
        maThietBi: "LT-001",
        loaiViPham: "TRA_TRE",
        soNgayTre: 2,
        soTien: 40000,
        maKhungPhat: null,
      },
      {
        maThietBi: "LT-002",
        loaiViPham: "HU_HONG",
        soNgayTre: null,
        soTien: 200000,
        maKhungPhat: null,
      },
    ],
  };
}

const DS = [bb("BB-000001", "CHUA_NOP"), bb("BB-000002", "DA_HUY")];

type GhiDe = {
  daNop?: (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp>;
  xacNhan?: (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp>;
  sv?: SinhVienTheInfo;
  ds?: BienBanViPham[];
};

function mayChu(g: GhiDe = {}) {
  const goi = vi.fn<BoChuyenDoi>((cfg) => {
    const url = cfg.url ?? "";
    if (url === "/quay/bien-ban-vi-pham") {
      const ds = g.ds ?? DS;
      return traVe(cfg, 200, {
        tongSo: ds.length,
        trang: 1,
        kichThuoc: 20,
        danhSach: ds,
      });
    }
    if (url === "/quay/sinh-vien/the/24520001")
      return traVe(cfg, 200, g.sv ?? SV);
    if (url.endsWith("/da-nop"))
      return (
        g.daNop?.(cfg) ?? traVe(cfg, 200, { ...bb("BB-000001", "DA_NOP") })
      );
    if (url.endsWith("/xac-nhan-nhan-du-thiet-bi"))
      return (
        g.xacNhan?.(cfg) ??
        traVe(cfg, 200, {
          maSV: SV.maSV,
          trangThaiQuyenMuon: "BINH_THUONG",
          daMoKhoa: true,
          dsLyDoConKhoa: [],
        })
      );
    return traVe(cfg, 404, { status: 404, maLoi: "KHONG_TIM_THAY" });
  });
  ganBoChuyenDoi({ api: goi });
  return goi;
}

const goiTheo = (goi: ReturnType<typeof mayChu>, url: string) =>
  goi.mock.calls.filter((c) => c[0].url === url);

async function xacNhanTrongHop(nhan: string) {
  const hop = await screen.findByRole("dialog");
  fireEvent.click(within(hop).getByRole("button", { name: nhan }));
  return hop;
}

beforeEach(() => {
  vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "https://api.test");
  xoaPhien();
  dieuHuong.push.mockClear();
  dieuHuong.thamSo = "maSV=24520001";
});
afterEach(() => {
  vi.unstubAllEnvs();
});

describe("SCR-NV-11 Biên bản và thu phạt", () => {
  it("?maSV → lọc theo SV, mặc định Chưa nộp (một giá trị); hồ sơ SV và liên kết Tìm phiếu", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<BienBanThuPhatScreen />);

    await screen.findByText("BB-000001");
    expect(goiTheo(goi, "/quay/bien-ban-vi-pham")[0]?.[0].params).toMatchObject(
      {
        maSV: "24520001",
        trangThai: "CHUA_NOP",
      },
    );
    expect(await screen.findByText("24520001 · Nguyễn Văn An")).toBeTruthy();
    expect(screen.getByText("Tạm khóa")).toBeTruthy();
    expect(
      screen
        .getByRole("link", { name: "Tìm phiếu của sinh viên" })
        .getAttribute("href"),
    ).toBe("/nv/nhan-tra?maSV=24520001");
  });

  it("nút Làm mới tải lại danh sách biên bản (UI-Screens 3.1, D28-T)", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<BienBanThuPhatScreen />);
    await screen.findByText("BB-000001");
    const truoc = goiTheo(goi, "/quay/bien-ban-vi-pham").length;
    fireEvent.click(screen.getByRole("button", { name: "Làm mới" }));
    await waitFor(() =>
      expect(goiTheo(goi, "/quay/bien-ban-vi-pham").length).toBe(truoc + 1),
    );
  });

  it("chọn Tất cả trạng thái → không gửi trangThai; rỗng → thông điệp", async () => {
    const goi = mayChu({ ds: [] });
    hienThiVoiNguCanh(<BienBanThuPhatScreen />);
    await screen.findByText("Không có biên bản phù hợp bộ lọc");

    fireEvent.change(screen.getByLabelText("Trạng thái"), {
      target: { value: "" },
    });
    await waitFor(() =>
      expect(
        goiTheo(goi, "/quay/bien-ban-vi-pham").some(
          (c) => c[0].params?.trangThai === undefined,
        ),
      ).toBe(true),
    );
  });

  it("dòng mở rộng hiển thị các khoản; Đã hủy chỉ xem (không có Ghi nhận đã nộp)", async () => {
    mayChu();
    hienThiVoiNguCanh(<BienBanThuPhatScreen />);
    await screen.findByText("BB-000001");

    const nut = screen.getByRole("button", {
      name: "Các khoản của biên bản BB-000001",
    });
    expect(nut.getAttribute("aria-expanded")).toBe("false");
    fireEvent.click(nut);
    expect(nut.getAttribute("aria-expanded")).toBe("true");
    expect(screen.getByText("2 ngày trễ")).toBeTruthy();
    expect(screen.getByText("200.000 VNĐ")).toBeTruthy();

    expect(
      screen.getAllByRole("button", { name: "Ghi nhận đã nộp" }),
    ).toHaveLength(1);
  });

  it("Ghi nhận đã nộp: hộp nêu mã và số tiền; gửi POST …/da-nop; báo thành công, tải lại danh sách và hồ sơ", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<BienBanThuPhatScreen />);
    await screen.findByText("BB-000001");
    await screen.findByText("24520001 · Nguyễn Văn An");
    const dsTruoc = goiTheo(goi, "/quay/bien-ban-vi-pham").length;
    const svTruoc = goiTheo(goi, "/quay/sinh-vien/the/24520001").length;

    fireEvent.click(screen.getByRole("button", { name: "Ghi nhận đã nộp" }));
    const hop = await xacNhanTrongHop("Ghi nhận đã nộp");
    expect(hop.textContent).toContain("BB-000001");
    expect(hop.textContent).toMatch(/240\.000\sVNĐ/);

    await screen.findByText(/Đã ghi nhận nộp tiền biên bản BB-000001/);
    expect(
      goi.mock.calls.some(
        (c) => c[0].url === "/quay/bien-ban-vi-pham/BB-000001/da-nop",
      ),
    ).toBe(true);
    await waitFor(() => {
      expect(goiTheo(goi, "/quay/bien-ban-vi-pham").length).toBeGreaterThan(
        dsTruoc,
      );
      expect(
        goiTheo(goi, "/quay/sinh-vien/the/24520001").length,
      ).toBeGreaterThan(svTruoc);
    });
  });

  it("E4 409 khi ghi nhận → tải lại danh sách và báo trạng thái mới", async () => {
    mayChu({
      daNop: (cfg) =>
        traVe(cfg, 409, { status: 409, maLoi: "TRANG_THAI_KHONG_HOP_LE" }),
    });
    hienThiVoiNguCanh(<BienBanThuPhatScreen />);
    await screen.findByText("BB-000001");
    fireEvent.click(screen.getByRole("button", { name: "Ghi nhận đã nộp" }));
    await xacNhanTrongHop("Ghi nhận đã nộp");
    expect(await screen.findByText(/đã được nộp hoặc đã bị hủy/)).toBeTruthy();
  });

  it.each<[string, XacNhanNhanDuResponse, RegExp[]]>([
    [
      "mở khóa",
      {
        maSV: "24520001",
        trangThaiQuyenMuon: "BINH_THUONG",
        daMoKhoa: true,
        dsLyDoConKhoa: [],
      },
      [/Đã mở khóa quyền mượn/],
    ],
    [
      "còn biên bản chưa nộp và thiết bị quá hạn",
      {
        maSV: "24520001",
        trangThaiQuyenMuon: "TAM_KHOA",
        daMoKhoa: false,
        dsLyDoConKhoa: [
          {
            maLoi: "SV_BI_KHOA_QUYEN_MUON",
            thongDiep: "Còn biên bản chưa nộp",
          },
          {
            maLoi: "SV_BI_KHOA_QUYEN_MUON",
            thongDiep: "Còn thiết bị quá hạn chưa trả",
          },
        ],
      },
      [
        /Quyền mượn vẫn bị khóa/,
        /Còn biên bản chưa nộp/,
        /Còn thiết bị quá hạn chưa trả/,
      ],
    ],
  ])(
    "Xác nhận đã nhận đủ thiết bị: %s → hiển thị kết quả máy chủ xét",
    async (_t, kq, dsChu) => {
      mayChu({ xacNhan: (cfg) => traVe(cfg, 200, kq) });
      hienThiVoiNguCanh(<BienBanThuPhatScreen />);
      fireEvent.click(
        await screen.findByRole("button", {
          name: "Xác nhận đã nhận đủ thiết bị",
        }),
      );
      const hop = await xacNhanTrongHop("Xác nhận đã nhận đủ");
      expect(hop.textContent).toContain("phiếu chưa đến hạn không giữ khóa");
      for (const chu of dsChu)
        expect(await screen.findByText(chu)).toBeTruthy();
    },
  );

  it("D-D33T-02 Bình thường, daMoKhoa=false, không lý do → 'đang bình thường', không báo còn khóa", async () => {
    mayChu({
      xacNhan: (cfg) =>
        traVe(cfg, 200, {
          maSV: SV.maSV,
          trangThaiQuyenMuon: "BINH_THUONG",
          daMoKhoa: false,
          dsLyDoConKhoa: [],
        }),
    });
    hienThiVoiNguCanh(<BienBanThuPhatScreen />);
    fireEvent.click(
      await screen.findByRole("button", {
        name: "Xác nhận đã nhận đủ thiết bị",
      }),
    );
    await xacNhanTrongHop("Xác nhận đã nhận đủ");
    expect(await screen.findByText("Quyền mượn đang bình thường")).toBeTruthy();
    expect(screen.queryByText(/Quyền mượn vẫn bị khóa/)).toBeNull();
  });

  it("D-D33T-01 xác nhận (còn khóa) → ghi nhận nộp → banner kết quả cũ biến mất", async () => {
    mayChu({
      xacNhan: (cfg) =>
        traVe(cfg, 200, {
          maSV: SV.maSV,
          trangThaiQuyenMuon: "TAM_KHOA",
          daMoKhoa: false,
          dsLyDoConKhoa: [
            {
              maLoi: "SV_BI_KHOA_QUYEN_MUON",
              thongDiep: "Còn biên bản chưa nộp",
            },
          ],
        }),
    });
    hienThiVoiNguCanh(<BienBanThuPhatScreen />);
    await screen.findByText("BB-000001");
    fireEvent.click(
      await screen.findByRole("button", {
        name: "Xác nhận đã nhận đủ thiết bị",
      }),
    );
    await xacNhanTrongHop("Xác nhận đã nhận đủ");
    expect(await screen.findByText("Quyền mượn vẫn bị khóa")).toBeTruthy();

    fireEvent.click(screen.getByRole("button", { name: "Ghi nhận đã nộp" }));
    await xacNhanTrongHop("Ghi nhận đã nộp");
    await screen.findByText(/Đã ghi nhận nộp tiền biên bản BB-000001/);
    expect(screen.queryByText("Quyền mượn vẫn bị khóa")).toBeNull();
    expect(screen.queryByText("Còn biên bản chưa nộp")).toBeNull();
  });

  it("E2 Cấm mượn dài hạn → hồ sơ nêu nộp phạt không tự mở khóa", async () => {
    mayChu({ sv: { ...SV, trangThaiQuyenMuon: "CAM_MUON_DAI_HAN" } });
    hienThiVoiNguCanh(<BienBanThuPhatScreen />);
    expect(
      await screen.findByText(
        /nộp phạt không tự mở khóa; chờ quản trị viên gỡ cấm/,
      ),
    ).toBeTruthy();
  });

  it("không có thao tác mở khóa thủ công", async () => {
    mayChu();
    hienThiVoiNguCanh(<BienBanThuPhatScreen />);
    await screen.findByText("BB-000001");
    expect(screen.queryByRole("button", { name: /^Mở khóa/ })).toBeNull();
  });
});
