// Hàm API lập biên bản vi phạm (SCR-NV-10; FA 4.6; FC 5.4). Sở hữu: Thịnh.
// Tên hàm trùng operationId; số tiền, số ngày trễ do máy chủ tính (BR-62), client không tính.
import { apiClient } from "@/shared/api/client";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type {
  BienBanViPham,
  BienBanViPhamPage,
  DeXuatBienBan,
  KhungPhatPage,
  LapBienBanRequest,
  operations,
  SinhVienTheInfo,
  XacNhanNhanDuResponse,
} from "@/shared/api/types";

type TuChon = { signal?: AbortSignal };

export type DsBienBanParams = NonNullable<
  operations["quayDsBienBanViPham"]["parameters"]["query"]
>;

export const khoaBienBan = {
  deXuat: (maPhieu: string) =>
    [...TIEN_TO_KHOA.quayBienBan, "de-xuat", maPhieu] as const,
  khungPhat: () => [...TIEN_TO_KHOA.quayBienBan, "khung-phat"] as const,
  ds: (tham: DsBienBanParams) =>
    [...TIEN_TO_KHOA.quayBienBan, "ds", tham] as const,
  hoSoSV: (maSV: string) =>
    [...TIEN_TO_KHOA.quaySinhVien, "the", maSV] as const,
};

export async function quayDeXuatBienBan(
  maPhieu: string,
  tuyChon?: TuChon,
): Promise<DeXuatBienBan> {
  const res = await apiClient.get<DeXuatBienBan>(
    `/quay/phieu-muon/${encodeURIComponent(maPhieu)}/de-xuat-bien-ban`,
    { signal: tuyChon?.signal },
  );
  return res.data;
}

/** Khung phạt hư hỏng; màn hình chỉ cho chọn khung `dangSuDung`. */
export async function quayDsKhungPhat(
  tuyChon?: TuChon,
): Promise<KhungPhatPage> {
  const res = await apiClient.get<KhungPhatPage>("/quay/khung-phat", {
    params: { trang: 1, kichThuoc: 100 },
    signal: tuyChon?.signal,
  });
  return res.data;
}

/** Lập biên bản; số tiền chính thức do máy chủ tính lại theo khung được gửi. */
export async function quayLapBienBanViPham(
  yeuCau: LapBienBanRequest,
): Promise<BienBanViPham> {
  const res = await apiClient.post<BienBanViPham>(
    "/quay/bien-ban-vi-pham",
    yeuCau,
  );
  return res.data;
}

/** Biên bản trong các phòng được cấp quyền; lọc maSV, trangThai (một giá trị), maPhong. */
export async function quayDsBienBanViPham(
  tham: DsBienBanParams,
  tuyChon?: TuChon,
): Promise<BienBanViPhamPage> {
  const res = await apiClient.get<BienBanViPhamPage>("/quay/bien-ban-vi-pham", {
    params: tham,
    signal: tuyChon?.signal,
  });
  return res.data;
}

/** Hồ sơ SV (maThe là MSSV, ĐX-KT-05) để hiển thị quyền mượn ở SCR-NV-11. */
export async function quayLayThongTinSinhVien(
  maThe: string,
  tuyChon?: TuChon,
): Promise<SinhVienTheInfo> {
  const res = await apiClient.get<SinhVienTheInfo>(
    `/quay/sinh-vien/the/${encodeURIComponent(maThe)}`,
    { signal: tuyChon?.signal },
  );
  return res.data;
}

/** Ghi nhận SV đã nộp tiền trực tiếp (hệ thống chỉ ghi nhận, BR-02); máy chủ xét mở khóa. */
export async function quayGhiNhanDaNop(
  maBienBan: string,
): Promise<BienBanViPham> {
  const res = await apiClient.post<BienBanViPham>(
    `/quay/bien-ban-vi-pham/${encodeURIComponent(maBienBan)}/da-nop`,
  );
  return res.data;
}

/** Xác nhận SV đã trả đủ thiết bị của các phiếu quá hạn; máy chủ xét mở khóa. */
export async function quayXacNhanNhanDuThietBi(
  maSV: string,
): Promise<XacNhanNhanDuResponse> {
  const res = await apiClient.post<XacNhanNhanDuResponse>(
    `/quay/sinh-vien/${encodeURIComponent(maSV)}/xac-nhan-nhan-du-thiet-bi`,
  );
  return res.data;
}
