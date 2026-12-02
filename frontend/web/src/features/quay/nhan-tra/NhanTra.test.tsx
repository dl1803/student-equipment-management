// @vitest-environment jsdom
// SCR-NV-08, SCR-NV-09 (khung đối chiếu) bằng fixture HTTP (D17-T).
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
  BanGiaoThietBi,
  ChiTietPhieuMuon,
  PhieuMuon,
  PhieuMuonQuayTomTat,
} from "@/shared/api/types";
import { hienThiVoiNguCanh } from "@/shared/testing/nguCanhKiemThu";
import { KiemTraNhanTraScreen } from "./KiemTraNhanTraScreen";
import { NhanTraScreen } from "./NhanTraScreen";

const dieuHuong = vi.hoisted(() => ({
  push: vi.fn<(tuyen: string) => void>(),
  replace: vi.fn<(tuyen: string) => void>(),
  thamSo: "",
}));
vi.mock("next/navigation", () => ({
  useRouter: () => dieuHuong,
  usePathname: () => "/nv/nhan-tra",
  useSearchParams: () => new URLSearchParams(dieuHuong.thamSo),
}));

const SV = { maSV: "24520001", hoTen: "Nguyễn Văn An", lop: "KTPM2024.1" };

const BAN_GIAO: BanGiaoThietBi = {
  maThietBi: "LT-001",
  tenThietBi: "Laptop Dell 5420",
  maPhieu: "PM-261130-000001",
  sinhVien: SV,
  ngayGioMuon: "2026-11-30T02:00:00Z",
  ngayGioHenTra: "2026-11-30T06:00:00Z",
  tinhTrangBanDau: "Trầy nhẹ nắp",
  dsAnhBanDau: [],
};

function tomTat(
  ma: string,
  trangThai: PhieuMuonQuayTomTat["trangThai"],
): PhieuMuonQuayTomTat {
  return {
    maPhieu: ma,
    maSV: SV.maSV,
    maYeuCau: null,
    maDangKy: null,
    ngayGioMuon: "2026-11-30T02:00:00Z",
    ngayGioHenTra: "2026-11-30T06:00:00Z",
    soLanGiaHan: 0,
    trangThai,
    soThietBi: 2,
    sinhVien: SV,
  };
}

function chiTiet(
  ma: string,
  ketQua: ChiTietPhieuMuon["ketQuaKiemTra"] = null,
): ChiTietPhieuMuon {
  return {
    maChiTiet: `019c0000-0000-7000-8000-0000000000${ma.slice(-2)}`,
    maThietBi: ma,
    tenThietBi: `Laptop ${ma}`,
    maLoai: "019c0000-0000-7000-8000-00000000c001",
    tenLoai: "Laptop",
    tinhTrangBanDau: `Ban đầu của ${ma}`,
    phiTreMoiNgay: 10000,
    tinhTrangKhiTra: null,
    ketQuaKiemTra: ketQua,
    ngayGioTraThucTe: null,
    maKhungPhat: null,
    dsAnhBanDau: [],
    dsAnhKhiTra: [],
  };
}

const PHIEU: PhieuMuon = {
  ...tomTat("PM-261130-000001", "DANG_MUON"),
  soThietBi: 3,
  dsChiTiet: [
    chiTiet("LT-001"),
    chiTiet("LT-002"),
    chiTiet("LT-003", "NGUYEN_VEN"),
  ],
};

