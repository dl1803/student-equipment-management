// Hàm API của SCR-NV-14 Bảo trì và sửa chữa (FA 4.6; FC 5.4). Sở hữu: Thịnh.
// Tên hàm trùng operationId. Ngày đến hạn, tình trạng do máy chủ trả; client không tính (BR-70).
// Hợp đồng không có GET đọc bản ghi bảo trì đang mở (G3 OPEN): maBaoTri chỉ có từ phản hồi lập.
import { apiClient } from "@/shared/api/client";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type {
  BaoTriSuaChua,
  HoanThanhBaoTriRequest,
  LapBaoTriRequest,
  operations,
  ThietBiChoTiepNhanSuaChuaPage,
  ThietBiDenHanBaoTriPage,
} from "@/shared/api/types";

type TuyChon = { signal?: AbortSignal };
type ThamSo<T extends keyof operations> = NonNullable<
  operations[T]["parameters"]["query"]
>;
export type DsDenHanParams = ThamSo<"quayDsThietBiDenHanBaoTri">;
export type DsChoTiepNhanParams = ThamSo<"quayDsChoTiepNhanSuaChua">;

export const khoaBaoTri = {
  denHan: (tham: DsDenHanParams) =>
    [...TIEN_TO_KHOA.quayBaoTri, "den-han", tham] as const,
  choTiepNhan: (tham: DsChoTiepNhanParams) =>
    [...TIEN_TO_KHOA.quayBaoTri, "cho-tiep-nhan", tham] as const,
};

export async function quayDsThietBiDenHanBaoTri(
  tham: DsDenHanParams,
  tuyChon?: TuyChon,
): Promise<ThietBiDenHanBaoTriPage> {
  const res = await apiClient.get<ThietBiDenHanBaoTriPage>(
    "/quay/bao-tri/den-han",
    { params: tham, signal: tuyChon?.signal },
  );
  return res.data;
}

export async function quayDsChoTiepNhanSuaChua(
  tham: DsChoTiepNhanParams,
  tuyChon?: TuyChon,
): Promise<ThietBiChoTiepNhanSuaChuaPage> {
  const res = await apiClient.get<ThietBiChoTiepNhanSuaChuaPage>(
    "/quay/bao-tri/cho-tiep-nhan-sua-chua",
    { params: tham, signal: tuyChon?.signal },
  );
  return res.data;
}

/** Lập lịch bảo trì định kỳ (thiết bị Sẵn sàng) hoặc tiếp nhận sửa chữa (kèm maPhieuMuon). */
export async function quayLapBaoTri(
  yeuCau: LapBaoTriRequest,
): Promise<BaoTriSuaChua> {
  const res = await apiClient.post<BaoTriSuaChua>("/quay/bao-tri", yeuCau);
  return res.data;
}

export async function quayHoanThanhBaoTri(tham: {
  maBaoTri: string;
  yeuCau: HoanThanhBaoTriRequest;
}): Promise<BaoTriSuaChua> {
  const res = await apiClient.post<BaoTriSuaChua>(
    `/quay/bao-tri/${encodeURIComponent(tham.maBaoTri)}/hoan-thanh`,
    tham.yeuCau,
  );
  return res.data;
}
