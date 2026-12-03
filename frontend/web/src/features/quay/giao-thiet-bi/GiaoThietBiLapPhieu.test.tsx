// @vitest-environment jsdom
// Lập phiếu mượn (SCR-NV-06) và SCR-NV-07 bằng fixture HTTP (D16-T).
import {
  act,
  fireEvent,
  screen,
  waitFor,
  within,
} from "@testing-library/react";
import { useEffect, type ReactNode } from "react";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import type { ApiError } from "@/shared/api/apiError";
import {
  ganBoChuyenDoi,
  matKetNoi,
  traVe,
  type BoChuyenDoi,
  type CauHinhYeuCau,
  type PhanHoiHttp,
} from "@/shared/api/giaLapHttp";
import { xoaPhien } from "@/shared/api/session/phien";
import type {
  KetQuaKiemTraNguon,
  PhieuMuon,
  SinhVienTheInfo,
  ThietBiKiemTra,
} from "@/shared/api/types";
import { hienThiVoiNguCanh } from "@/shared/testing/nguCanhKiemThu";
import { LapPhieuMuon, loiLapPhieu } from "./components/LapPhieuMuon";
import { GiaoThietBiPhieuScreen } from "./GiaoThietBiPhieuScreen";
import { GiaoThietBiTheScreen } from "./GiaoThietBiTheScreen";
import { GiaoThietBiThietBiScreen } from "./GiaoThietBiThietBiScreen";
import {
  LuongGiaoThietBiContext,
  LuongGiaoThietBiProvider,
  useLuongGiaoThietBi,
  type GiaTriLuongGiaoThietBi,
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
  dsLoaiVaSoLuong: [{ maLoai: LAPTOP, tenLoai: "Laptop", soLuong: 1 }],
  dsViTriLayHang: [],
};

const TB: ThietBiKiemTra = {
  maThietBi: "LT-001",
  tenThietBi: "Laptop Dell 5420",
  maLoai: LAPTOP,
  tenLoai: "Laptop",
  maPhong: PHONG,
  tenPhong: "Phòng thiết bị A1",
  viTriKe: null,
  viTriTu: null,
};

const PHIEU: PhieuMuon = {
  maPhieu: "PM-261130-000001",
  maSV: SV.maSV,
  maYeuCau: "YC-261128-000001",
  maDangKy: null,
  ngayGioMuon: "2026-11-30T02:00:00Z",
  ngayGioHenTra: "2026-11-30T06:00:00Z",
  soLanGiaHan: 0,
  trangThai: "DANG_MUON",
  soThietBi: 1,
  dsChiTiet: [
    {
      maChiTiet: "019c0000-0000-7000-8000-0000000000d1",
      maThietBi: "LT-001",
      tenThietBi: "Laptop Dell 5420",
      maLoai: LAPTOP,
      tenLoai: "Laptop",
      tinhTrangBanDau: "Trầy nhẹ nắp",
      phiTreMoiNgay: 10000,
      tinhTrangKhiTra: null,
      ketQuaKiemTra: null,
      ngayGioTraThucTe: null,
      maKhungPhat: null,
      dsAnhBanDau: [],
      dsAnhKhiTra: [],
    },
  ],
};

