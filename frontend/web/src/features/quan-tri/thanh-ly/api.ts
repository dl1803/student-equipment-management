// Hàm API thanh lý thiết bị (SCR-QT-11; FA 4.6; FC 5.4). Sở hữu: Thịnh.
// Tên hàm trùng operationId. Danh mục phòng/loại/thiết bị gọi lại endpoint của QT nhưng khai báo
// riêng ở đây (không import chéo tính năng, FC 4.1); khóa dùng chung tiền tố để thao tác ghi của danh
// mục đánh dấu lỗi thời luôn các nguồn này (FA 4.7).
import { apiClient } from "@/shared/api/client";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type {
  LapQuyetDinhThanhLyRequest,
  LoaiThietBiPage,
  operations,
  PhongThietBiPage,
  QuyetDinhThanhLy,
  ThietBiChoQuyetDinhThanhLyPage,
  ThietBiPage,
} from "@/shared/api/types";

type TuyChon = { signal?: AbortSignal };

export type DsChoQuyetDinhParams = NonNullable<
  operations["qtDsChoQuyetDinhThanhLy"]["parameters"]["query"]
>;
export type DsThietBiParams = NonNullable<
  operations["qtDsThietBi"]["parameters"]["query"]
>;

export const khoaThanhLy = {
  choQuyetDinh: (tham: DsChoQuyetDinhParams) =>
    [...TIEN_TO_KHOA.quanTriThanhLy, "cho-quyet-dinh", tham] as const,
  // Cùng hậu tố "tat-ca" với nguồn lựa chọn của danh mục (SCR-QT-02..04).
  loaiTatCa: () => [...TIEN_TO_KHOA.quanTriLoaiThietBi, "tat-ca"] as const,
  phongTatCa: () => [...TIEN_TO_KHOA.quanTriPhong, "tat-ca"] as const,
  thietBi: (tham: DsThietBiParams) =>
    [...TIEN_TO_KHOA.quanTriThietBi, "thanh-ly", tham] as const,
};

export async function qtDsChoQuyetDinhThanhLy(
  tham: DsChoQuyetDinhParams,
  tuyChon?: TuyChon,
): Promise<ThietBiChoQuyetDinhThanhLyPage> {
  const res = await apiClient.get<ThietBiChoQuyetDinhThanhLyPage>(
    "/quan-tri/thanh-ly/cho-quyet-dinh",
    { params: tham, signal: tuyChon?.signal },
  );
  return res.data;
}

export async function qtDsThietBi(
  tham: DsThietBiParams,
  tuyChon?: TuyChon,
): Promise<ThietBiPage> {
  const res = await apiClient.get<ThietBiPage>("/quan-tri/thiet-bi", {
    params: tham,
    signal: tuyChon?.signal,
  });
  return res.data;
}

export async function qtDsLoaiThietBi(
  tham: { trang: number; kichThuoc: number },
  tuyChon?: TuyChon,
): Promise<LoaiThietBiPage> {
  const res = await apiClient.get<LoaiThietBiPage>("/quan-tri/loai-thiet-bi", {
    params: tham,
    signal: tuyChon?.signal,
  });
  return res.data;
}

export async function qtDsPhongThietBi(
  tham: { trang: number; kichThuoc: number },
  tuyChon?: TuyChon,
): Promise<PhongThietBiPage> {
  const res = await apiClient.get<PhongThietBiPage>(
    "/quan-tri/phong-thiet-bi",
    { params: tham, signal: tuyChon?.signal },
  );
  return res.data;
}

/** Mỗi đợt một quyết định; thiết bị phải Sẵn sàng hoặc Đang bảo trì/sửa chữa. */
export async function qtLapQuyetDinhThanhLy(
  yeuCau: LapQuyetDinhThanhLyRequest,
): Promise<QuyetDinhThanhLy> {
  const res = await apiClient.post<QuyetDinhThanhLy>(
    "/quan-tri/quyet-dinh-thanh-ly",
    yeuCau,
  );
  return res.data;
}
