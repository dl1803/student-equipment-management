// Hàm API cấu hình quy định mượn, phí trả trễ và khung phạt hư hỏng (SCR-QT-05, SCR-QT-06,
// SCR-QT-07, SCR-QT-08; FA 4.6; FC 5.4).
// Sở hữu: Long.
// Tên hàm trùng operationId; đường dẫn tương đối, không lặp /api/v1.
import { apiClient } from "@/shared/api/client";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type {
  components,
  KhungPhatPage,
  LoaiThietBiPage,
  operations,
} from "@/shared/api/types";

type Schemas = components["schemas"];

export type QuyDinhMuonResponse = Schemas["QuyDinhMuonResponse"];
export type QuyDinhNhom = Schemas["QuyDinhNhom"];
export type CapNhatQuyDinhMuonRequest = Schemas["CapNhatQuyDinhMuonRequest"];
export type PhiTre = Schemas["PhiTre"];
export type PhiTreRequest = Schemas["PhiTreRequest"];
export type KhungPhat = Schemas["KhungPhat"];
export type KhungPhatRequest = Schemas["KhungPhatRequest"];
// GET và PUT tham số hệ thống dùng chung một schema (openapi.yaml).
export type ThamSoHeThong = Schemas["ThamSoHeThong"];

type TuyChon = { signal?: AbortSignal };

export type DsLoaiParams = NonNullable<
  operations["qtDsLoaiThietBi"]["parameters"]["query"]
>;

export const khoaPhiTre = {
  ds: (tham: DsLoaiParams) => [...TIEN_TO_KHOA.quanTriPhiTre, tham] as const,
};

export type DsKhungPhatParams = NonNullable<
  operations["qtDsKhungPhat"]["parameters"]["query"]
>;

export const khoaKhungPhat = {
  ds: (tham: DsKhungPhatParams) =>
    [...TIEN_TO_KHOA.quanTriKhungPhat, tham] as const,
};

export const khoaQuyDinhMuon = {
  hienTai: () => [...TIEN_TO_KHOA.quanTriQuyDinhMuon] as const,
};

export const khoaThamSo = {
  hienTai: () => [...TIEN_TO_KHOA.quanTriThamSo] as const,
};

// Nguồn lựa chọn loại cho ngoại lệ của SCR-QT-05: tải đủ mọi trang. Cùng tiền tố
// quan-tri/loai-thiet-bi và cùng hậu tố "tat-ca" với danh mục (SCR-QT-03/04), nên thao tác ghi
// của danh mục đánh dấu lỗi thời cả nguồn này (FA 4.7). Không import chéo tính năng (FC 4.1).
export const khoaLoaiNguon = {
  tatCa: () => [...TIEN_TO_KHOA.quanTriLoaiThietBi, "tat-ca"] as const,
};

function maHoa(ma: string): string {
  return encodeURIComponent(ma);
}

export async function qtLayQuyDinhMuon(
  tuyChon?: TuyChon,
): Promise<QuyDinhMuonResponse> {
  const res = await apiClient.get<QuyDinhMuonResponse>(
    "/quan-tri/cau-hinh/quy-dinh-muon",
    { signal: tuyChon?.signal },
  );
  return res.data;
}

export async function qtCapNhatQuyDinhMuon(
  yeuCau: CapNhatQuyDinhMuonRequest,
): Promise<QuyDinhNhom> {
  const res = await apiClient.put<QuyDinhNhom>(
    "/quan-tri/cau-hinh/quy-dinh-muon",
    yeuCau,
  );
  return res.data;
}

export async function qtDsLoaiThietBi(
  tham: DsLoaiParams,
  tuyChon?: TuyChon,
): Promise<LoaiThietBiPage> {
  const res = await apiClient.get<LoaiThietBiPage>("/quan-tri/loai-thiet-bi", {
    params: tham,
    signal: tuyChon?.signal,
  });
  return res.data;
}

export async function qtCapNhatPhiTre(
  maLoai: string,
  yeuCau: PhiTreRequest,
): Promise<PhiTre> {
  const res = await apiClient.put<PhiTre>(
    `/quan-tri/cau-hinh/phi-tre/${maHoa(maLoai)}`,
    yeuCau,
  );
  return res.data;
}


// ---------- Khung phạt hư hỏng (SCR-QT-07) ----------

export async function qtDsKhungPhat(
  tham: DsKhungPhatParams,
  tuyChon?: TuyChon,
): Promise<KhungPhatPage> {
  const res = await apiClient.get<KhungPhatPage>(
    "/quan-tri/cau-hinh/khung-phat",
    { params: tham, signal: tuyChon?.signal },
  );
  return res.data;
}

export async function qtTaoKhungPhat(
  yeuCau: KhungPhatRequest,
): Promise<KhungPhat> {
  const res = await apiClient.post<KhungPhat>(
    "/quan-tri/cau-hinh/khung-phat",
    yeuCau,
  );
  return res.data;
}

export async function qtSuaKhungPhat(
  ma: string,
  yeuCau: KhungPhatRequest,
): Promise<KhungPhat> {
  const res = await apiClient.put<KhungPhat>(
    `/quan-tri/cau-hinh/khung-phat/${maHoa(ma)}`,
    yeuCau,
  );
  return res.data;
}

export async function qtXoaKhungPhat(ma: string): Promise<void> {
  await apiClient.delete(`/quan-tri/cau-hinh/khung-phat/${maHoa(ma)}`);
}

export async function qtTatKhungPhat(ma: string): Promise<KhungPhat> {
  const res = await apiClient.post<KhungPhat>(
    `/quan-tri/cau-hinh/khung-phat/${maHoa(ma)}/tat`,
  );
  return res.data;
}

// ---------- Tham số hệ thống (SCR-QT-08) ----------

export async function qtLayThamSo(
  tuyChon?: TuyChon,
): Promise<ThamSoHeThong> {
  const res = await apiClient.get<ThamSoHeThong>(
    "/quan-tri/cau-hinh/tham-so",
    { signal: tuyChon?.signal },
  );
  return res.data;
}

/** Thay thế toàn bộ bộ tham số (một dòng duy nhất, không hồi tố). */
export async function qtCapNhatThamSo(
  yeuCau: ThamSoHeThong,
): Promise<ThamSoHeThong> {
  const res = await apiClient.put<ThamSoHeThong>(
    "/quan-tri/cau-hinh/tham-so",
    yeuCau,
  );
  return res.data;
}

