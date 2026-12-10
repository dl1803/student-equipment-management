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
const PHONG_C3 = {
  maPhong: "019c0000-0000-7000-8000-00000000b003",
  tenPhong: "Phòng C3",
  coSo: "Cơ sở 1",
};
const DUONG_PHONG = "/quan-tri/phong-thiet-bi";

/** Mục menu "Thao tác" theo trạng thái tài khoản (UI-Screens 7.9); Khóa (hủy bỏ) đặt cuối. */
const MUC_THEO_TRANG_THAI: Array<[string, string, string[]]> = [
  ["nv01", "Hoạt động", ["Sửa", "Cấp quyền phòng", "Đặt lại mật khẩu", "Khóa"]],
  [
    "nv02",
    "Bị khóa",
    ["Sửa", "Cấp quyền phòng", "Mở khóa", "Đặt lại mật khẩu"],
  ],
  [
    "nv03",
    "Tạm khóa đăng nhập",
    ["Sửa", "Cấp quyền phòng", "Mở khóa", "Đặt lại mật khẩu", "Khóa"],
  ],
];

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

function trangPhong() {
  const danhSach = [PHONG_A1, PHONG_B2, PHONG_C3];
  return { tongSo: danhSach.length, trang: 1, kichThuoc: 100, danhSach };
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
    if (cfg.method === "get" && url === DUONG_PHONG)
      return traVe(cfg, 200, trangPhong());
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

/** Hành động ở dòng gom vào menu Thao tác (ĐX-DS-14): mở menu rồi chọn mục. */
function chonHanhDong(tenDangNhap: string, nhan: string) {
  fireEvent.click(
    within(dongCua(tenDangNhap)).getByRole("button", { name: "Thao tác" }),
  );
  fireEvent.click(screen.getByRole("menuitem", { name: nhan }));
}

async function moFormSua(tenDangNhap = "nv01") {
  await screen.findByText(tenDangNhap);
  chonHanhDong(tenDangNhap, "Sửa");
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

  it.each(MUC_THEO_TRANG_THAI)(
    "UI-Screens 7.9: tài khoản %s (%s) → menu Thao tác có đúng hành động theo trạng thái",
    async (tenDangNhap, _trangThai, dsMucKyVong) => {
      mayChu();
      hienThi();
      await screen.findByText(tenDangNhap);

      fireEvent.click(
        within(dongCua(tenDangNhap)).getByRole("button", { name: "Thao tác" }),
      );

      expect(
        screen.getAllByRole("menuitem").map((muc) => muc.textContent),
      ).toEqual(dsMucKyVong);
      expect(screen.queryByRole("button", { name: "Sửa" })).toBeNull();
    },
  );

  it("UI-Screens 7.9 E5: màn hình không có xóa tài khoản và không có thao tác quyền mượn của SV", async () => {
    mayChu();
    hienThi();
    await screen.findByText("nv01");

    expect(screen.queryByText(/Xóa/)).toBeNull();
    expect(screen.queryByText(/quyền mượn/i)).toBeNull();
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

// ---------- D24-L: Khóa, Mở khóa, Cấp quyền phòng (fixture; tích hợp thật thuộc D25-L) ----------

function duongNv(nv: NhanVien, hau: string) {
  return `${DUONG}/${nv.maNguoiDung}/${hau}`;
}

/** Đợi hộp xuất hiện (hộp mở bằng useEffect/handleSubmit nên có thể sau một nhịp). */
async function hopSau(tieuDe: string) {
  return within(await waitFor(() => hop(tieuDe)));
}

describe("TaiKhoanNhanVienScreen — Khóa và Mở khóa (D24-L)", () => {
  it("UF-QT-03: Khóa → hộp xác nhận nêu token còn hạn bị từ chối; Hủy không gọi API", async () => {
    const goi = mayChu();
    hienThi();
    await screen.findByText("nv01");

    chonHanhDong("nv01", "Khóa");
    const hopKhoa = await hopSau("Khóa tài khoản");
    expect(hopKhoa.getByText(/Token còn hạn/)).toBeTruthy();
    fireEvent.click(hopKhoa.getByRole("button", { name: "Hủy" }));

    expect(document.querySelector("dialog")).toBeNull();
    expect(goiTheo(goi, "post")).toHaveLength(0);
  });

  it("UF-QT-03: Khóa → một POST .../khoa không body, báo đã khóa, tải lại danh sách", async () => {
    const goi = mayChu({
      post: (cfg) =>
        cfg.url === duongNv(NV01, "khoa")
          ? traVe(cfg, 200, { ...NV01, trangThaiKhoa: "BI_KHOA" })
          : undefined,
    });
    hienThi();
    await screen.findByText("nv01");

    chonHanhDong("nv01", "Khóa");
    const hopKhoa = await hopSau("Khóa tài khoản");
    fireEvent.click(hopKhoa.getByRole("button", { name: "Khóa" }));

    await waitFor(() => expect(goiTheo(goi, "post")).toHaveLength(1));
    expect(goiTheo(goi, "post")[0]?.data).toBeUndefined();
    expect(
      await screen.findByText("Đã khóa tài khoản nhân viên nv01"),
    ).toBeTruthy();
    expect(document.querySelector("dialog")).toBeNull();
    await waitFor(() => expect(goiTheo(goi, "get")).toHaveLength(2));
  });

  for (const nv of [NV02, NV03]) {
    it(`UF-QT-03: Mở khóa ${nv.tenDangNhap} (${nv.trangThaiKhoa}) → một POST .../mo-khoa không body, báo đã mở khóa`, async () => {
      const goi = mayChu({
        post: (cfg) =>
          cfg.url === duongNv(nv, "mo-khoa")
            ? traVe(cfg, 200, { ...nv, trangThaiKhoa: "HOAT_DONG" })
            : undefined,
      });
      hienThi();
      await screen.findByText(nv.tenDangNhap);

      chonHanhDong(nv.tenDangNhap, "Mở khóa");
      const hopMoKhoa = await hopSau("Mở khóa tài khoản");
      expect(hopMoKhoa.getByText(/trở lại Hoạt động/)).toBeTruthy();
      fireEvent.click(hopMoKhoa.getByRole("button", { name: "Mở khóa" }));

      await waitFor(() => expect(goiTheo(goi, "post")).toHaveLength(1));
      expect(goiTheo(goi, "post")[0]?.data).toBeUndefined();
      expect(
        await screen.findByText(
          `Đã mở khóa tài khoản nhân viên ${nv.tenDangNhap}`,
        ),
      ).toBeTruthy();
      expect(document.querySelector("dialog")).toBeNull();
    });
  }

  it("UI-Screens 7.9 E4: 409 TRANG_THAI_KHONG_HOP_LE khi khóa → đóng hộp, báo trạng thái đã đổi, tải lại, không tự thử lại", async () => {
    const goi = mayChu({
      post: (cfg) =>
        traVe(cfg, 409, { status: 409, maLoi: "TRANG_THAI_KHONG_HOP_LE" }),
    });
    hienThi();
    await screen.findByText("nv01");

    chonHanhDong("nv01", "Khóa");
    fireEvent.click(
      (await hopSau("Khóa tài khoản")).getByRole("button", { name: "Khóa" }),
    );

    expect(
      await screen.findByText(/Trạng thái tài khoản vừa được thay đổi/),
    ).toBeTruthy();
    expect(document.querySelector("dialog")).toBeNull();
    await waitFor(() =>
      expect(goiTheo(goi, "get").length).toBeGreaterThanOrEqual(2),
    );
    expect(goiTheo(goi, "post")).toHaveLength(1);
  });

  it("UI-Screens 7.9 E4: 409 XUNG_DOT_CAP_NHAT khi mở khóa → cùng cách xử lý, không tự thử lại", async () => {
    const goi = mayChu({
      post: (cfg) =>
        traVe(cfg, 409, { status: 409, maLoi: "XUNG_DOT_CAP_NHAT" }),
    });
    hienThi();
    await screen.findByText("nv02");

    chonHanhDong("nv02", "Mở khóa");
    fireEvent.click(
      (await hopSau("Mở khóa tài khoản")).getByRole("button", {
        name: "Mở khóa",
      }),
    );

    expect(
      await screen.findByText(/Trạng thái tài khoản vừa được thay đổi/),
    ).toBeTruthy();
    expect(document.querySelector("dialog")).toBeNull();
    expect(goiTheo(goi, "post")).toHaveLength(1);
  });

  it("FA 3.4: 404 KHONG_TIM_THAY khi khóa → đóng hộp, báo không tìm thấy, tải lại danh sách", async () => {
    const goi = mayChu({
      post: (cfg) => traVe(cfg, 404, { status: 404, maLoi: "KHONG_TIM_THAY" }),
    });
    hienThi();
    await screen.findByText("nv01");

    chonHanhDong("nv01", "Khóa");
    fireEvent.click(
      (await hopSau("Khóa tài khoản")).getByRole("button", { name: "Khóa" }),
    );

    expect(await screen.findByText(/Không tìm thấy/)).toBeTruthy();
    expect(document.querySelector("dialog")).toBeNull();
    await waitFor(() =>
      expect(goiTheo(goi, "get").length).toBeGreaterThanOrEqual(2),
    );
  });

  it("DS 9.4: 403 KHONG_DU_QUYEN khi khóa (vai trò hoặc quyền sai) → báo không có quyền trong hộp, hộp vẫn mở", async () => {
    mayChu({
      post: (cfg) => traVe(cfg, 403, { status: 403, maLoi: "KHONG_DU_QUYEN" }),
    });
    hienThi();
    await screen.findByText("nv01");

    chonHanhDong("nv01", "Khóa");
    const hopKhoa = await hopSau("Khóa tài khoản");
    fireEvent.click(hopKhoa.getByRole("button", { name: "Khóa" }));

    expect(
      await hopKhoa.findByText("Bạn không có quyền thực hiện thao tác này"),
    ).toBeTruthy();
    expect(hopMo("Khóa tài khoản")).toBeDefined();
  });

  it("FA 3.11: mất kết nối khi khóa → Chưa xác định được kết quả, bấm lại không gửi lại; Kiểm tra lại tải danh sách rồi đóng hộp", async () => {
    const goi = mayChu({ post: (cfg) => matKetNoi(cfg) });
    hienThi();
    await screen.findByText("nv01");

    chonHanhDong("nv01", "Khóa");
    const hopKhoa = await hopSau("Khóa tài khoản");
    fireEvent.click(hopKhoa.getByRole("button", { name: "Khóa" }));

    expect(await hopKhoa.findByText(/Chưa xác định được kết quả/)).toBeTruthy();
    fireEvent.click(hopKhoa.getByRole("button", { name: "Khóa" }));
    expect(goiTheo(goi, "post")).toHaveLength(1);

    fireEvent.click(hopKhoa.getByRole("button", { name: "Kiểm tra lại" }));

    await waitFor(() => expect(document.querySelector("dialog")).toBeNull());
    expect(goiTheo(goi, "get").length).toBeGreaterThanOrEqual(2);
    expect(goiTheo(goi, "post")).toHaveLength(1);
  });
});

async function moQuyenPhong(tenDangNhap = "nv01") {
  await screen.findByText(tenDangNhap);
  chonHanhDong(tenDangNhap, "Cấp quyền phòng");
  return hopSau("Cấp quyền phòng");
}

const oPhong = (form: ReturnType<typeof within>) =>
  form.getByRole("combobox", { name: /Phòng được cấp quyền/ });

/** Ô chọn bị vô hiệu trong lúc tải nguồn phòng; đợi tải xong. */
async function doiNguonPhong(form: ReturnType<typeof within>) {
  await waitFor(() => expect(oPhong(form)).toHaveProperty("disabled", false));
}

describe("TaiKhoanNhanVienScreen — Cấp quyền phòng (D24-L)", () => {
  it("UI-Screens 7.9: nạp đủ phòng (cỡ trang 100), ô hiện số phòng đang được cấp, mục có cơ sở và trạng thái chọn", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moQuyenPhong();
    await doiNguonPhong(form);

    expect(oPhong(form).textContent).toContain("2 phòng đã chọn");
    expect(
      goiTheo(goi, "get").find((c) => c.url === DUONG_PHONG)?.params,
    ).toEqual({ trang: 1, kichThuoc: 100 });
    fireEvent.click(oPhong(form));
    expect(
      form
        .getByRole("option", { name: "Phòng A1" })
        .getAttribute("aria-selected"),
    ).toBe("true");
    expect(
      form
        .getByRole("option", { name: "Phòng C3" })
        .getAttribute("aria-selected"),
    ).toBe("false");
    expect(form.getByText("Cơ sở 2")).toBeTruthy();
  });

  it("UF-QT-03: thêm phòng → Lưu mở hộp xác nhận nêu thay thế toàn bộ → một PUT .../quyen-phong có đủ phòng, báo thành công, tải lại", async () => {
    const goi = mayChu({
      put: (cfg) =>
        cfg.url === duongNv(NV01, "quyen-phong")
          ? traVe(cfg, 200, {
              ...NV01,
              dsPhong: [PHONG_A1, PHONG_B2, PHONG_C3],
            })
          : undefined,
    });
    hienThi();
    const form = await moQuyenPhong();
    await doiNguonPhong(form);

    fireEvent.click(oPhong(form));
    fireEvent.click(form.getByRole("option", { name: "Phòng C3" }));
    fireEvent.click(form.getByRole("button", { name: "Lưu" }));

    const xacNhan = await hopSau("Lưu quyền phòng");
    expect(xacNhan.getByText(/thay thế toàn bộ danh sách phòng/)).toBeTruthy();
    expect(xacNhan.getByText("Phòng A1, Phòng B2, Phòng C3")).toBeTruthy();
    expect(goiTheo(goi, "put")).toHaveLength(0);
    fireEvent.click(xacNhan.getByRole("button", { name: "Lưu quyền phòng" }));

    await waitFor(() => expect(goiTheo(goi, "put")).toHaveLength(1));
    expect(goiTheo(goi, "put")[0]?.url).toBe(duongNv(NV01, "quyen-phong"));
    expect(JSON.parse(String(goiTheo(goi, "put")[0]?.data))).toEqual({
      dsMaPhong: [PHONG_A1.maPhong, PHONG_B2.maPhong, PHONG_C3.maPhong],
    });
    expect(
      await screen.findByText("Đã cập nhật quyền phòng của nhân viên nv01"),
    ).toBeTruthy();
    expect(document.querySelector("dialog")).toBeNull();
    await waitFor(() =>
      expect(goiTheo(goi, "get").length).toBeGreaterThanOrEqual(3),
    );
  });

  it("UF-QT-03: bỏ chọn hết phòng → hộp xác nhận nêu không còn thấy phòng nào → PUT dsMaPhong rỗng", async () => {
    const goi = mayChu({
      put: (cfg) => traVe(cfg, 200, { ...NV01, dsPhong: [] }),
    });
    hienThi();
    const form = await moQuyenPhong();
    await doiNguonPhong(form);

    fireEvent.click(oPhong(form));
    fireEvent.click(form.getByRole("option", { name: "Phòng A1" }));
    fireEvent.click(form.getByRole("option", { name: "Phòng B2" }));
    fireEvent.click(form.getByRole("button", { name: "Lưu" }));

    const xacNhan = await hopSau("Lưu quyền phòng");
    expect(xacNhan.getByText(/không còn thấy phòng nào/)).toBeTruthy();
    expect(xacNhan.getByText("Chưa cấp phòng")).toBeTruthy();
    fireEvent.click(xacNhan.getByRole("button", { name: "Lưu quyền phòng" }));

    await waitFor(() => expect(goiTheo(goi, "put")).toHaveLength(1));
    expect(JSON.parse(String(goiTheo(goi, "put")[0]?.data))).toEqual({
      dsMaPhong: [],
    });
  });

  it("ĐX-UF-05: Hủy ở hộp xác nhận → không gọi API, biểu mẫu vẫn mở và giữ lựa chọn", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moQuyenPhong();
    await doiNguonPhong(form);

    fireEvent.click(form.getByRole("button", { name: "Lưu" }));
    const xacNhan = await hopSau("Lưu quyền phòng");
    fireEvent.click(xacNhan.getByRole("button", { name: "Hủy" }));

    await waitFor(() => expect(hopMo("Lưu quyền phòng")).toBeUndefined());
    expect(hopMo("Cấp quyền phòng")).toBeDefined();
    expect(oPhong(form).textContent).toContain("2 phòng đã chọn");
    expect(goiTheo(goi, "put")).toHaveLength(0);
  });

  it("FA 4.8: 409 XUNG_DOT_CAP_NHAT → đóng hộp xác nhận, tải lại, nạp phòng mới nhất vào ô chọn, báo thay đổi", async () => {
    let soLanGetDanhSach = 0;
    const goi = mayChu({
      get: (cfg) => {
        if (cfg.url === DUONG_PHONG) return traVe(cfg, 200, trangPhong());
        soLanGetDanhSach += 1;
        return traVe(
          cfg,
          200,
          trangNhanVien(
            soLanGetDanhSach === 1
              ? [NV01, NV02, NV03]
              : [{ ...NV01, dsPhong: [PHONG_A1] }, NV02, NV03],
          ),
        );
      },
      put: (cfg) =>
        traVe(cfg, 409, { status: 409, maLoi: "XUNG_DOT_CAP_NHAT" }),
    });
    hienThi();
    const form = await moQuyenPhong();
    await doiNguonPhong(form);

    fireEvent.click(form.getByRole("button", { name: "Lưu" }));
    fireEvent.click(
      (await hopSau("Lưu quyền phòng")).getByRole("button", {
        name: "Lưu quyền phòng",
      }),
    );

    await waitFor(() =>
      expect(oPhong(form).textContent).toContain("1 phòng đã chọn"),
    );
    expect(form.getByText(/đã nạp giá trị mới nhất/)).toBeTruthy();
    expect(hopMo("Lưu quyền phòng")).toBeUndefined();
    expect(goiTheo(goi, "put")).toHaveLength(1);
  });

  it("FA 3.4: 404 KHONG_TIM_THAY khi lưu quyền phòng → đóng hộp, báo không tìm thấy, tải lại danh sách", async () => {
    const goi = mayChu({
      put: (cfg) => traVe(cfg, 404, { status: 404, maLoi: "KHONG_TIM_THAY" }),
    });
    hienThi();
    const form = await moQuyenPhong();
    await doiNguonPhong(form);

    fireEvent.click(form.getByRole("button", { name: "Lưu" }));
    fireEvent.click(
      (await hopSau("Lưu quyền phòng")).getByRole("button", {
        name: "Lưu quyền phòng",
      }),
    );

    expect(await screen.findByText(/Không tìm thấy/)).toBeTruthy();
    expect(document.querySelector("dialog")).toBeNull();
    await waitFor(() =>
      expect(goiTheo(goi, "get").length).toBeGreaterThanOrEqual(3),
    );
  });

  it("DS 9.4: 403 KHONG_DU_QUYEN khi lưu quyền phòng → báo không có quyền ở biểu mẫu, hộp xác nhận đóng", async () => {
    mayChu({
      put: (cfg) => traVe(cfg, 403, { status: 403, maLoi: "KHONG_DU_QUYEN" }),
    });
    hienThi();
    const form = await moQuyenPhong();
    await doiNguonPhong(form);

    fireEvent.click(form.getByRole("button", { name: "Lưu" }));
    fireEvent.click(
      (await hopSau("Lưu quyền phòng")).getByRole("button", {
        name: "Lưu quyền phòng",
      }),
    );

    expect(
      await form.findByText("Bạn không có quyền thực hiện thao tác này"),
    ).toBeTruthy();
    await waitFor(() => expect(hopMo("Lưu quyền phòng")).toBeUndefined());
  });

  it("FA 3.11: mất kết nối khi lưu quyền phòng → Chưa xác định được kết quả, khóa Lưu, không gửi lại; Kiểm tra lại mở khóa", async () => {
    const goi = mayChu({ put: (cfg) => matKetNoi(cfg) });
    hienThi();
    const form = await moQuyenPhong();
    await doiNguonPhong(form);

    fireEvent.click(form.getByRole("button", { name: "Lưu" }));
    fireEvent.click(
      (await hopSau("Lưu quyền phòng")).getByRole("button", {
        name: "Lưu quyền phòng",
      }),
    );

    expect(await form.findByText(/Chưa xác định được kết quả/)).toBeTruthy();
    const nutLuu = () => form.getByRole("button", { name: "Lưu" });
    expect(nutLuu()).toHaveProperty("disabled", true);
    expect(goiTheo(goi, "put")).toHaveLength(1);
    await waitFor(() => expect(hopMo("Lưu quyền phòng")).toBeUndefined());

    fireEvent.click(form.getByRole("button", { name: "Kiểm tra lại" }));

    await waitFor(() => expect(nutLuu()).toHaveProperty("disabled", false));
    expect(goiTheo(goi, "put")).toHaveLength(1);
  });

  it("DS CMP-06: nguồn phòng tải lỗi → hiện Thử lại, vẫn giữ các phòng đang được cấp, Lưu không mất quyền", async () => {
    mayChu({
      get: (cfg) =>
        cfg.url === DUONG_PHONG ? traVe(cfg, 500, { status: 500 }) : undefined,
    });
    hienThi();
    const form = await moQuyenPhong();

    expect(await form.findByRole("button", { name: "Thử lại" })).toBeTruthy();
    expect(oPhong(form).textContent).toContain("2 phòng đã chọn");
    expect(form.getByRole("button", { name: "Lưu" })).toHaveProperty(
      "disabled",
      false,
    );
  });
});

const MAT_KHAU_MOI = "mk-moi-9876543";

async function moDatLai(tenDangNhap = "nv01") {
  await screen.findByText(tenDangNhap);
  chonHanhDong(tenDangNhap, "Đặt lại mật khẩu");
  return hopSau("Đặt lại mật khẩu nhân viên");
}

const oMatKhauMoi = (form: ReturnType<typeof within>) =>
  o(form, /Mật khẩu mới/);

function khongConChuoiTrongMutation(
  queryClient: ReturnType<typeof hienThi>["queryClient"],
  chuoi: string,
) {
  return !queryClient
    .getMutationCache()
    .getAll()
    .some((m) => JSON.stringify(m.state.variables ?? null).includes(chuoi));
}

/** Nhập mật khẩu mới, bấm Đặt lại ở biểu mẫu, rồi trả hộp xác nhận. */
async function datLaiToiXacNhan(form: ReturnType<typeof within>) {
  fireEvent.change(oMatKhauMoi(form), { target: { value: MAT_KHAU_MOI } });
  fireEvent.click(form.getByRole("button", { name: "Đặt lại" }));
  return hopSau("Đặt lại mật khẩu");
}

describe("TaiKhoanNhanVienScreen — Đặt lại mật khẩu (D24-L)", () => {
  it("UI-Screens 7.9: để trống hoặc dưới 8 ký tự → lỗi tại trường, không mở hộp xác nhận, không gửi", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moDatLai();

    fireEvent.click(form.getByRole("button", { name: "Đặt lại" }));
    expect(await form.findByText("Nhập mật khẩu mới")).toBeTruthy();

    fireEvent.change(oMatKhauMoi(form), { target: { value: "1234567" } });
    fireEvent.click(form.getByRole("button", { name: "Đặt lại" }));
    expect(await form.findByText("Mật khẩu tối thiểu 8 ký tự")).toBeTruthy();

    expect(hopMo("Đặt lại mật khẩu")).toBeUndefined();
    expect(goiTheo(goi, "post")).toHaveLength(0);
  });

  it("UF-QT-03: Đặt lại → hộp xác nhận nêu hệ quả, không hiện mật khẩu → một POST .../dat-lai-mat-khau đúng payload, báo thành công, dọn mật khẩu", async () => {
    const goi = mayChu({
      post: (cfg) =>
        cfg.url === duongNv(NV01, "dat-lai-mat-khau")
          ? traVe(cfg, 204)
          : undefined,
    });
    const { queryClient } = hienThi();
    const form = await moDatLai();

    const xacNhan = await datLaiToiXacNhan(form);
    expect(xacNhan.getByText(/dùng mật khẩu mới để đăng nhập/)).toBeTruthy();
    expect(document.body.textContent).not.toContain(MAT_KHAU_MOI);
    expect(goiTheo(goi, "post")).toHaveLength(0);
    fireEvent.click(xacNhan.getByRole("button", { name: "Đặt lại mật khẩu" }));

    await waitFor(() => expect(goiTheo(goi, "post")).toHaveLength(1));
    expect(goiTheo(goi, "post")[0]?.url).toBe(
      duongNv(NV01, "dat-lai-mat-khau"),
    );
    expect(JSON.parse(String(goiTheo(goi, "post")[0]?.data))).toEqual({
      matKhauMoi: MAT_KHAU_MOI,
    });
    expect(
      await screen.findByText("Đã đặt lại mật khẩu cho nhân viên nv01"),
    ).toBeTruthy();
    expect(document.querySelector("dialog")).toBeNull();
    await waitFor(() =>
      expect(queryClient.getMutationCache().getAll()).toHaveLength(0),
    );
    expect(document.body.textContent).not.toContain(MAT_KHAU_MOI);
  });

  it("ĐX-UF-05: Hủy ở hộp xác nhận → không gọi API, biểu mẫu vẫn mở và giữ mật khẩu đã nhập", async () => {
    const goi = mayChu();
    hienThi();
    const form = await moDatLai();

    const xacNhan = await datLaiToiXacNhan(form);
    fireEvent.click(xacNhan.getByRole("button", { name: "Hủy" }));

    await waitFor(() => expect(hopMo("Đặt lại mật khẩu")).toBeUndefined());
    expect(hopMo("Đặt lại mật khẩu nhân viên")).toBeDefined();
    expect(oMatKhauMoi(form).value).toBe(MAT_KHAU_MOI);
    expect(goiTheo(goi, "post")).toHaveLength(0);
  });

  it("FA 3.11: DU_LIEU_KHONG_HOP_LE → lỗi gắn đúng trường, khóa lạ hiện ở đầu biểu mẫu, mật khẩu bị xóa nhưng lỗi giữ lại, mutation sạch", async () => {
    mayChu({
      post: (cfg) =>
        traVe(cfg, 400, {
          status: 400,
          maLoi: "DU_LIEU_KHONG_HOP_LE",
          errors: {
            matKhauMoi: ["Mật khẩu quá yếu."],
            truongLa: ["Lỗi không gắn được trường."],
          },
        }),
    });
    const { queryClient } = hienThi();
    const form = await moDatLai();

    const xacNhan = await datLaiToiXacNhan(form);
    fireEvent.click(xacNhan.getByRole("button", { name: "Đặt lại mật khẩu" }));

    expect(await form.findByText("Mật khẩu quá yếu.")).toBeTruthy();
    expect(form.getByText("Lỗi không gắn được trường.")).toBeTruthy();
    await waitFor(() => expect(oMatKhauMoi(form).value).toBe(""));
    expect(form.getByText("Mật khẩu quá yếu.")).toBeTruthy();
    expect(hopMo("Đặt lại mật khẩu")).toBeUndefined();
    expect(document.body.textContent).not.toContain(MAT_KHAU_MOI);
    await waitFor(() =>
      expect(khongConChuoiTrongMutation(queryClient, MAT_KHAU_MOI)).toBe(true),
    );
  });

  it("FA 3.4: 404 KHONG_TIM_THAY khi đặt lại → đóng hộp, báo không tìm thấy, tải lại danh sách", async () => {
    const goi = mayChu({
      post: (cfg) => traVe(cfg, 404, { status: 404, maLoi: "KHONG_TIM_THAY" }),
    });
    hienThi();
    const form = await moDatLai();

    const xacNhan = await datLaiToiXacNhan(form);
    fireEvent.click(xacNhan.getByRole("button", { name: "Đặt lại mật khẩu" }));

    expect(await screen.findByText(/Không tìm thấy/)).toBeTruthy();
    expect(document.querySelector("dialog")).toBeNull();
    await waitFor(() =>
      expect(goiTheo(goi, "get").length).toBeGreaterThanOrEqual(2),
    );
  });

  it("DS 9.4: 403 KHONG_DU_QUYEN khi đặt lại → báo không có quyền ở biểu mẫu, mật khẩu bị xóa", async () => {
    mayChu({
      post: (cfg) => traVe(cfg, 403, { status: 403, maLoi: "KHONG_DU_QUYEN" }),
    });
    const { queryClient } = hienThi();
    const form = await moDatLai();

    const xacNhan = await datLaiToiXacNhan(form);
    fireEvent.click(xacNhan.getByRole("button", { name: "Đặt lại mật khẩu" }));

    expect(
      await form.findByText("Bạn không có quyền thực hiện thao tác này"),
    ).toBeTruthy();
    await waitFor(() => expect(oMatKhauMoi(form).value).toBe(""));
    await waitFor(() =>
      expect(khongConChuoiTrongMutation(queryClient, MAT_KHAU_MOI)).toBe(true),
    );
  });

  it("FA 3.11: mất kết nối khi đặt lại → Chưa xác định được kết quả, khóa Đặt lại, không gửi lại, mật khẩu đã xóa; Kiểm tra lại tải danh sách rồi mở khóa", async () => {
    const goi = mayChu({ post: (cfg) => matKetNoi(cfg) });
    const { queryClient } = hienThi();
    const form = await moDatLai();

    const xacNhan = await datLaiToiXacNhan(form);
    fireEvent.click(xacNhan.getByRole("button", { name: "Đặt lại mật khẩu" }));

    expect(await form.findByText(/Chưa xác định được kết quả/)).toBeTruthy();
    const nutDatLai = () => form.getByRole("button", { name: "Đặt lại" });
    expect(nutDatLai()).toHaveProperty("disabled", true);
    expect(goiTheo(goi, "post")).toHaveLength(1);
    await waitFor(() => expect(oMatKhauMoi(form).value).toBe(""));
    await waitFor(() =>
      expect(khongConChuoiTrongMutation(queryClient, MAT_KHAU_MOI)).toBe(true),
    );
    expect(document.body.textContent).not.toContain(MAT_KHAU_MOI);

    fireEvent.click(form.getByRole("button", { name: "Kiểm tra lại" }));

    await waitFor(() => expect(nutDatLai()).toHaveProperty("disabled", false));
    expect(goiTheo(goi, "get").length).toBeGreaterThanOrEqual(2);
    expect(goiTheo(goi, "post")).toHaveLength(1);
  });
});
