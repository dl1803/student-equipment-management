"use client";

// Truy vấn và thao tác ghi của SCR-QT-11 (FA 4.7; FC 5.4). Sở hữu: Thịnh.
// Lập quyết định thành công → đánh dấu lỗi thời quan-tri/thanh-ly và quan-tri/thiet-bi (thiết bị
// chuyển Đã thanh lý). Không cập nhật lạc quan, không tự gửi lại.
import {
  keepPreviousData,
  useMutation,
  useQuery,
  useQueryClient,
} from "@tanstack/react-query";
import type { ApiError } from "@/shared/api/apiError";
import { taiTatCaTrang } from "@/shared/api/phanTrang";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type {
  LapQuyetDinhThanhLyRequest,
  QuyetDinhThanhLy,
} from "@/shared/api/types";
import {
  khoaThanhLy,
  qtDsChoQuyetDinhThanhLy,
  qtDsLoaiThietBi,
  qtDsPhongThietBi,
  qtDsThietBi,
  qtLapQuyetDinhThanhLy,
  type DsChoQuyetDinhParams,
  type DsThietBiParams,
} from "./api";

export function useChoQuyetDinhQuery(tham: DsChoQuyetDinhParams) {
  return useQuery({
    queryKey: khoaThanhLy.choQuyetDinh(tham),
    queryFn: ({ signal }) => qtDsChoQuyetDinhThanhLy(tham, { signal }),
    placeholderData: keepPreviousData,
  });
}

/** Nạp đủ các trang loại để tra tên theo maLoai (UI-Screens 7.11). */
export function useTatCaLoaiQuery() {
  return useQuery({
    queryKey: khoaThanhLy.loaiTatCa(),
    queryFn: ({ signal }) =>
      taiTatCaTrang((trang, kichThuoc) =>
        qtDsLoaiThietBi({ trang, kichThuoc }, { signal }),
      ),
  });
}

export function useTatCaPhongQuery(tuyChon: { enabled: boolean }) {
  return useQuery({
    queryKey: khoaThanhLy.phongTatCa(),
    queryFn: ({ signal }) =>
      taiTatCaTrang((trang, kichThuoc) =>
        qtDsPhongThietBi({ trang, kichThuoc }, { signal }),
      ),
    enabled: tuyChon.enabled,
  });
}

export function useThietBiDanhMucQuery(tham: DsThietBiParams) {
  return useQuery({
    queryKey: khoaThanhLy.thietBi(tham),
    queryFn: ({ signal }) => qtDsThietBi(tham, { signal }),
    placeholderData: keepPreviousData,
  });
}

export function useLapQuyetDinhMutation(tuyChon: {
  onThanhCong: (quyetDinh: QuyetDinhThanhLy) => void;
  onLoi: (loi: ApiError) => void;
}) {
  const queryClient = useQueryClient();
  return useMutation<QuyetDinhThanhLy, ApiError, LapQuyetDinhThanhLyRequest>({
    mutationFn: qtLapQuyetDinhThanhLy,
    onError: tuyChon.onLoi,
    onSuccess: (qd) => {
      for (const tienTo of [
        TIEN_TO_KHOA.quanTriThanhLy,
        TIEN_TO_KHOA.quanTriThietBi,
      ]) {
        void queryClient.invalidateQueries({ queryKey: tienTo });
      }
      tuyChon.onThanhCong(qd);
    },
  });
}
