"use client";

// Truy vấn của luồng Nhận trả (FA 4.7; FC 5.4). Sở hữu: Thịnh. Mặc định staleTime 0, retry 0.
import {
  keepPreviousData,
  useMutation,
  useQuery,
  useQueryClient,
} from "@tanstack/react-query";
import type { ApiError } from "@/shared/api/apiError";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import { useCallback, useRef } from "react";
import type {
  BanGiaoThietBi,
  GhiKetQuaKiemTraRequest,
  PhieuMuon,
} from "@/shared/api/types";
import {
  khoaNhanTra,
  quayBanGiaoThietBi,
  quayChiTietPhieuMuon,
  quayDsKhungPhat,
  quayDsPhieuMuon,
  quayGhiKetQuaKiemTra,
  type DsPhieuMuonParams,
} from "./api";

/** Tra bàn giao theo mã thiết bị; mỗi lần gọi là một lần tra mới (NV chủ động nhấn Enter). */
export function useTraBanGiao(): (
  maThietBi: string,
) => Promise<BanGiaoThietBi> {
  const queryClient = useQueryClient();
  const lan = useRef(0);
  return useCallback(
    (maThietBi: string) => {
      lan.current += 1;
      return queryClient.fetchQuery({
        queryKey: khoaNhanTra.banGiao(maThietBi, lan.current),
        queryFn: ({ signal }) => quayBanGiaoThietBi(maThietBi, { signal }),
        gcTime: 0,
      });
    },
    [queryClient],
  );
}

export function useDsPhieuCuaSVQuery(
  tham: DsPhieuMuonParams,
  tuyChon: { enabled: boolean },
) {
  return useQuery({
    queryKey: khoaNhanTra.dsPhieu(tham),
    queryFn: ({ signal }) => quayDsPhieuMuon(tham, { signal }),
    placeholderData: keepPreviousData,
    enabled: tuyChon.enabled,
  });
}

export function useChiTietPhieuQuery(maPhieu: string | null) {
  return useQuery({
    queryKey: khoaNhanTra.chiTiet(maPhieu ?? ""),
    queryFn: ({ signal }) => quayChiTietPhieuMuon(maPhieu ?? "", { signal }),
    enabled: maPhieu !== null,
  });
}

export function useKhungPhatQuery() {
  return useQuery({
    queryKey: khoaNhanTra.khungPhat(),
    queryFn: ({ signal }) => quayDsKhungPhat({ signal }),
  });
}

/**
 * Ghi kết quả kiểm tra. Thành công: đặt chi tiết phiếu theo phản hồi, đánh dấu lỗi thời quay/phieu-muon,
 * quay/danh-sach-cho, quay/loai-thiet-bi, quay/bao-tri (FA 4.7). Không cập nhật lạc quan, không tự gửi lại.
 */
export function useGhiKetQuaMutation(tuyChon: {
  onThanhCong: (phieu: PhieuMuon) => void;
  onLoi: (loi: ApiError) => void;
}) {
  const queryClient = useQueryClient();
  return useMutation<
    PhieuMuon,
    ApiError,
    { maPhieu: string; yeuCau: GhiKetQuaKiemTraRequest }
  >({
    mutationFn: quayGhiKetQuaKiemTra,
    onError: tuyChon.onLoi,
    onSuccess: (phieu) => {
      queryClient.setQueryData(khoaNhanTra.chiTiet(phieu.maPhieu), phieu);
      for (const tienTo of [
        TIEN_TO_KHOA.quayDanhSachCho,
        TIEN_TO_KHOA.quayLoaiThietBi,
        TIEN_TO_KHOA.quayBaoTri,
      ]) {
        void queryClient.invalidateQueries({ queryKey: tienTo });
      }
      // quay/phieu-muon trừ chi tiết vừa đặt (đã là dữ liệu mới nhất).
      const khoaChiTiet = JSON.stringify(khoaNhanTra.chiTiet(phieu.maPhieu));
      void queryClient.invalidateQueries({
        queryKey: TIEN_TO_KHOA.quayPhieuMuon,
        predicate: (q) => JSON.stringify(q.queryKey) !== khoaChiTiet,
      });
      tuyChon.onThanhCong(phieu);
    },
  });
}
