"use client";

// SegmentedControl — CMP-08 Điều khiển phân đoạn (DS 8.3). Sở hữu: Thịnh (shared core).
// Dãy ô liền nhau, rộng bằng nhau, chữ type.label, viền color.border.control. Ô đang chọn: nền
// color.surface.selected, viền color.border.selected dày border.width.strong, kèm dấu check (dấu hiệu
// ngoài màu). Là nhóm nút chọn (role radiogroup) có tên nhóm; mũi tên trái/phải chuyển lựa chọn, chỉ ô
// đang chọn (hoặc ô đầu khi chưa chọn) nhận Tab. Có thể chưa chọn gì (Kết quả kiểm tra, SCR-NV-09).
import { useRef, type KeyboardEvent } from "react";
import { classNames } from "./classNames";
import { IconCheck } from "./icons/IconCheck";

export type SegmentedControlProps<T extends string> = {
  tenNhom: string;
  dsLuaChon: ReadonlyArray<{ giaTri: T; nhan: string }>;
  giaTri: T | null;
  onChange: (giaTri: T) => void;
  /** Đánh dấu lỗi (thiếu lựa chọn) theo DS 9.1; id phần tử lỗi để gắn aria-describedby. */
  idLoi?: string;
};

export function SegmentedControl<T extends string>({
  tenNhom,
  dsLuaChon,
  giaTri,
  onChange,
  idLoi,
}: SegmentedControlProps<T>) {
  const dsNut = useRef<Array<HTMLButtonElement | null>>([]);
  const chiSoChon = dsLuaChon.findIndex((l) => l.giaTri === giaTri);

  const khiNhanPhim = (e: KeyboardEvent<HTMLButtonElement>, i: number) => {
    const buoc = e.key === "ArrowRight" ? 1 : e.key === "ArrowLeft" ? -1 : 0;
    if (buoc === 0) return;
    e.preventDefault();
    const moi = (i + buoc + dsLuaChon.length) % dsLuaChon.length;
    const muc = dsLuaChon[moi];
    if (muc === undefined) return;
    onChange(muc.giaTri);
    dsNut.current[moi]?.focus();
  };

  return (
    <div
      role="radiogroup"
      aria-label={tenNhom}
      aria-invalid={idLoi !== undefined || undefined}
      aria-describedby={idLoi}
      className="grid auto-cols-fr grid-flow-col"
    >
      {dsLuaChon.map((l, i) => {
        const chon = l.giaTri === giaTri;
        return (
          <button
            key={l.giaTri}
            ref={(el) => {
              dsNut.current[i] = el;
            }}
            type="button"
            role="radio"
            aria-checked={chon}
            tabIndex={chon || (chiSoChon === -1 && i === 0) ? 0 : -1}
            onClick={() => onChange(l.giaTri)}
            onKeyDown={(e) => khiNhanPhim(e, i)}
            className={classNames(
              // Cột hẹp (SCR-NV-09 nhiều thiết bị): chữ xuống dòng trong ô thay vì tràn; ô cao tối thiểu control.md.
              "flex min-h-control-md min-w-0 items-center justify-center gap-1 border px-3 py-1 text-center type-label transition-colors",
              "first:rounded-l-md last:rounded-r-md",
              chon
                ? "border-[length:var(--ds-border-width-strong)] border-border-selected bg-surface-selected text-text-primary"
                : idLoi !== undefined
                  ? "border-border-error bg-surface-default text-text-primary"
                  : "border-border-control bg-surface-default text-text-primary hover:bg-surface-subtle",
            )}
          >
            {chon ? <IconCheck kichThuoc="sm" /> : null}
            {l.nhan}
          </button>
        );
      })}
    </div>
  );
}
