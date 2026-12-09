// Checkbox — CMP-07 Ô tích (DS 8.x). Sở hữu: Thịnh (shared core). Hiện thực ở D22-T.
// Ô tích gốc <input type="checkbox"> (Space chọn, trình đọc màn hình đọc đúng vai trò), ẩn hình gốc và vẽ
// ô vuông size.icon.md, radius.sm theo token. Cả hàng nhãn bấm được; vùng bấm tối thiểu size.control.sm.
// Dùng ở SCR-NV-12 (thiết bị cần lập biên bản mất) và SCR-QT-11 (thiết bị cần thanh lý).
import type { ReactNode } from "react";
import { classNames } from "./classNames";
import { IconCheck } from "./icons/IconCheck";

export type CheckboxProps = {
  id: string;
  nhan: ReactNode;
  checked: boolean;
  onChange: (checked: boolean) => void;
  disabled?: boolean;
  "aria-invalid"?: boolean;
  "aria-describedby"?: string;
};

export function Checkbox({
  id,
  nhan,
  checked,
  onChange,
  disabled = false,
  "aria-invalid": loi,
  "aria-describedby": moTaBoi,
}: CheckboxProps) {
  return (
    <label
      htmlFor={id}
      className={classNames(
        "inline-flex min-h-control-sm items-center gap-2",
        disabled ? "cursor-not-allowed" : "cursor-pointer",
      )}
    >
      <input
        id={id}
        type="checkbox"
        className="peer sr-only"
        checked={checked}
        disabled={disabled}
        aria-invalid={loi || undefined}
        aria-describedby={moTaBoi}
        onChange={(e) => onChange(e.target.checked)}
      />
      <span
        aria-hidden="true"
        className={classNames(
          "flex size-icon-md shrink-0 items-center justify-center rounded-sm border",
          "peer-focus-visible:outline-[length:var(--ds-border-width-strong)] peer-focus-visible:outline-offset-2 peer-focus-visible:outline-focus-ring",
          disabled
            ? "border-action-disabled-border bg-action-disabled-bg text-action-disabled-text"
            : checked
              ? "border-action-primary-bg bg-action-primary-bg text-text-inverse"
              : loi
                ? "border-border-error bg-surface-default"
                : "border-border-control bg-surface-default",
        )}
      >
        {checked ? <IconCheck kichThuoc="sm" /> : null}
      </span>
      <span
        className={classNames(
          "type-body",
          disabled ? "text-action-disabled-text" : "text-text-primary",
        )}
      >
        {nhan}
      </span>
    </label>
  );
}
