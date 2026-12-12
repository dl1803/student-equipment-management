// @vitest-environment jsdom
// SCR-QT-12 Báo cáo bằng fixture HTTP (D27-T).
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
import type { BaoCaoJson, LoaiBaoCao } from "@/shared/api/types";
import { hienThiVoiNguCanh } from "@/shared/testing/nguCanhKiemThu";
import { tenTepBaoCao } from "./api";
import { BaoCaoScreen } from "./BaoCaoScreen";

const TAO_LUC = "2026-12-11T02:30:00Z"; // 09:30 giờ VN

const MAU: Record<LoaiBaoCao, BaoCaoJson> = {
  "tinh-trang-kho": {
    loai: "tinh-trang-kho",
    taoLuc: TAO_LUC,
    dsDong: [
      {
        maLoai: "0190a000-0000-7000-8000-000000000001",
        tenLoai: "Laptop",
        maPhong: "0190b000-0000-7000-8000-000000000001",
        tenPhong: "Phòng Thiết bị A",
        soSanSang: 7,
        soDangDuocMuon: 2,
        soDangBaoTriSuaChua: 1,
        soDaThanhLy: 3,
        soDaBaoMat: 0,
        tong: 13,
      },
    ],
  },
  "qua-han": {
    loai: "qua-han",
    tuNgay: "2026-12-01",
    denNgay: null,
    taoLuc: TAO_LUC,
    dsDong: [
      {
        maPhieu: "PM-031",
        maSV: "24520001",
        hoTen: "Nguyễn Văn A",
        lop: null,
        ngayGioMuon: "2026-12-01T01:00:00Z",
        ngayGioHenTra: "2026-12-03T10:00:00Z",
        soNgayTre: 45,
        maThietBi: "LT-001",
        tenThietBi: "Laptop Dell",
        tenPhong: "Phòng Thiết bị A",
      },
    ],
  },
  "hu-hong-mat": {
    loai: "hu-hong-mat",
    taoLuc: TAO_LUC,
    dsDong: [
      {
        maThietBi: "LT-002",
        tenThietBi: "Laptop HP",
        tenLoai: "Laptop",
        tenPhong: "Phòng Thiết bị A",
        ketQuaKiemTra: "THIEU_PHU_KIEN",
        tinhTrangKhiTra: "Thiếu sạc",
        maPhieu: "PM-040",
        maSV: "24520002",
        hoTen: "Trần Thị B",
        ngayGioMuon: "2026-12-02T01:00:00Z",
        ngayGioTraThucTe: null,
        maBienBan: "BB-007",
      },
    ],
  },
  "tan-suat-muon": {
    loai: "tan-suat-muon",
    taoLuc: TAO_LUC,
    dsDong: [
      {
        maLoai: "0190a000-0000-7000-8000-000000000001",
        tenLoai: "Laptop",
        soLuotMuon: 128,
        soPhieuMuon: 97,
      },
    ],
  },
  "vi-pham-sinh-vien": {
    loai: "vi-pham-sinh-vien",
    taoLuc: TAO_LUC,
    dsDong: [
      {
        maSV: "24520003",
        hoTen: "Lê Văn C",
        lop: "KTPM2024",
        soTraTre: 2,
        soHuHong: 1,
        soMat: 0,
        soKhongDenNhan: 3,
        tongSoViPham: 6,
      },
    ],
  },
  "bao-tri-thanh-ly": {
    loai: "bao-tri-thanh-ly",
    taoLuc: TAO_LUC,
    dsDong: [
      {
        loaiBanGhi: "BAO_TRI",
        maThietBi: "LT-003",
        tenThietBi: "Laptop Asus",
        tenPhong: "Phòng Thiết bị A",
        loaiThucHien: "SUA_CHUA",
        ngayLap: "2026-11-20T02:00:00Z",
        ngayHoanThanh: "2026-11-25T02:00:00Z",
        ketQuaBaoTri: "DE_XUAT_THANH_LY",
        noiDungThucHien: "Hỏng mainboard",
        maQuyetDinh: null,
        ngayThanhLy: null,
      },
      {
        loaiBanGhi: "THANH_LY",
        maThietBi: "LT-003",
        tenThietBi: "Laptop Asus",
        tenPhong: "Phòng Thiết bị A",
        loaiThucHien: null,
        ngayLap: null,
        ngayHoanThanh: null,
        ketQuaBaoTri: null,
        noiDungThucHien: null,
        maQuyetDinh: "QD-000003",
        ngayThanhLy: "2026-12-15",
      },
    ],
  },
};

