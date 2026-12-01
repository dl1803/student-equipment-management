"use client";

// Truy vấn của luồng Nhận trả (FA 4.7; FC 5.4). Sở hữu: Thịnh. Mặc định staleTime 0, retry 0.
import {
  keepPreviousData,
  useQuery,
  useQueryClient,
} from "@tanstack/react-query";
import { useCallback, useRef } from "react";
import type { BanGiaoThietBi } from "@/shared/api/types";
import {
  khoaNhanTra,
  quayBanGiaoThietBi,
  quayChiTietPhieuMuon,
  quayDsPhieuMuon,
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
