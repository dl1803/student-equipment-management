// @vitest-environment jsdom
// SCR-QT-11 Thanh lý thiết bị bằng fixture HTTP (D26-T).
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
import type {
  LoaiThietBi,
  ThietBi,
  ThietBiChoQuyetDinhThanhLy,
} from "@/shared/api/types";
import { hienThiVoiNguCanh } from "@/shared/testing/nguCanhKiemThu";
import { ThanhLyScreen } from "./ThanhLyScreen";

const URL_CHO = "/quan-tri/thanh-ly/cho-quyet-dinh";
const URL_TB = "/quan-tri/thiet-bi";
const URL_LOAI = "/quan-tri/loai-thiet-bi";
const URL_PHONG = "/quan-tri/phong-thiet-bi";
const URL_LAP = "/quan-tri/quyet-dinh-thanh-ly";

const MA_LOAI_LAPTOP = "0190a000-0000-7000-8000-000000000001";
const MA_PHONG = "0190b000-0000-7000-8000-000000000001";

const LOAI = {
  maLoai: MA_LOAI_LAPTOP,
  tenLoai: "Laptop",
} as LoaiThietBi;

function deXuat(ma: string, ten: string): ThietBiChoQuyetDinhThanhLy {
  return {
    maThietBi: ma,
    tenThietBi: ten,
    maLoai: MA_LOAI_LAPTOP,
    maPhong: MA_PHONG,
    tenPhong: "Phòng Thiết bị A",
    maBaoTri: "0190c000-0000-7000-8000-000000000001",
    noiDungThucHien: "Hỏng mainboard, không sửa được",
    ngayHoanThanh: "2026-12-01T03:00:00Z",
    giaTriHienHanh: 12000000,
  };
}

function thietBi(ma: string, tinhTrang: ThietBi["tinhTrang"]): ThietBi {
  return {
    maThietBi: ma,
    maLoai: MA_LOAI_LAPTOP,
    tenLoai: "Laptop",
    maPhong: MA_PHONG,
    tenPhong: "Phòng Thiết bị A",
    tenThietBi: `Laptop ${ma}`,
    ngayNhapKho: "2020-01-01",
    tinhTrang,
  } as ThietBi;
}

const DS_DE_XUAT = [
  deXuat("LT-001", "Laptop Dell"),
  deXuat("LT-007", "Laptop HP"),
];
const DS_DANH_MUC = [
  thietBi("LT-003", "SAN_SANG"),
  thietBi("LT-004", "DANG_DUOC_MUON"),
  thietBi("LT-008", "DANG_BAO_TRI_SUA_CHUA"),
  thietBi("LT-001", "DANG_BAO_TRI_SUA_CHUA"),
];

const trangCua = <T,>(cfg: CauHinhYeuCau, ds: T[]) =>
  traVe(cfg, 200, { tongSo: ds.length, trang: 1, kichThuoc: 20, danhSach: ds });

