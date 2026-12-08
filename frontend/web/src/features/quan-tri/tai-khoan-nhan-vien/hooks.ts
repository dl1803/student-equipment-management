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
import { taiTatCaTrang } from "@/shared/api/phanTrang";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import {
  khoaNhanVien,
  khoaPhongNguon,
  qtCapNhatQuyenPhong,
  qtDatLaiMatKhauNhanVien,
  qtDsNhanVien,
  qtDsPhongThietBi,
  qtKhoaNhanVien,
  qtMoKhoaNhanVien,
  qtSuaNhanVien,
  qtTaoNhanVien,
  type DatLaiMatKhauRequest,
  type DsNhanVienParams,
  type NhanVien,
  type NhanVienCapNhatRequest,
  type NhanVienTaoMoiRequest,
  type QuyenPhongRequest,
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

/** Mọi phòng thiết bị, làm nguồn chọn quyền phòng (UI-Screens 7.9: GET /quan-tri/phong-thiet-bi). */
export function useTatCaPhongQuery() {
  return useQuery({
    queryKey: khoaPhongNguon.tatCa(),
    queryFn: ({ signal }) =>
      taiTatCaTrang((trang, kichThuoc) =>
        qtDsPhongThietBi({ trang, kichThuoc }, { signal }),
      ),
  });
}

/** Khóa tài khoản: POST .../khoa, không body. Biến của mutation là mã người dùng. */
export function useKhoaNhanVienMutation(tuyChon: TuyChonGhi<NhanVien> = {}) {
  const queryClient = useQueryClient();
  return useMutation<NhanVien, ApiError, string>({
    mutationFn: qtKhoaNhanVien,
    onSuccess: (duLieu) => {
      void queryClient.invalidateQueries({
        queryKey: TIEN_TO_KHOA.quanTriNhanVien,
      });
      tuyChon.onSuccess?.(duLieu);
    },
    onError: tuyChon.onError,
  });
}

/** Mở khóa: POST .../mo-khoa, không body; áp dụng cho cả Bị khóa và Tạm khóa đăng nhập. */
export function useMoKhoaNhanVienMutation(tuyChon: TuyChonGhi<NhanVien> = {}) {
  const queryClient = useQueryClient();
  return useMutation<NhanVien, ApiError, string>({
    mutationFn: qtMoKhoaNhanVien,
    onSuccess: (duLieu) => {
      void queryClient.invalidateQueries({
        queryKey: TIEN_TO_KHOA.quanTriNhanVien,
      });
      tuyChon.onSuccess?.(duLieu);
    },
    onError: tuyChon.onError,
  });
}

export type CapNhatQuyenPhongBien = {
  maNguoiDung: string;
  yeuCau: QuyenPhongRequest;
};

/** Lưu quyền phòng: PUT thay thế toàn bộ danh sách phòng (kể cả rỗng). */
export function useCapNhatQuyenPhongMutation(
  tuyChon: TuyChonGhi<NhanVien> = {},
) {
  const queryClient = useQueryClient();
  return useMutation<NhanVien, ApiError, CapNhatQuyenPhongBien>({
    mutationFn: ({ maNguoiDung, yeuCau }) =>
      qtCapNhatQuyenPhong(maNguoiDung, yeuCau),
    onSuccess: (duLieu) => {
      void queryClient.invalidateQueries({
        queryKey: TIEN_TO_KHOA.quanTriNhanVien,
      });
      tuyChon.onSuccess?.(duLieu);
    },
    onError: tuyChon.onError,
  });
}

export type DatLaiMatKhauBien = {
  maNguoiDung: string;
  yeuCau: DatLaiMatKhauRequest;
};

/**
 * Đặt lại mật khẩu nhân viên. Biến của mutation chứa mật khẩu nên gcTime 0 (FA 4.8); màn hình vẫn
 * phải gọi reset() sau khi có kết quả (xem NhanVienDatLaiMatKhauDialog). Không làm đổi dữ liệu
 * của danh sách nên không đánh dấu lỗi thời truy vấn nào.
 */
export function useDatLaiMatKhauNhanVienMutation(
  tuyChon: TuyChonGhi<void> = {},
) {
  return useMutation<void, ApiError, DatLaiMatKhauBien>({
    mutationFn: ({ maNguoiDung, yeuCau }) =>
      qtDatLaiMatKhauNhanVien(maNguoiDung, yeuCau),
    gcTime: 0,
    onSuccess: () => tuyChon.onSuccess?.(),
    onError: tuyChon.onError,
  });
}
