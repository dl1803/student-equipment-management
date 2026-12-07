// @vitest-environment jsdom
// SCR-QT-09 (D23-L: danh sách, tạo, sửa) bằng fixture: giả lập HTTP qua giaLapHttp, chưa cần backend
// thật. Đây KHÔNG phải kiểm thử tích hợp API thật (thuộc D25-L).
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
import type { NhanVien } from "./api";
import { TaiKhoanNhanVienScreen } from "./TaiKhoanNhanVienScreen";

const DUONG = "/quan-tri/nhan-vien";
const MAT_KHAU = "mk-bi-mat-123";

const PHONG_A1 = {
  maPhong: "019c0000-0000-7000-8000-00000000b001",
  tenPhong: "Phòng A1",
  coSo: "Cơ sở 1",
};
const PHONG_B2 = {
  maPhong: "019c0000-0000-7000-8000-00000000b002",
  tenPhong: "Phòng B2",
  coSo: "Cơ sở 2",
};

const NV01: NhanVien = {
  maNguoiDung: "019c0000-0000-7000-8000-00000000e001",
  maNV: "NV01",
  tenDangNhap: "nv01",
  hoTen: "Nguyễn Văn An",
  email: "an@truong.edu.vn",
  trangThaiKhoa: "HOAT_DONG",
  dsPhong: [PHONG_A1, PHONG_B2],
};
const NV02: NhanVien = {
  maNguoiDung: "019c0000-0000-7000-8000-00000000e002",
  maNV: "NV02",
  tenDangNhap: "nv02",
  hoTen: "Lê Thị Bình",
  email: null,
  trangThaiKhoa: "BI_KHOA",
  dsPhong: [],
};
const NV03: NhanVien = {
  maNguoiDung: "019c0000-0000-7000-8000-00000000e003",
  maNV: "NV03",
  tenDangNhap: "nv03",
  hoTen: "Phạm Văn Cường",
  email: "cuong@truong.edu.vn",
  trangThaiKhoa: "TAM_KHOA_DANG_NHAP",
  dsPhong: [PHONG_A1],
};
const MOI: NhanVien = {
  maNguoiDung: "019c0000-0000-7000-8000-00000000e009",
  maNV: "NV09",
  tenDangNhap: "nv.moi",
  hoTen: "Trần Thị Mới",
  email: null,
  trangThaiKhoa: "HOAT_DONG",
  dsPhong: [],
};

function trangNhanVien(danhSach: NhanVien[], tongSo = danhSach.length) {
  return { tongSo, trang: 1, kichThuoc: 20, danhSach };
}

type Route = (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp> | undefined;
type TuyChonMayChu = { get?: Route; post?: Route; put?: Route };

function tuyChonTheo(cfg: CauHinhYeuCau, t: TuyChonMayChu) {
  switch (cfg.method) {
    case "get":
      return t.get?.(cfg);
    case "post":
      return t.post?.(cfg);
    case "put":
      return t.put?.(cfg);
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
      return traVe(cfg, 200, trangNhanVien([NV01, NV02, NV03]));
    if (cfg.method === "post" && url === DUONG) return traVe(cfg, 201, MOI);
    if (cfg.method === "put")
      return traVe(cfg, 200, { ...NV01, hoTen: "Đã sửa" });
    return traVe(cfg, 404, { status: 404, maLoi: "KHONG_TIM_THAY" });
  });
  ganBoChuyenDoi({ api: goi });
  return goi;
}

function goiTheo(goi: ReturnType<typeof vi.fn<BoChuyenDoi>>, method: string) {
  return goi.mock.calls.map((c) => c[0]).filter((c) => c.method === method);
}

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

function dongCua(tenDangNhap: string): HTMLElement {
  const dong = screen.getByText(tenDangNhap).closest("tr");
  if (dong === null) throw new Error(`Không có dòng ${tenDangNhap}`);
  return dong;
}

function o(form: ReturnType<typeof within>, nhan: RegExp): HTMLInputElement {
  const e = form.getByLabelText(nhan);
  if (!(e instanceof HTMLInputElement)) throw new Error("Không phải input");
  return e;
}

async function moFormTao() {
  await screen.findByText("nv01");
  fireEvent.click(screen.getByRole("button", { name: "Tạo tài khoản" }));
  return within(hop("Tạo tài khoản"));
}

