"use client";

// Truy vấn và thao tác ghi của SCR-QT-10 (FA 4.7; FC 5.4). Sở hữu: Thịnh.
// Hủy hoặc điều chỉnh thành công → đánh dấu lỗi thời quan-tri/bien-ban (FA 4.7). Không cập nhật lạc
// quan, không tự gửi lại.
import {
  keepPreviousData,
  useMutation,
  useQuery,
  useQueryClient,
} from "@tanstack/react-query";
import type { ApiError } from "@/shared/api/apiError";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type { BienBanViPham } from "@/shared/api/types";
import {
  khoaBienBanQuanTri,
  qtDieuChinhBienBanViPham,
  qtDsBienBanViPham,
  qtHuyBienBanViPham,
  type DsBienBanQuanTriParams,
} from "./api";

type TuyChonGhi = {
  onThanhCong: (bienBan: BienBanViPham) => void;
  onLoi: (loi: ApiError) => void;
};

export function useDsBienBanQuanTriQuery(tham: DsBienBanQuanTriParams) {
  return useQuery({
    queryKey: khoaBienBanQuanTri.ds(tham),
    queryFn: ({ signal }) => qtDsBienBanViPham(tham, { signal }),
    placeholderData: keepPreviousData,
  });
}

export function useHuyBienBanMutation(tuyChon: TuyChonGhi) {
  const queryClient = useQueryClient();
  return useMutation<BienBanViPham, ApiError, string>({
    mutationFn: qtHuyBienBanViPham,
    onError: tuyChon.onLoi,
    onSuccess: (bb) => {
      void queryClient.invalidateQueries({
        queryKey: TIEN_TO_KHOA.quanTriBienBan,
      });
      tuyChon.onThanhCong(bb);
    },
  });
}

export function useDieuChinhBienBanMutation(tuyChon: TuyChonGhi) {
  const queryClient = useQueryClient();
  return useMutation<
    BienBanViPham,
    ApiError,
    Parameters<typeof qtDieuChinhBienBanViPham>[0]
  >({
    mutationFn: qtDieuChinhBienBanViPham,
    onError: tuyChon.onLoi,
    onSuccess: (bb) => {
      void queryClient.invalidateQueries({
        queryKey: TIEN_TO_KHOA.quanTriBienBan,
      });
      tuyChon.onThanhCong(bb);
    },
  });
}
