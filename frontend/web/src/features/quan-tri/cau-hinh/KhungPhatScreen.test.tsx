// @vitest-environment jsdom
// SCR-QT-07 bằng fixture: giả lập HTTP qua giaLapHttp, chưa cần backend thật (D21-L).
// Đây KHÔNG phải kiểm thử tích hợp API thật (thuộc D25-L).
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
import type { KhungPhat } from "./api";
import { KhungPhatScreen } from "./KhungPhatScreen";

const DUONG = "/quan-tri/cau-hinh/khung-phat";

const NHE: KhungPhat = {
  maKhung: "019c0000-0000-7000-8000-00000000d001",
  tenKhung: "Nhẹ",
  tyLePhanTram: 15,
  dangSuDung: true,
};
const VUA: KhungPhat = {
  maKhung: "019c0000-0000-7000-8000-00000000d002",
  tenKhung: "Vừa",
  tyLePhanTram: 40,
  dangSuDung: true,
};
const CU: KhungPhat = {
  maKhung: "019c0000-0000-7000-8000-00000000d003",
  tenKhung: "Cũ",
  tyLePhanTram: 10,
  dangSuDung: false,
};
const MOI: KhungPhat = {
  maKhung: "019c0000-0000-7000-8000-00000000d004",
  tenKhung: "Rất nặng",
  tyLePhanTram: 15.5,
  dangSuDung: true,
};

function trangKhung(danhSach: KhungPhat[], tongSo = danhSach.length) {
  return { tongSo, trang: 1, kichThuoc: 20, danhSach };
}

type Route = (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp> | undefined;
type TuyChonMayChu = {
  get?: Route;
  post?: Route;
  put?: Route;
  delete?: Route;
};

function tuyChonTheo(cfg: CauHinhYeuCau, t: TuyChonMayChu) {
  switch (cfg.method) {
    case "get":
      return t.get?.(cfg);
    case "post":
      return t.post?.(cfg);
    case "put":
      return t.put?.(cfg);
    case "delete":
      return t.delete?.(cfg);
    default:
      return undefined;
  }
}

function mayChu(tuyChon: TuyChonMayChu = {}) {
  const goi = vi.fn<BoChuyenDoi>((cfg) => {
    const rieng = tuyChonTheo(cfg, tuyChon);
    if (rieng !== undefined) return rieng;
    const url = cfg.url ?? "";
    if (cfg.method === "get" && url === DUONG)
      return traVe(cfg, 200, trangKhung([NHE, VUA, CU]));
    if (cfg.method === "post" && url.endsWith("/tat"))
      return traVe(cfg, 200, { ...NHE, dangSuDung: false });
    if (cfg.method === "post" && url === DUONG) return traVe(cfg, 201, MOI);
    if (cfg.method === "put")
      return traVe(cfg, 200, { ...NHE, tyLePhanTram: 20 });
    if (cfg.method === "delete") return traVe(cfg, 204, {});
    return traVe(cfg, 404, { maLoi: "KHONG_TIM_THAY" });
  });
  ganBoChuyenDoi({ api: goi });
  return goi;
}

function goiTheo(goi: ReturnType<typeof vi.fn<BoChuyenDoi>>, method: string) {
  return goi.mock.calls.map((c) => c[0]).filter((c) => c.method === method);
}

/** Hộp thoại đang mở có tiêu đề `tieuDe` (có thể có hai hộp chồng nhau: biểu mẫu và xác nhận). */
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

function dongCua(tenKhung: string): HTMLElement {
  const dong = screen.getByText(tenKhung).closest("tr");
  if (dong === null) throw new Error(`Không có dòng ${tenKhung}`);
  return dong;
}

/** Khung đang sử dụng: ba hành động gom vào menu Thao tác (ĐX-DS-14); mở menu rồi chọn mục. */
async function chonMucMenu(tenKhung: string, muc: string) {
  await screen.findByText(tenKhung);
  fireEvent.click(
    within(dongCua(tenKhung)).getByRole("button", { name: "Thao tác" }),
  );
  fireEvent.click(screen.getByRole("menuitem", { name: muc }));
}

async function moFormSua() {
  await chonMucMenu("Nhẹ", "Sửa");
  return within(hop("Sửa khung phạt"));
}

async function moFormThem() {
  await screen.findByText("Nhẹ");
  fireEvent.click(screen.getByRole("button", { name: "Thêm khung phạt" }));
  return within(hop("Thêm khung phạt"));
}

async function luuVaXacNhan(form: ReturnType<typeof within>) {
  fireEvent.click(form.getByRole("button", { name: "Lưu" }));
  const xacNhan = within(await waitFor(() => hop("Lưu cấu hình")));
  fireEvent.click(xacNhan.getByRole("button", { name: "Lưu cấu hình" }));
}

function nhap(form: ReturnType<typeof within>, ten: string, tyLe: string) {
  fireEvent.change(form.getByLabelText(/Tên khung/), {
    target: { value: ten },
  });
  fireEvent.change(form.getByLabelText(/Tỷ lệ phần trăm/), {
    target: { value: tyLe },
  });
}

function hienThi() {
  return hienThiVoiNguCanh(<KhungPhatScreen />, { nguoiDung: QUAN_TRI_MAU });
}

beforeEach(() => {
  vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "https://api.test");
  xoaPhien();
});

