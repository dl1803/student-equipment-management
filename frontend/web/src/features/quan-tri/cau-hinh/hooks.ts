"use client";

// Truy vấn và thao tác ghi cấu hình quy định mượn, phí trả trễ (FA 4.7; FC 5.4). Sở hữu: Long.
// Mặc định QueryClient: staleTime 0, retry 0; mutation networkMode "always", không cập nhật lạc
// quan. Ghi thành công thì đánh dấu lỗi thời dữ liệu của chính tài nguyên (FA 4.7).
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import type { ApiError } from "@/shared/api/apiError";
import { taiTatCaTrang } from "@/shared/api/phanTrang";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import {
  khoaLoaiNguon,
  khoaQuyDinhMuon,
  qtCapNhatQuyDinhMuon,
  qtDsLoaiThietBi,
  qtLayQuyDinhMuon,
  type CapNhatQuyDinhMuonRequest,
  type QuyDinhNhom,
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
