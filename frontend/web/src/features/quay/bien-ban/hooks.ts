"use client";

// Truy vấn và thao tác ghi của SCR-NV-10 (FA 4.7; FC 5.4). Sở hữu: Thịnh.
import {
  keepPreviousData,
  useMutation,
  useQuery,
  useQueryClient,
  type QueryClient,
} from "@tanstack/react-query";
import type { ApiError } from "@/shared/api/apiError";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type {
  BienBanViPham,
  LapBienBanRequest,
  XacNhanNhanDuResponse,
} from "@/shared/api/types";
import {
  khoaBienBan,
  quayDeXuatBienBan,
  quayDsBienBanViPham,
  quayGhiNhanDaNop,
  quayLayThongTinSinhVien,
  quayXacNhanNhanDuThietBi,
  type DsBienBanParams,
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

// ---------------- SCR-NV-11 ----------------

export function useDsBienBanQuery(tham: DsBienBanParams) {
  return useQuery({
    queryKey: khoaBienBan.ds(tham),
    queryFn: ({ signal }) => quayDsBienBanViPham(tham, { signal }),
    placeholderData: keepPreviousData,
  });
}

export function useHoSoSVQuery(maSV: string | null) {
  return useQuery({
    queryKey: khoaBienBan.hoSoSV(maSV ?? ""),
    queryFn: ({ signal }) => quayLayThongTinSinhVien(maSV ?? "", { signal }),
    enabled: maSV !== null,
  });
}

/** Ghi nhận đã nộp, xác nhận nhận đủ (FA 4.7): đánh dấu lỗi thời quay/bien-ban, quay/phieu-muon, quay/sinh-vien. */
function danhDauSauThuPhat(queryClient: QueryClient) {
  for (const tienTo of [
    TIEN_TO_KHOA.quayBienBan,
    TIEN_TO_KHOA.quayPhieuMuon,
    TIEN_TO_KHOA.quaySinhVien,
  ]) {
    void queryClient.invalidateQueries({ queryKey: tienTo });
  }
}

export function useGhiNhanDaNopMutation(tuyChon: {
  onThanhCong: (bienBan: BienBanViPham) => void;
  onLoi: (loi: ApiError) => void;
}) {
  const queryClient = useQueryClient();
  return useMutation<BienBanViPham, ApiError, string>({
    mutationFn: quayGhiNhanDaNop,
    onError: tuyChon.onLoi,
    onSuccess: (bb) => {
      danhDauSauThuPhat(queryClient);
      tuyChon.onThanhCong(bb);
    },
  });
}

export function useXacNhanNhanDuMutation(tuyChon: {
  onThanhCong: (kq: XacNhanNhanDuResponse) => void;
  onLoi: (loi: ApiError) => void;
}) {
  const queryClient = useQueryClient();
  return useMutation<XacNhanNhanDuResponse, ApiError, string>({
    mutationFn: quayXacNhanNhanDuThietBi,
    onError: tuyChon.onLoi,
    onSuccess: (kq) => {
      danhDauSauThuPhat(queryClient);
      tuyChon.onThanhCong(kq);
    },
  });
}