afterEach(() => {
  vi.unstubAllEnvs();
});

describe("KhungPhatScreen (SCR-QT-07)", () => {
  it("UI-Screens 7.7: bảng tên khung, tỷ lệ định dạng %, nhãn trạng thái; yêu cầu trang 1 cỡ 20", async () => {
    const goi = mayChu();
    hienThi();

    expect(await screen.findByText("Nhẹ")).toBeTruthy();
    expect(
      screen.getAllByRole("columnheader").map((th) => th.textContent),
    ).toEqual(["Tên khung", "Tỷ lệ (%)", "Trạng thái", "Thao tác"]);
    expect(screen.getByText("15%")).toBeTruthy();
    expect(screen.getByText("40%")).toBeTruthy();
    expect(screen.getByText("10%")).toBeTruthy();
    expect(within(dongCua("Nhẹ")).getByText("Đang sử dụng")).toBeTruthy();
    expect(within(dongCua("Cũ")).getByText("Đã tắt")).toBeTruthy();
    expect(goiTheo(goi, "get")[0]?.params).toEqual({ trang: 1, kichThuoc: 20 });
  });

  it("DS 8.4: tỷ lệ thập phân giữ nguyên, hiển thị dấu phẩy (15.5 → 15,5%)", async () => {
    mayChu({
      get: (cfg) =>
        cfg.url === DUONG
          ? traVe(cfg, 200, trangKhung([{ ...NHE, tyLePhanTram: 15.5 }]))
          : undefined,
    });
    hienThi();
    expect(await screen.findByText("15,5%")).toBeTruthy();
  });

  it("Wireframes SCR-QT-07: khung đang sử dụng có menu Sửa, Tắt, Xóa; khung đã tắt chỉ có nút Sửa, Xóa", async () => {
    mayChu();
    hienThi();
    await screen.findByText("Nhẹ");

    fireEvent.click(
      within(dongCua("Nhẹ")).getByRole("button", { name: "Thao tác" }),
    );
    expect(screen.getAllByRole("menuitem").map((m) => m.textContent)).toEqual([
      "Sửa",
      "Tắt",
      "Xóa",
    ]);

    const dongCu = within(dongCua("Cũ"));
    expect(dongCu.getByRole("button", { name: "Sửa" })).toBeTruthy();
    expect(dongCu.getByRole("button", { name: "Xóa" })).toBeTruthy();
    expect(dongCu.queryByRole("button", { name: "Tắt" })).toBeNull();
    expect(dongCu.queryByRole("button", { name: "Thao tác" })).toBeNull();
  });

  it("UI-Screens 7.7: không có khung → 'Chưa có khung phạt'", async () => {
    mayChu({
      get: (cfg) =>
        cfg.url === DUONG ? traVe(cfg, 200, trangKhung([])) : undefined,
    });
    hienThi();
    expect(await screen.findByText("Chưa có khung phạt")).toBeTruthy();
  });

  it("P-02: nhiều trang → Sau tải trang 2 từ máy chủ", async () => {
    const goi = mayChu({
      get: (cfg) =>
        cfg.url === DUONG
          ? traVe(cfg, 200, trangKhung([NHE, VUA, CU], 45))
          : undefined,
    });
    hienThi();
    await screen.findByText("Nhẹ");

    fireEvent.click(screen.getByRole("button", { name: "Sau" }));

    await waitFor(() =>
      expect(goiTheo(goi, "get").at(-1)?.params).toEqual({
        trang: 2,
        kichThuoc: 20,
      }),
    );
  });

  it.each(["15,5", "15.5"])(
    "FC 5.6: Thêm khung với tỷ lệ '%s' gửi một POST có JSON number 15.5, báo đã thêm và tải lại danh sách",
    async (chuoi) => {
      const goi = mayChu();
      hienThi();
      const form = await moFormThem();
      nhap(form, "  Rất nặng  ", chuoi);

      fireEvent.click(form.getByRole("button", { name: "Lưu" }));
      const xacNhan = await waitFor(() => hop("Lưu cấu hình"));
      expect(xacNhan.textContent).toContain(
        "chỉ áp dụng cho giao dịch phát sinh sau",
      );
      expect(xacNhan.textContent).toContain("15,5%");
      const nutXacNhan = within(xacNhan).getByRole("button", {
        name: "Lưu cấu hình",
      });
      fireEvent.click(nutXacNhan);
      fireEvent.click(nutXacNhan);

      await waitFor(() => expect(goiTheo(goi, "post")).toHaveLength(1));
      const post = goiTheo(goi, "post")[0];
      expect(post?.url).toBe(DUONG);
      expect(JSON.parse(String(post?.data))).toEqual({
        tenKhung: "Rất nặng",
        tyLePhanTram: 15.5,
      });
      expect(String(post?.data)).toContain('"tyLePhanTram":15.5');
      expect(
        await screen.findByText("Đã thêm khung phạt Rất nặng: 15,5%"),
      ).toBeTruthy();
      expect(document.querySelector("dialog")).toBeNull();
      await waitFor(() =>
        expect(goiTheo(goi, "get").length).toBeGreaterThanOrEqual(2),
      );
    },
  );

  it.each(["15.5abc", "1.234,5", "1,2,3", "NaN", "Infinity", ""])(
    "FC 5.6: tỷ lệ '%s' bị từ chối cú pháp ở client, không mở xác nhận, không gửi",
    async (chuoi) => {
      const goi = mayChu();
      hienThi();
      const form = await moFormThem();
      nhap(form, "Rất nặng", chuoi);

      fireEvent.click(form.getByRole("button", { name: "Lưu" }));

      expect(
        await form.findByText("Nhập tỷ lệ là số, ví dụ 15 hoặc 15,5"),
      ).toBeTruthy();
      expect(hopMo("Lưu cấu hình")).toBeUndefined();
      expect(goiTheo(goi, "post")).toHaveLength(0);
    },
  );

  it("Bắt buộc nhập tên khung; không gửi", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moFormThem();
    nhap(form, "   ", "15");

    fireEvent.click(form.getByRole("button", { name: "Lưu" }));

    expect(await form.findByText("Nhập tên khung")).toBeTruthy();
    expect(hopMo("Lưu cấu hình")).toBeUndefined();
    expect(goiTheo(goi, "post")).toHaveLength(0);
  });

  it.each(["0", "-5", "101"])(
    "UF-QT-02 E1: tỷ lệ '%s' không bị client chặn, gửi nguyên giá trị; 422 từ BE báo không lưu, giữ biểu mẫu",
    async (chuoi) => {
      const goi = mayChu({
        post: (cfg) =>
          cfg.url === DUONG
            ? traVe(cfg, 422, { maLoi: "GIA_TRI_CAU_HINH_KHONG_HOP_LE" })
            : undefined,
      });
      hienThi();
      const form = await moFormThem();
      nhap(form, "Rất nặng", chuoi);
      await luuVaXacNhan(form);

      expect(
        await form.findByText(
          /Tỷ lệ phần trăm phải lớn hơn 0 và không vượt quá 100/,
        ),
      ).toBeTruthy();
      expect(JSON.parse(String(goiTheo(goi, "post")[0]?.data))).toEqual({
        tenKhung: "Rất nặng",
        tyLePhanTram: Number(chuoi),
      });
      expect(hopMo("Lưu cấu hình")).toBeUndefined();
      expect(hopMo("Thêm khung phạt")).toBeDefined();
    },
  );

  it("DS 9.1, 9.2: Sửa mở biểu mẫu với giá trị hiện tại; Lưu mở xác nhận không hồi tố; Hủy không gửi PUT", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moFormSua();

    expect((form.getByLabelText(/Tên khung/) as HTMLInputElement).value).toBe(
      "Nhẹ",
    );
    expect(
      (form.getByLabelText(/Tỷ lệ phần trăm/) as HTMLInputElement).value,
    ).toBe("15");

    fireEvent.click(form.getByRole("button", { name: "Lưu" }));
    const xacNhan = await waitFor(() => hop("Lưu cấu hình"));
    expect(xacNhan.textContent).toContain(
      "chỉ áp dụng cho giao dịch phát sinh sau",
    );
    fireEvent.click(within(xacNhan).getByRole("button", { name: "Hủy" }));
    await waitFor(() => expect(hopMo("Lưu cấu hình")).toBeUndefined());
    expect(hopMo("Sửa khung phạt")).toBeDefined();
    expect(goiTheo(goi, "put")).toHaveLength(0);
  });

  it("UI-Screens 7.7: Sửa gửi một PUT theo mã khung với tên đã cắt khoảng trắng và tỷ lệ thập phân, báo đã lưu", async () => {
    const goi = mayChu({
      put: (cfg) =>
        traVe(cfg, 200, { ...NHE, tenKhung: "Nhẹ+", tyLePhanTram: 12.25 }),
    });
    hienThi();
    const form = await moFormSua();
    nhap(form, " Nhẹ+ ", "12,25");
    await luuVaXacNhan(form);

    await waitFor(() => expect(goiTheo(goi, "put")).toHaveLength(1));
    const put = goiTheo(goi, "put")[0];
    expect(put?.url).toBe(`${DUONG}/${NHE.maKhung}`);
    expect(JSON.parse(String(put?.data))).toEqual({
      tenKhung: "Nhẹ+",
      tyLePhanTram: 12.25,
    });
    expect(
      await screen.findByText("Đã lưu khung phạt Nhẹ+: 12,25%"),
    ).toBeTruthy();
    expect(document.querySelector("dialog")).toBeNull();
  });

  it("FA 3.4: 400 lỗi theo trường gắn đúng ô tên khung", async () => {
    mayChu({
      put: (cfg) =>
        traVe(cfg, 400, {
          maLoi: "DU_LIEU_KHONG_HOP_LE",
          errors: { tenKhung: ["Tên khung không hợp lệ."] },
        }),
    });
    hienThi();
    const form = await moFormSua();
    await luuVaXacNhan(form);

    const loi = await form.findByText("Tên khung không hợp lệ.");
    expect(loi.closest("[role=alert]")?.id).toBe("tenKhung-loi");
  });

  it("UF-QT-02 E3: 409 XUNG_DOT_CAP_NHAT → tải lại và nạp giá trị mới vào biểu mẫu", async () => {
    let lanGet = 0;
    mayChu({
      get: (cfg) => {
        if (cfg.url !== DUONG) return undefined;
        lanGet += 1;
        return lanGet >= 2
          ? traVe(cfg, 200, trangKhung([{ ...NHE, tyLePhanTram: 25 }, VUA, CU]))
          : undefined;
      },
      put: (cfg) => traVe(cfg, 409, { maLoi: "XUNG_DOT_CAP_NHAT" }),
    });
    hienThi();
    const form = await moFormSua();
    await luuVaXacNhan(form);

    const oTyLe = form.getByLabelText(/Tỷ lệ phần trăm/) as HTMLInputElement;
    await waitFor(() => expect(oTyLe.value).toBe("25"));
    expect(
      await form.findByText(/Dữ liệu vừa được người khác thay đổi\. Biểu mẫu/),
    ).toBeTruthy();
  });

  it("FA 3.4: 404 KHONG_TIM_THAY khi sửa → đóng hộp, báo ở màn hình", async () => {
    mayChu({ put: (cfg) => traVe(cfg, 404, { maLoi: "KHONG_TIM_THAY" }) });
    hienThi();
    const form = await moFormSua();
    await luuVaXacNhan(form);

    expect(
      await screen.findByText(/Không tìm thấy\. Khung phạt có thể đã bị/),
    ).toBeTruthy();
    expect(document.querySelector("dialog")).toBeNull();
  });

  it("FA 3.11: mất kết nối khi lưu → Chưa xác định được kết quả, khóa Lưu, không gửi lại", async () => {
    const goi = mayChu({ put: (cfg) => matKetNoi(cfg) });
    hienThi();
    const form = await moFormSua();
    await luuVaXacNhan(form);

    expect(await form.findByText(/Chưa xác định được kết quả/)).toBeTruthy();
    expect(
      (form.getByRole("button", { name: "Lưu" }) as HTMLButtonElement).disabled,
    ).toBe(true);
    expect(goiTheo(goi, "put")).toHaveLength(1);
  });

  it("UI-Screens 7.7: Xóa khung chưa dùng → hộp xác nhận, một DELETE theo mã, báo đã xóa", async () => {
    const goi = mayChu();
    hienThi();
    await chonMucMenu("Nhẹ", "Xóa");

    const xacNhan = hop("Xóa khung phạt");
    fireEvent.click(within(xacNhan).getByRole("button", { name: "Xóa" }));

    await waitFor(() => expect(goiTheo(goi, "delete")).toHaveLength(1));
    expect(goiTheo(goi, "delete")[0]?.url).toBe(`${DUONG}/${NHE.maKhung}`);
    expect(await screen.findByText("Đã xóa khung phạt Nhẹ")).toBeTruthy();
    expect(document.querySelector("dialog")).toBeNull();
  });

  it("UF-QT-02 E2: 409 KHUNG_PHAT_DA_DUNG_KHONG_XOA với khung đang dùng → đề nghị Tắt khung phạt; xác nhận gửi POST .../tat", async () => {
    const goi = mayChu({
      delete: (cfg) =>
        traVe(cfg, 409, { maLoi: "KHUNG_PHAT_DA_DUNG_KHONG_XOA" }),
    });
    hienThi();
    await chonMucMenu("Nhẹ", "Xóa");
    fireEvent.click(
      within(hop("Xóa khung phạt")).getByRole("button", { name: "Xóa" }),
    );

    const deNghi = await waitFor(() => hop("Không xóa được khung phạt này"));
    expect(deNghi.textContent).toContain("Khung đã được dùng, chỉ được tắt.");
    fireEvent.click(
      within(deNghi).getByRole("button", { name: "Tắt khung phạt" }),
    );

    await waitFor(() => expect(goiTheo(goi, "post")).toHaveLength(1));
    expect(goiTheo(goi, "post")[0]?.url).toBe(`${DUONG}/${NHE.maKhung}/tat`);
    expect(await screen.findByText("Đã tắt khung phạt Nhẹ")).toBeTruthy();
  });

  it("UF-QT-02 E2: 409 KHUNG_PHAT_DA_DUNG_KHONG_XOA với khung đã tắt → đóng hộp, báo, không đề nghị tắt", async () => {
    const goi = mayChu({
      delete: (cfg) =>
        traVe(cfg, 409, { maLoi: "KHUNG_PHAT_DA_DUNG_KHONG_XOA" }),
    });
    hienThi();
    await screen.findByText("Cũ");
    fireEvent.click(within(dongCua("Cũ")).getByRole("button", { name: "Xóa" }));
    fireEvent.click(
      within(hop("Xóa khung phạt")).getByRole("button", { name: "Xóa" }),
    );

    expect(
      await screen.findByText(/đã được dùng và đã tắt nên không xóa được/),
    ).toBeTruthy();
    expect(document.querySelector("dialog")).toBeNull();
    expect(goiTheo(goi, "post")).toHaveLength(0);
  });

  it("UI-Screens 7.7: Tắt từ menu → hộp xác nhận nêu khung không còn trong danh sách chọn của NV; xác nhận gửi POST .../tat", async () => {
    const goi = mayChu();
    hienThi();
    await chonMucMenu("Nhẹ", "Tắt");

    const xacNhan = hop("Tắt khung phạt");
    expect(xacNhan.textContent).toContain(
      "không còn trong danh sách chọn ở màn hình nhận trả",
    );
    fireEvent.click(
      within(xacNhan).getByRole("button", { name: "Tắt khung phạt" }),
    );

    await waitFor(() => expect(goiTheo(goi, "post")).toHaveLength(1));
    expect(goiTheo(goi, "post")[0]?.url).toBe(`${DUONG}/${NHE.maKhung}/tat`);
    expect(await screen.findByText("Đã tắt khung phạt Nhẹ")).toBeTruthy();
    await waitFor(() =>
      expect(goiTheo(goi, "get").length).toBeGreaterThanOrEqual(2),
    );
  });

  it("FA 3.11: mất kết nối khi tắt → Chưa xác định được kết quả, không gửi lại", async () => {
    const goi = mayChu({ post: (cfg) => matKetNoi(cfg) });
    hienThi();
    await chonMucMenu("Nhẹ", "Tắt");
    const xacNhan = within(hop("Tắt khung phạt"));
    fireEvent.click(xacNhan.getByRole("button", { name: "Tắt khung phạt" }));

    expect(await xacNhan.findByText(/Chưa xác định được kết quả/)).toBeTruthy();
    fireEvent.click(xacNhan.getByRole("button", { name: "Tắt khung phạt" }));
    expect(goiTheo(goi, "post")).toHaveLength(1);
  });
});
