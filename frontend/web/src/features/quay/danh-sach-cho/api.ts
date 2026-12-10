// Hàm API của SCR-NV-13 Danh sách chờ của phòng (FA 4.6; FC 5.4). Sở hữu: Thịnh.
// Tên hàm trùng operationId. Thứ tự, số thứ tự chờ, hạn giữ chỗ do máy chủ trả; client không tính.
import { apiClient } from "@/shared/api/client";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type {
  DangKyChoQuay,
  DangKyChoQuayPage,
  operations,
  TraCuuThietBiItemPage,
} from "@/shared/api/types";

type TuyChon = { signal?: AbortSignal };
type ThamSo<T extends keyof operations> = NonNullable<
  operations[T]["parameters"]["query"]
>;
export type DsDanhSachChoParams = ThamSo<"quayDsDanhSachCho">;
export type DsLoaiThietBiParams = ThamSo<"quayDsLoaiThietBi">;
/** Nguồn lựa chọn tải đủ mọi trang nên khóa không chứa trang/kích thước. */
export type LocLoaiThietBi = Omit<DsLoaiThietBiParams, "trang" | "kichThuoc">;

export const khoaDanhSachCho = {
  ds: (tham: DsDanhSachChoParams) =>
    [...TIEN_TO_KHOA.quayDanhSachCho, "ds", tham] as const,
  loaiThietBiTatCa: (loc: LocLoaiThietBi) =>
    [...TIEN_TO_KHOA.quayLoaiThietBi, "tat-ca", loc] as const,
};

/** Đăng ký chờ trong các phòng được cấp quyền; máy chủ xếp đăng ký trước đứng trước. */
export async function quayDsDanhSachCho(
  tham: DsDanhSachChoParams,
  tuyChon?: TuyChon,
): Promise<DangKyChoQuayPage> {
  const res = await apiClient.get<DangKyChoQuayPage>("/quay/danh-sach-cho", {
    params: tham,
    signal: tuyChon?.signal,
  });
  return res.data;
}

/** Nguồn lựa chọn của bộ lọc Loại thiết bị (một dòng là một loại tại một phòng). */
export async function quayDsLoaiThietBi(
  tham: DsLoaiThietBiParams,
  tuyChon?: TuyChon,
): Promise<TraCuuThietBiItemPage> {
  const res = await apiClient.get<TraCuuThietBiItemPage>(
    "/quay/loai-thiet-bi",
    { params: tham, signal: tuyChon?.signal },
  );
  return res.data;
}

/** Chuyển lượt khi SV đang được giữ chỗ báo không mượn nữa: đăng ký → Đã hủy, không tính vi phạm. */
export async function quayChuyenLuotDanhSachCho(
  maDangKy: string,
): Promise<DangKyChoQuay> {
  const res = await apiClient.post<DangKyChoQuay>(
    `/quay/danh-sach-cho/${encodeURIComponent(maDangKy)}/chuyen-luot`,
  );
  return res.data;
}
