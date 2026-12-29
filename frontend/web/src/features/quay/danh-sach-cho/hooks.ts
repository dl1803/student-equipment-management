"use client";

// Truy vấn và thao tác ghi của SCR-NV-13 (FA 4.7; FC 5.4). Sở hữu: Thịnh.
import {
  keepPreviousData,
  useMutation,
  useQuery,
  useQueryClient,
} from "@tanstack/react-query";
import type { ApiError } from "@/shared/api/apiError";
import { taiTatCaTrang } from "@/shared/api/phanTrang";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type { DangKyChoQuay } from "@/shared/api/types";
import {
  khoaDanhSachCho,
  quayChuyenLuotDanhSachCho,
  quayDsDanhSachCho,
  quayDsLoaiThietBi,
  type DsDanhSachChoParams,
  type LocLoaiThietBi,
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

/** Nguồn ô lọc Loại thiết bị: tải đủ mọi trang (một dòng là một loại tại một phòng). */
export function useDsLoaiThietBiQuery(
  loc: LocLoaiThietBi,
  tuyChon: { enabled: boolean },
) {
  return useQuery({
    queryKey: khoaDanhSachCho.loaiThietBiTatCa(loc),
    queryFn: ({ signal }) =>
      taiTatCaTrang((trang, kichThuoc) =>
        quayDsLoaiThietBi({ ...loc, trang, kichThuoc }, { signal }),
      ),
    enabled: tuyChon.enabled,
  });
}

const LOI_XUNG_DOT = new Set(["TRANG_THAI_KHONG_HOP_LE", "XUNG_DOT_CAP_NHAT"]);

/**
 * Chuyển lượt. Thành công → đánh dấu lỗi thời quay/danh-sach-cho, quay/loai-thiet-bi (FA 4.7).
 * 409 (dữ liệu đã đổi ở máy chủ) cũng đánh dấu lỗi thời quay/loai-thiet-bi; danh sách chờ do màn
 * hình tải lại để báo kết quả. Không cập nhật lạc quan, không tự gửi lại.
 */
export function useChuyenLuotMutation(tuyChon: {
  onThanhCong: (dangKy: DangKyChoQuay) => void;
  onLoi: (loi: ApiError) => void;
}) {
  const queryClient = useQueryClient();
  return useMutation<DangKyChoQuay, ApiError, string>({
    mutationFn: quayChuyenLuotDanhSachCho,
    onError: (loi) => {
      if (loi.maLoi !== undefined && LOI_XUNG_DOT.has(loi.maLoi)) {
        void queryClient.invalidateQueries({
          queryKey: TIEN_TO_KHOA.quayLoaiThietBi,
        });
      }
      tuyChon.onLoi(loi);
    },
    // O-D32T-01: chờ danh sách chờ tải lại xong rồi mới báo "đã tải lại" (trước đó banner hiện
    // trong lúc bảng còn dữ liệu cũ). Thao tác vẫn khóa trong lúc chờ vì mutation chưa xong.
    onSuccess: async (dangKy) => {
      void queryClient.invalidateQueries({
        queryKey: TIEN_TO_KHOA.quayLoaiThietBi,
      });
      await queryClient.invalidateQueries({
        queryKey: TIEN_TO_KHOA.quayDanhSachCho,
      });
      tuyChon.onThanhCong(dangKy);
    },
  });
}
