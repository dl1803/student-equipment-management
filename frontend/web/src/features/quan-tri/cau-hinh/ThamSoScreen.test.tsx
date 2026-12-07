// @vitest-environment jsdom
// SCR-QT-08 bằng fixture: giả lập HTTP qua giaLapHttp, chưa cần backend thật (gate D11-N còn OPEN).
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
import {
  hienThiVoiNguCanh,
  QUAN_TRI_MAU,
} from "@/shared/testing/nguCanhKiemThu";
import type { ThamSoHeThong } from "./api";
import { ThamSoScreen } from "./ThamSoScreen";

const DUONG_THAM_SO = "/quan-tri/cau-hinh/tham-so";

const THAM_SO: ThamSoHeThong = {
  soNgayKhoa: 3,
  thoiGianGiuChoPhut: 30,
  anHanPhut: 15,
  soGioGiaHanToiDa: 2,
  nguongViPham: 3,
  soLanDangNhapSaiToiDa: 5,
  gioMoCua: "07:30:00",
  gioDongCua: "17:00:00",
};
const THAM_SO_CHUA_CO_GIO: ThamSoHeThong = {
  ...THAM_SO,
  gioMoCua: null,
  gioDongCua: null,
};

type Route = (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp> | undefined;

function mayChu(tuyChon: { get?: Route; put?: Route } = {}) {
  const goi = vi.fn<BoChuyenDoi>((cfg) => {
    const rieng =
      cfg.method === "put" ? tuyChon.put?.(cfg) : tuyChon.get?.(cfg);
    if (rieng !== undefined) return rieng;
    if (cfg.url === DUONG_THAM_SO && cfg.method === "get")
      return traVe(cfg, 200, THAM_SO);
    if (cfg.url === DUONG_THAM_SO && cfg.method === "put")
      return traVe(cfg, 200, JSON.parse(String(cfg.data)));
    return traVe(cfg, 404, { maLoi: "KHONG_TIM_THAY" });
  });
  ganBoChuyenDoi({ api: goi });
  return goi;
}

function goiTheo(goi: ReturnType<typeof vi.fn<BoChuyenDoi>>, method: string) {
  return goi.mock.calls.map((c) => c[0]).filter((c) => c.method === method);
}

/** Hộp thoại đang mở có tiêu đề `tieuDe`. */
function hopMo(tieuDe: string): HTMLElement | undefined {
  return Array.from(document.querySelectorAll("dialog")).find(
    (d) =>
      d.hasAttribute("open") && d.querySelector("h2")?.textContent === tieuDe,
  );
}

function hop(tieuDe: string): HTMLElement {
  const h = hopMo(tieuDe);
  if (h === undefined) throw new Error(`Không có hộp thoại ${tieuDe}`);
  return h;
}

function oNhap(nhan: RegExp): HTMLInputElement {
  return screen.getByLabelText(nhan) as HTMLInputElement;
}

function datGiaTri(nhan: RegExp, giaTri: string) {
  fireEvent.change(oNhap(nhan), { target: { value: giaTri } });
}

function bamLuu() {
  fireEvent.click(screen.getByRole("button", { name: "Lưu" }));
}

async function luuVaXacNhan() {
  bamLuu();
  const xacNhan = within(await waitFor(() => hop("Lưu cấu hình")));
  fireEvent.click(xacNhan.getByRole("button", { name: "Lưu cấu hình" }));
}

async function hienThiBieuMau() {
  hienThiVoiNguCanh(<ThamSoScreen />, { nguoiDung: QUAN_TRI_MAU });
  await screen.findByLabelText(/Số ngày quá hạn để khóa quyền mượn/);
}

const NHAN_GIU_CHO = /Thời gian giữ chỗ/;
const NHAN_GIO_MO = /Giờ mở cửa quầy/;
const NHAN_GIO_DONG = /Giờ đóng cửa quầy/;

beforeEach(() => {
  vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "https://api.test");
  xoaPhien();
});

afterEach(() => {
  vi.unstubAllEnvs();
});

