"use client";

// Truy vấn và thao tác ghi của SCR-NV-12 (FA 4.7; FC 5.4). Sở hữu: Thịnh.
import {
  keepPreviousData,
  useMutation,
  useQuery,
  useQueryClient,
} from "@tanstack/react-query";
import type { ApiError } from "@/shared/api/apiError";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type { BienBanViPham, LapBienBanRequest } from "@/shared/api/types";
import {
  khoaQuaHan30Ngay,
  quayDsPhieuQuaHan30Ngay,
  quayLapBienBanViPham,
  type DsQuaHan30NgayParams,
} from "./api";

export function useDsQuaHan30NgayQuery(
  tham: DsQuaHan30NgayParams,
  tuyChon: { enabled: boolean },
) {
  return useQuery({
    queryKey: khoaQuaHan30Ngay.ds(tham),
    queryFn: ({ signal }) => quayDsPhieuQuaHan30Ngay(tham, { signal }),
    placeholderData: keepPreviousData,
    enabled: tuyChon.enabled,
  });
}

/**
 * Lập biên bản mất. Thành công → đánh dấu lỗi thời quay/bien-ban, quay/phieu-muon, quay/sinh-vien
 * (FA 4.7). Không cập nhật lạc quan, không tự gửi lại.
 */
export function useLapBienBanMatMutation(tuyChon: {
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
