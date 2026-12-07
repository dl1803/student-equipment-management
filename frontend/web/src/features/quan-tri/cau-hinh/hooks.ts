"use client";

// Truy vấn và thao tác ghi cấu hình quy định mượn, phí trả trễ, khung phạt (FA 4.7; FC 5.4).
// Sở hữu: Long.
// Mặc định QueryClient: staleTime 0, retry 0; mutation networkMode "always", không cập nhật lạc
// quan. Ghi thành công thì đánh dấu lỗi thời dữ liệu của chính tài nguyên (FA 4.7).
import {
  keepPreviousData,
  useMutation,
  useQuery,
  useQueryClient,
} from "@tanstack/react-query";
import type { ApiError } from "@/shared/api/apiError";
import { taiTatCaTrang } from "@/shared/api/phanTrang";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import {
  khoaKhungPhat,
  khoaLoaiNguon,
  khoaPhiTre,
  khoaQuyDinhMuon,
  khoaThamSo,
  qtCapNhatPhiTre,
  qtCapNhatQuyDinhMuon,
  qtCapNhatThamSo,
  qtDsKhungPhat,
  qtDsLoaiThietBi,
  qtLayQuyDinhMuon,
  qtLayThamSo,
  qtSuaKhungPhat,
  qtTaoKhungPhat,
  qtTatKhungPhat,
  qtXoaKhungPhat,
  type CapNhatQuyDinhMuonRequest,
  type DsKhungPhatParams,
  type DsLoaiParams,
  type KhungPhat,
  type KhungPhatRequest,
  type PhiTre,
  type PhiTreRequest,
  type QuyDinhNhom,
  type ThamSoHeThong,
} from "./api";

/** Tùy chọn gắn vào mutation ở nơi dùng (ví dụ gắn lỗi theo trường vào biểu mẫu). */
type TuyChonGhi<TData> = {
  onSuccess?: (duLieu: TData) => void;
  onError?: (loi: ApiError) => void;
};

export function useQuyDinhMuonQuery() {
  return useQuery({
    queryKey: khoaQuyDinhMuon.hienTai(),
    queryFn: ({ signal }) => qtLayQuyDinhMuon({ signal }),
  });
}

/** Lưu quy định của MỘT nhóm: thay thế toàn bộ dòng chung và danh sách ngoại lệ (UI-Screens 7.5). */
export function useLuuQuyDinhMuonMutation(
  tuyChon: TuyChonGhi<QuyDinhNhom> = {},
) {
  const queryClient = useQueryClient();
  return useMutation<QuyDinhNhom, ApiError, CapNhatQuyDinhMuonRequest>({
    mutationFn: qtCapNhatQuyDinhMuon,
    onSuccess: (duLieu) => {
      void queryClient.invalidateQueries({
        queryKey: TIEN_TO_KHOA.quanTriQuyDinhMuon,
      });
      tuyChon.onSuccess?.(duLieu);
    },
    onError: tuyChon.onError,
  });
}

/** Mọi loại thiết bị, gồm cả loại đã ngưng sử dụng (hiển thị kèm nhãn), để chọn loại ngoại lệ. */
export function useTatCaLoaiQuery() {
  return useQuery({
    queryKey: khoaLoaiNguon.tatCa(),
    queryFn: ({ signal }) =>
      taiTatCaTrang((trang, kichThuoc) =>
        qtDsLoaiThietBi({ trang, kichThuoc }, { signal }),
      ),
  });
}

// ---------- Phí trả trễ theo loại (SCR-QT-06) ----------

/** Danh sách loại thiết bị phân trang; phí hiện tại là `phiTreMoiNgay` của từng loại (UI-Screens 7.6). */
export function usePhiTreQuery(tham: DsLoaiParams) {
  return useQuery({
    queryKey: khoaPhiTre.ds(tham),
    queryFn: ({ signal }) => qtDsLoaiThietBi(tham, { signal }),
    placeholderData: keepPreviousData,
  });
}

export type LuuPhiTreBien = { maLoai: string; yeuCau: PhiTreRequest };

/**
 * Lưu phí trả trễ của một loại. FA 4.7: đánh dấu lỗi thời danh sách của chính màn hình
 * (quan-tri/phi-tre) và danh sách loại ở danh mục (quan-tri/loai-thiet-bi).
 */