type Route = (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp> | undefined;

function mayChu(ghiDe: Route = () => undefined) {
  const goi = vi.fn<BoChuyenDoi>((cfg) => {
    const rieng = ghiDe(cfg);
    if (rieng !== undefined) return rieng;
    const url = cfg.url ?? "";
    if (url === "/quay/thiet-bi/LT-001/ban-giao")
      return traVe(cfg, 200, BAN_GIAO);
    if (url === "/quay/phieu-muon") {
      const tt = String(cfg.params?.trangThai);
      const ds =
        tt === "DA_TRA"
          ? [tomTat("PM-261101-000009", "DA_TRA")]
          : tt === "QUA_HAN"
            ? []
            : [tomTat("PM-261130-000001", "DANG_MUON")];
      return traVe(cfg, 200, {
        tongSo: ds.length,
        trang: 1,
        kichThuoc: 20,
        danhSach: ds,
      });
    }
    if (url === "/quay/phieu-muon/PM-261130-000001")
      return traVe(cfg, 200, PHIEU);
    return traVe(cfg, 404, { status: 404, maLoi: "KHONG_TIM_THAY" });
  });
  ganBoChuyenDoi({ api: goi });
  return goi;
}

function oNhap(nhan: string): HTMLInputElement {
  const o = screen.getByLabelText(nhan);
  if (!(o instanceof HTMLInputElement)) throw new Error("Không phải input");
  return o;
}

function go(nhan: string, ma: string) {
  fireEvent.change(oNhap(nhan), { target: { value: ma } });
  fireEvent.keyDown(oNhap(nhan), { key: "Enter" });
}

beforeEach(() => {
  vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "https://api.test");
  xoaPhien();
  dieuHuong.push.mockClear();
  dieuHuong.replace.mockClear();
  dieuHuong.thamSo = "";
});
afterEach(() => {
  vi.unstubAllEnvs();
});

describe("SCR-NV-08 Tìm thiết bị hoặc phiếu mượn", () => {
  it("theo mã thiết bị → thông tin bàn giao; Nhận trả thiết bị này mở SCR-NV-09 kèm maPhieu và maThietBi", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<NhanTraScreen />);

    go("Mã thiết bị", " LT-001 ");

    await screen.findByText("Thông tin bàn giao");
    expect(goi.mock.calls[0]?.[0].url).toBe("/quay/thiet-bi/LT-001/ban-giao");
    expect(
      screen.getByText("24520001 · Nguyễn Văn An · KTPM2024.1"),
    ).toBeTruthy();
    expect(screen.getByText("Trầy nhẹ nắp")).toBeTruthy();
    fireEvent.click(
      screen.getByRole("button", { name: "Nhận trả thiết bị này" }),
    );
    expect(dieuHuong.push).toHaveBeenCalledWith(
      "/nv/nhan-tra/kiem-tra?maPhieu=PM-261130-000001&maThietBi=LT-001",
    );
  });

  it.each([
    [
      "THIET_BI_KHONG_THUOC_PHIEU",
      422,
      "Thiết bị không thuộc phiếu mượn đang hiệu lực nào",
    ],
    ["KHONG_TIM_THAY", 404, "Không tìm thấy thiết bị"],
    ["PHONG_CHUA_CAP_QUYEN", 403, "Phòng này chưa được cấp quyền cho bạn"],
  ])(
    "%s → báo dưới ô, giữ mã, không có thông tin bàn giao",
    async (maLoi, status, chu) => {
      mayChu((cfg) =>
        cfg.url?.endsWith("/ban-giao")
          ? traVe(cfg, status, { status, maLoi })
          : undefined,
      );
      hienThiVoiNguCanh(<NhanTraScreen />);

      go("Mã thiết bị", "LT-404");

      expect(
        (await screen.findByText(chu)).closest("[role=alert]"),
      ).not.toBeNull();
      expect(oNhap("Mã thiết bị").value).toBe("LT-404");
      expect(screen.queryByText("Thông tin bàn giao")).toBeNull();
    },
  );

  it("theo SV: mỗi tab gửi đúng MỘT giá trị trangThai; Đang mượn → SCR-NV-09, Đã trả → SCR-NV-10; tab rỗng báo", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<NhanTraScreen />);

    go("Mã số sinh viên", "24520001");
    await screen.findByText("PM-261130-000001");
    const lanDau = goi.mock.calls.find(
      (c) => c[0].url === "/quay/phieu-muon",
    )?.[0];
    expect(lanDau?.params).toMatchObject({
      maSV: "24520001",
      trangThai: "DANG_MUON",
    });
    fireEvent.click(screen.getByRole("button", { name: "Nhận trả" }));
    expect(dieuHuong.push).toHaveBeenCalledWith(
      "/nv/nhan-tra/kiem-tra?maPhieu=PM-261130-000001",
    );

    fireEvent.click(screen.getByRole("tab", { name: "Quá hạn" }));
    await screen.findByText("Không có phiếu ở trạng thái này của sinh viên");

    fireEvent.click(screen.getByRole("tab", { name: "Đã trả" }));
    await screen.findByText("PM-261101-000009");
    fireEvent.click(screen.getByRole("button", { name: "Xem khoản phạt" }));
    expect(dieuHuong.push).toHaveBeenCalledWith(
      "/nv/bien-ban/lap?maPhieu=PM-261101-000009",
    );

    const dsTrangThai = goi.mock.calls
      .filter((c) => c[0].url === "/quay/phieu-muon")
      .map((c) => c[0].params?.trangThai);
    expect(dsTrangThai.every((t) => typeof t === "string")).toBe(true);
    expect(new Set(dsTrangThai)).toEqual(
      new Set(["DANG_MUON", "QUA_HAN", "DA_TRA"]),
    );
  });

  it("?maSV (từ SCR-NV-11) → tìm theo SV ngay", async () => {
    mayChu();
    dieuHuong.thamSo = "maSV=24520001";
    hienThiVoiNguCanh(<NhanTraScreen />);
    expect(await screen.findByText("PM-261130-000001")).toBeTruthy();
  });
});