describe("ThamSoScreen (SCR-QT-08)", () => {
  it("UI-Screens 7.8: tám trường theo thứ tự, giá trị hiện tại, giờ HH:mm; chỉ một nút Lưu", async () => {
    const goi = mayChu();
    await hienThiBieuMau();

    const cacO = Array.from(
      document.querySelectorAll<HTMLInputElement>("form input"),
    );
    expect(cacO.map((o) => o.id)).toEqual([
      "soNgayKhoa",
      "thoiGianGiuChoPhut",
      "anHanPhut",
      "soGioGiaHanToiDa",
      "nguongViPham",
      "soLanDangNhapSaiToiDa",
      "gioMoCua",
      "gioDongCua",
    ]);
    expect(cacO.map((o) => o.value)).toEqual([
      "3",
      "30",
      "15",
      "2",
      "3",
      "5",
      "07:30",
      "17:00",
    ]);
    // Không có nút lưu từng tham số: biểu mẫu chỉ có đúng một nút.
    expect(document.querySelectorAll("form button")).toHaveLength(1);
    expect(screen.getAllByRole("button", { name: "Lưu" })).toHaveLength(1);
    expect(goiTheo(goi, "get")[0]?.url).toBe(DUONG_THAM_SO);
  });

  it("UF-QT-02 A2: hai giờ trống → ô trống, 'Chưa thiết lập', cảnh báo NV chưa lập được phiếu, không điền mặc định", async () => {
    mayChu({
      get: (cfg) =>
        cfg.url === DUONG_THAM_SO
          ? traVe(cfg, 200, THAM_SO_CHUA_CO_GIO)
          : undefined,
    });
    await hienThiBieuMau();

    expect(oNhap(NHAN_GIO_MO).value).toBe("");
    expect(oNhap(NHAN_GIO_DONG).value).toBe("");
    expect(screen.getAllByText("Chưa thiết lập")).toHaveLength(2);
    expect(screen.getByText("Chưa thiết lập giờ quầy")).toBeTruthy();
    expect(screen.getByText(/nhân viên chưa lập được phiếu mượn/)).toBeTruthy();
  });

  it("đã có giờ → không hiện cảnh báo và không hiện 'Chưa thiết lập'", async () => {
    mayChu();
    await hienThiBieuMau();

    expect(screen.queryByText("Chưa thiết lập giờ quầy")).toBeNull();
    expect(screen.queryAllByText("Chưa thiết lập")).toHaveLength(0);
  });

  it("DS 9.1, 9.2: Lưu mở hộp xác nhận nêu không hồi tố; Hủy không gửi PUT", async () => {
    const goi = mayChu();
    await hienThiBieuMau();

    bamLuu();
    const xacNhan = await waitFor(() => hop("Lưu cấu hình"));
    expect(xacNhan.textContent).toContain(
      "chỉ áp dụng cho giao dịch phát sinh sau",
    );
    expect(xacNhan.textContent).toContain("07:30");

    fireEvent.click(within(xacNhan).getByRole("button", { name: "Hủy" }));
    await waitFor(() => expect(hopMo("Lưu cấu hình")).toBeUndefined());
    expect(goiTheo(goi, "put")).toHaveLength(0);
  });

  it("UI-Screens 7.8: xác nhận gửi một PUT toàn bộ tám trường, báo đã lưu và tải lại", async () => {
    const goi = mayChu();
    await hienThiBieuMau();
    datGiaTri(NHAN_GIU_CHO, "45");
    datGiaTri(NHAN_GIO_MO, "08:00");
    datGiaTri(NHAN_GIO_DONG, "16:30");

    bamLuu();
    const nutXacNhan = within(
      await waitFor(() => hop("Lưu cấu hình")),
    ).getByRole("button", { name: "Lưu cấu hình" });
    fireEvent.click(nutXacNhan);
    fireEvent.click(nutXacNhan);

    await waitFor(() => expect(goiTheo(goi, "put")).toHaveLength(1));
    const put = goiTheo(goi, "put")[0];
    expect(put?.url).toBe(DUONG_THAM_SO);
    expect(JSON.parse(String(put?.data))).toEqual({
      soNgayKhoa: 3,
      thoiGianGiuChoPhut: 45,
      anHanPhut: 15,
      soGioGiaHanToiDa: 2,
      nguongViPham: 3,
      soLanDangNhapSaiToiDa: 5,
      gioMoCua: "08:00",
      gioDongCua: "16:30",
    });
    expect(await screen.findByText("Đã lưu tham số hệ thống")).toBeTruthy();
    expect(hopMo("Lưu cấu hình")).toBeUndefined();
    await waitFor(() =>
      expect(goiTheo(goi, "get").length).toBeGreaterThanOrEqual(2),
    );
  });

  it("cả hai giờ trống → PUT gửi gioMoCua và gioDongCua là null", async () => {
    const goi = mayChu();
    await hienThiBieuMau();
    datGiaTri(NHAN_GIO_MO, "");
    datGiaTri(NHAN_GIO_DONG, "");
    await luuVaXacNhan();

    await waitFor(() => expect(goiTheo(goi, "put")).toHaveLength(1));
    const thanYeuCau = JSON.parse(String(goiTheo(goi, "put")[0]?.data));
    expect(thanYeuCau.gioMoCua).toBeNull();
    expect(thanYeuCau.gioDongCua).toBeNull();
  });

  it("cặp giờ sai (mở không nhỏ hơn đóng) → lỗi ở ô giờ đóng, không mở hộp xác nhận, không PUT", async () => {
    const goi = mayChu();
    await hienThiBieuMau();
    datGiaTri(NHAN_GIO_MO, "17:00");
    datGiaTri(NHAN_GIO_DONG, "07:30");
    bamLuu();

    const loi = await screen.findByText("Giờ mở cửa phải nhỏ hơn giờ đóng cửa");
    expect(loi.closest("[role=alert]")?.id).toBe("gioDongCua-loi");
    expect(hopMo("Lưu cấu hình")).toBeUndefined();
    expect(goiTheo(goi, "put")).toHaveLength(0);
  });

  it("chỉ có một giờ → lỗi ở ô còn trống, không PUT", async () => {
    const goi = mayChu();
    await hienThiBieuMau();
    datGiaTri(NHAN_GIO_DONG, "");
    bamLuu();

    const loi = await screen.findByText(
      "Nhập giờ đóng cửa, hoặc để trống cả giờ mở cửa",
    );
    expect(loi.closest("[role=alert]")?.id).toBe("gioDongCua-loi");
    expect(goiTheo(goi, "put")).toHaveLength(0);
  });

  it("số nguyên sai cú pháp (âm, thập phân, rỗng) → lỗi ở từng ô, không PUT", async () => {
    const goi = mayChu();
    await hienThiBieuMau();
    datGiaTri(/Số ngày quá hạn để khóa quyền mượn/, "-1");
    datGiaTri(/Ân hạn trả trễ/, "1.5");
    datGiaTri(/Ngưỡng vi phạm mỗi học kỳ/, "");
    bamLuu();

    expect(await screen.findAllByText("Nhập số nguyên không âm")).toHaveLength(
      3,
    );
    expect(hopMo("Lưu cấu hình")).toBeUndefined();
    expect(goiTheo(goi, "put")).toHaveLength(0);
  });

  it("UF-QT-02 E1: 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE → báo không lưu, giữ giá trị đã nhập", async () => {
    mayChu({
      put: (cfg) => traVe(cfg, 422, { maLoi: "GIA_TRI_CAU_HINH_KHONG_HOP_LE" }),
    });
    await hienThiBieuMau();
    datGiaTri(NHAN_GIU_CHO, "0");
    await luuVaXacNhan();

    expect(
      await screen.findByText(/Giá trị không hợp lệ nên chưa được lưu/),
    ).toBeTruthy();
    expect(hopMo("Lưu cấu hình")).toBeUndefined();
    expect(oNhap(NHAN_GIU_CHO).value).toBe("0");
  });

  it("422 có errors theo trường → gắn đúng ô và vẫn hiện thông điệp ràng buộc", async () => {
    mayChu({
      put: (cfg) =>
        traVe(cfg, 422, {
          maLoi: "GIA_TRI_CAU_HINH_KHONG_HOP_LE",
          errors: {
            thoiGianGiuChoPhut: ["Thời gian giữ chỗ phải lớn hơn 0 phút."],
          },
        }),
    });
    await hienThiBieuMau();
    await luuVaXacNhan();

    const loi = await screen.findByText(
      "Thời gian giữ chỗ phải lớn hơn 0 phút.",
    );
    expect(loi.closest("[role=alert]")?.id).toBe("thoiGianGiuChoPhut-loi");
    expect(
      screen.getByText(/Giá trị không hợp lệ nên chưa được lưu/),
    ).toBeTruthy();
  });

  it("FA 3.4: 400 lỗi theo trường gắn đúng ô giờ", async () => {
    mayChu({
      put: (cfg) =>
        traVe(cfg, 400, {
          maLoi: "DU_LIEU_KHONG_HOP_LE",
          errors: { gioMoCua: ["Giờ không hợp lệ."] },
        }),
    });
    await hienThiBieuMau();
    await luuVaXacNhan();

    const loi = await screen.findByText("Giờ không hợp lệ.");
    expect(loi.closest("[role=alert]")?.id).toBe("gioMoCua-loi");
    expect(hopMo("Lưu cấu hình")).toBeUndefined();
  });

  it("UF-QT-02 E3: 409 XUNG_DOT_CAP_NHAT → tải lại và nạp cả bộ giá trị mới vào biểu mẫu", async () => {
    let lanGet = 0;
    mayChu({
      get: (cfg) => {
        if (cfg.url !== DUONG_THAM_SO) return undefined;
        lanGet += 1;
        return lanGet >= 2
          ? traVe(cfg, 200, {
              ...THAM_SO,
              thoiGianGiuChoPhut: 60,
              gioMoCua: "08:00:00",
            })
          : undefined;
      },
      put: (cfg) => traVe(cfg, 409, { maLoi: "XUNG_DOT_CAP_NHAT" }),
    });
    await hienThiBieuMau();
    datGiaTri(/Số ngày quá hạn để khóa quyền mượn/, "9");
    await luuVaXacNhan();

    await waitFor(() => expect(oNhap(NHAN_GIU_CHO).value).toBe("60"));
    expect(oNhap(NHAN_GIO_MO).value).toBe("08:00");
    // Giá trị đang sửa dở bị thay bằng giá trị mới của máy chủ.
    expect(oNhap(/Số ngày quá hạn để khóa quyền mượn/).value).toBe("3");
    expect(
      await screen.findByText(
        /Dữ liệu vừa được người khác thay đổi\. Biểu mẫu/,
      ),
    ).toBeTruthy();
  });

  it("FA 3.11: mất kết nối khi lưu → Chưa xác định được kết quả, khóa Lưu, không gửi lại; Kiểm tra lại mở khóa", async () => {
    const goi = mayChu({ put: (cfg) => matKetNoi(cfg) });
    await hienThiBieuMau();
    await luuVaXacNhan();

    expect(await screen.findByText(/Chưa xác định được kết quả/)).toBeTruthy();
    const nutLuu = screen.getByRole("button", { name: "Lưu" });
    expect((nutLuu as HTMLButtonElement).disabled).toBe(true);
    expect(goiTheo(goi, "put")).toHaveLength(1);

    fireEvent.click(screen.getByRole("button", { name: "Kiểm tra lại" }));
    await waitFor(() =>
      expect(
        (screen.getByRole("button", { name: "Lưu" }) as HTMLButtonElement)
          .disabled,
      ).toBe(false),
    );
    expect(goiTheo(goi, "put")).toHaveLength(1);
  });

  it("DS 9.3: lỗi mạng khi tải tham số → khối lỗi kèm Thử lại, không hiện biểu mẫu", async () => {
    mayChu({
      get: (cfg) => (cfg.url === DUONG_THAM_SO ? matKetNoi(cfg) : undefined),
    });
    hienThiVoiNguCanh(<ThamSoScreen />, { nguoiDung: QUAN_TRI_MAU });

    expect(await screen.findByRole("button", { name: "Thử lại" })).toBeTruthy();
    expect(
      screen.queryByLabelText(/Số ngày quá hạn để khóa quyền mượn/),
    ).toBeNull();
  });
});