export function useLuuPhiTreMutation(tuyChon: TuyChonGhi<PhiTre> = {}) {
  const queryClient = useQueryClient();
  return useMutation<PhiTre, ApiError, LuuPhiTreBien>({
    mutationFn: ({ maLoai, yeuCau }) => qtCapNhatPhiTre(maLoai, yeuCau),
    onSuccess: (duLieu) => {
      for (const queryKey of [
        TIEN_TO_KHOA.quanTriPhiTre,
        TIEN_TO_KHOA.quanTriLoaiThietBi,
      ]) {
        void queryClient.invalidateQueries({ queryKey });
      }
      tuyChon.onSuccess?.(duLieu);
    },
    onError: tuyChon.onError,
  });
}


// ---------- Khung phạt hư hỏng (SCR-QT-07) ----------

/** Danh sách khung phạt phân trang, gồm cả khung đã tắt; máy chủ sắp xếp (UI-Screens 7.7). */
export function useKhungPhatQuery(tham: DsKhungPhatParams) {
  return useQuery({
    queryKey: khoaKhungPhat.ds(tham),
    queryFn: ({ signal }) => qtDsKhungPhat(tham, { signal }),
    placeholderData: keepPreviousData,
  });
}

/** maKhung null: thêm khung mới (POST); có mã: sửa (PUT). */
export type LuuKhungPhatBien = {
  maKhung: string | null;
  yeuCau: KhungPhatRequest;
};

export function useLuuKhungPhatMutation(tuyChon: TuyChonGhi<KhungPhat> = {}) {
  const queryClient = useQueryClient();
  return useMutation<KhungPhat, ApiError, LuuKhungPhatBien>({
    mutationFn: ({ maKhung, yeuCau }) =>
      maKhung === null
        ? qtTaoKhungPhat(yeuCau)
        : qtSuaKhungPhat(maKhung, yeuCau),
    onSuccess: (duLieu) => {
      void queryClient.invalidateQueries({
        queryKey: TIEN_TO_KHOA.quanTriKhungPhat,
      });
      tuyChon.onSuccess?.(duLieu);
    },
    onError: tuyChon.onError,
  });
}

export function useXoaKhungPhatMutation(tuyChon: TuyChonGhi<void> = {}) {
  const queryClient = useQueryClient();
  return useMutation<void, ApiError, string>({
    mutationFn: qtXoaKhungPhat,
    onSuccess: () => {
      void queryClient.invalidateQueries({
        queryKey: TIEN_TO_KHOA.quanTriKhungPhat,
      });
      tuyChon.onSuccess?.();
    },
    onError: tuyChon.onError,
  });
}

export function useTatKhungPhatMutation(tuyChon: TuyChonGhi<KhungPhat> = {}) {
  const queryClient = useQueryClient();
  return useMutation<KhungPhat, ApiError, string>({
    mutationFn: qtTatKhungPhat,
    onSuccess: (duLieu) => {
      void queryClient.invalidateQueries({
        queryKey: TIEN_TO_KHOA.quanTriKhungPhat,
      });
      tuyChon.onSuccess?.(duLieu);
    },
    onError: tuyChon.onError,
  });
}

// ---------- Tham số hệ thống (SCR-QT-08) ----------

export function useThamSoQuery() {
  return useQuery({
    queryKey: khoaThamSo.hienTai(),
    queryFn: ({ signal }) => qtLayThamSo({ signal }),
  });
}

/** Lưu TOÀN BỘ bộ tham số một lần (UI-Screens 7.8); không có thao tác lưu từng trường. */
export function useLuuThamSoMutation(tuyChon: TuyChonGhi<ThamSoHeThong> = {}) {
  const queryClient = useQueryClient();
  return useMutation<ThamSoHeThong, ApiError, ThamSoHeThong>({
    mutationFn: qtCapNhatThamSo,
    onSuccess: (duLieu) => {
      void queryClient.invalidateQueries({
        queryKey: TIEN_TO_KHOA.quanTriThamSo,
      });
      tuyChon.onSuccess?.(duLieu);
    },
    onError: tuyChon.onError,
  });
}