const NHAN: Record<LoaiBaoCao, string> = {
  "tinh-trang-kho": "Tình trạng thiết bị trong kho",
  "qua-han": "Sinh viên mượn quá hạn",
  "hu-hong-mat": "Thiết bị hư hỏng hoặc mất",
  "tan-suat-muon": "Tần suất mượn theo loại",
  "vi-pham-sinh-vien": "Vi phạm theo sinh viên",
  "bao-tri-thanh-ly": "Lịch sử bảo trì và thanh lý",
};

const COT: Record<LoaiBaoCao, string[]> = {
  "tinh-trang-kho": [
    "Mã loại",
    "Tên loại",
    "Mã phòng",
    "Phòng",
    "Sẵn sàng",
    "Đang mượn",
    "Bảo trì/sửa chữa",
    "Đã thanh lý",
    "Đã báo mất",
    "Tổng",
  ],
  "qua-han": [
    "Mã phiếu",
    "Mã SV",
    "Họ tên",
    "Lớp",
    "Ngày giờ mượn",
    "Ngày giờ hẹn trả",
    "Số ngày trễ",
    "Mã thiết bị",
    "Tên thiết bị",
    "Phòng",
  ],
  "hu-hong-mat": [
    "Mã thiết bị",
    "Tên thiết bị",
    "Loại",
    "Phòng",
    "Kết quả kiểm tra",
    "Tình trạng khi trả",
    "Mã phiếu",
    "Mã SV",
    "Họ tên",
    "Ngày giờ mượn",
    "Ngày giờ trả thực tế",
    "Mã biên bản",
  ],
  "tan-suat-muon": ["Mã loại", "Tên loại", "Số lượt mượn", "Số phiếu mượn"],
  "vi-pham-sinh-vien": [
    "Mã SV",
    "Họ tên",
    "Lớp",
    "Trả trễ",
    "Hư hỏng",
    "Mất",
    "Không đến nhận",
    "Tổng số vi phạm",
  ],
  "bao-tri-thanh-ly": [
    "Loại bản ghi",
    "Mã thiết bị",
    "Tên thiết bị",
    "Phòng",
    "Loại thực hiện",
    "Ngày lập",
    "Ngày hoàn thành",
    "Kết quả bảo trì",
    "Nội dung thực hiện",
    "Mã quyết định",
    "Ngày thanh lý",
  ],
};

const loaiTuUrl = (url: string | undefined) =>
  (url ?? "").replace("/quan-tri/bao-cao/", "") as LoaiBaoCao;

function mayChu(
  ghiDe?: (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp> | undefined,
) {
  const goi = vi.fn<BoChuyenDoi>((cfg) => {
    const rieng = ghiDe?.(cfg);
    if (rieng !== undefined) return rieng;
    const dinhDang = (cfg.params as { dinhDang?: string }).dinhDang;
    if (dinhDang === "xlsx" || dinhDang === "csv")
      return traVe(cfg, 200, new Blob(["Mã loại,Tên loại\n"]));
    return traVe(cfg, 200, MAU[loaiTuUrl(cfg.url)]);
  });
  ganBoChuyenDoi({ api: goi });
  return goi;
}

const nut = (ten: string) =>
  screen.getByRole("button", { name: ten }) as HTMLButtonElement;
const chonBaoCao = (loai: LoaiBaoCao) =>
  fireEvent.change(screen.getByLabelText("Báo cáo"), {
    target: { value: loai },
  });
const datNgay = (nhan: "Từ ngày" | "Đến ngày", v: string) =>
  fireEvent.change(screen.getByLabelText(nhan), { target: { value: v } });

let nhanTai: string[];

beforeEach(() => {
  vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "https://api.test");
  xoaPhien();
  nhanTai = [];
  vi.spyOn(URL, "createObjectURL").mockReturnValue("blob:gia-lap");
  vi.spyOn(URL, "revokeObjectURL").mockImplementation(() => undefined);
  vi.spyOn(HTMLAnchorElement.prototype, "click").mockImplementation(function (
    this: HTMLAnchorElement,
  ) {
    nhanTai.push(this.download);
  });
});
afterEach(() => {
  vi.unstubAllEnvs();
  vi.restoreAllMocks();
});

