// @vitest-environment jsdom
// SCR-QT-05 bằng fixture: giả lập HTTP qua giaLapHttp (D05-T), chưa cần backend thật.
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
import type { QuyDinhNhom } from "./api";
import { QuyDinhMuonScreen } from "./QuyDinhMuonScreen";

const DUONG_QUY_DINH = "/quan-tri/cau-hinh/quy-dinh-muon";
const DUONG_LOAI = "/quan-tri/loai-thiet-bi";

function loai(hau: string, tenLoai: string, ngungSuDung = false): LoaiThietBi {
  return {
    maLoai: `019c0000-0000-7000-8000-00000000c${hau}`,
    tenLoai,
    hangSanXuat: null,
    moTa: null,
    chuKyBaoTri: 90,
    phiTreMoiNgay: 20000,
    ngungSuDung,
  };
}

const LAPTOP = loai("001", "Laptop");
const MAY_CHIEU = loai("002", "Máy chiếu");
const BANG_VE = loai("003", "Bảng vẽ", true);

const DAI_HOC: QuyDinhNhom = {
  maNhom: "DAI_HOC",
  tenNhom: "Sinh viên đại học",
  soThietBiToiDa: 2,
  thoiGianMuonToiDaGio: 5,
  dsNgoaiLeTheoLoai: [
    {
      maLoai: MAY_CHIEU.maLoai,
      tenLoai: MAY_CHIEU.tenLoai,
      thoiGianMuonToiDaGio: 48,
    },
  ],
};
const CAO_HOC: QuyDinhNhom = {
  maNhom: "CAO_HOC",
  tenNhom: "Sinh viên sau đại học",
  soThietBiToiDa: 3,
  thoiGianMuonToiDaGio: 10,
  dsNgoaiLeTheoLoai: [],
};

function trangLoai(danhSach: LoaiThietBi[]) {
  return { tongSo: danhSach.length, trang: 1, kichThuoc: 100, danhSach };
}