type GhiDe = {
  cho?: (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp>;
  lap?: (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp>;
};

function mayChu(g: GhiDe = {}) {
  const goi = vi.fn<BoChuyenDoi>((cfg) => {
    const url = cfg.url ?? "";
    if (url === URL_CHO) return g.cho?.(cfg) ?? trangCua(cfg, DS_DE_XUAT);
    if (url === URL_LOAI) return trangCua(cfg, [LOAI]);
    if (url === URL_PHONG)
      return trangCua(cfg, [
        { maPhong: MA_PHONG, tenPhong: "Phòng Thiết bị A" },
      ]);
    if (url === URL_TB) return trangCua(cfg, DS_DANH_MUC);
    if (url === URL_LAP)
      return (
        g.lap?.(cfg) ??
        traVe(cfg, 201, {
          maQuyetDinh: "QD-000003",
          maQTLap: "0190d000-0000-7000-8000-000000000001",
          ngayThanhLy: "2026-12-15",
          dsThietBi: [
            { maThietBi: "LT-001", tenThietBi: "Laptop Dell" },
            { maThietBi: "LT-003", tenThietBi: "Laptop LT-003" },
          ],
        })
      );
    return traVe(cfg, 404, { status: 404, maLoi: "KHONG_TIM_THAY" });
  });
  ganBoChuyenDoi({ api: goi });
  return goi;
}

const goiTheo = (goi: ReturnType<typeof mayChu>, url: string) =>
  goi.mock.calls.filter((c) => c[0].url === url);
const nut = (ten: string) =>
  screen.getByRole("button", { name: ten }) as HTMLButtonElement;
const tich = async (ten: string) =>
  fireEvent.click(await screen.findByRole("checkbox", { name: ten }));
const datNgay = (v: string) =>
  fireEvent.change(screen.getByLabelText(/Ngày thanh lý/), {
    target: { value: v },
  });

async function chonThemLT003() {
  fireEvent.click(nut("Chọn thêm từ danh mục"));
  const hop = await screen.findByRole("dialog");
  fireEvent.click(
    await within(hop).findByRole("checkbox", { name: "Chọn LT-003" }),
  );
  fireEvent.click(
    within(hop).getByRole("button", { name: "Thêm vào danh sách" }),
  );
  await waitFor(() => expect(screen.queryByRole("dialog")).toBeNull());
}

beforeEach(() => {
  vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "https://api.test");
  xoaPhien();
});
afterEach(() => {
  vi.unstubAllEnvs();
});

describe("SCR-QT-11 Thanh lý thiết bị", () => {
  it("bảng chờ: tên loại tra từ danh sách loại nạp đủ trang (cỡ 100), giá trị VNĐ", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<ThanhLyScreen />);
    expect(await screen.findByText("LT-001")).toBeTruthy();
    await waitFor(() => expect(screen.getAllByText("Laptop").length).toBe(2));
    expect(screen.getAllByText("12.000.000 VNĐ")).toHaveLength(2);
    expect(goiTheo(goi, URL_LOAI)[0]?.[0].params).toEqual({
      trang: 1,
      kichThuoc: 100,
    });
  });

  it("rỗng → thông điệp; chưa chọn gì hoặc thiếu ngày → nút Lập vô hiệu", async () => {
    mayChu({ cho: (cfg) => trangCua(cfg, []) });
    hienThiVoiNguCanh(<ThanhLyScreen />);
    expect(
      await screen.findByText("Không có thiết bị chờ quyết định thanh lý"),
    ).toBeTruthy();
    expect(nut("Lập quyết định thanh lý").disabled).toBe(true);
    datNgay("2026-12-15");
    expect(nut("Lập quyết định thanh lý").disabled).toBe(true);
  });

  it("có thiết bị nhưng thiếu ngày → vẫn vô hiệu; đủ cả hai → bật", async () => {
    mayChu();
    hienThiVoiNguCanh(<ThanhLyScreen />);
    await tich("Chọn LT-001");
    expect(screen.getByText("Danh sách đã chọn (1)")).toBeTruthy();
    expect(nut("Lập quyết định thanh lý").disabled).toBe(true);
    datNgay("2026-12-15");
    expect(nut("Lập quyết định thanh lý").disabled).toBe(false);
  });

  it("bảng chọn danh mục: chỉ tích được Sẵn sàng / Đang bảo trì; thiết bị đã chọn tích sẵn, không trùng", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<ThanhLyScreen />);
    await tich("Chọn LT-001");
    fireEvent.click(nut("Chọn thêm từ danh mục"));
    const hop = await screen.findByRole("dialog");
    const o = async (ma: string) =>
      (await within(hop).findByRole("checkbox", {
        name: `Chọn ${ma}`,
      })) as HTMLInputElement;
    expect((await o("LT-003")).disabled).toBe(false);
    expect((await o("LT-008")).disabled).toBe(false);
    expect((await o("LT-004")).disabled).toBe(true);
    const lt001 = await o("LT-001");
    expect(lt001.checked).toBe(true);
    expect(lt001.disabled).toBe(true);

    fireEvent.change(within(hop).getByLabelText("Tình trạng"), {
      target: { value: "SAN_SANG" },
    });
    await waitFor(() =>
      expect(goiTheo(goi, URL_TB).at(-1)?.[0].params).toMatchObject({
        tinhTrang: "SAN_SANG",
        trang: 1,
      }),
    );
    fireEvent.click(await o("LT-003"));
    fireEvent.click(await o("LT-008"));
    fireEvent.click(
      within(hop).getByRole("button", { name: "Thêm vào danh sách" }),
    );
    expect(await screen.findByText("Danh sách đã chọn (3)")).toBeTruthy();
  });

  it("bỏ chọn ở danh sách đã chọn và bỏ tích ở bảng chờ", async () => {
    mayChu();
    hienThiVoiNguCanh(<ThanhLyScreen />);
    await tich("Chọn LT-001");
    await tich("Chọn LT-007");
    expect(screen.getByText("Danh sách đã chọn (2)")).toBeTruthy();
    fireEvent.click(nut("Bỏ chọn LT-001"));
    expect(screen.getByText("Danh sách đã chọn (1)")).toBeTruthy();
    await tich("Chọn LT-007");
    expect(screen.getByText("Chưa chọn thiết bị nào.")).toBeTruthy();
  });

  it("lập nhiều thiết bị từ hai nguồn: xác nhận liệt kê và nêu hệ quả; POST đúng; hộp kết quả; tải lại", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<ThanhLyScreen />);
    await tich("Chọn LT-001");
    await chonThemLT003();
    datNgay("2026-12-15");
    const choTruoc = goiTheo(goi, URL_CHO).length;
    fireEvent.click(nut("Lập quyết định thanh lý"));
    const hop = await screen.findByRole("dialog");
    expect(within(hop).getByText(/15\/12\/2026 · 2 thiết bị/)).toBeTruthy();
    expect(within(hop).getByText(/vẫn giữ lịch sử/)).toBeTruthy();
    fireEvent.click(
      within(hop).getByRole("button", { name: "Lập quyết định thanh lý" }),
    );
    const kq = await screen.findByRole("dialog", {
      name: "Quyết định thanh lý",
    });
    expect(within(kq).getByText("QD-000003")).toBeTruthy();
    expect(within(kq).getAllByText("Đã thanh lý")).toHaveLength(2);
    expect(JSON.parse(String(goiTheo(goi, URL_LAP)[0]?.[0].data))).toEqual({
      ngayThanhLy: "2026-12-15",
      dsMaThietBi: ["LT-001", "LT-003"],
    });
    await waitFor(() =>
      expect(goiTheo(goi, URL_CHO).length).toBeGreaterThan(choTruoc),
    );
    fireEvent.click(within(kq).getByRole("button", { name: "Đóng" }));
    expect(screen.getByText("Chưa chọn thiết bị nào.")).toBeTruthy();
  });

  it("409 TRANG_THAI_KHONG_HOP_LE (race): tải lại, nêu lý do, giữ lựa chọn để bỏ thiết bị vi phạm", async () => {
    const goi = mayChu({
      lap: (cfg) =>
        traVe(cfg, 409, {
          status: 409,
          maLoi: "TRANG_THAI_KHONG_HOP_LE",
          detail: "Thiết bị LT-003 đang được mượn.",
        }),
    });
    hienThiVoiNguCanh(<ThanhLyScreen />);
    await tich("Chọn LT-001");
    await chonThemLT003();
    datNgay("2026-12-15");
    const choTruoc = goiTheo(goi, URL_CHO).length;
    fireEvent.click(nut("Lập quyết định thanh lý"));
    fireEvent.click(
      within(await screen.findByRole("dialog")).getByRole("button", {
        name: "Lập quyết định thanh lý",
      }),
    );
    expect(
      await screen.findByText("Thiết bị LT-003 đang được mượn."),
    ).toBeTruthy();
    expect(screen.getByText("Danh sách đã chọn (2)")).toBeTruthy();
    await waitFor(() =>
      expect(goiTheo(goi, URL_CHO).length).toBeGreaterThan(choTruoc),
    );
    expect(goiTheo(goi, URL_LAP)).toHaveLength(1);
  });

  it("400 có errors → lỗi tại trường ngày thanh lý", async () => {
    mayChu({
      lap: (cfg) =>
        traVe(cfg, 400, {
          status: 400,
          maLoi: "DU_LIEU_KHONG_HOP_LE",
          errors: { ngayThanhLy: ["Ngày thanh lý không hợp lệ."] },
        }),
    });
    hienThiVoiNguCanh(<ThanhLyScreen />);
    await tich("Chọn LT-001");
    datNgay("2026-12-15");
    fireEvent.click(nut("Lập quyết định thanh lý"));
    fireEvent.click(
      within(await screen.findByRole("dialog")).getByRole("button", {
        name: "Lập quyết định thanh lý",
      }),
    );
    expect(await screen.findByText("Ngày thanh lý không hợp lệ.")).toBeTruthy();
    expect(
      screen.getByLabelText(/Ngày thanh lý/).getAttribute("aria-invalid"),
    ).toBe("true");
  });

  it("400 không kèm errors → hiện detail", async () => {
    mayChu({
      lap: (cfg) =>
        traVe(cfg, 400, {
          status: 400,
          maLoi: "DU_LIEU_KHONG_HOP_LE",
          detail: "Danh sách thiết bị không được trống.",
        }),
    });
    hienThiVoiNguCanh(<ThanhLyScreen />);
    await tich("Chọn LT-001");
    datNgay("2026-12-15");
    fireEvent.click(nut("Lập quyết định thanh lý"));
    fireEvent.click(
      within(await screen.findByRole("dialog")).getByRole("button", {
        name: "Lập quyết định thanh lý",
      }),
    );
    expect(
      await screen.findByText("Danh sách thiết bị không được trống."),
    ).toBeTruthy();
  });

  it("mất kết nối → chưa biết kết quả, khóa nút tới khi tải lại thành công, chỉ gửi một lần", async () => {
    const goi = mayChu({ lap: (cfg) => matKetNoi(cfg) });
    hienThiVoiNguCanh(<ThanhLyScreen />);
    await tich("Chọn LT-001");
    datNgay("2026-12-15");
    fireEvent.click(nut("Lập quyết định thanh lý"));
    fireEvent.click(
      within(await screen.findByRole("dialog")).getByRole("button", {
        name: "Lập quyết định thanh lý",
      }),
    );
    expect(await screen.findByText(/Chưa xác định được kết quả/)).toBeTruthy();
    expect(nut("Lập quyết định thanh lý").disabled).toBe(true);
    fireEvent.click(nut("Tải lại danh sách"));
    await waitFor(() =>
      expect(nut("Lập quyết định thanh lý").disabled).toBe(false),
    );
    expect(goiTheo(goi, URL_LAP)).toHaveLength(1);
  });

  it("nguồn đề xuất sau bảo trì: thiết bị mới đề xuất xuất hiện sau Làm mới", async () => {
    let lan = 0;
    mayChu({
      cho: (cfg) => {
        lan += 1;
        return trangCua(
          cfg,
          lan === 1
            ? DS_DE_XUAT
            : [...DS_DE_XUAT, deXuat("LT-009", "Máy chiếu")],
        );
      },
    });
    hienThiVoiNguCanh(<ThanhLyScreen />);
    expect(await screen.findByText("LT-001")).toBeTruthy();
    expect(screen.queryByText("LT-009")).toBeNull();
    fireEvent.click(nut("Làm mới"));
    expect(await screen.findByText("LT-009")).toBeTruthy();
  });
});
