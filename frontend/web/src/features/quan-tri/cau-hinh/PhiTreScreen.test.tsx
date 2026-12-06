// @vitest-environment jsdom
// SCR-QT-06 bằng fixture: giả lập HTTP qua giaLapHttp (D05-T), chưa cần backend thật.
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
import type { LoaiThietBi } from "@/shared/api/types";
import {
  hienThiVoiNguCanh,
  QUAN_TRI_MAU,
} from "@/shared/testing/nguCanhKiemThu";
import { PhiTreScreen } from "./PhiTreScreen";

const DUONG_LOAI = "/quan-tri/loai-thiet-bi";

const LAPTOP: LoaiThietBi = {
  maLoai: "019c0000-0000-7000-8000-00000000c001",
  tenLoai: "Laptop",
  hangSanXuat: "Dell",
  moTa: null,
  chuKyBaoTri: 180,
  phiTreMoiNgay: 50000,
  ngungSuDung: false,
};
const MAY_CHIEU: LoaiThietBi = {
  maLoai: "019c0000-0000-7000-8000-00000000c002",
  tenLoai: "Máy chiếu",
  hangSanXuat: null,
  moTa: null,
  chuKyBaoTri: 90,
  phiTreMoiNgay: 30000,
  ngungSuDung: false,
};

function trangLoai(danhSach: LoaiThietBi[], tongSo = danhSach.length) {
  return { tongSo, trang: 1, kichThuoc: 20, danhSach };
}

