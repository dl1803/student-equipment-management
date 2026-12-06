// ComparePanel — CMP-22 Khối đối chiếu (DS 8.4; UI-Screens 6.9). Sở hữu: Thịnh (shared core).
// Hai cột bằng nhau, luôn cạnh nhau từ 1024 px (ĐX-DS-07): bên trái "Lúc giao" nền color.surface.subtle,
// chỉ đọc; bên phải "Lúc trả" nền color.surface.default, phần nhập do màn hình truyền vào. Tiêu đề cột
// type.title-card.
import type { ReactNode } from "react";

export type ComparePanelProps = {
  /** Mô tả tình trạng ban đầu và ảnh lúc giao (chỉ đọc). */
  lucGiao: ReactNode;
  /** Ô mô tả, khu đính ảnh, kết quả kiểm tra, khung phạt lúc trả. */
  lucTra: ReactNode;
};

export function ComparePanel({ lucGiao, lucTra }: ComparePanelProps) {
  return (
    <div className="grid grid-cols-2 gap-4">
      <section
        aria-label="Lúc giao"
        className="flex flex-col gap-3 rounded-md bg-surface-subtle p-4"
      >
        <h4 className="type-title-card text-text-primary">Lúc giao</h4>
        {lucGiao}
      </section>
      <section
        aria-label="Lúc trả"
        className="flex flex-col gap-3 rounded-md border border-border-subtle bg-surface-default p-4"
      >
        <h4 className="type-title-card text-text-primary">Lúc trả</h4>
        {lucTra}
      </section>
    </div>
  );
}
