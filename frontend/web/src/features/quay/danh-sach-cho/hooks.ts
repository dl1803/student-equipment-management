"use client";

// Truy vấn và thao tác ghi của SCR-NV-13 (FA 4.7; FC 5.4). Sở hữu: Thịnh.
import {
  keepPreviousData,
  useMutation,
  useQuery,
  useQueryClient,
} from "@tanstack/react-query";
import type { ApiError } from "@/shared/api/apiError";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type { DangKyChoQuay } from "@/shared/api/types";
import {
  khoaDanhSachCho,
  quayChuyenLuotDanhSachCho,
  quayDsDanhSachCho,
  quayDsLoaiThietBi,
  type DsDanhSachChoParams,
  type DsLoaiThietBiParams,
} from "./api";

export function useDsDanhSachChoQuery(
  tham: DsDanhSachChoParams,
  tuyChon: { enabled: boolean },
) {
  return useQuery({
    queryKey: khoaDanhSachCho.ds(tham),
    queryFn: ({ signal }) => quayDsDanhSachCho(tham, { signal }),
    placeholderData: keepPreviousData,
    enabled: tuyChon.enabled,
  });
}

export function useDsLoaiThietBiQuery(
  tham: DsLoaiThietBiParams,
  tuyChon: { enabled: boolean },
) {
  return useQuery({
    queryKey: khoaDanhSachCho.loaiThietBi(tham),
    queryFn: ({ signal }) => quayDsLoaiThietBi(tham, { signal }),
    enabled: tuyChon.enabled,
  });
}

/**
 * Chuyển lượt. Thành công → đánh dấu lỗi thời quay/danh-sach-cho, quay/loai-thiet-bi (FA 4.7).
 * Không cập nhật lạc quan, không tự gửi lại.
 */
export function useChuyenLuotMutation(tuyChon: {
  onThanhCong: (dangKy: DangKyChoQuay) => void;
  onLoi: (loi: ApiError) => void;
}) {
  const queryClient = useQueryClient();
  return useMutation<DangKyChoQuay, ApiError, string>({
    mutationFn: quayChuyenLuotDanhSachCho,
    onError: tuyChon.onLoi,
    onSuccess: (dangKy) => {
      for (const tienTo of [
        TIEN_TO_KHOA.quayDanhSachCho,
        TIEN_TO_KHOA.quayLoaiThietBi,
      ]) {
        void queryClient.invalidateQueries({ queryKey: tienTo });
      }
      tuyChon.onThanhCong(dangKy);
    },
  });
}
