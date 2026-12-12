// Hàm API báo cáo (SCR-QT-12; FA 4.11; FC 5.4). Sở hữu: Thịnh.
// Một endpoint qtBaoCao, ba định dạng: json hiển thị bảng; xlsx/csv tải bằng Blob. Lỗi trả về khi
// responseType là blob được lớp chuẩn hóa lỗi đọc thành problem+json (FA 4.11 quy tắc 2).
import { apiClient } from "@/shared/api/client";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type {
  BaoCaoJson,
  DinhDangBaoCao,
  LoaiBaoCao,
} from "@/shared/api/types";

export type ThamBaoCao = {
  loai: LoaiBaoCao;
  /** yyyy-MM-dd; null là không giới hạn đầu đó. Không gửi với tinh-trang-kho. */
  tuNgay: string | null;
  denNgay: string | null;
};

export const khoaBaoCao = {
  chuaXem: () => [...TIEN_TO_KHOA.quanTriBaoCao, "chua-xem"] as const,
  xem: (tham: ThamBaoCao) =>
    [...TIEN_TO_KHOA.quanTriBaoCao, tham.loai, tham] as const,
};

export const coLocNgay = (loai: LoaiBaoCao) => loai !== "tinh-trang-kho";

function thamTruyVan(tham: ThamBaoCao, dinhDang: DinhDangBaoCao) {
  const locNgay = coLocNgay(tham.loai);
  return {
    dinhDang,
    ...(locNgay && tham.tuNgay !== null ? { tuNgay: tham.tuNgay } : {}),
    ...(locNgay && tham.denNgay !== null ? { denNgay: tham.denNgay } : {}),
  };
}

export async function qtBaoCao(
  tham: ThamBaoCao,
  tuyChon?: { signal?: AbortSignal },
): Promise<BaoCaoJson> {
  const res = await apiClient.get<BaoCaoJson>(
    `/quan-tri/bao-cao/${tham.loai}`,
    { params: thamTruyVan(tham, "json"), signal: tuyChon?.signal },
  );
  return res.data;
}

/** Cùng operationId qtBaoCao, dinhDang xlsx hoặc csv; trả Blob nội dung tệp. */
export async function qtBaoCaoTep(
  tham: ThamBaoCao,
  dinhDang: Exclude<DinhDangBaoCao, "json">,
): Promise<Blob> {
  const res = await apiClient.get<Blob>(`/quan-tri/bao-cao/${tham.loai}`, {
    params: thamTruyVan(tham, dinhDang),
    responseType: "blob",
  });
  return res.data;
}

const KHONG_GIOI_HAN = "khong-gioi-han";

/** Tên tệp theo FA 4.11 quy tắc 1. */
export function tenTepBaoCao(
  tham: ThamBaoCao,
  dinhDang: Exclude<DinhDangBaoCao, "json">,
): string {
  const coNgay =
    coLocNgay(tham.loai) && (tham.tuNgay !== null || tham.denNgay !== null);
  const phanNgay = coNgay
    ? `-${tham.tuNgay ?? KHONG_GIOI_HAN}-${tham.denNgay ?? KHONG_GIOI_HAN}`
    : "";
  return `bao-cao-${tham.loai}${phanNgay}.${dinhDang}`;
}

/** Tải Blob về máy bằng thẻ a với URL tạm, rồi thu hồi URL (FA 4.11). */
export function taiBlobVeMay(blob: Blob, tenTep: string): void {
  const url = URL.createObjectURL(blob);
  const a = document.createElement("a");
  a.href = url;
  a.download = tenTep;
  document.body.appendChild(a);
  try {
    a.click();
  } finally {
    a.remove();
    // Thu hồi ở lượt kế tiếp để trình duyệt kịp bắt đầu tải (Safari/Firefox).
    setTimeout(() => URL.revokeObjectURL(url), 0);
  }
}
