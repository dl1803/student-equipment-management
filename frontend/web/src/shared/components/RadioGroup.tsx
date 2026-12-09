// RadioGroup — CMP-07 Nút chọn (DS 8.x). Sở hữu: Thịnh (shared core). Hiện thực ở D24-T.
// Nhóm nút chọn gốc <input type="radio"> trong <fieldset> có <legend> là tên nhóm (trình đọc màn hình
// đọc tên nhóm; mũi tên chuyển lựa chọn, Space chọn). Hình tròn size.icon.md, radius.full theo token;
// cả hàng nhãn bấm được, vùng bấm tối thiểu size.control.sm. Dùng ở SCR-NV-14 (Kết quả bảo trì).
import type { Ref } from "react";
import { IconError } from "./icons/IconError";
import { classNames } from "./classNames";

export type RadioGroupProps<T extends string = string> = {
  /** Tên nhóm hiển thị (legend) cho cả người nhìn và trình đọc màn hình (DS CMP-07). */
  tenNhom: string;
  name: string;
  dsLuaChon: ReadonlyArray<{ giaTri: T; nhan: string }>;
  giaTri: T | null;
  onChange: (giaTri: T) => void;
  batBuoc?: boolean;
  disabled?: boolean;
  /** Thông báo lỗi của nhóm (React Hook Form hoặc errors của máy chủ). */
  loi?: string;
  /**
   * Gắn vào nút đang chọn (chưa chọn thì nút đầu tiên) để React Hook Form đưa tiêu điểm tới nhóm khi
   * có lỗi (`field.ref` của Controller, ganLoiMayChu/setFocus).
   */
  ref?: Ref<HTMLInputElement>;
};

export function RadioGroup<T extends string = string>({
  tenNhom,
  name,
  dsLuaChon,
  giaTri,
  onChange,
  batBuoc = false,
  disabled = false,
  loi,
  ref,
}: RadioGroupProps<T>) {
  const idLoi = loi ? `${name}-loi` : undefined;
  const giaTriNhanRef = dsLuaChon.some((lc) => lc.giaTri === giaTri)
    ? giaTri
    : (dsLuaChon[0]?.giaTri ?? null);
  return (
    <fieldset
      className="flex flex-col gap-field-label"
      aria-invalid={loi ? true : undefined}
      aria-describedby={idLoi}
    >
      <legend className="type-label text-text-primary">
        {tenNhom}
        {batBuoc ? <span aria-hidden="true"> *</span> : null}
      </legend>
      <div className="flex flex-col gap-1">
        {dsLuaChon.map((lc) => {
          const id = `${name}-${lc.giaTri}`;
          const chon = giaTri === lc.giaTri;
          return (
            <label
              key={lc.giaTri}
              htmlFor={id}
              className={classNames(
                "inline-flex min-h-control-sm items-center gap-2",
                disabled ? "cursor-not-allowed" : "cursor-pointer",
              )}
            >
              <input
                ref={lc.giaTri === giaTriNhanRef ? ref : undefined}
                id={id}
                type="radio"
                name={name}
                value={lc.giaTri}
                className="peer sr-only"
                checked={chon}
                disabled={disabled}
                required={batBuoc}
                onChange={() => onChange(lc.giaTri)}
              />
              <span
                aria-hidden="true"
                className={classNames(
                  "flex size-icon-md shrink-0 items-center justify-center rounded-full border",
                  "peer-focus-visible:outline-[length:var(--ds-border-width-strong)] peer-focus-visible:outline-offset-2 peer-focus-visible:outline-focus-ring",
                  disabled
                    ? "border-action-disabled-border bg-action-disabled-bg"
                    : chon
                      ? "border-action-primary-bg bg-action-primary-bg"
                      : loi
                        ? "border-border-error bg-surface-default"
                        : "border-border-control bg-surface-default",
                )}
              >
                {chon ? (
                  <span className="size-2 rounded-full bg-text-inverse" />
                ) : null}
              </span>
              <span
                className={classNames(
                  "type-body",
                  disabled ? "text-action-disabled-text" : "text-text-primary",
                )}
              >
                {lc.nhan}
              </span>
            </label>
          );
        })}
      </div>
      {loi ? (
        <p
          id={idLoi}
          role="alert"
          className="flex items-start gap-1 type-caption text-tone-danger-text"
        >
          <IconError kichThuoc="sm" />
          <span>{loi}</span>
        </p>
      ) : null}
    </fieldset>
  );
}
