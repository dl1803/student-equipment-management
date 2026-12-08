// Hàm API tài khoản nhân viên (SCR-QT-09; FA 4.6; FC 5.4).
// Sở hữu: Long.
// Tên hàm trùng operationId; đường dẫn tương đối, không lặp /api/v1.
import { apiClient } from "@/shared/api/client";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type { components, operations } from "@/shared/api/types";

type Schemas = components["schemas"];

export type NhanVien = Schemas["NhanVien"];
export type NhanVienPage = Schemas["NhanVienPage"];
export type NhanVienTaoMoiRequest = Schemas["NhanVienTaoMoiRequest"];
export type NhanVienCapNhatRequest = Schemas["NhanVienCapNhatRequest"];
export type QuyenPhongRequest = Schemas["QuyenPhongRequest"];
export type DatLaiMatKhauRequest = Schemas["DatLaiMatKhauRequest"];
export type PhongThietBi = Schemas["PhongThietBi"];
export type PhongThietBiPage = Schemas["PhongThietBiPage"];

type TuyChon = { signal?: AbortSignal };

export type DsNhanVienParams = NonNullable<
  operations["qtDsNhanVien"]["parameters"]["query"]
>;

export const khoaNhanVien = {
  ds: (tham: DsNhanVienParams) =>
    [...TIEN_TO_KHOA.quanTriNhanVien, tham] as const,
};

export type DsPhongParams = NonNullable<
  operations["qtDsPhongThietBi"]["parameters"]["query"]
>;

// Nguồn lựa chọn phòng cho SCR-QT-09: tải đủ mọi trang. Cùng tiền tố quan-tri/phong và cùng hậu tố
// "tat-ca" với nguồn phòng của danh mục (SCR-QT-02/04), nên thao tác ghi của danh mục đánh dấu
// lỗi thời cả nguồn này (FA 4.7). Không import chéo tính năng (FC 4.1).
export const khoaPhongNguon = {
  tatCa: () => [...TIEN_TO_KHOA.quanTriPhong, "tat-ca"] as const,
};

function maHoa(ma: string): string {
  return encodeURIComponent(ma);
}

export async function qtDsNhanVien(
  tham: DsNhanVienParams,
  tuyChon?: TuyChon,
): Promise<NhanVienPage> {
  const res = await apiClient.get<NhanVienPage>("/quan-tri/nhan-vien", {
    params: tham,
    signal: tuyChon?.signal,
  });
  return res.data;
}

export async function qtTaoNhanVien(
  yeuCau: NhanVienTaoMoiRequest,
): Promise<NhanVien> {
  const res = await apiClient.post<NhanVien>("/quan-tri/nhan-vien", yeuCau);
  return res.data;
}

export async function qtSuaNhanVien(
  maNguoiDung: string,
  yeuCau: NhanVienCapNhatRequest,
): Promise<NhanVien> {
  const res = await apiClient.put<NhanVien>(
    `/quan-tri/nhan-vien/${maHoa(maNguoiDung)}`,
    yeuCau,
  );
  return res.data;
}

export async function qtKhoaNhanVien(maNguoiDung: string): Promise<NhanVien> {
  const res = await apiClient.post<NhanVien>(
    `/quan-tri/nhan-vien/${maHoa(maNguoiDung)}/khoa`,
  );
  return res.data;
}

export async function qtMoKhoaNhanVien(maNguoiDung: string): Promise<NhanVien> {
  const res = await apiClient.post<NhanVien>(
    `/quan-tri/nhan-vien/${maHoa(maNguoiDung)}/mo-khoa`,
  );
  return res.data;
}

export async function qtCapNhatQuyenPhong(
  maNguoiDung: string,
  yeuCau: QuyenPhongRequest,
): Promise<NhanVien> {
  const res = await apiClient.put<NhanVien>(
    `/quan-tri/nhan-vien/${maHoa(maNguoiDung)}/quyen-phong`,
    yeuCau,
  );
  return res.data;
}

/** 204, không có thân phản hồi. */
export async function qtDatLaiMatKhauNhanVien(
  maNguoiDung: string,
  yeuCau: DatLaiMatKhauRequest,
): Promise<void> {
  await apiClient.post(
    `/quan-tri/nhan-vien/${maHoa(maNguoiDung)}/dat-lai-mat-khau`,
    yeuCau,
  );
}

export async function qtDsPhongThietBi(
  tham: DsPhongParams,
  tuyChon?: TuyChon,
): Promise<PhongThietBiPage> {
  const res = await apiClient.get<PhongThietBiPage>(
    "/quan-tri/phong-thiet-bi",
    { params: tham, signal: tuyChon?.signal },
  );
  return res.data;
}