describe("SCR-NV-09 khung đối chiếu", () => {
  it("thiếu maPhieu → về SCR-NV-08", () => {
    mayChu();
    hienThiVoiNguCanh(<KiemTraNhanTraScreen />);
    expect(dieuHuong.replace).toHaveBeenCalledWith("/nv/nhan-tra");
  });

  it("maThietBi chọn sẵn → thẻ đối chiếu: Lúc giao (tình trạng ban đầu) cạnh Lúc trả (mô tả, ảnh)", async () => {
    mayChu();
    dieuHuong.thamSo = "maPhieu=PM-261130-000001&maThietBi=LT-001";
    hienThiVoiNguCanh(<KiemTraNhanTraScreen />);

    const lanGhi = await screen.findByRole("list", {
      name: "Thiết bị trong lần ghi",
    });
    const lucGiao = within(lanGhi).getByRole("region", { name: "Lúc giao" });
    expect(lucGiao.textContent).toContain("Ban đầu của LT-001");
    const lucTra = within(lanGhi).getByRole("region", { name: "Lúc trả" });
    expect(
      within(lucTra).getByLabelText("Mô tả tình trạng lúc trả"),
    ).toBeTruthy();
    expect(within(lucTra).getByText(/Thêm ảnh/)).toBeTruthy();
  });

  it("thêm nhiều thiết bị cùng phiếu; từ chối mã ngoài phiếu, mã đã có kết quả, mã đã thêm", async () => {
    mayChu();
    dieuHuong.thamSo = "maPhieu=PM-261130-000001&maThietBi=LT-001";
    hienThiVoiNguCanh(<KiemTraNhanTraScreen />);
    await screen.findByRole("list", { name: "Thiết bị trong lần ghi" });

    go("Mã thiết bị", "XX-999");
    expect(
      await screen.findByText("Thiết bị không thuộc phiếu này"),
    ).toBeTruthy();
    expect(oNhap("Mã thiết bị").value).toBe("XX-999");

    go("Mã thiết bị", "LT-003");
    expect(
      await screen.findByText("Thiết bị đã có kết quả kiểm tra"),
    ).toBeTruthy();

    go("Mã thiết bị", "LT-001");
    expect(
      await screen.findByText("Thiết bị đã có trong lần ghi này"),
    ).toBeTruthy();

    go("Mã thiết bị", "LT-002");
    const lanGhi = screen.getByRole("list", { name: "Thiết bị trong lần ghi" });
    await waitFor(() =>
      expect(lanGhi.querySelectorAll(":scope > li")).toHaveLength(2),
    );
    await waitFor(() => expect(oNhap("Mã thiết bị").value).toBe(""));
    // Thiết bị đã thêm hoặc đã có kết quả không còn nút "Thêm vào lần ghi".
    expect(
      screen.queryAllByRole("button", { name: "Thêm vào lần ghi" }),
    ).toHaveLength(0);
  });

  it("maThietBi chọn sẵn đã có kết quả → không chọn sẵn; chọn từ danh sách bằng Thêm vào lần ghi", async () => {
    mayChu();
    dieuHuong.thamSo = "maPhieu=PM-261130-000001&maThietBi=LT-003";
    hienThiVoiNguCanh(<KiemTraNhanTraScreen />);

    await screen.findByText(/Chưa có thiết bị nào trong lần ghi/);
    const nut = screen.getAllByRole("button", { name: "Thêm vào lần ghi" });
    expect(nut).toHaveLength(2);
    fireEvent.click(nut[0] as HTMLElement);
    expect(
      screen
        .getByRole("list", { name: "Thiết bị trong lần ghi" })
        .querySelectorAll(":scope > li"),
    ).toHaveLength(1);
  });
});

