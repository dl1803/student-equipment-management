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
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type {
  KetQuaKiemTraNguon,
  KiemTraNguonRequest,
  KiemTraThietBiRequest,
  LapPhieuMuonRequest,
  PhieuMuon,
  PhieuMuonQuayTomTatPage,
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
  quayChiTietPhieuMuon,
  quayDsPhieuMuon,
  quayLapPhieuMuon,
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

/**
 * Lập phiếu mượn (SCR-NV-06). Thành công → đánh dấu lỗi thời quay/phieu-yeu-cau, quay/danh-sach-cho,
 * quay/loai-thiet-bi, quay/phieu-muon (FA 4.7). Mặc định retry 0, không cập nhật lạc quan.
 */
export function useLapPhieuMuonMutation(tuyChon: {
  onThanhCong: (phieu: PhieuMuon) => void;
  onLoi: (loi: ApiError) => void;
}) {
  const queryClient = useQueryClient();
  return useMutation<PhieuMuon, ApiError, LapPhieuMuonRequest>({
    mutationFn: quayLapPhieuMuon,
    onError: tuyChon.onLoi,
    onSuccess: (phieu) => {
      tuyChon.onThanhCong(phieu);
      for (const tienTo of [
        TIEN_TO_KHOA.quayPhieuYeuCau,
        TIEN_TO_KHOA.quayDanhSachCho,
        TIEN_TO_KHOA.quayLoaiThietBi,
        TIEN_TO_KHOA.quayPhieuMuon,
      ]) {
        void queryClient.invalidateQueries({ queryKey: tienTo });
      }
    },
  });
}

/**
 * Tải phiếu đang mượn của SV (ĐX-UF-06): sau khi mất phản hồi lập phiếu, NV kiểm tra phiếu đã được lập
 * chưa trước khi lập lại. Mỗi lần gọi là một lần tải mới.
 */
export function useTaiPhieuDangMuonCuaSV(): (
  maSV: string,
) => Promise<PhieuMuonQuayTomTatPage> {
  const queryClient = useQueryClient();
  return useCallback(
    (maSV: string) => {
      const tham = {
        maSV,
        trangThai: "DANG_MUON" as const,
        trang: 1,
        kichThuoc: 20,
      };
      return queryClient.fetchQuery({
        queryKey: khoaGiaoThietBi.phieuMuon(tham),
        queryFn: ({ signal }) => quayDsPhieuMuon(tham, { signal }),
        staleTime: 0,
      });
    },
    [queryClient],
  );
}

/** Tải chi tiết phiếu mượn (mỗi lần gọi là một lần tải mới). */
export function useTaiChiTietPhieuMuon(): (
  maPhieu: string,
) => Promise<PhieuMuon> {
  const queryClient = useQueryClient();
  return useCallback(
    (maPhieu: string) =>
      queryClient.fetchQuery({
        queryKey: khoaGiaoThietBi.chiTietPhieuMuon(maPhieu),
        queryFn: ({ signal }) => quayChiTietPhieuMuon(maPhieu, { signal }),
        staleTime: 0,
      }),
    [queryClient],
  );
}