type Route = (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp> | undefined;

function mayChu(tuyChon: { get?: Route; put?: Route } = {}) {
  const goi = vi.fn<BoChuyenDoi>((cfg) => {
    const rieng =
      cfg.method === "put" ? tuyChon.put?.(cfg) : tuyChon.get?.(cfg);
    if (rieng !== undefined) return rieng;
    if (cfg.method === "get" && cfg.url === DUONG_QUY_DINH)
      return traVe(cfg, 200, { dsNhom: [DAI_HOC, CAO_HOC] });
    if (cfg.method === "get" && cfg.url === DUONG_LOAI)
      return traVe(cfg, 200, trangLoai([LAPTOP, MAY_CHIEU, BANG_VE]));
    if (cfg.method === "put") return traVe(cfg, 200, DAI_HOC);
    return traVe(cfg, 404, { maLoi: "KHONG_TIM_THAY" });
  });
  ganBoChuyenDoi({ api: goi });
  return goi;
}

function goiTheo(
  goi: ReturnType<typeof vi.fn<BoChuyenDoi>>,
  method: string,
  url?: string,
) {
  return goi.mock.calls
    .map((c) => c[0])
    .filter((c) => c.method === method && (url === undefined || c.url === url));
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

const TIEU_DE_FORM = "Sửa quy định nhóm Sinh viên đại học";

async function moFormDaiHoc() {
  fireEvent.click(
    await screen.findByRole("button", {
      name: "Sửa quy định nhóm Sinh viên đại học",
    }),
  );
  return within(hop(TIEU_DE_FORM));
}

function nhapSo(form: ReturnType<typeof within>, nhan: RegExp, giaTri: string) {
  fireEvent.change(form.getByLabelText(nhan), { target: { value: giaTri } });
}

async function luuVaXacNhan(form: ReturnType<typeof within>) {
  fireEvent.click(form.getByRole("button", { name: "Lưu" }));
  const xacNhan = within(await waitFor(() => hop("Lưu cấu hình")));
  fireEvent.click(xacNhan.getByRole("button", { name: "Lưu cấu hình" }));
}

function hienThi() {
  return hienThiVoiNguCanh(<QuyDinhMuonScreen />, {
    nguoiDung: QUAN_TRI_MAU,
  });
}

beforeEach(() => {
  vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "https://api.test");
  xoaPhien();
});

afterEach(() => {
  vi.unstubAllEnvs();
});

describe("QuyDinhMuonScreen (SCR-QT-05)", () => {
  it("UI-Screens 7.5: mỗi nhóm một thẻ với số thiết bị, giờ, ngoại lệ; không có thêm/xóa nhóm", async () => {
    mayChu();
    hienThi();

    expect(await screen.findByText("Nhóm: Sinh viên đại học")).toBeTruthy();
    expect(screen.getByText("Nhóm: Sinh viên sau đại học")).toBeTruthy();
    expect(screen.getByText("5 giờ")).toBeTruthy();
    expect(screen.getByText("10 giờ")).toBeTruthy();
    expect(screen.getByText("Máy chiếu · 48 giờ")).toBeTruthy();
    expect(screen.getByText("Không có ngoại lệ")).toBeTruthy();
    expect(
      screen.queryByRole("button", { name: /thêm nhóm|xóa nhóm/i }),
    ).toBeNull();
  });

  it("DS 9.3: không có nhóm → thông điệp rỗng, không phải lỗi", async () => {
    mayChu({
      get: (cfg) =>
        cfg.url === DUONG_QUY_DINH
          ? traVe(cfg, 200, { dsNhom: [] })
          : undefined,
    });
    hienThi();
    expect(await screen.findByText("Chưa có nhóm sinh viên")).toBeTruthy();
  });

  it("DS 9.3: lỗi mạng khi tải quy định → khối lỗi kèm Thử lại", async () => {
    mayChu({
      get: (cfg) => (cfg.url === DUONG_QUY_DINH ? matKetNoi(cfg) : undefined),
    });
    hienThi();
    expect(await screen.findByRole("button", { name: "Thử lại" })).toBeTruthy();
  });

  it("UI-Screens 7.5: Sửa mở biểu mẫu với giá trị hiện tại và dòng ngoại lệ", async () => {
    mayChu();
    hienThi();
    const form = await moFormDaiHoc();

    expect(
      (
        form.getByLabelText(
          /Số thiết bị tối đa mượn cùng lúc/,
        ) as HTMLInputElement
      ).value,
    ).toBe("2");
    expect(
      (form.getByLabelText(/Thời gian mượn tối đa/) as HTMLInputElement).value,
    ).toBe("5");
    const oLoai = form.getByLabelText(/Loại thiết bị/) as HTMLSelectElement;
    await waitFor(() => expect(oLoai.value).toBe(MAY_CHIEU.maLoai));
    expect(
      (form.getByLabelText(/Số giờ tối đa/) as HTMLInputElement).value,
    ).toBe("48");
  });

  it("FC 5.6: số 0 bị chặn ở client, không mở hộp xác nhận, không gửi PUT", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moFormDaiHoc();

    nhapSo(form, /Số thiết bị tối đa mượn cùng lúc/, "0");
    fireEvent.click(form.getByRole("button", { name: "Lưu" }));

    expect(await form.findByText("Nhập số nguyên lớn hơn 0")).toBeTruthy();
    expect(hopMo("Lưu cấu hình")).toBeUndefined();
    expect(goiTheo(goi, "put")).toHaveLength(0);
  });

  it("DS 9.1: dòng ngoại lệ chưa chọn loại bị chặn ở client", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moFormDaiHoc();
    const nutThem = form.getByRole("button", { name: "Thêm dòng" });
    await waitFor(() =>
      expect((nutThem as HTMLButtonElement).disabled).toBe(false),
    );

    fireEvent.click(nutThem);
    fireEvent.click(form.getByRole("button", { name: "Lưu" }));

    expect(await form.findByText("Chọn loại thiết bị")).toBeTruthy();
    expect(goiTheo(goi, "put")).toHaveLength(0);
  });

  it("DS 9.1, 9.2: Lưu mở hộp xác nhận nêu thay thế toàn bộ và không hồi tố; Hủy không gửi PUT", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moFormDaiHoc();

    fireEvent.click(form.getByRole("button", { name: "Lưu" }));
    const xacNhan = await waitFor(() => hop("Lưu cấu hình"));
    expect(xacNhan.textContent).toContain("thay thế toàn bộ quy định của nhóm");
    expect(xacNhan.textContent).toContain(
      "chỉ áp dụng cho giao dịch phát sinh sau",
    );
    expect(goiTheo(goi, "put")).toHaveLength(0);

    fireEvent.click(within(xacNhan).getByRole("button", { name: "Hủy" }));
    await waitFor(() => expect(hopMo("Lưu cấu hình")).toBeUndefined());
    expect(hopMo(TIEU_DE_FORM)).toBeDefined();
    expect(goiTheo(goi, "put")).toHaveLength(0);
  });

  it("UI-Screens 7.5: xác nhận gửi một PUT thay thế toàn bộ nhóm, rồi báo đã lưu và tải lại", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moFormDaiHoc();
    nhapSo(form, /Số thiết bị tối đa mượn cùng lúc/, "3");
    nhapSo(form, /Thời gian mượn tối đa/, "6");

    fireEvent.click(form.getByRole("button", { name: "Lưu" }));
    const nutXacNhan = within(
      await waitFor(() => hop("Lưu cấu hình")),
    ).getByRole("button", { name: "Lưu cấu hình" });
    fireEvent.click(nutXacNhan);
    fireEvent.click(nutXacNhan);

    await waitFor(() => expect(goiTheo(goi, "put")).toHaveLength(1));
    const put = goiTheo(goi, "put")[0];
    expect(put?.url).toBe(DUONG_QUY_DINH);
    expect(JSON.parse(String(put?.data))).toEqual({
      maNhom: "DAI_HOC",
      soThietBiToiDa: 3,
      thoiGianMuonToiDaGio: 6,
      dsNgoaiLeTheoLoai: [
        { maLoai: MAY_CHIEU.maLoai, thoiGianMuonToiDaGio: 48 },
      ],
    });
    expect(
      await screen.findByText(
        "Đã lưu quy định mượn của nhóm Sinh viên đại học",
      ),
    ).toBeTruthy();
    expect(document.querySelector("dialog")).toBeNull();
    await waitFor(() =>
      expect(goiTheo(goi, "get", DUONG_QUY_DINH).length).toBeGreaterThanOrEqual(
        2,
      ),
    );
  });

  it("DS 9.1: Xóa dòng ngoại lệ rồi lưu → danh sách ngoại lệ gửi lên rỗng", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moFormDaiHoc();

    fireEvent.click(form.getByRole("button", { name: "Xóa dòng 1" }));
    await luuVaXacNhan(form);

    await waitFor(() => expect(goiTheo(goi, "put")).toHaveLength(1));
    expect(
      JSON.parse(String(goiTheo(goi, "put")[0]?.data)).dsNgoaiLeTheoLoai,
    ).toEqual([]);
  });

  it("DS 9.1: Thêm dòng ẩn loại đã chọn ở dòng khác, ghi nhãn loại đã ngưng; gửi đủ hai dòng", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moFormDaiHoc();
    const nutThem = form.getByRole("button", { name: "Thêm dòng" });
    await waitFor(() =>
      expect((nutThem as HTMLButtonElement).disabled).toBe(false),
    );

    fireEvent.click(nutThem);
    const dsOLoai = form.getAllByLabelText(
      /Loại thiết bị/,
    ) as HTMLSelectElement[];
    expect(dsOLoai).toHaveLength(2);
    expect(
      Array.from(dsOLoai[1]?.options ?? []).map((o) => o.textContent),
    ).toEqual(["Chọn loại", "Laptop", "Bảng vẽ (Đã ngưng sử dụng)"]);

    fireEvent.change(dsOLoai[1] as HTMLSelectElement, {
      target: { value: LAPTOP.maLoai },
    });
    const dsOGio = form.getAllByLabelText(/Số giờ tối đa/);
    fireEvent.change(dsOGio[1] as HTMLElement, { target: { value: "12" } });
    await luuVaXacNhan(form);

    await waitFor(() => expect(goiTheo(goi, "put")).toHaveLength(1));
    expect(
      JSON.parse(String(goiTheo(goi, "put")[0]?.data)).dsNgoaiLeTheoLoai,
    ).toEqual([
      { maLoai: MAY_CHIEU.maLoai, thoiGianMuonToiDaGio: 48 },
      { maLoai: LAPTOP.maLoai, thoiGianMuonToiDaGio: 12 },
    ]);
  });

  it("UF-QT-02 E1: 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE → báo không lưu, giữ biểu mẫu", async () => {
    mayChu({
      put: (cfg) => traVe(cfg, 422, { maLoi: "GIA_TRI_CAU_HINH_KHONG_HOP_LE" }),
    });
    hienThi();
    const form = await moFormDaiHoc();
    await luuVaXacNhan(form);

    expect(
      await form.findByText(/Giá trị không hợp lệ nên chưa được lưu/),
    ).toBeTruthy();
    expect(hopMo("Lưu cấu hình")).toBeUndefined();
    expect(hopMo(TIEU_DE_FORM)).toBeDefined();
  });

  it("FA 3.4: 400 lỗi theo trường gắn đúng ô", async () => {
    mayChu({
      put: (cfg) =>
        traVe(cfg, 400, {
          maLoi: "DU_LIEU_KHONG_HOP_LE",
          errors: { soThietBiToiDa: ["Số thiết bị tối đa quá lớn."] },
        }),
    });
    hienThi();
    const form = await moFormDaiHoc();
    await luuVaXacNhan(form);

    const loi = await form.findByText("Số thiết bị tối đa quá lớn.");
    expect(loi.closest("[role=alert]")?.id).toBe("soThietBiToiDa-loi");
  });

  it("UF-QT-02 E3: 409 XUNG_DOT_CAP_NHAT → tải lại và nạp giá trị mới vào biểu mẫu", async () => {
    let lanGet = 0;
    mayChu({
      get: (cfg) => {
        if (cfg.url !== DUONG_QUY_DINH) return undefined;
        lanGet += 1;
        return lanGet >= 2
          ? traVe(cfg, 200, {
              dsNhom: [{ ...DAI_HOC, soThietBiToiDa: 7 }, CAO_HOC],
            })
          : undefined;
      },
      put: (cfg) => traVe(cfg, 409, { maLoi: "XUNG_DOT_CAP_NHAT" }),
    });
    hienThi();
    const form = await moFormDaiHoc();
    await luuVaXacNhan(form);

    const oSo = form.getByLabelText(
      /Số thiết bị tối đa mượn cùng lúc/,
    ) as HTMLInputElement;
    await waitFor(() => expect(oSo.value).toBe("7"));
    expect(
      await form.findByText(/Dữ liệu vừa được người khác thay đổi\. Biểu mẫu/),
    ).toBeTruthy();
  });

  it("FA 3.11: mất kết nối khi lưu → Chưa xác định được kết quả, khóa Lưu, không gửi lại", async () => {
    const goi = mayChu({ put: (cfg) => matKetNoi(cfg) });
    hienThi();
    const form = await moFormDaiHoc();
    await luuVaXacNhan(form);

    expect(await form.findByText(/Chưa xác định được kết quả/)).toBeTruthy();
    expect(
      (form.getByRole("button", { name: "Lưu" }) as HTMLButtonElement).disabled,
    ).toBe(true);
    expect(goiTheo(goi, "put")).toHaveLength(1);
  });
});
