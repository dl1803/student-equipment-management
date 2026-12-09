"use client";

// Truy vấn và thao tác ghi của SCR-NV-14 (FA 4.7; FC 5.4). Sở hữu: Thịnh.
// Lập lịch, tiếp nhận, ghi hoàn thành → đánh dấu lỗi thời quay/bao-tri (FA 4.7). Không cập nhật lạc
// quan, không tự gửi lại.
import {
  keepPreviousData,
  useMutation,
  useQuery,
  useQueryClient,
} from "@tanstack/react-query";
import type { ApiError } from "@/shared/api/apiError";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type {
  BaoTriSuaChua,
  HoanThanhBaoTriRequest,
  LapBaoTriRequest,
} from "@/shared/api/types";
import {
  khoaBaoTri,
  quayDsChoTiepNhanSuaChua,
  quayDsThietBiDenHanBaoTri,
  quayHoanThanhBaoTri,
  quayLapBaoTri,
  type DsChoTiepNhanParams,
  type DsDenHanParams,
} from "./api";

export function useDsDenHanQuery(
  tham: DsDenHanParams,
  tuyChon: { enabled: boolean },
) {
  return useQuery({
    queryKey: khoaBaoTri.denHan(tham),
    queryFn: ({ signal }) => quayDsThietBiDenHanBaoTri(tham, { signal }),
    placeholderData: keepPreviousData,
    enabled: tuyChon.enabled,
  });
}

export function useDsChoTiepNhanQuery(
  tham: DsChoTiepNhanParams,
  tuyChon: { enabled: boolean },
) {
  return useQuery({
    queryKey: khoaBaoTri.choTiepNhan(tham),
    queryFn: ({ signal }) => quayDsChoTiepNhanSuaChua(tham, { signal }),
    placeholderData: keepPreviousData,
    enabled: tuyChon.enabled,
  });
}

type TuyChonGhi = {
  onThanhCong: (banGhi: BaoTriSuaChua) => void;
  onLoi: (loi: ApiError) => void;
};

export function useLapBaoTriMutation(tuyChon: TuyChonGhi) {
  const queryClient = useQueryClient();
  return useMutation<BaoTriSuaChua, ApiError, LapBaoTriRequest>({
    mutationFn: quayLapBaoTri,
    onError: tuyChon.onLoi,
    onSuccess: (banGhi) => {
      void queryClient.invalidateQueries({ queryKey: TIEN_TO_KHOA.quayBaoTri });
      tuyChon.onThanhCong(banGhi);
    },
  });
}

export function useHoanThanhBaoTriMutation(tuyChon: TuyChonGhi) {
  const queryClient = useQueryClient();
  return useMutation<
    BaoTriSuaChua,
    ApiError,
    { maBaoTri: string; yeuCau: HoanThanhBaoTriRequest }
  >({
    mutationFn: quayHoanThanhBaoTri,
    onError: tuyChon.onLoi,
    onSuccess: (banGhi) => {
      void queryClient.invalidateQueries({ queryKey: TIEN_TO_KHOA.quayBaoTri });
      tuyChon.onThanhCong(banGhi);
    },
  });
}
