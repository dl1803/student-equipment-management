"use client";

// Truy vấn và thao tác ghi của SCR-NV-10 (FA 4.7; FC 5.4). Sở hữu: Thịnh.
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import type { ApiError } from "@/shared/api/apiError";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type { BienBanViPham, LapBienBanRequest } from "@/shared/api/types";
import {
  khoaBienBan,
  quayDeXuatBienBan,
  quayDsKhungPhat,
  quayLapBienBanViPham,
} from "./api";

export function useDeXuatBienBanQuery(maPhieu: string | null) {
  return useQuery({
    queryKey: khoaBienBan.deXuat(maPhieu ?? ""),
    queryFn: ({ signal }) => quayDeXuatBienBan(maPhieu ?? "", { signal }),
    enabled: maPhieu !== null,
  });
}

/** Chỉ tải khi có khoản Hư hỏng cần chọn khung (review PR #113). */
export function useKhungPhatQuery(tuyChon: { enabled: boolean }) {
  return useQuery({
    queryKey: khoaBienBan.khungPhat(),
    queryFn: ({ signal }) => quayDsKhungPhat({ signal }),
    enabled: tuyChon.enabled,
  });
}

/**
 * Lập biên bản. Thành công → đánh dấu lỗi thời quay/bien-ban, quay/phieu-muon, quay/sinh-vien (FA 4.7).
 * Không cập nhật lạc quan, không tự gửi lại.
 */
export function useLapBienBanMutation(tuyChon: {
  onThanhCong: (bienBan: BienBanViPham) => void;
  onLoi: (loi: ApiError) => void;
}) {
  const queryClient = useQueryClient();
  return useMutation<BienBanViPham, ApiError, LapBienBanRequest>({
    mutationFn: quayLapBienBanViPham,
    onError: tuyChon.onLoi,
    onSuccess: (bienBan) => {
      for (const tienTo of [
        TIEN_TO_KHOA.quayBienBan,
        TIEN_TO_KHOA.quayPhieuMuon,
        TIEN_TO_KHOA.quaySinhVien,
      ]) {
        void queryClient.invalidateQueries({ queryKey: tienTo });
      }
      tuyChon.onThanhCong(bienBan);
    },
  });
}
