// @vitest-environment jsdom
// SCR-NV-14 Bảo trì và sửa chữa bằng fixture HTTP (D24-T).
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
  BaoTriSuaChua,
  ThietBiChoTiepNhanSuaChua,
  ThietBiDenHanBaoTri,
} from "@/shared/api/types";
import {
  hienThiVoiNguCanh,
  NHAN_VIEN_MAU,
} from "@/shared/testing/nguCanhKiemThu";
import { BaoTriScreen } from "./BaoTriScreen";

vi.mock("next/navigation", () => ({
  useRouter: () => ({ push: vi.fn(), replace: vi.fn() }),
  usePathname: () => "/nv/bao-tri",
  useSearchParams: () => new URLSearchParams(),
}));

const URL_DEN_HAN = "/quay/bao-tri/den-han";
const URL_CHO = "/quay/bao-tri/cho-tiep-nhan-sua-chua";
const URL_LAP = "/quay/bao-tri";
const MA_PHONG = NHAN_VIEN_MAU.dsPhong[0]?.maPhong ?? "";
const MA_BT = "019c0000-0000-7000-8000-0000000000b1";

function tbDenHan(
  ma: string,
  tinhTrang: ThietBiDenHanBaoTri["tinhTrang"],
): ThietBiDenHanBaoTri {
  return {
    maThietBi: ma,
    tenThietBi: "Laptop Dell 5420",
    maLoai: "019c0000-0000-7000-8000-00000000c001",
    tenLoai: "Laptop",
    maPhong: MA_PHONG,
    tenPhong: "Phòng thiết bị A1",
    tinhTrang,
    ngayDenHan: "2026-12-01",
  };
}
const LT_002_DANG_MUON = tbDenHan("LT-002", "DANG_DUOC_MUON");
const DEN_HAN = [tbDenHan("LT-001", "SAN_SANG"), LT_002_DANG_MUON];
const CHO: ThietBiChoTiepNhanSuaChua[] = [
  {
    maThietBi: "MC-001",
    tenThietBi: "Máy chiếu Epson",
    maPhong: MA_PHONG,
    tenPhong: "Phòng thiết bị A1",
    maPhieuMuon: "PM-261120-000003",
  },
];

function banGhi(thayDoi: Partial<BaoTriSuaChua> = {}): BaoTriSuaChua {
  return {
    maBaoTri: MA_BT,
    maThietBi: "LT-001",
    tenThietBi: "Laptop Dell 5420",
    maNVThucHien: "019c0000-0000-7000-8000-0000000000aa",
    maPhieuMuon: null,
    loaiThucHien: "BAO_TRI_DINH_KY",
    ngayLap: "2026-12-07T02:00:00Z",
    noiDungThucHien: null,
    ketQua: null,
    ngayHoanThanh: null,
    ...thayDoi,
  };
}

const trang = <T,>(ds: T[]) => ({
  tongSo: ds.length,
  trang: 1,
  kichThuoc: 20,
  danhSach: ds,
});