function mayChu(
  lapPhieu: (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp>,
  tuyChon: { dsPhieu?: ReadonlyArray<unknown>; loiDs?: boolean } = {},
) {
  const dsPhieu = tuyChon.dsPhieu ?? [];
  const goi = vi.fn<BoChuyenDoi>((cfg) => {
    if (cfg.url === "/quay/phieu-muon" && cfg.method === "post")
      return lapPhieu(cfg);
    if (cfg.url === "/quay/phieu-muon" && cfg.method === "get")
      return tuyChon.loiDs === true
        ? traVe(cfg, 500, { status: 500, traceId: "trace-ds" })
        : traVe(cfg, 200, {
            tongSo: dsPhieu.length,
            trang: 1,
            kichThuoc: 20,
            danhSach: dsPhieu,
          });
    if (cfg.url === `/quay/phieu-muon/${PHIEU.maPhieu}`)
      return traVe(cfg, 200, PHIEU);
    return traVe(cfg, 404, { status: 404, maLoi: "KHONG_TIM_THAY" });
  });
  ganBoChuyenDoi({ api: goi });
  return goi;
}

const soLanLap = (goi: ReturnType<typeof mayChu>) =>
  goi.mock.calls.filter(
    (c) => c[0].url === "/quay/phieu-muon" && c[0].method === "post",
  ).length;

/** Ngữ cảnh thật sau bước 2 kèm một thiết bị (có/không mô tả). */
function KhoiTao({
  moTa,
  anhXong = true,
  children,
}: {
  moTa: string;
  anhXong?: boolean;
  children: ReactNode;
}) {
  const g = useLuongGiaoThietBi();
  const { ghiNhanSinhVien, ghiNhanNguon, themThietBi, capNhatThietBi } = g;
  useEffect(() => {
    ghiNhanSinhVien(SV);
    ghiNhanNguon({
      yeuCau: { nguon: "PHIEU_YEU_CAU", maYeuCau: "YC-261128-000001" },
      ketQua: KET_QUA_NGUON,
    });
    themThietBi(TB);
    capNhatThietBi(TB.maThietBi, { moTa, anhXong });
  }, [
    ghiNhanSinhVien,
    ghiNhanNguon,
    themThietBi,
    capNhatThietBi,
    moTa,
    anhXong,
  ]);
  return g.dsThietBi.length > 0 ? children : null;
}

function hienThiBuoc3(moTa = "Trầy nhẹ nắp", anhXong = true) {
  return hienThiVoiNguCanh(
    <LuongGiaoThietBiProvider>
      <KhoiTao moTa={moTa} anhXong={anhXong}>
        <GiaoThietBiThietBiScreen />
      </KhoiTao>
    </LuongGiaoThietBiProvider>,
  );
}

async function nutLapTrenTrang(): Promise<HTMLButtonElement> {
  const nut = await screen.findByRole("button", { name: "Lập phiếu mượn" });
  if (!(nut instanceof HTMLButtonElement)) throw new Error("Không phải nút");
  return nut;
}

async function moHopVaXacNhan() {
  fireEvent.click(await nutLapTrenTrang());
  const hop = await screen.findByRole("dialog");
  fireEvent.click(within(hop).getByRole("button", { name: "Lập phiếu mượn" }));
  return hop;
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

describe("SCR-NV-06 Lập phiếu mượn", () => {
  it("thiếu mô tả → nút vô hiệu và nêu thiết bị thiếu mô tả", async () => {
    mayChu((cfg) => traVe(cfg, 201, PHIEU));
    hienThiBuoc3("   ");
    expect((await nutLapTrenTrang()).disabled).toBe(true);
    expect(screen.getByText("Còn thiếu mô tả: LT-001")).toBeTruthy();
  });

  it("hộp xác nhận liệt kê SV, nguồn, thiết bị và mô tả; xác nhận gửi đúng thân, bấm đúp chỉ một yêu cầu; thành công sang bước 4", async () => {
    const goi = mayChu(
      (cfg) =>
        new Promise((r) => setTimeout(() => r(traVe(cfg, 201, PHIEU)), 10)),
    );
    hienThiBuoc3();

    fireEvent.click(await nutLapTrenTrang());
    const hop = await screen.findByRole("dialog");
    expect(hop.textContent).toContain("24520001");
    expect(hop.textContent).toContain("YC-261128-000001");
    expect(hop.textContent).toContain("Trầy nhẹ nắp");
    expect(hop.textContent).toContain("Hạn trả do hệ thống tính");
    const xacNhan = within(hop).getByRole("button", { name: "Lập phiếu mượn" });
    fireEvent.click(xacNhan);
    fireEvent.click(xacNhan);

    await waitFor(() =>
      expect(dieuHuong.push).toHaveBeenCalledWith("/nv/giao-thiet-bi/phieu"),
    );
    expect(soLanLap(goi)).toBe(1);
    const than: unknown = JSON.parse(
      String(goi.mock.calls.find((c) => c[0].method === "post")?.[0].data),
    );
    expect(than).toEqual({
      nguon: "PHIEU_YEU_CAU",
      maYeuCau: "YC-261128-000001",
      dsThietBi: [{ maThietBi: "LT-001", moTa: "Trầy nhẹ nắp" }],
    });
  });

  it("E3 409 THIET_BI_DA_DUOC_GIAO → báo, giữ bản nháp để thay thiết bị, không sang bước 4", async () => {
    mayChu((cfg) =>
      traVe(cfg, 409, { status: 409, maLoi: "THIET_BI_DA_DUOC_GIAO" }),
    );
    hienThiBuoc3();
    await moHopVaXacNhan();

    expect(
      await screen.findByText(/vừa được giao trong giao dịch khác/),
    ).toBeTruthy();
    expect(screen.getByText("LT-001")).toBeTruthy();
    expect(screen.queryByRole("dialog")).toBeNull();
    expect(dieuHuong.push).not.toHaveBeenCalled();
  });

  it("409 GIU_CHO_HET_HAN → báo và có hành động Chọn lại nguồn về bước 2", async () => {
    mayChu((cfg) => traVe(cfg, 409, { status: 409, maLoi: "GIU_CHO_HET_HAN" }));
    hienThiBuoc3();
    await moHopVaXacNhan();

    await screen.findByText(/Không giao theo chứng từ cũ/);
    fireEvent.click(screen.getByRole("button", { name: "Chọn lại nguồn" }));
    expect(dieuHuong.push).toHaveBeenCalledWith("/nv/giao-thiet-bi/nguon");
  });

  it("ĐX-UF-06 mất phản hồi → khóa lập lại; kiểm tra phiếu đang mượn của SV rồi mới mở khóa", async () => {
    const goi = mayChu((cfg) => matKetNoi(cfg));
    hienThiBuoc3();
    await moHopVaXacNhan();

    await screen.findByText(/Chưa xác định được phiếu mượn đã được lập/);
    expect((await nutLapTrenTrang()).disabled).toBe(true);

    fireEvent.click(
      screen.getByRole("button", { name: "Kiểm tra phiếu của sinh viên" }),
    );
    await screen.findByText(/Không có phiếu đang mượn/);
    const get = goi.mock.calls.find(
      (c) => c[0].url === "/quay/phieu-muon" && c[0].method === "get",
    )?.[0];
    expect(get?.params).toMatchObject({
      maSV: "24520001",
      trangThai: "DANG_MUON",
    });
    await waitFor(async () =>
      expect((await nutLapTrenTrang()).disabled).toBe(false),
    );
    expect(soLanLap(goi)).toBe(1);
  });

  it("còn ảnh đang tải hoặc lỗi chưa gỡ → nút vô hiệu, nêu thiết bị", async () => {
    // Ngữ cảnh giả, không gắn AnhUploader thật (nó tự báo trạng thái ảnh khi gắn).
    hienThiVoiNguCanh(
      <LuongGiaoThietBiContext.Provider
        value={nguCanhBuoc4({
          phieuDaLap: null,
          dsThietBi: [
            { thietBi: TB, moTa: "Trầy", dsMaAnh: [], anhXong: false },
          ],
        })}
      >
        <LapPhieuMuon>{null}</LapPhieuMuon>
      </LuongGiaoThietBiContext.Provider>,
    );
    expect((await nutLapTrenTrang()).disabled).toBe(true);
    expect(
      screen.getByText("Còn ảnh đang tải hoặc lỗi chưa gỡ: LT-001"),
    ).toBeTruthy();
  });

  it("ĐX-UF-06 mất phản hồi, SV ĐÃ có phiếu đang mượn → vẫn khóa lập lại; Mở phiếu tải chi tiết rồi sang bước 4", async () => {
    const goi = mayChu((cfg) => matKetNoi(cfg), {
      dsPhieu: [
        {
          maPhieu: PHIEU.maPhieu,
          maSV: PHIEU.maSV,
          ngayGioMuon: PHIEU.ngayGioMuon,
          ngayGioHenTra: PHIEU.ngayGioHenTra,
          soLanGiaHan: 0,
          trangThai: "DANG_MUON",
          soThietBi: 1,
        },
      ],
    });
    hienThiBuoc3();
    await moHopVaXacNhan();
    const nutKiemTra = await screen.findByRole("button", {
      name: "Kiểm tra phiếu của sinh viên",
    });
    fireEvent.click(nutKiemTra);
    fireEvent.click(nutKiemTra);

    await screen.findByText("Sinh viên đang có phiếu mượn");
    expect(
      goi.mock.calls.filter(
        (c) => c[0].url === "/quay/phieu-muon" && c[0].method === "get",
      ),
    ).toHaveLength(1);
    expect((await nutLapTrenTrang()).disabled).toBe(true);

    fireEvent.click(
      screen.getByRole("button", { name: `Mở phiếu ${PHIEU.maPhieu}` }),
    );
    await waitFor(() =>
      expect(dieuHuong.push).toHaveBeenCalledWith("/nv/giao-thiet-bi/phieu"),
    );
    expect(soLanLap(goi)).toBe(1);
  });

  it("ĐX-UF-06 có phiếu nhưng là phiếu cũ → NV xác nhận thì mới mở khóa lập lại", async () => {
    mayChu((cfg) => matKetNoi(cfg), {
      dsPhieu: [
        {
          maPhieu: "PM-261101-000009",
          maSV: SV.maSV,
          ngayGioMuon: "2026-11-01T02:00:00Z",
          ngayGioHenTra: "2026-11-01T06:00:00Z",
          soLanGiaHan: 0,
          trangThai: "DANG_MUON",
          soThietBi: 1,
        },
      ],
    });
    hienThiBuoc3();
    await moHopVaXacNhan();
    fireEvent.click(
      await screen.findByRole("button", {
        name: "Kiểm tra phiếu của sinh viên",
      }),
    );
    fireEvent.click(
      await screen.findByRole("button", {
        name: "Không phải phiếu vừa lập, cho lập lại",
      }),
    );
    await waitFor(async () =>
      expect((await nutLapTrenTrang()).disabled).toBe(false),
    );
  });

  it("ĐX-UF-06 kiểm tra phiếu của SV lỗi → báo lỗi kèm mã tra cứu, vẫn khóa lập lại", async () => {
    mayChu((cfg) => matKetNoi(cfg), { loiDs: true });
    hienThiBuoc3();
    await moHopVaXacNhan();
    fireEvent.click(
      await screen.findByRole("button", {
        name: "Kiểm tra phiếu của sinh viên",
      }),
    );

    await screen.findByText("trace-ds");
    expect((await nutLapTrenTrang()).disabled).toBe(true);
  });

  it("D19-T: rời bước 3 khi đang chờ phản hồi lập phiếu → phản hồi đến muộn KHÔNG kéo NV sang bước 4", async () => {
    let traLoi: (() => void) | undefined;
    const goi = mayChu(
      (cfg) =>
        new Promise((r) => {
          traLoi = () => r(traVe(cfg, 201, PHIEU));
        }),
    );
    const { unmount } = hienThiBuoc3();
    await moHopVaXacNhan();
    await waitFor(() => expect(soLanLap(goi)).toBe(1));

    unmount();
    await act(async () => traLoi?.());

    expect(dieuHuong.push).not.toHaveBeenCalled();
    expect(soLanLap(goi)).toBe(1);
  });

  it.each<[string, number, RegExp]>([
    ["SO_LUONG_KHA_DUNG_THAY_DOI", 409, /vừa thay đổi/],
    ["XUNG_DOT_CAP_NHAT", 409, /vừa thay đổi/],
    ["GIAO_SAU_GIO_DONG_CUA", 422, /giờ đóng cửa quầy/],
    ["CHUA_CAU_HINH_GIO_QUAY", 409, /Chưa cấu hình giờ mở và đóng cửa quầy/],
    ["DU_LIEU_KHONG_HOP_LE", 400, /mô tả hoặc ảnh/],
    ["SV_BI_KHOA_QUYEN_MUON", 422, /không còn đủ điều kiện/],
    ["VUOT_GIOI_HAN_THIET_BI", 422, /không còn đủ điều kiện/],
    ["SV_THE_HET_HAN", 422, /không còn đủ điều kiện/],
    ["SV_KHONG_CON_THEO_HOC", 422, /không còn đủ điều kiện/],
    ["THIET_BI_KHONG_SAN_SANG", 422, /không ở tình trạng Sẵn sàng/],
    ["THIET_BI_SAI_PHONG", 422, /không thuộc phòng giao/],
    ["THIET_BI_SAI_LOAI", 422, /không đúng loại/],
    ["TRANG_THAI_KHONG_HOP_LE", 409, /chọn lại nguồn/],
    ["KHONG_TIM_THAY", 404, /chọn lại nguồn/],
  ])("bảng lỗi lập phiếu: %s", (maLoi, status, chu) => {
    const loi: ApiError = { loai: "HTTP", status, maLoi };
    expect(loiLapPhieu(loi).noiDung).toMatch(chu);
  });
});

// ---------------- SCR-NV-07 ----------------

function nguCanhBuoc4(
  thayDoi: Partial<GiaTriLuongGiaoThietBi> = {},
): GiaTriLuongGiaoThietBi {
  return {
    sinhVien: SV,
    nguon: {
      yeuCau: { nguon: "PHIEU_YEU_CAU", maYeuCau: "YC-261128-000001" },
      ketQua: KET_QUA_NGUON,
    },
    dsThietBi: [],
    phieuDaLap: PHIEU,
    ghiNhanSinhVien: vi.fn(),
    ghiNhanNguon: vi.fn(),
    ghiNhanPhieuDaLap: vi.fn(),
    themThietBi: vi.fn(),
    capNhatThietBi: vi.fn(),
    xoaThietBi: vi.fn(),
    datLai: vi.fn(),
    danhDauQuayLai: vi.fn(),
    ...thayDoi,
  };
}

function hienThiBuoc4(giaTri: GiaTriLuongGiaoThietBi) {
  return hienThiVoiNguCanh(
    <LuongGiaoThietBiContext.Provider value={giaTri}>
      <GiaoThietBiPhieuScreen />
    </LuongGiaoThietBiContext.Provider>,
  );
}

describe("SCR-NV-07 Phiếu mượn vừa lập", () => {
  it("hiển thị phiếu từ phản hồi: mã, SV khớp nguồn kèm họ tên, ngày giờ, Đang mượn, thiết bị và tình trạng ban đầu; không có hành động sửa", () => {
    hienThiBuoc4(nguCanhBuoc4());

    expect(screen.getByText("Đã lập phiếu mượn PM-261130-000001")).toBeTruthy();
    expect(screen.getByText("24520001 · Nguyễn Văn An")).toBeTruthy();
    expect(screen.getByText("30/11/2026 09:00")).toBeTruthy();
    expect(screen.getByText("30/11/2026 13:00")).toBeTruthy();
    expect(screen.getByText("Đang mượn")).toBeTruthy();
    expect(screen.getByText("Trầy nhẹ nắp")).toBeTruthy();
    expect(screen.queryByRole("button", { name: /Sửa/ })).toBeNull();
  });

  it("maSV của phiếu khác SV của nguồn → chỉ hiện mã SV của phiếu, không ghép họ tên", () => {
    hienThiBuoc4(nguCanhBuoc4({ phieuDaLap: { ...PHIEU, maSV: "24529999" } }));

    expect(screen.getByText("24529999")).toBeTruthy();
    expect(screen.queryByText(/Nguyễn Văn An/)).toBeNull();
  });

  it("Giao cho sinh viên khác → đặt lại luồng, về bước 1; Về trang chủ → SCR-NV-01", () => {
    const giaTri = nguCanhBuoc4();
    hienThiBuoc4(giaTri);

    fireEvent.click(
      screen.getByRole("button", { name: "Giao cho sinh viên khác" }),
    );
    expect(giaTri.datLai).toHaveBeenCalled();
    expect(dieuHuong.push).toHaveBeenCalledWith("/nv/giao-thiet-bi/the");

    fireEvent.click(screen.getByRole("button", { name: "Về trang chủ" }));
    expect(dieuHuong.push).toHaveBeenCalledWith("/nv");
  });
});

describe("SCR-NV-04 khi ngữ cảnh đã có phiếu (D19-T)", () => {
  it("không trống trơn: báo phiếu vừa lập, Xem phiếu → bước 4, Giao cho sinh viên khác → đặt lại", async () => {
    const giaTri = nguCanhBuoc4();
    hienThiVoiNguCanh(
      <LuongGiaoThietBiContext.Provider value={giaTri}>
        <GiaoThietBiTheScreen />
      </LuongGiaoThietBiContext.Provider>,
    );

    expect(screen.getByText(`Đã lập phiếu mượn ${PHIEU.maPhieu}`)).toBeTruthy();
    fireEvent.click(screen.getByRole("button", { name: "Xem phiếu" }));
    expect(dieuHuong.push).toHaveBeenCalledWith("/nv/giao-thiet-bi/phieu");
    fireEvent.click(
      screen.getByRole("button", { name: "Giao cho sinh viên khác" }),
    );
    expect(giaTri.datLai).toHaveBeenCalled();
  });
});