async function moFormSua(tenDangNhap = "nv01") {
  await screen.findByText(tenDangNhap);
  fireEvent.click(
    within(dongCua(tenDangNhap)).getByRole("button", { name: "Sửa" }),
  );
  return within(hop("Sửa tài khoản nhân viên"));
}

function nhapTao(
  form: ReturnType<typeof within>,
  giaTri: {
    tenDangNhap?: string;
    matKhau?: string;
    hoTen?: string;
    maNV?: string;
    email?: string;
  },
) {
  const cacTruong: Array<[RegExp, string | undefined]> = [
    [/Tên đăng nhập/, giaTri.tenDangNhap],
    [/Mật khẩu/, giaTri.matKhau],
    [/Họ tên/, giaTri.hoTen],
    [/Mã nhân viên/, giaTri.maNV],
    [/Email/, giaTri.email],
  ];
  for (const [nhan, v] of cacTruong) {
    if (v !== undefined)
      fireEvent.change(o(form, nhan), { target: { value: v } });
  }
}

const HOP_LE = {
  tenDangNhap: " nv.moi ",
  matKhau: MAT_KHAU,
  hoTen: " Trần Thị Mới ",
  maNV: " NV09 ",
  email: "",
};

function hienThi() {
  return hienThiVoiNguCanh(<TaiKhoanNhanVienScreen />, {
    nguoiDung: QUAN_TRI_MAU,
  });
}

function khongConMatKhauTrongMutation(
  queryClient: ReturnType<typeof hienThi>["queryClient"],
) {
  return !queryClient
    .getMutationCache()
    .getAll()
    .some((m) => JSON.stringify(m.state.variables ?? null).includes(MAT_KHAU));
}

beforeEach(() => {
  vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "https://api.test");
  xoaPhien();
});

afterEach(() => {
  vi.unstubAllEnvs();
});