type Route = (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp> | undefined;

function mayChu(tuyChon: { get?: Route; put?: Route } = {}) {
  const goi = vi.fn<BoChuyenDoi>((cfg) => {
    const rieng =
      cfg.method === "put" ? tuyChon.put?.(cfg) : tuyChon.get?.(cfg);
    if (rieng !== undefined) return rieng;
    if (cfg.method === "get" && cfg.url === DUONG_LOAI)
      return traVe(cfg, 200, trangLoai([LAPTOP, MAY_CHIEU]));
    if (cfg.method === "put")
      return traVe(cfg, 200, { maLoai: LAPTOP.maLoai, phiTreMoiNgay: 60000 });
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

function nutCuaDong(tenLoai: string, nhan: string): HTMLElement {
  const dong = screen.getByText(tenLoai).closest("tr");
  if (dong === null) throw new Error(`Không có dòng ${tenLoai}`);
  return within(dong).getByRole("button", { name: nhan });
}

async function moFormLaptop() {
  await screen.findByText("Laptop");
  fireEvent.click(nutCuaDong("Laptop", "Sửa phí"));
  return within(hop("Sửa phí trả trễ"));
}

async function luuVaXacNhan(form: ReturnType<typeof within>) {
  fireEvent.click(form.getByRole("button", { name: "Lưu" }));
  const xacNhan = within(await waitFor(() => hop("Lưu cấu hình")));
  fireEvent.click(xacNhan.getByRole("button", { name: "Lưu cấu hình" }));
}

function hienThi() {
  return hienThiVoiNguCanh(<PhiTreScreen />, { nguoiDung: QUAN_TRI_MAU });
}

beforeEach(() => {
  vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "https://api.test");
  xoaPhien();
});

afterEach(() => {
  vi.unstubAllEnvs();
});

describe("PhiTreScreen (SCR-QT-06)", () => {
  it("UI-Screens 7.6: bảng tên loại và phí định dạng VNĐ, mỗi dòng có Sửa phí; yêu cầu trang 1 cỡ 20", async () => {
    const goi = mayChu();
    hienThi();

    expect(await screen.findByText("Laptop")).toBeTruthy();
    expect(
      screen.getAllByRole("columnheader").map((th) => th.textContent),
    ).toEqual(["Tên loại", "Phí trả trễ mỗi ngày (VNĐ)", "Thao tác"]);
    expect(screen.getByText("50.000 VNĐ")).toBeTruthy();
    expect(screen.getByText("30.000 VNĐ")).toBeTruthy();
    expect(nutCuaDong("Máy chiếu", "Sửa phí")).toBeTruthy();
    expect(goiTheo(goi, "get")[0]?.params).toEqual({ trang: 1, kichThuoc: 20 });
  });

  it("UI-Screens 7.6: không có loại → 'Chưa có loại thiết bị'", async () => {
    mayChu({
      get: (cfg) =>
        cfg.url === DUONG_LOAI ? traVe(cfg, 200, trangLoai([])) : undefined,
    });
    hienThi();
    expect(await screen.findByText("Chưa có loại thiết bị")).toBeTruthy();
  });

  it("P-02: nhiều trang → Sau tải trang 2 từ máy chủ", async () => {
    const goi = mayChu({
      get: (cfg) =>
        cfg.url === DUONG_LOAI
          ? traVe(cfg, 200, trangLoai([LAPTOP, MAY_CHIEU], 45))
          : undefined,
    });
    hienThi();
    await screen.findByText("Laptop");

    fireEvent.click(screen.getByRole("button", { name: "Sau" }));

    await waitFor(() =>
      expect(goiTheo(goi, "get").at(-1)?.params).toEqual({
        trang: 2,
        kichThuoc: 20,
      }),
    );
  });

  it("UI-Screens 7.6: Sửa phí mở biểu mẫu một trường; số âm hoặc thập phân bị chặn ở client", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moFormLaptop();

    expect(form.getByText("Laptop")).toBeTruthy();
    const oPhi = form.getByLabelText(
      /Phí trả trễ mỗi ngày/,
    ) as HTMLInputElement;
    expect(oPhi.value).toBe("50000");

    fireEvent.change(oPhi, { target: { value: "-1" } });
    fireEvent.click(form.getByRole("button", { name: "Lưu" }));
    expect(await form.findByText("Nhập số nguyên không âm")).toBeTruthy();

    fireEvent.change(oPhi, { target: { value: "1.5" } });
    fireEvent.click(form.getByRole("button", { name: "Lưu" }));
    await waitFor(() =>
      expect(form.getByText("Nhập số nguyên không âm")).toBeTruthy(),
    );
    expect(hopMo("Lưu cấu hình")).toBeUndefined();
    expect(goiTheo(goi, "put")).toHaveLength(0);
  });

  it("DS 9.1, 9.2: Lưu mở hộp xác nhận nêu không hồi tố; Hủy không gửi PUT", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moFormLaptop();

    fireEvent.click(form.getByRole("button", { name: "Lưu" }));
    const xacNhan = await waitFor(() => hop("Lưu cấu hình"));
    expect(xacNhan.textContent).toContain("lưu tại thời điểm giao");
    expect(xacNhan.textContent).toContain(
      "chỉ áp dụng cho giao dịch phát sinh sau",
    );

    fireEvent.click(within(xacNhan).getByRole("button", { name: "Hủy" }));
    await waitFor(() => expect(hopMo("Lưu cấu hình")).toBeUndefined());
    expect(hopMo("Sửa phí trả trễ")).toBeDefined();
    expect(goiTheo(goi, "put")).toHaveLength(0);
  });

  it("UI-Screens 7.6: xác nhận gửi một PUT theo loại với số nguyên, báo đã lưu và tải lại danh sách", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moFormLaptop();
    fireEvent.change(form.getByLabelText(/Phí trả trễ mỗi ngày/), {
      target: { value: "60000" },
    });

    fireEvent.click(form.getByRole("button", { name: "Lưu" }));
    const nutXacNhan = within(
      await waitFor(() => hop("Lưu cấu hình")),
    ).getByRole("button", { name: "Lưu cấu hình" });
    fireEvent.click(nutXacNhan);
    fireEvent.click(nutXacNhan);

    await waitFor(() => expect(goiTheo(goi, "put")).toHaveLength(1));
    const put = goiTheo(goi, "put")[0];
    expect(put?.url).toBe(`/quan-tri/cau-hinh/phi-tre/${LAPTOP.maLoai}`);
    expect(JSON.parse(String(put?.data))).toEqual({ phiTreMoiNgay: 60000 });
    expect(
      await screen.findByText(
        /Đã lưu phí trả trễ của loại Laptop: 60\.000.VNĐ mỗi ngày/,
      ),
    ).toBeTruthy();
    expect(document.querySelector("dialog")).toBeNull();
    await waitFor(() =>
      expect(goiTheo(goi, "get").length).toBeGreaterThanOrEqual(2),
    );
  });

  it("PhiTreRequest: phí 0 hợp lệ (không âm)", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moFormLaptop();
    fireEvent.change(form.getByLabelText(/Phí trả trễ mỗi ngày/), {
      target: { value: "0" },
    });
    await luuVaXacNhan(form);

    await waitFor(() => expect(goiTheo(goi, "put")).toHaveLength(1));
    expect(JSON.parse(String(goiTheo(goi, "put")[0]?.data))).toEqual({
      phiTreMoiNgay: 0,
    });
  });

  it("UF-QT-02 E1: 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE → báo không lưu, giữ biểu mẫu", async () => {
    mayChu({
      put: (cfg) => traVe(cfg, 422, { maLoi: "GIA_TRI_CAU_HINH_KHONG_HOP_LE" }),
    });
    hienThi();
    const form = await moFormLaptop();
    await luuVaXacNhan(form);

    expect(
      await form.findByText(/Giá trị không hợp lệ nên chưa được lưu/),
    ).toBeTruthy();
    expect(hopMo("Lưu cấu hình")).toBeUndefined();
    expect(hopMo("Sửa phí trả trễ")).toBeDefined();
  });

  it("FA 3.4: 400 lỗi theo trường gắn đúng ô phí", async () => {
    mayChu({
      put: (cfg) =>
        traVe(cfg, 400, {
          maLoi: "DU_LIEU_KHONG_HOP_LE",
          errors: { phiTreMoiNgay: ["Phí trả trễ không hợp lệ."] },
        }),
    });
    hienThi();
    const form = await moFormLaptop();
    await luuVaXacNhan(form);

    const loi = await form.findByText("Phí trả trễ không hợp lệ.");
    expect(loi.closest("[role=alert]")?.id).toBe("phiTreMoiNgay-loi");
  });

  it("UF-QT-02 E3: 409 XUNG_DOT_CAP_NHAT → tải lại và nạp phí mới vào biểu mẫu", async () => {
    let lanGet = 0;
    mayChu({
      get: (cfg) => {
        if (cfg.url !== DUONG_LOAI) return undefined;
        lanGet += 1;
        return lanGet >= 2
          ? traVe(
              cfg,
              200,
              trangLoai([{ ...LAPTOP, phiTreMoiNgay: 70000 }, MAY_CHIEU]),
            )
          : undefined;
      },
      put: (cfg) => traVe(cfg, 409, { maLoi: "XUNG_DOT_CAP_NHAT" }),
    });
    hienThi();
    const form = await moFormLaptop();
    await luuVaXacNhan(form);

    const oPhi = form.getByLabelText(
      /Phí trả trễ mỗi ngày/,
    ) as HTMLInputElement;
    await waitFor(() => expect(oPhi.value).toBe("70000"));
    expect(
      await form.findByText(/Dữ liệu vừa được người khác thay đổi\. Biểu mẫu/),
    ).toBeTruthy();
  });

  it("FA 3.4: 404 KHONG_TIM_THAY → đóng hộp, báo ở màn hình, tải lại danh sách", async () => {
    mayChu({ put: (cfg) => traVe(cfg, 404, { maLoi: "KHONG_TIM_THAY" }) });
    hienThi();
    const form = await moFormLaptop();
    await luuVaXacNhan(form);

    expect(
      await screen.findByText(/Không tìm thấy\. Nhóm hoặc loại thiết bị/),
    ).toBeTruthy();
    expect(document.querySelector("dialog")).toBeNull();
  });

  it("FA 3.11: mất kết nối khi lưu → Chưa xác định được kết quả, khóa Lưu, không gửi lại", async () => {
    const goi = mayChu({ put: (cfg) => matKetNoi(cfg) });
    hienThi();
    const form = await moFormLaptop();
    await luuVaXacNhan(form);

    expect(await form.findByText(/Chưa xác định được kết quả/)).toBeTruthy();
    expect(
      (form.getByRole("button", { name: "Lưu" }) as HTMLButtonElement).disabled,
    ).toBe(true);
    expect(goiTheo(goi, "put")).toHaveLength(1);
  });
});
