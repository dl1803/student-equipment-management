// @vitest-environment jsdom
// SCR-QT-10 Biên bản vi phạm (hủy hoặc điều chỉnh) bằng fixture HTTP (D25-T).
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
import type { BienBanViPham } from "@/shared/api/types";
import { hienThiVoiNguCanh } from "@/shared/testing/nguCanhKiemThu";
import { BienBanQuanTriScreen } from "./BienBanQuanTriScreen";

const URL_DS = "/quan-tri/bien-ban-vi-pham";

function bb(
  ma: string,
  trangThai: BienBanViPham["trangThai"],
  dsTien: [number, number] = [40000, 200000],
  tongTien = 240000,
): BienBanViPham {
  return {
    maBienBan: ma,
    maPhieuMuon: "PM-261130-000001",
    maSV: "24520001",
    ngayLap: "2026-11-30T03:00:00Z",
    tongTien,
    trangThai,
    thoiDiemNop: trangThai === "DA_NOP" ? "2026-12-01T03:00:00Z" : null,
    dsChiTiet: [
      {
        maThietBi: "LT-001",
        loaiViPham: "TRA_TRE",
        soNgayTre: 2,
        soTien: dsTien[0],
        maKhungPhat: null,
      },
      {
        maThietBi: "LT-002",
        loaiViPham: "HU_HONG",
        soNgayTre: null,
        soTien: dsTien[1],
        maKhungPhat: null,
      },
    ],
  };
}

const DS = [
  bb("BB-000001", "CHUA_NOP"),
  bb("BB-000002", "DA_NOP"),
  bb("BB-000003", "DA_HUY"),
];

