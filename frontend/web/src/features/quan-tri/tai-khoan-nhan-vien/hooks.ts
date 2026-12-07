"use client";

// Truy vấn và thao tác ghi tài khoản nhân viên (FA 4.7, 4.8; FC 5.4). Sở hữu: Long.
// Mặc định QueryClient: staleTime 0, retry 0; mutation networkMode "always", không cập nhật lạc
// quan. Ghi thành công thì đánh dấu lỗi thời danh sách nhân viên (FA 4.7).
import {
  keepPreviousData,
  useMutation,
  useQuery,
  useQueryClient,
} from "@tanstack/react-query";
import type { ApiError } from "@/shared/api/apiError";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import {
  khoaNhanVien,
  qtDsNhanVien,
  qtSuaNhanVien,
  qtTaoNhanVien,
  type DsNhanVienParams,
  type NhanVien,
  type NhanVienCapNhatRequest,
  type NhanVienTaoMoiRequest,
} from "./api";

/** Tùy chọn gắn vào mutation ở nơi dùng (ví dụ gắn lỗi theo trường vào biểu mẫu). */
type TuyChonGhi<TData> = {
  onSuccess?: (duLieu: TData) => void;
  onError?: (loi: ApiError) => void;
};

/** Danh sách nhân viên phân trang; thứ tự do máy chủ quyết định (UI-Screens 7.9). */
export function useNhanVienQuery(tham: DsNhanVienParams) {
  return useQuery({
    queryKey: khoaNhanVien.ds(tham),
    queryFn: ({ signal }) => qtDsNhanVien(tham, { signal }),
    placeholderData: keepPreviousData,
  });
}

/**
 * Tạo tài khoản nhân viên. Biến của mutation chứa mật khẩu nên gcTime 0 (FA 4.8): mutation không
 * còn được dùng thì bị thu gom ngay. gcTime không tự xóa `variables` khi còn observer, nên màn hình
 * vẫn phải gọi reset() sau khi có kết quả (xem NhanVienTaoDialog).
 */
export function useTaoNhanVienMutation(tuyChon: TuyChonGhi<NhanVien> = {}) {
  const queryClient = useQueryClient();
  return useMutation<NhanVien, ApiError, NhanVienTaoMoiRequest>({
    mutationFn: qtTaoNhanVien,
    gcTime: 0,
    onSuccess: (duLieu) => {
      void queryClient.invalidateQueries({
        queryKey: TIEN_TO_KHOA.quanTriNhanVien,
      });
      tuyChon.onSuccess?.(duLieu);
    },
    onError: tuyChon.onError,
  });
}

export type SuaNhanVienBien = {
  maNguoiDung: string;
  yeuCau: NhanVienCapNhatRequest;
};

/** Sửa họ tên, email. Không có mật khẩu trong yêu cầu nên không cần gcTime 0. */
export function useSuaNhanVienMutation(tuyChon: TuyChonGhi<NhanVien> = {}) {
  const queryClient = useQueryClient();
  return useMutation<NhanVien, ApiError, SuaNhanVienBien>({
    mutationFn: ({ maNguoiDung, yeuCau }) => qtSuaNhanVien(maNguoiDung, yeuCau),
    onSuccess: (duLieu) => {
      void queryClient.invalidateQueries({
        queryKey: TIEN_TO_KHOA.quanTriNhanVien,
      });
      tuyChon.onSuccess?.(duLieu);
    },
    onError: tuyChon.onError,
  });
}