function mayChu(
  g: {
    denHanLan?: ThietBiDenHanBaoTri[][];
    /** Ghi đè phản hồi tab Đến hạn theo lần gọi (tính từ 0). */
    denHan?: (cfg: CauHinhYeuCau, lan: number) => Promise<PhanHoiHttp>;
    lap?: (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp>;
    hoanThanh?: (cfg: CauHinhYeuCau) => Promise<PhanHoiHttp>;
  } = {},
) {
  const denHanLan = g.denHanLan ?? [DEN_HAN];
  let lan = 0;
  const goi = vi.fn<BoChuyenDoi>((cfg) => {
    if (cfg.url === URL_DEN_HAN && g.denHan !== undefined) {
      lan += 1;
      return g.denHan(cfg, lan - 1);
    }
    if (cfg.url === URL_DEN_HAN) {
      const ds = denHanLan[Math.min(lan, denHanLan.length - 1)] ?? [];
      lan += 1;
      return traVe(cfg, 200, trang(ds));
    }
    if (cfg.url === URL_CHO) return traVe(cfg, 200, trang(CHO));
    if (cfg.url === URL_LAP && cfg.method === "post") {
      const than = JSON.parse(String(cfg.data)) as {
        maThietBi: string;
        loaiThucHien: BaoTriSuaChua["loaiThucHien"];
        maPhieuMuon?: string | null;
      };
      return (
        g.lap?.(cfg) ??
        traVe(
          cfg,
          201,
          banGhi({
            maThietBi: than.maThietBi,
            loaiThucHien: than.loaiThucHien,
            maPhieuMuon: than.maPhieuMuon ?? null,
          }),
        )
      );
    }
    if (cfg.url === `${URL_LAP}/${MA_BT}/hoan-thanh`) {
      const than = JSON.parse(String(cfg.data)) as {
        ketQua: BaoTriSuaChua["ketQua"];
      };
      return (
        g.hoanThanh?.(cfg) ?? traVe(cfg, 200, banGhi({ ketQua: than.ketQua }))
      );
    }
    return traVe(cfg, 404, { status: 404, maLoi: "KHONG_TIM_THAY" });
  });
  ganBoChuyenDoi({ api: goi });
  return goi;
}

const goiTheo = (goi: ReturnType<typeof mayChu>, url: string) =>
  goi.mock.calls.filter((c) => c[0].url === url);
const thanGui = (goi: ReturnType<typeof mayChu>, url: string): unknown =>
  JSON.parse(String(goiTheo(goi, url).at(-1)?.[0].data));

async function lapLichLT001() {
  await screen.findByText("LT-001");
  fireEvent.click(screen.getByRole("button", { name: "Lập lịch bảo trì" }));
  const hop = await screen.findByRole("dialog");
  fireEvent.click(within(hop).getByRole("button", { name: "Lập lịch" }));
  return hop;
}

async function moGhiHoanThanh() {
  fireEvent.click(
    await screen.findByRole("button", { name: /Ghi (lại )?hoàn thành/ }),
  );
  return screen.findByRole("dialog");
}

beforeEach(() => {
  vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "https://api.test");
  xoaPhien();
});
afterEach(() => {
  vi.unstubAllEnvs();
});

