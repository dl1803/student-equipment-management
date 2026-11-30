"use client";

// Truy vấn của luồng Giao thiết bị (FA 4.7; FC 5.4). Sở hữu: Thịnh.
// Mặc định QueryClient: staleTime 0, retry 0. Quét thẻ là GET không tác dụng phụ nhưng do NV chủ động
// gọi (Enter), nên dùng fetchQuery thay vì truy vấn tự chạy theo state.
import {
  keepPreviousData,
  useMutation,
  useQuery,
  useQueryClient,
} from "@tanstack/react-query";
import { useCallback, useRef } from "react";
import type { ApiError } from "@/shared/api/apiError";
import type {
  KetQuaKiemTraNguon,
  KiemTraNguonRequest,
  KiemTraThietBiRequest,
  SinhVienTheInfo,
  ThietBiKiemTra,
} from "@/shared/api/types";
import {
  khoaGiaoThietBi,
  quayDsDanhSachCho,
  quayDsLoaiThietBi,
  quayDsPhieuYeuCauMuon,
  quayKiemTraNguonGiao,
  quayKiemTraThietBiGiao,
  quayLayThongTinSinhVien,
  type DsDangKyChoParams,
  type DsLoaiThietBiParams,
  type DsPhieuDaDuyetParams,
} from "./api";

/** Tra cứu SV theo mã thẻ; mỗi lần gọi là một lần tra cứu mới (không dùng kết quả cũ). */
export function useTraCuuSinhVien(): (
  maThe: string,
) => Promise<SinhVienTheInfo> {
  const queryClient = useQueryClient();
  const lan = useRef(0);
  return useCallback(
    (maThe: string) => {
      lan.current += 1;
      return queryClient.fetchQuery({
        queryKey: khoaGiaoThietBi.sinhVienTheoThe(maThe, lan.current),
        queryFn: ({ signal }) => quayLayThongTinSinhVien(maThe, { signal }),
        gcTime: 0,
      });
    },
    [queryClient],
  );
}

// ---------------- SCR-NV-05: danh sách nguồn và kiểm tra nguồn ----------------

export function usePhieuDaDuyetQuery(
  tham: DsPhieuDaDuyetParams,
  tuyChon: { enabled: boolean },
) {
  return useQuery({
    queryKey: khoaGiaoThietBi.phieuDaDuyet(tham),
    queryFn: ({ signal }) => quayDsPhieuYeuCauMuon(tham, { signal }),
    placeholderData: keepPreviousData,
    enabled: tuyChon.enabled,
  });
}

export function useDangKyChoQuery(
  tham: DsDangKyChoParams,
  tuyChon: { enabled: boolean },
) {
  return useQuery({
    queryKey: khoaGiaoThietBi.dangKyCho(tham),
    queryFn: ({ signal }) => quayDsDanhSachCho(tham, { signal }),
    placeholderData: keepPreviousData,
    enabled: tuyChon.enabled,
  });
}

export function useLoaiThietBiQuery(
  tham: DsLoaiThietBiParams,
  tuyChon: { enabled: boolean },
) {
  return useQuery({
    queryKey: khoaGiaoThietBi.loaiThietBi(tham),
    queryFn: ({ signal }) => quayDsLoaiThietBi(tham, { signal }),
    placeholderData: keepPreviousData,
    enabled: tuyChon.enabled,
  });
}

/**
 * POST kiểm tra nguồn: không tác dụng phụ nên không đánh dấu lỗi thời gì khi thành công. Mutation
 * vì NV chủ động bấm và thân là dữ liệu chọn (mặc định retry 0, networkMode always).
 */
export function useKiemTraNguonMutation() {
  return useMutation<KetQuaKiemTraNguon, ApiError, KiemTraNguonRequest>({
    mutationFn: quayKiemTraNguonGiao,
  });
}

/** POST kiểm tra thiết bị (SCR-NV-06): không tác dụng phụ; mỗi mã NV nhập là một lần kiểm tra. */
export function useKiemTraThietBiMutation() {
  return useMutation<ThietBiKiemTra, ApiError, KiemTraThietBiRequest>({
    mutationFn: quayKiemTraThietBiGiao,
  });
}
