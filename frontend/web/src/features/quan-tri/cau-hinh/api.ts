// Hàm API cấu hình quy định mượn và phí trả trễ (SCR-QT-05, SCR-QT-06; FA 4.6; FC 5.4).
// Sở hữu: Long.
// Tên hàm trùng operationId; đường dẫn tương đối, không lặp /api/v1.
import { apiClient } from "@/shared/api/client";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type {
  components,
  LoaiThietBiPage,
  operations,
} from "@/shared/api/types";

type Schemas = components["schemas"];

export type QuyDinhMuonResponse = Schemas["QuyDinhMuonResponse"];
export type QuyDinhNhom = Schemas["QuyDinhNhom"];
export type CapNhatQuyDinhMuonRequest = Schemas["CapNhatQuyDinhMuonRequest"];
export type PhiTre = Schemas["PhiTre"];
export type PhiTreRequest = Schemas["PhiTreRequest"];

type TuyChon = { signal?: AbortSignal };

export type DsLoaiParams = NonNullable<
  operations["qtDsLoaiThietBi"]["parameters"]["query"]
>;

export const khoaPhiTre = {
  ds: (tham: DsLoaiParams) => [...TIEN_TO_KHOA.quanTriPhiTre, tham] as const,
};

export const khoaQuyDinhMuon = {
  hienTai: () => [...TIEN_TO_KHOA.quanTriQuyDinhMuon] as const,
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