// ---------------- D18-T: ghi kết quả kiểm tra ----------------

const KHUNG = {
  tongSo: 2,
  trang: 1,
  kichThuoc: 100,
  danhSach: [
    {
      maKhung: "019c0000-0000-7000-8000-0000000000f1",
      tenKhung: "Nhẹ",
      tyLePhanTram: 15,
      dangSuDung: true,
    },
    {
      maKhung: "019c0000-0000-7000-8000-0000000000f2",
      tenKhung: "Cũ",
      tyLePhanTram: 50,
      dangSuDung: false,
    },
  ],
};

function mayChuGhi(ghi: (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp>) {
  return mayChu((cfg) => {
    if (cfg.url === "/quay/khung-phat") return traVe(cfg, 200, KHUNG);
    if (cfg.url?.endsWith("/ket-qua-kiem-tra")) return ghi(cfg);
    return undefined;
  });
}

const thanGhi = (goi: ReturnType<typeof mayChu>): unknown =>
  JSON.parse(
    String(
      goi.mock.calls.find((c) => c[0].url?.endsWith("/ket-qua-kiem-tra"))?.[0]
        .data,
    ),
  );

async function moManHinhGhi(
  thamSo = "maPhieu=PM-261130-000001&maThietBi=LT-001",
) {
  dieuHuong.thamSo = thamSo;
  hienThiVoiNguCanh(<KiemTraNhanTraScreen />);
  await screen.findByRole("list", { name: "Thiết bị trong lần ghi" });
}

function chonKetQua(ma: string, nhan: string) {
  const nhom = screen.getByRole("radiogroup", {
    name: `Kết quả kiểm tra ${ma}`,
  });
  fireEvent.click(within(nhom).getByRole("radio", { name: nhan }));
}

async function xacNhanGhi() {
  fireEvent.click(screen.getByRole("button", { name: "Ghi kết quả" }));
  const hop = await screen.findByRole("dialog");
  fireEvent.click(within(hop).getByRole("button", { name: "Ghi kết quả" }));
  return hop;
}

describe("SCR-NV-09 ghi kết quả (D18-T)", () => {
  it("chưa chọn kết quả → đánh dấu thiếu, không mở hộp, không gửi", async () => {
    const goi = mayChuGhi((cfg) => traVe(cfg, 200, PHIEU));
    await moManHinhGhi();

    fireEvent.click(screen.getByRole("button", { name: "Ghi kết quả" }));

    expect(await screen.findByText("Chọn kết quả kiểm tra")).toBeTruthy();
    expect(screen.queryByRole("dialog")).toBeNull();
    expect(
      goi.mock.calls.some((c) => c[0].url?.endsWith("/ket-qua-kiem-tra")),
    ).toBe(false);
  });

  it("Hư hỏng: bắt buộc mô tả và khung phạt (chỉ khung đang dùng); gửi đúng thân; sau ghi hiện trạng thái phiếu và dẫn khoản phạt", async () => {
    const sau: PhieuMuon = {
      ...PHIEU,
      dsChiTiet: [
        chiTiet("LT-001", "HU_HONG"),
        chiTiet("LT-002"),
        chiTiet("LT-003", "NGUYEN_VEN"),
      ],
    };
    const goi = mayChuGhi((cfg) => traVe(cfg, 200, sau));
    await moManHinhGhi();

    chonKetQua("LT-001", "Hư hỏng");
    fireEvent.click(screen.getByRole("button", { name: "Ghi kết quả" }));
    expect(
      await screen.findByText("Nhập mô tả tình trạng lúc trả"),
    ).toBeTruthy();
    expect(
      screen.getByText("Chọn khung phạt", { selector: "span" }),
    ).toBeTruthy();

    const khung = await screen.findByRole("combobox", { name: /Khung phạt/ });
    await waitFor(() =>
      expect(within(khung).getAllByRole("option").length).toBe(2),
    );
    expect(within(khung).queryByText(/Cũ/)).toBeNull();
    fireEvent.change(khung, { target: { value: KHUNG.danhSach[0]?.maKhung } });
    fireEvent.change(screen.getByLabelText(/Mô tả tình trạng lúc trả/), {
      target: { value: " Vỡ góc màn hình " },
    });
    await xacNhanGhi();

    await screen.findByText("Đã ghi kết quả kiểm tra");
    expect(thanGhi(goi)).toEqual({
      dsKetQua: [
        {
          maThietBi: "LT-001",
          ketQua: "HU_HONG",
          moTa: "Vỡ góc màn hình",
          maKhungPhat: KHUNG.danhSach[0]?.maKhung,
        },
      ],
    });
    // Trả một phần: phiếu vẫn Đang mượn (theo phản hồi).
    expect(screen.getAllByText("Đang mượn").length).toBeGreaterThan(0);
    fireEvent.click(
      screen.getByRole("button", { name: "Xem khoản phạt đề xuất" }),
    );
    expect(dieuHuong.push).toHaveBeenCalledWith(
      "/nv/bien-ban/lap?maPhieu=PM-261130-000001",
    );
  });

  it("Mất: ảnh vô hiệu, hộp xác nhận nhấn mạnh Đã báo mất; thân không có ảnh, khung phạt", async () => {
    const goi = mayChuGhi((cfg) => traVe(cfg, 200, PHIEU));
    await moManHinhGhi();

    chonKetQua("LT-001", "Mất");
    expect(screen.getByText("Kết quả Mất không có ảnh")).toBeTruthy();
    const hop = await xacNhanGhi();
    expect(hop.textContent).toContain("Đã báo mất");
    expect(hop.textContent).toContain("không thể đổi sau khi ghi");

    await screen.findByText("Đã ghi kết quả kiểm tra");
    expect(thanGhi(goi)).toEqual({
      dsKetQua: [{ maThietBi: "LT-001", ketQua: "MAT" }],
    });
  });

  it("ghi nhiều thiết bị cùng phiếu trong một yêu cầu", async () => {
    const goi = mayChuGhi((cfg) => traVe(cfg, 200, PHIEU));
    await moManHinhGhi();
    go("Mã thiết bị", "LT-002");
    await waitFor(() =>
      expect(
        screen.getByRole("radiogroup", { name: "Kết quả kiểm tra LT-002" }),
      ).toBeTruthy(),
    );

    chonKetQua("LT-001", "Nguyên vẹn");
    chonKetQua("LT-002", "Nguyên vẹn");
    await xacNhanGhi();

    await screen.findByText("Đã ghi kết quả kiểm tra");
    expect(thanGhi(goi)).toEqual({
      dsKetQua: [
        { maThietBi: "LT-001", ketQua: "NGUYEN_VEN" },
        { maThietBi: "LT-002", ketQua: "NGUYEN_VEN" },
      ],
    });
  });

  it("409 TRANG_THAI_KHONG_HOP_LE → báo, tải lại phiếu", async () => {
    const goi = mayChuGhi((cfg) =>
      traVe(cfg, 409, { status: 409, maLoi: "TRANG_THAI_KHONG_HOP_LE" }),
    );
    await moManHinhGhi();
    const soGetTruoc = goi.mock.calls.filter(
      (c) => c[0].url === "/quay/phieu-muon/PM-261130-000001",
    ).length;

    chonKetQua("LT-001", "Nguyên vẹn");
    await xacNhanGhi();

    await screen.findByText(/Có thiết bị đã có kết quả/);
    await waitFor(() =>
      expect(
        goi.mock.calls.filter(
          (c) => c[0].url === "/quay/phieu-muon/PM-261130-000001",
        ).length,
      ).toBeGreaterThan(soGetTruoc),
    );
  });

  it("422 THIEU_MO_TA_HOAC_KHUNG_PHAT → báo và đánh dấu trường", async () => {
    mayChuGhi((cfg) =>
      traVe(cfg, 422, { status: 422, maLoi: "THIEU_MO_TA_HOAC_KHUNG_PHAT" }),
    );
    await moManHinhGhi();
    chonKetQua("LT-001", "Nguyên vẹn");
    await xacNhanGhi();
    expect(
      await screen.findByText(/Còn thiếu mô tả hoặc khung phạt/),
    ).toBeTruthy();
  });
});
