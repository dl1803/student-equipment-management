"use client";

// Truy vấn báo cáo JSON của SCR-QT-12 (FA 4.11). Sở hữu: Thịnh.
// Chỉ gọi khi bấm Xem báo cáo (tham số đã chốt); không tự gửi lại khi lỗi (retry 0).
import { useQuery } from "@tanstack/react-query";
import { khoaBaoCao, qtBaoCao, type ThamBaoCao } from "./api";

export function useBaoCaoQuery(tham: ThamBaoCao | null) {
  return useQuery({
    queryKey: tham === null ? khoaBaoCao.chuaXem() : khoaBaoCao.xem(tham),
    queryFn: ({ signal }) => {
      if (tham === null) throw new Error("Chưa chọn báo cáo");
      return qtBaoCao(tham, { signal });
    },
    enabled: tham !== null,
  });
}