describe("SCR-NV-14 Bảo trì và sửa chữa", () => {
  it("tab Đến hạn: chỉ dòng Sẵn sàng có Lập lịch; Đang được mượn ghi lập sau khi trả (A2)", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<BaoTriScreen />);

    await screen.findByText("LT-001");
    expect(goiTheo(goi, URL_DEN_HAN)[0]?.[0].params).toEqual({
      trang: 1,
      kichThuoc: 20,
    });
    expect(goiTheo(goi, URL_CHO)).toHaveLength(0);
    expect(
      screen.getAllByRole("button", { name: "Lập lịch bảo trì" }),
    ).toHaveLength(1);
    expect(screen.getByText("Lập lịch sau khi thiết bị được trả")).toBeTruthy();
    expect(screen.getAllByText("01/12/2026")).toHaveLength(2);
  });

  it("NV chưa được cấp phòng → báo, không gọi API", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<BaoTriScreen />, {
      nguoiDung: { ...NHAN_VIEN_MAU, dsPhong: [] },
    });
    expect(
      await screen.findByText(/chưa được cấp quyền phòng thiết bị nào/),
    ).toBeTruthy();
    expect(goi).not.toHaveBeenCalled();
  });

  it("lập lịch: hộp nêu thiết bị, loại, hệ quả; gửi BAO_TRI_DINH_KY không kèm phiếu; hiện bản ghi kèm Ghi hoàn thành", async () => {
    const goi = mayChu({ denHanLan: [DEN_HAN, [LT_002_DANG_MUON]] });
    hienThiVoiNguCanh(<BaoTriScreen />);
    const hop = await lapLichLT001();
    expect(hop.textContent).toContain("LT-001");
    expect(hop.textContent).toContain("Bảo trì định kỳ");
    expect(hop.textContent).toContain("không còn cho mượn");

    expect(await screen.findByText("Bản ghi vừa lập")).toBeTruthy();
    expect(thanGui(goi, URL_LAP)).toEqual({
      maThietBi: "LT-001",
      loaiThucHien: "BAO_TRI_DINH_KY",
    });
    expect(screen.getByText(MA_BT)).toBeTruthy();
    expect(screen.getByRole("button", { name: "Ghi hoàn thành" })).toBeTruthy();
    expect(screen.getByText(/chưa hỗ trợ tìm lại bản ghi/)).toBeTruthy();
  });

  it("tab Chờ tiếp nhận: Tiếp nhận sửa chữa gửi SUA_CHUA kèm maPhieuMuon", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<BaoTriScreen />);
    await screen.findByText("LT-001");
    fireEvent.click(
      screen.getByRole("tab", { name: "Chờ tiếp nhận sửa chữa" }),
    );
    await screen.findByText("MC-001");
    expect(screen.getByText("PM-261120-000003")).toBeTruthy();

    fireEvent.click(screen.getByRole("button", { name: "Tiếp nhận sửa chữa" }));
    const hop = await screen.findByRole("dialog");
    expect(hop.textContent).toContain("PM-261120-000003");
    fireEvent.click(
      within(hop).getByRole("button", { name: "Tiếp nhận sửa chữa" }),
    );
    await screen.findByText("Bản ghi vừa lập");
    expect(thanGui(goi, URL_LAP)).toEqual({
      maThietBi: "MC-001",
      loaiThucHien: "SUA_CHUA",
      maPhieuMuon: "PM-261120-000003",
    });
  });

  it("409 khi lập (không còn Sẵn sàng) → tải lại danh sách và báo (E1)", async () => {
    const goi = mayChu({
      denHanLan: [DEN_HAN, [tbDenHan("LT-001", "DANG_DUOC_MUON")]],
      lap: (cfg) =>
        traVe(cfg, 409, { status: 409, maLoi: "TRANG_THAI_KHONG_HOP_LE" }),
    });
    hienThiVoiNguCanh(<BaoTriScreen />);
    await lapLichLT001();
    expect(
      await screen.findByText(/không còn ở trạng thái phù hợp/),
    ).toBeTruthy();
    expect(goiTheo(goi, URL_DEN_HAN).length).toBeGreaterThanOrEqual(2);
    await waitFor(() =>
      expect(
        screen.queryByRole("button", { name: "Lập lịch bảo trì" }),
      ).toBeNull(),
    );
  });

  it("mất phản hồi khi lập → khóa lập tới khi tải lại danh sách", async () => {
    mayChu({ lap: (cfg) => matKetNoi(cfg) });
    hienThiVoiNguCanh(<BaoTriScreen />);
    await lapLichLT001();
    await screen.findByText(/thiết bị đã được lập chưa/);
    expect(
      screen.queryByRole("button", { name: "Lập lịch bảo trì" }),
    ).toBeNull();
    fireEvent.click(screen.getByRole("button", { name: "Tải lại danh sách" }));
    expect(
      await screen.findByRole("button", { name: "Lập lịch bảo trì" }),
    ).toBeTruthy();
  });

  it("ghi hoàn thành: bắt buộc nội dung, kết quả, ngày; gửi +07:00; hệ quả theo kết quả; xong thì bỏ bản ghi khỏi phiên", async () => {
    const goi = mayChu();
    hienThiVoiNguCanh(<BaoTriScreen />);
    await lapLichLT001();
    const hop = await moGhiHoanThanh();

    fireEvent.click(
      within(hop).getByRole("button", { name: "Ghi hoàn thành" }),
    );
    expect(
      await within(hop).findByText("Nhập nội dung thực hiện"),
    ).toBeTruthy();
    expect(within(hop).getByText("Chọn kết quả")).toBeTruthy();
    expect(within(hop).getByText("Nhập ngày hoàn thành")).toBeTruthy();
    expect(goiTheo(goi, `${URL_LAP}/${MA_BT}/hoan-thanh`)).toHaveLength(0);

    const oNgay = within(hop).getByLabelText(/Ngày hoàn thành/);
    expect(oNgay.getAttribute("min")).toBe("2026-12-07T09:00");
    fireEvent.change(within(hop).getByLabelText(/Nội dung thực hiện/), {
      target: { value: "  Vệ sinh, thay keo tản nhiệt " },
    });
    fireEvent.click(
      within(hop).getByRole("radio", { name: "Đưa về Sẵn sàng" }),
    );
    expect(hop.textContent).toContain(
      "giữ chỗ và thông báo cho người đứng đầu",
    );
    fireEvent.click(
      within(hop).getByRole("radio", { name: "Đề xuất thanh lý" }),
    );
    expect(hop.textContent).toContain("chờ quản trị viên quyết định thanh lý");
    fireEvent.change(oNgay, { target: { value: "2026-12-07T15:30" } });
    fireEvent.click(
      within(hop).getByRole("button", { name: "Ghi hoàn thành" }),
    );

    expect(
      await screen.findByText(/đề xuất thanh lý, chờ quản trị viên/),
    ).toBeTruthy();
    expect(thanGui(goi, `${URL_LAP}/${MA_BT}/hoan-thanh`)).toEqual({
      noiDungThucHien: "Vệ sinh, thay keo tản nhiệt",
      ketQua: "DE_XUAT_THANH_LY",
      ngayHoanThanh: "2026-12-07T15:30:00+07:00",
    });
    expect(screen.queryByText("Bản ghi vừa lập")).toBeNull();
  });

  it("400 ngày hoàn thành sớm hơn ngày lập → lỗi cạnh ô Ngày hoàn thành, giữ hộp (E2)", async () => {
    mayChu({
      hoanThanh: (cfg) =>
        traVe(cfg, 400, {
          status: 400,
          maLoi: "DU_LIEU_KHONG_HOP_LE",
          errors: {
            ngayHoanThanh: ["Ngày hoàn thành không được sớm hơn ngày lập"],
          },
        }),
    });
    hienThiVoiNguCanh(<BaoTriScreen />);
    await lapLichLT001();
    const hop = await moGhiHoanThanh();
    fireEvent.change(within(hop).getByLabelText(/Nội dung thực hiện/), {
      target: { value: "Sửa" },
    });
    fireEvent.click(
      within(hop).getByRole("radio", { name: "Đưa về Sẵn sàng" }),
    );
    fireEvent.change(within(hop).getByLabelText(/Ngày hoàn thành/), {
      target: { value: "2026-12-06T08:00" },
    });
    fireEvent.click(
      within(hop).getByRole("button", { name: "Ghi hoàn thành" }),
    );
    expect(
      await within(hop).findByText(
        "Ngày hoàn thành không được sớm hơn ngày lập",
      ),
    ).toBeTruthy();
    expect(screen.getByRole("dialog")).toBe(hop);
  });

  it("mất phản hồi khi ghi hoàn thành → báo chưa rõ; ghi lại nhận 409 → đánh dấu đã đóng", async () => {
    let lan = 0;
    const goi = mayChu({
      hoanThanh: (cfg) => {
        lan += 1;
        return lan === 1
          ? matKetNoi(cfg)
          : traVe(cfg, 409, { status: 409, maLoi: "TRANG_THAI_KHONG_HOP_LE" });
      },
    });
    hienThiVoiNguCanh(<BaoTriScreen />);
    await lapLichLT001();

    const dien = async () => {
      const hop = await moGhiHoanThanh();
      fireEvent.change(within(hop).getByLabelText(/Nội dung thực hiện/), {
        target: { value: "Sửa" },
      });
      fireEvent.click(
        within(hop).getByRole("radio", { name: "Đưa về Sẵn sàng" }),
      );
      fireEvent.change(within(hop).getByLabelText(/Ngày hoàn thành/), {
        target: { value: "2026-12-07T15:30" },
      });
      fireEvent.click(
        within(hop).getByRole("button", { name: "Ghi hoàn thành" }),
      );
    };

    await dien();
    expect(await screen.findByText(/chưa rõ bản ghi LT-001/)).toBeTruthy();
    expect(
      screen.getByRole("button", { name: "Ghi lại hoàn thành" }),
    ).toBeTruthy();

    await dien();
    expect(await screen.findByText(/đã được đóng trước đó/)).toBeTruthy();
    expect(screen.queryByText("Bản ghi vừa lập")).toBeNull();
    expect(goiTheo(goi, `${URL_LAP}/${MA_BT}/hoan-thanh`)).toHaveLength(2);
  });

  it("mất phản hồi khi lập: Làm mới ở đúng tab đã lập cũng mở khóa", async () => {
    mayChu({ lap: (cfg) => matKetNoi(cfg) });
    hienThiVoiNguCanh(<BaoTriScreen />);
    await lapLichLT001();
    await screen.findByText(/thiết bị đã được lập chưa/);

    fireEvent.click(screen.getByRole("button", { name: "Làm mới" }));
    expect(
      await screen.findByRole("button", { name: "Lập lịch bảo trì" }),
    ).toBeTruthy();
    expect(screen.queryByText(/thiết bị đã được lập chưa/)).toBeNull();
  });

  it("mất phản hồi khi lập ở tab Đến hạn: Làm mới ở tab kia không mở khóa; nút banner về đúng tab rồi mở khóa", async () => {
    const goi = mayChu({ lap: (cfg) => matKetNoi(cfg) });
    hienThiVoiNguCanh(<BaoTriScreen />);
    await lapLichLT001();
    await screen.findByText(/thiết bị đã được lập chưa/);

    fireEvent.click(
      screen.getByRole("tab", { name: "Chờ tiếp nhận sửa chữa" }),
    );
    await screen.findByText("MC-001");
    fireEvent.click(screen.getByRole("button", { name: "Làm mới" }));
    await waitFor(() =>
      expect(goiTheo(goi, URL_CHO).length).toBeGreaterThanOrEqual(2),
    );
    expect(screen.getByText(/thiết bị đã được lập chưa/)).toBeTruthy();
    expect(
      screen.queryByRole("button", { name: "Tiếp nhận sửa chữa" }),
    ).toBeNull();

    const soLanDenHan = goiTheo(goi, URL_DEN_HAN).length;
    fireEvent.click(screen.getByRole("button", { name: "Tải lại danh sách" }));
    expect(
      await screen.findByRole("button", { name: "Lập lịch bảo trì" }),
    ).toBeTruthy();
    expect(
      screen
        .getByRole("tab", { name: "Đến hạn bảo trì" })
        .getAttribute("aria-selected"),
    ).toBe("true");
    expect(goiTheo(goi, URL_DEN_HAN).length).toBeGreaterThan(soLanDenHan);
    expect(screen.queryByText(/thiết bị đã được lập chưa/)).toBeNull();
  });

  it("409 khi lập rồi tải lại lỗi máy chủ → báo theo lỗi, không gán cứng lỗi mạng", async () => {
    mayChu({
      denHan: (cfg, lan) =>
        lan === 0
          ? traVe(cfg, 200, trang(DEN_HAN))
          : traVe(cfg, 500, { status: 500, traceId: "trace-500" }),
      lap: (cfg) =>
        traVe(cfg, 409, { status: 409, maLoi: "TRANG_THAI_KHONG_HOP_LE" }),
    });
    hienThiVoiNguCanh(<BaoTriScreen />);
    await lapLichLT001();
    expect(await screen.findByText(/Đã xảy ra lỗi hệ thống/)).toBeTruthy();
    expect(screen.getByText("trace-500")).toBeTruthy();
  });

  it("400 chỉ lỗi ketQua → lỗi gắn nhóm Kết quả và tiêu điểm tới nút chọn", async () => {
    mayChu({
      hoanThanh: (cfg) =>
        traVe(cfg, 400, {
          status: 400,
          maLoi: "DU_LIEU_KHONG_HOP_LE",
          errors: { ketQua: ["Kết quả không hợp lệ"] },
        }),
    });
    hienThiVoiNguCanh(<BaoTriScreen />);
    await lapLichLT001();
    const hop = await moGhiHoanThanh();
    fireEvent.change(within(hop).getByLabelText(/Nội dung thực hiện/), {
      target: { value: "Sửa" },
    });
    fireEvent.click(
      within(hop).getByRole("radio", { name: "Đưa về Sẵn sàng" }),
    );
    fireEvent.change(within(hop).getByLabelText(/Ngày hoàn thành/), {
      target: { value: "2026-12-07T15:30" },
    });
    fireEvent.click(
      within(hop).getByRole("button", { name: "Ghi hoàn thành" }),
    );

    expect(await within(hop).findByText("Kết quả không hợp lệ")).toBeTruthy();
    await waitFor(() =>
      expect(document.activeElement).toBe(
        within(hop).getByRole("radio", { name: "Đưa về Sẵn sàng" }),
      ),
    );
  });

  it("400 không kèm errors (như API thật) → hiện detail ở đầu hộp, không nuốt lỗi", async () => {
    mayChu({
      hoanThanh: (cfg) =>
        traVe(cfg, 400, {
          status: 400,
          maLoi: "DU_LIEU_KHONG_HOP_LE",
          detail: "Ngày hoàn thành không được trước ngày lập.",
        }),
    });
    hienThiVoiNguCanh(<BaoTriScreen />);
    await lapLichLT001();
    const hop = await moGhiHoanThanh();
    fireEvent.change(within(hop).getByLabelText(/Nội dung thực hiện/), {
      target: { value: "Sửa" },
    });
    fireEvent.click(
      within(hop).getByRole("radio", { name: "Đưa về Sẵn sàng" }),
    );
    fireEvent.change(within(hop).getByLabelText(/Ngày hoàn thành/), {
      target: { value: "2026-12-06T08:00" },
    });
    fireEvent.click(
      within(hop).getByRole("button", { name: "Ghi hoàn thành" }),
    );
    expect(
      await within(hop).findByText(
        "Ngày hoàn thành không được trước ngày lập.",
      ),
    ).toBeTruthy();
  });
});