type GhiDe = {
  ds?: (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp>;
  huy?: (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp>;
  dieuChinh?: (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp>;
};

const trangDs = (cfg: CauHinhYeuCau, ds: BienBanViPham[]) =>
  traVe(cfg, 200, { tongSo: ds.length, trang: 1, kichThuoc: 20, danhSach: ds });

function mayChu(g: GhiDe = {}) {
  const goi = vi.fn<BoChuyenDoi>((cfg) => {
    const url = cfg.url ?? "";
    if (url === URL_DS) return g.ds?.(cfg) ?? trangDs(cfg, DS);
    if (url.endsWith("/huy"))
      return g.huy?.(cfg) ?? traVe(cfg, 200, bb("BB-000001", "DA_HUY"));
    if (url.endsWith("/dieu-chinh"))
      return (
        g.dieuChinh?.(cfg) ??
        traVe(cfg, 200, bb("BB-000001", "CHUA_NOP", [30000, 200000], 230000))
      );
    return traVe(cfg, 404, { status: 404, maLoi: "KHONG_TIM_THAY" });
  });
  ganBoChuyenDoi({ api: goi });
  return goi;
}

const goiTheo = (goi: ReturnType<typeof mayChu>, duoi: string) =>
  goi.mock.calls.filter((c) => (c[0].url ?? "").endsWith(duoi));

async function chonDong(ma: string) {
  fireEvent.click(
    await screen.findByRole("radio", { name: `Xem chi tiết biên bản ${ma}` }),
  );
  return screen.findByText("Chi tiết biên bản");
}

const nut = (ten: string) => screen.getByRole("button", { name: ten });

async function moDieuChinhVaSua(giaTri: string) {
  await chonDong("BB-000001");
  fireEvent.click(nut("Điều chỉnh"));
  fireEvent.change(await screen.findByLabelText(/Số tiền LT-001 · Trả trễ/), {
    target: { value: giaTri },
  });
  fireEvent.click(nut("Lưu điều chỉnh"));
}

beforeEach(() => {
  vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "https://api.test");
  xoaPhien();
});
afterEach(() => {
  vi.unstubAllEnvs();
});

describe("SCR-QT-10 Biên bản vi phạm", () => {
  it("danh sách mặc định Tất cả; lọc trạng thái gửi một giá trị, lọc mã SV gửi maSV", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<BienBanQuanTriScreen />);
    expect(await screen.findByText("BB-000001")).toBeTruthy();
    expect(goiTheo(goi, URL_DS)[0]?.[0].params).toEqual({
      trang: 1,
      kichThuoc: 20,
    });

    fireEvent.change(screen.getByLabelText("Trạng thái"), {
      target: { value: "CHUA_NOP" },
    });
    await waitFor(() =>
      expect(goiTheo(goi, URL_DS).at(-1)?.[0].params).toEqual({
        trang: 1,
        kichThuoc: 20,
        trangThai: "CHUA_NOP",
      }),
    );

    fireEvent.change(screen.getByLabelText("Mã số sinh viên"), {
      target: { value: " 24520001 " },
    });
    fireEvent.click(nut("Lọc"));
    await waitFor(() =>
      expect(goiTheo(goi, URL_DS).at(-1)?.[0].params).toEqual({
        trang: 1,
        kichThuoc: 20,
        trangThai: "CHUA_NOP",
        maSV: "24520001",
      }),
    );
  });

  it("rỗng → thông điệp bộ lọc", async () => {
    mayChu({ ds: (cfg) => trangDs(cfg, []) });
    hienThiVoiNguCanh(<BienBanQuanTriScreen />);
    expect(
      await screen.findByText("Không có biên bản phù hợp bộ lọc"),
    ).toBeTruthy();
  });

  it("chọn dòng mở chi tiết dưới bảng: các khoản, tổng tiền máy chủ trả", async () => {
    mayChu();
    hienThiVoiNguCanh(<BienBanQuanTriScreen />);
    await chonDong("BB-000001");
    const form = screen.getByRole("form", {
      name: "Các khoản của biên bản BB-000001",
    });
    expect(within(form).getByText("LT-001")).toBeTruthy();
    expect(within(form).getByText("2 ngày trễ")).toBeTruthy();
    expect(within(form).getByText("200.000 VNĐ")).toBeTruthy();
    expect(screen.getByText(/Tổng tiền: 240\.000/)).toBeTruthy();
  });

  it.each([
    ["BB-000001", false, false],
    ["BB-000002", false, true],
    ["BB-000003", true, true],
  ])("%s: Hủy vô hiệu=%s, Điều chỉnh vô hiệu=%s", async (ma, huyTat, dcTat) => {
    mayChu();
    hienThiVoiNguCanh(<BienBanQuanTriScreen />);
    await chonDong(ma);
    expect((nut("Hủy biên bản") as HTMLButtonElement).disabled).toBe(huyTat);
    expect((nut("Điều chỉnh") as HTMLButtonElement).disabled).toBe(dcTat);
  });

  it("Hủy: hộp xác nhận nêu quyền mượn, không có ô lý do; POST không body; thành công tải lại", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<BienBanQuanTriScreen />);
    await chonDong("BB-000002");
    fireEvent.click(nut("Hủy biên bản"));
    const hop = await screen.findByRole("dialog");
    expect(
      within(hop).getByText(/xét lại việc mở khóa quyền mượn/),
    ).toBeTruthy();
    expect(within(hop).queryByRole("textbox")).toBeNull();
    const dsTruoc = goiTheo(goi, URL_DS).length;
    fireEvent.click(within(hop).getByRole("button", { name: "Hủy biên bản" }));
    expect(await screen.findByText(/Đã hủy biên bản BB-000001/)).toBeTruthy();
    const yc = goiTheo(goi, "/huy")[0]?.[0];
    expect(yc?.url).toBe("/quan-tri/bien-ban-vi-pham/BB-000002/huy");
    expect(yc?.method).toBe("post");
    expect(yc?.data).toBeUndefined();
    await waitFor(() =>
      expect(goiTheo(goi, URL_DS).length).toBeGreaterThan(dsTruoc),
    );
  });

  it("Hủy → 409 TRANG_THAI_KHONG_HOP_LE: tải lại, báo trạng thái mới, không gửi lại", async () => {
    let lan = 0;
    const goi = mayChu({
      ds: (cfg) => {
        lan += 1;
        return trangDs(
          cfg,
          lan === 1 ? DS : [bb("BB-000001", "DA_HUY"), ...DS.slice(1)],
        );
      },
      huy: (cfg) =>
        traVe(cfg, 409, { status: 409, maLoi: "TRANG_THAI_KHONG_HOP_LE" }),
    });
    hienThiVoiNguCanh(<BienBanQuanTriScreen />);
    await chonDong("BB-000001");
    fireEvent.click(nut("Hủy biên bản"));
    fireEvent.click(
      within(await screen.findByRole("dialog")).getByRole("button", {
        name: "Hủy biên bản",
      }),
    );
    expect(
      await screen.findByText(/vừa được thay đổi nên thao tác không thực hiện/),
    ).toBeTruthy();
    await waitFor(() =>
      expect((nut("Hủy biên bản") as HTMLButtonElement).disabled).toBe(true),
    );
    expect(goiTheo(goi, "/huy")).toHaveLength(1);
  });

  it("Điều chỉnh: chỉ gửi khoản đổi; xác nhận nêu cũ → mới; tổng tiền lấy từ máy chủ", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<BienBanQuanTriScreen />);
    await moDieuChinhVaSua("30000");
    const hop = await screen.findByRole("dialog");
    expect(within(hop).getByText(/40\.000 VNĐ → 30\.000 VNĐ/)).toBeTruthy();
    fireEvent.click(
      within(hop).getByRole("button", { name: "Lưu điều chỉnh" }),
    );
    expect(
      await screen.findByText(/Tổng tiền do hệ thống tính lại: 230\.000/),
    ).toBeTruthy();
    const yc = goiTheo(goi, "/dieu-chinh")[0]?.[0];
    expect(yc?.method).toBe("put");
    expect(JSON.parse(String(yc?.data))).toEqual({
      dsKhoan: [{ maThietBi: "LT-001", loaiViPham: "TRA_TRE", soTien: 30000 }],
    });
  });

  it.each([
    ["", "Nhập số tiền"],
    ["-5", "Số tiền là số nguyên không âm (VNĐ)"],
    ["1.5", "Số tiền là số nguyên không âm (VNĐ)"],
    ["abc", "Số tiền là số nguyên không âm (VNĐ)"],
  ])("số tiền %j → lỗi tại trường, không gửi", async (giaTri, thongDiep) => {
    const goi = mayChu();
    hienThiVoiNguCanh(<BienBanQuanTriScreen />);
    await moDieuChinhVaSua(giaTri);
    expect(await screen.findByText(thongDiep)).toBeTruthy();
    expect(screen.queryByRole("dialog")).toBeNull();
    expect(goiTheo(goi, "/dieu-chinh")).toHaveLength(0);
  });

  it("0 là số tiền hợp lệ", async () => {
    mayChu();
    hienThiVoiNguCanh(<BienBanQuanTriScreen />);
    await moDieuChinhVaSua("0");
    expect(
      within(await screen.findByRole("dialog")).getByText(/→ 0 VNĐ/),
    ).toBeTruthy();
  });

  it("không đổi khoản nào → báo, không mở hộp xác nhận", async () => {
    mayChu();
    hienThiVoiNguCanh(<BienBanQuanTriScreen />);
    await moDieuChinhVaSua("40000");
    expect(
      await screen.findByText("Chưa có khoản nào thay đổi số tiền."),
    ).toBeTruthy();
    expect(screen.queryByRole("dialog")).toBeNull();
  });

  it("Điều chỉnh → 400 không kèm errors: hiện detail ở khối chi tiết", async () => {
    mayChu({
      dieuChinh: (cfg) =>
        traVe(cfg, 400, {
          status: 400,
          maLoi: "DU_LIEU_KHONG_HOP_LE",
          detail: "Khoản không thuộc biên bản.",
        }),
    });
    hienThiVoiNguCanh(<BienBanQuanTriScreen />);
    await moDieuChinhVaSua("30000");
    fireEvent.click(
      within(await screen.findByRole("dialog")).getByRole("button", {
        name: "Lưu điều chỉnh",
      }),
    );
    expect(await screen.findByText("Khoản không thuộc biên bản.")).toBeTruthy();
    expect(screen.getByLabelText(/Số tiền LT-001/)).toBeTruthy();
  });

  it("Điều chỉnh mất kết nối → chưa biết kết quả, khóa tới khi tải lại thành công", async () => {
    const goi = mayChu({ dieuChinh: (cfg) => matKetNoi(cfg) });
    hienThiVoiNguCanh(<BienBanQuanTriScreen />);
    await moDieuChinhVaSua("30000");
    fireEvent.click(
      within(await screen.findByRole("dialog")).getByRole("button", {
        name: "Lưu điều chỉnh",
      }),
    );
    expect(await screen.findByText(/Chưa xác định được kết quả/)).toBeTruthy();
    expect((nut("Lưu điều chỉnh") as HTMLButtonElement).disabled).toBe(true);
    fireEvent.click(nut("Tải lại danh sách"));
    await waitFor(() =>
      expect(screen.queryByText(/Chưa xác định được kết quả/)).toBeNull(),
    );
    expect((nut("Điều chỉnh") as HTMLButtonElement).disabled).toBe(false);
    expect(goiTheo(goi, "/dieu-chinh")).toHaveLength(1);
  });

  it("403 (không phải QT) → thông báo theo nhóm lỗi trong khối chi tiết", async () => {
    mayChu({
      huy: (cfg) => traVe(cfg, 403, { status: 403, maLoi: "KHONG_DU_QUYEN" }),
    });
    hienThiVoiNguCanh(<BienBanQuanTriScreen />);
    await chonDong("BB-000001");
    fireEvent.click(nut("Hủy biên bản"));
    fireEvent.click(
      within(await screen.findByRole("dialog")).getByRole("button", {
        name: "Hủy biên bản",
      }),
    );
    await waitFor(() => expect(screen.queryByRole("dialog")).toBeNull());
    expect(screen.getAllByRole("alert").length).toBeGreaterThan(0);
  });
});