describe("TaiKhoanNhanVienScreen (SCR-QT-09)", () => {
  it("UI-Screens 7.9: bảng đủ cột, nhãn trạng thái, phòng, email thiếu; yêu cầu trang 1 cỡ 20", async () => {
    const goi = mayChu();
    hienThi();

    expect(await screen.findByText("nv01")).toBeTruthy();
    expect(
      screen.getAllByRole("columnheader").map((th) => th.textContent),
    ).toEqual([
      "Mã NV",
      "Tên đăng nhập",
      "Họ tên",
      "Email",
      "Trạng thái",
      "Phòng",
      "Thao tác",
    ]);
    expect(screen.getByText("Hoạt động")).toBeTruthy();
    expect(screen.getByText("Bị khóa")).toBeTruthy();
    expect(screen.getByText("Tạm khóa đăng nhập")).toBeTruthy();
    expect(screen.getByText("Phòng A1, Phòng B2")).toBeTruthy();
    expect(within(dongCua("nv02")).getByText("Chưa cấp phòng")).toBeTruthy();
    expect(within(dongCua("nv02")).getByText("—")).toBeTruthy();
    expect(goiTheo(goi, "get")[0]?.params).toEqual({ trang: 1, kichThuoc: 20 });
  });

  it("UI-Screens 7.9 (D23-L): mỗi dòng chỉ có Sửa; chưa có Khóa, Mở khóa, Cấp quyền phòng, Đặt lại mật khẩu", async () => {
    mayChu();
    hienThi();
    await screen.findByText("nv01");

    expect(screen.getAllByRole("button", { name: "Sửa" })).toHaveLength(3);
    expect(screen.queryByRole("button", { name: "Thao tác" })).toBeNull();
    for (const nhan of [
      "Khóa",
      "Mở khóa",
      "Cấp quyền phòng",
      "Đặt lại mật khẩu",
    ]) {
      expect(screen.queryByText(nhan)).toBeNull();
    }
  });

  it("UI-Screens 7.9: danh sách rỗng → Chưa có tài khoản nhân viên", async () => {
    mayChu({ get: (cfg) => traVe(cfg, 200, trangNhanVien([])) });
    hienThi();

    expect(await screen.findByText("Chưa có tài khoản nhân viên")).toBeTruthy();
  });

  it("P-02: nhiều trang → Sau tải trang 2 từ máy chủ", async () => {
    const goi = mayChu({
      get: (cfg) => traVe(cfg, 200, trangNhanVien([NV01], 45)),
    });
    hienThi();
    await screen.findByText("nv01");
    expect(screen.getByText(/Hiển thị 1–20 trên tổng 45/)).toBeTruthy();

    fireEvent.click(screen.getByRole("button", { name: "Sau" }));

    await waitFor(() =>
      expect(goiTheo(goi, "get").map((c) => c.params)).toContainEqual({
        trang: 2,
        kichThuoc: 20,
      }),
    );
  });

  it("UF-QT-03: Tạo tài khoản → một POST đúng payload (cắt khoảng trắng, email trống là null, mật khẩu giữ nguyên), báo thành công, tải lại danh sách", async () => {
    const goi = mayChu();
    const { queryClient } = hienThi();
    const form = await moFormTao();
    expect(form.getByText(/chưa có quyền phòng nào/)).toBeTruthy();

    nhapTao(form, HOP_LE);
    fireEvent.click(form.getByRole("button", { name: "Tạo" }));

    await waitFor(() => expect(goiTheo(goi, "post")).toHaveLength(1));
    expect(JSON.parse(String(goiTheo(goi, "post")[0]?.data))).toEqual({
      tenDangNhap: "nv.moi",
      matKhau: MAT_KHAU,
      hoTen: "Trần Thị Mới",
      maNV: "NV09",
      email: null,
    });
    expect(
      await screen.findByText("Đã tạo tài khoản nhân viên nv.moi"),
    ).toBeTruthy();
    expect(document.querySelector("dialog")).toBeNull();
    await waitFor(() => expect(goiTheo(goi, "get")).toHaveLength(2));
    await waitFor(() =>
      expect(queryClient.getMutationCache().getAll()).toHaveLength(0),
    );
    expect(document.body.textContent).not.toContain(MAT_KHAU);
  });

  it("UF-QT-03: có email → gửi email đã cắt khoảng trắng", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moFormTao();

    nhapTao(form, { ...HOP_LE, email: " nv.moi@truong.edu.vn " });
    fireEvent.click(form.getByRole("button", { name: "Tạo" }));

    await waitFor(() => expect(goiTheo(goi, "post")).toHaveLength(1));
    expect(JSON.parse(String(goiTheo(goi, "post")[0]?.data)).email).toBe(
      "nv.moi@truong.edu.vn",
    );
  });

  it("UI-Screens 7.9 E3: mật khẩu 7 ký tự → lỗi tại trường mật khẩu, không gửi", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moFormTao();

    nhapTao(form, { ...HOP_LE, matKhau: "1234567" });
    fireEvent.click(form.getByRole("button", { name: "Tạo" }));

    expect(await form.findByText("Mật khẩu tối thiểu 8 ký tự")).toBeTruthy();
    expect(goiTheo(goi, "post")).toHaveLength(0);
  });

  it("DS 9.1: thiếu trường bắt buộc → lỗi dưới từng trường, không gửi", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moFormTao();

    fireEvent.click(form.getByRole("button", { name: "Tạo" }));

    for (const chu of [
      "Nhập tên đăng nhập",
      "Nhập mật khẩu",
      "Nhập họ tên",
      "Nhập mã nhân viên",
    ]) {
      expect(await form.findByText(chu)).toBeTruthy();
    }
    expect(goiTheo(goi, "post")).toHaveLength(0);
  });

  it("UI-Screens 7.9 E1: TEN_DANG_NHAP_TRUNG → lỗi dưới tên đăng nhập, giữ dữ liệu khác, xóa mật khẩu và mutation", async () => {
    mayChu({
      post: (cfg) =>
        traVe(cfg, 409, { status: 409, maLoi: "TEN_DANG_NHAP_TRUNG" }),
    });
    const { queryClient } = hienThi();
    const form = await moFormTao();

    nhapTao(form, HOP_LE);
    fireEvent.click(form.getByRole("button", { name: "Tạo" }));

    expect(await form.findByText("Tên đăng nhập đã tồn tại")).toBeTruthy();
    expect(o(form, /Tên đăng nhập/).value).toBe(" nv.moi ");
    expect(o(form, /Họ tên/).value).toBe(" Trần Thị Mới ");
    expect(o(form, /Mã nhân viên/).value).toBe(" NV09 ");
    await waitFor(() => expect(o(form, /Mật khẩu/).value).toBe(""));
    expect(document.body.textContent).not.toContain(MAT_KHAU);
    await waitFor(() =>
      expect(khongConMatKhauTrongMutation(queryClient)).toBe(true),
    );
  });

  it("UI-Screens 7.9 E2: MA_NV_TRUNG → lỗi dưới mã nhân viên, giữ dữ liệu khác, xóa mật khẩu", async () => {
    mayChu({
      post: (cfg) => traVe(cfg, 409, { status: 409, maLoi: "MA_NV_TRUNG" }),
    });
    hienThi();
    const form = await moFormTao();

    nhapTao(form, HOP_LE);
    fireEvent.click(form.getByRole("button", { name: "Tạo" }));

    expect(await form.findByText("Mã nhân viên đã tồn tại")).toBeTruthy();
    expect(o(form, /Tên đăng nhập/).value).toBe(" nv.moi ");
    await waitFor(() => expect(o(form, /Mật khẩu/).value).toBe(""));
  });

  it("FA 3.11: DU_LIEU_KHONG_HOP_LE → lỗi gắn đúng trường, khóa lạ hiện ở đầu biểu mẫu, mật khẩu bị xóa nhưng lỗi giữ lại", async () => {
    mayChu({
      post: (cfg) =>
        traVe(cfg, 400, {
          status: 400,
          maLoi: "DU_LIEU_KHONG_HOP_LE",
          errors: {
            matKhau: ["Mật khẩu phải có tối thiểu 8 ký tự."],
            email: ["Email không đúng định dạng."],
            truongLa: ["Lỗi không gắn được trường."],
          },
        }),
    });
    const { queryClient } = hienThi();
    const form = await moFormTao();

    nhapTao(form, { ...HOP_LE, email: "khong-hop-le" });
    fireEvent.click(form.getByRole("button", { name: "Tạo" }));

    expect(await form.findByText("Email không đúng định dạng.")).toBeTruthy();
    expect(form.getByText("Lỗi không gắn được trường.")).toBeTruthy();
    await waitFor(() => expect(o(form, /Mật khẩu/).value).toBe(""));
    expect(form.getByText("Mật khẩu phải có tối thiểu 8 ký tự.")).toBeTruthy();
    await waitFor(() =>
      expect(khongConMatKhauTrongMutation(queryClient)).toBe(true),
    );
  });

  it("FA 3.11: mất kết nối khi tạo → Chưa xác định được kết quả, khóa Tạo, không gửi lại, mật khẩu đã xóa; Kiểm tra lại tải danh sách rồi mở khóa", async () => {
    const goi = mayChu({ post: (cfg) => matKetNoi(cfg) });
    hienThi();
    const form = await moFormTao();

    nhapTao(form, HOP_LE);
    fireEvent.click(form.getByRole("button", { name: "Tạo" }));

    expect(await form.findByText(/Chưa xác định được kết quả/)).toBeTruthy();
    const nutTao = () => form.getByRole("button", { name: "Tạo" });
    expect(nutTao()).toHaveProperty("disabled", true);
    expect(goiTheo(goi, "post")).toHaveLength(1);
    await waitFor(() => expect(o(form, /Mật khẩu/).value).toBe(""));
    expect(o(form, /Tên đăng nhập/).value).toBe(" nv.moi ");

    fireEvent.click(form.getByRole("button", { name: "Kiểm tra lại" }));

    await waitFor(() => expect(nutTao()).toHaveProperty("disabled", false));
    expect(goiTheo(goi, "get").length).toBeGreaterThanOrEqual(2);
    expect(goiTheo(goi, "post")).toHaveLength(1);
  });

  it("UI-Screens 7.9: Sửa → tên đăng nhập và mã NV chỉ đọc, họ tên và email điền sẵn", async () => {
    mayChu();
    hienThi();
    const form = await moFormSua();

    expect(o(form, /Tên đăng nhập/).value).toBe("nv01");
    expect(o(form, /Tên đăng nhập/).readOnly).toBe(true);
    expect(o(form, /Mã nhân viên/).value).toBe("NV01");
    expect(o(form, /Mã nhân viên/).readOnly).toBe(true);
    expect(o(form, /Họ tên/).value).toBe("Nguyễn Văn An");
    expect(o(form, /Email/).value).toBe("an@truong.edu.vn");
    expect(form.queryByLabelText(/Mật khẩu/)).toBeNull();
  });

  it("UI-Screens 7.9: Sửa → một PUT theo mã người dùng chỉ có họ tên và email (email trống là null), báo đã lưu", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moFormSua();

    fireEvent.change(o(form, /Họ tên/), { target: { value: " Họ Mới " } });
    fireEvent.change(o(form, /Email/), { target: { value: "" } });
    fireEvent.click(form.getByRole("button", { name: "Lưu" }));

    await waitFor(() => expect(goiTheo(goi, "put")).toHaveLength(1));
    expect(goiTheo(goi, "put")[0]?.url).toBe(`${DUONG}/${NV01.maNguoiDung}`);
    expect(JSON.parse(String(goiTheo(goi, "put")[0]?.data))).toEqual({
      hoTen: "Họ Mới",
      email: null,
    });
    expect(
      await screen.findByText("Đã lưu thông tin nhân viên nv01"),
    ).toBeTruthy();
    expect(document.querySelector("dialog")).toBeNull();
  });

  it("UI-Screens 7.9: Sửa với họ tên trống → lỗi dưới trường, không gửi", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moFormSua();

    fireEvent.change(o(form, /Họ tên/), { target: { value: "  " } });
    fireEvent.click(form.getByRole("button", { name: "Lưu" }));

    expect(await form.findByText("Nhập họ tên")).toBeTruthy();
    expect(goiTheo(goi, "put")).toHaveLength(0);
  });

  it("FA 4.8: 409 XUNG_DOT_CAP_NHAT khi sửa → tải lại, nạp giá trị mới nhất vào biểu mẫu, báo thay đổi", async () => {
    let soLanGet = 0;
    mayChu({
      get: (cfg) => {
        soLanGet += 1;
        return traVe(
          cfg,
          200,
          trangNhanVien(
            soLanGet === 1
              ? [NV01, NV02, NV03]
              : [{ ...NV01, hoTen: "Tên từ máy chủ" }, NV02, NV03],
          ),
        );
      },
      put: (cfg) =>
        traVe(cfg, 409, { status: 409, maLoi: "XUNG_DOT_CAP_NHAT" }),
    });
    hienThi();
    const form = await moFormSua();

    fireEvent.click(form.getByRole("button", { name: "Lưu" }));

    await waitFor(() => expect(o(form, /Họ tên/).value).toBe("Tên từ máy chủ"));
    expect(form.getByText(/Biểu mẫu đã nạp giá trị mới nhất/)).toBeTruthy();
  });

  it("FA 3.4: 404 KHONG_TIM_THAY khi sửa → đóng hộp, báo không tìm thấy, tải lại danh sách", async () => {
    const goi = mayChu({
      put: (cfg) => traVe(cfg, 404, { status: 404, maLoi: "KHONG_TIM_THAY" }),
    });
    hienThi();
    const form = await moFormSua();

    fireEvent.click(form.getByRole("button", { name: "Lưu" }));

    expect(await screen.findByText(/Không tìm thấy/)).toBeTruthy();
    expect(document.querySelector("dialog")).toBeNull();
    await waitFor(() =>
      expect(goiTheo(goi, "get").length).toBeGreaterThanOrEqual(2),
    );
  });

  it("FA 3.11: mất kết nối khi sửa → Chưa xác định được kết quả, khóa Lưu, không gửi lại", async () => {
    const goi = mayChu({ put: (cfg) => matKetNoi(cfg) });
    hienThi();
    const form = await moFormSua();

    fireEvent.click(form.getByRole("button", { name: "Lưu" }));

    expect(await form.findByText(/Chưa xác định được kết quả/)).toBeTruthy();
    expect(form.getByRole("button", { name: "Lưu" })).toHaveProperty(
      "disabled",
      true,
    );
    expect(goiTheo(goi, "put")).toHaveLength(1);
  });
});