describe("SCR-QT-12 Báo cáo", () => {
  it.each(Object.keys(MAU) as LoaiBaoCao[])(
    "%s: bảng đúng cột UI-Screens 7.12 và hiển thị taoLuc",
    async (loai) => {
      const goi = mayChu();
      hienThiVoiNguCanh(<BaoCaoScreen />);
      chonBaoCao(loai);
      fireEvent.click(nut("Xem báo cáo"));
      const bang = await screen.findByRole("table", { name: NHAN[loai] });
      await waitFor(() =>
        expect(within(bang).queryAllByRole("row").length).toBeGreaterThan(1),
      );
      const tieuDe = within(bang)
        .getAllByRole("columnheader")
        .map((th) => th.textContent);
      expect(tieuDe).toEqual(COT[loai]);
      expect(screen.getByText(/Tạo lúc: 11\/12\/2026 09:30/)).toBeTruthy();
      expect(goi.mock.calls[0]?.[0].params).toEqual({ dinhDang: "json" });
    },
  );

  it("nhãn mã tiếng Việt: kết quả kiểm tra, loại bản ghi, loại thực hiện, kết quả bảo trì", async () => {
    mayChu();
    hienThiVoiNguCanh(<BaoCaoScreen />);
    chonBaoCao("hu-hong-mat");
    fireEvent.click(nut("Xem báo cáo"));
    expect(await screen.findByText("Thiếu phụ kiện")).toBeTruthy();
    chonBaoCao("bao-tri-thanh-ly");
    fireEvent.click(nut("Xem báo cáo"));
    expect(await screen.findByText("Bảo trì")).toBeTruthy();
    expect(screen.getByText("Thanh lý")).toBeTruthy();
    expect(screen.getByText("Sửa chữa")).toBeTruthy();
    expect(screen.getByText("Đề xuất thanh lý")).toBeTruthy();
    expect(screen.getByText("15/12/2026")).toBeTruthy();
  });

  it("tình trạng kho: không có bộ chọn thời gian; báo cáo khác ghi mốc lọc", () => {
    mayChu();
    hienThiVoiNguCanh(<BaoCaoScreen />);
    expect(screen.queryByLabelText("Từ ngày")).toBeNull();
    expect(screen.getByText(/không lọc theo thời gian/)).toBeTruthy();
    chonBaoCao("qua-han");
    expect(screen.getByLabelText("Từ ngày")).toBeTruthy();
    expect(screen.getByText(/Mốc lọc: ngày giờ hẹn trả/)).toBeTruthy();
    chonBaoCao("vi-pham-sinh-vien");
    expect(
      screen.getByText(/Mốc lọc: thời điểm ghi nhận vi phạm/),
    ).toBeTruthy();
  });

  it("khoảng ngày mở một đầu: chỉ gửi đầu đã nhập; kỳ hiển thị theo máy chủ", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<BaoCaoScreen />);
    chonBaoCao("qua-han");
    datNgay("Từ ngày", "2026-12-01");
    fireEvent.click(nut("Xem báo cáo"));
    expect(
      await screen.findByText(/Kỳ: từ 01\/12\/2026 đến không giới hạn/),
    ).toBeTruthy();
    expect(goi.mock.calls[0]?.[0].params).toEqual({
      dinhDang: "json",
      tuNgay: "2026-12-01",
    });
  });

  it("đến ngày sớm hơn từ ngày: lỗi tại bộ chọn thời gian, không gọi API", () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<BaoCaoScreen />);
    chonBaoCao("tan-suat-muon");
    datNgay("Từ ngày", "2026-12-10");
    datNgay("Đến ngày", "2026-12-01");
    fireEvent.click(nut("Xem báo cáo"));
    expect(screen.getByRole("alert").textContent).toBe(
      "Đến ngày không được sớm hơn từ ngày.",
    );
    fireEvent.click(nut("Xuất CSV"));
    expect(goi).not.toHaveBeenCalled();
  });

  it("400 từ máy chủ: lỗi đặt tại bộ chọn thời gian", async () => {
    mayChu((cfg) =>
      traVe(cfg, 400, {
        status: 400,
        maLoi: "DU_LIEU_KHONG_HOP_LE",
        errors: { denNgay: ["Đến ngày sớm hơn từ ngày."] },
      }),
    );
    hienThiVoiNguCanh(<BaoCaoScreen />);
    chonBaoCao("qua-han");
    fireEvent.click(nut("Xem báo cáo"));
    expect((await screen.findByRole("alert")).textContent).toBe(
      "Đến ngày sớm hơn từ ngày.",
    );
    expect(screen.queryByRole("table")).toBeNull();
  });

  it("rỗng: bảng trống kèm thông điệp, không phải lỗi", async () => {
    mayChu((cfg) =>
      traVe(cfg, 200, { loai: "qua-han", taoLuc: TAO_LUC, dsDong: [] }),
    );
    hienThiVoiNguCanh(<BaoCaoScreen />);
    chonBaoCao("qua-han");
    fireEvent.click(nut("Xem báo cáo"));
    expect(
      await screen.findByText("Không có dữ liệu trong kỳ đã chọn"),
    ).toBeTruthy();
    expect(screen.getAllByRole("columnheader")).toHaveLength(10);
  });

  it("xuất Excel: gọi blob cùng loại và khoảng ngày, tên tệp theo FA, thu hồi URL", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<BaoCaoScreen />);
    chonBaoCao("hu-hong-mat");
    datNgay("Từ ngày", "2026-12-01");
    datNgay("Đến ngày", "2026-12-31");
    fireEvent.click(nut("Xuất Excel"));
    await waitFor(() =>
      expect(nhanTai).toEqual([
        "bao-cao-hu-hong-mat-2026-12-01-2026-12-31.xlsx",
      ]),
    );
    const cfg = goi.mock.calls[0]?.[0];
    expect(cfg?.responseType).toBe("blob");
    expect(cfg?.params).toEqual({
      dinhDang: "xlsx",
      tuNgay: "2026-12-01",
      denNgay: "2026-12-31",
    });
    await waitFor(() =>
      expect(URL.revokeObjectURL).toHaveBeenCalledWith("blob:gia-lap"),
    );
  });

  it("xuất CSV tình trạng kho: không gửi ngày, tên tệp không có phần ngày", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<BaoCaoScreen />);
    fireEvent.click(nut("Xuất CSV"));
    await waitFor(() =>
      expect(nhanTai).toEqual(["bao-cao-tinh-trang-kho.csv"]),
    );
    expect(goi.mock.calls[0]?.[0].params).toEqual({ dinhDang: "csv" });
  });

  it("lỗi khi tải tệp: thân ProblemDetails nằm trong Blob vẫn đọc được (403 → không đủ quyền)", async () => {
    mayChu((cfg) =>
      traVe(
        cfg,
        403,
        new Blob([JSON.stringify({ status: 403, maLoi: "KHONG_DU_QUYEN" })], {
          type: "application/problem+json",
        }),
      ),
    );
    hienThiVoiNguCanh(<BaoCaoScreen />);
    fireEvent.click(nut("Xuất Excel"));
    expect(await screen.findByText(/không có quyền/i)).toBeTruthy();
    expect(nhanTai).toEqual([]);
    expect(nut("Xuất Excel").disabled).toBe(false);
  });

  it("mất kết nối khi xem → khung lỗi mạng có Thử lại", async () => {
    mayChu((cfg) => matKetNoi(cfg));
    hienThiVoiNguCanh(<BaoCaoScreen />);
    fireEvent.click(nut("Xem báo cáo"));
    expect(await screen.findByRole("button", { name: "Thử lại" })).toBeTruthy();
  });

  it("đổi loại báo cáo ẩn bảng cũ để bảng và tệp cùng cột", async () => {
    mayChu();
    hienThiVoiNguCanh(<BaoCaoScreen />);
    fireEvent.click(nut("Xem báo cáo"));
    expect(
      await screen.findByRole("table", { name: NHAN["tinh-trang-kho"] }),
    ).toBeTruthy();
    chonBaoCao("qua-han");
    expect(screen.queryByRole("table")).toBeNull();
  });

  it("không vẽ biểu đồ (chỉ bảng)", async () => {
    mayChu();
    const { container } = hienThiVoiNguCanh(<BaoCaoScreen />);
    fireEvent.click(nut("Xem báo cáo"));
    await screen.findByRole("table");
    expect(container.querySelector("canvas")).toBeNull();
  });
});

describe("tenTepBaoCao (FA 4.11 quy tắc 1)", () => {
  it.each([
    [
      { tuNgay: "2026-12-01", denNgay: "2026-12-31" },
      "bao-cao-qua-han-2026-12-01-2026-12-31.csv",
    ],
    [
      { tuNgay: "2026-12-01", denNgay: null },
      "bao-cao-qua-han-2026-12-01-khong-gioi-han.csv",
    ],
    [
      { tuNgay: null, denNgay: "2026-12-31" },
      "bao-cao-qua-han-khong-gioi-han-2026-12-31.csv",
    ],
    [{ tuNgay: null, denNgay: null }, "bao-cao-qua-han.csv"],
  ])("%o → %s", (ngay, ten) => {
    expect(tenTepBaoCao({ loai: "qua-han", ...ngay }, "csv")).toBe(ten);
  });
});
