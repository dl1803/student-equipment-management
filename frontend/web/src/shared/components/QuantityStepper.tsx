// QuantityStepper — CMP-10 Bộ chọn số lượng (DS 8.3). Sở hữu: Thịnh (shared core).
// [Web] Nút giảm, ô nhập số, nút tăng (CMP-02, biểu tượng remove/add). Nút giảm vô hiệu ở mức tối
// thiểu, nút tăng vô hiệu ở mức tối đa; lý do là số lượng khả dụng hiển thị cùng dòng (ĐX-DS-11).
// Giá trị giữ dạng chuỗi để người dùng gõ tự do; kiểm tra giới hạn do màn hình (FormField) báo lỗi.
// Dùng ở SCR-NV-05 (nguồn Mượn trực tiếp, tối thiểu 1, tối đa soLuongKhaDung).
import { docSoNguyen } from "@/shared/format/docSo";
import { IconButton } from "./IconButton";
import { IconAdd } from "./icons/IconAdd";
import { IconRemove } from "./icons/IconRemove";
import { TextField } from "./TextField";

export type QuantityStepperProps = {
  id: string;
  giaTri: string;
  onChange: (giaTri: string) => void;
  toiThieu: number;
  toiDa: number;
  /** Phần tên truy cập của hai nút, ví dụ "số lượng Laptop" → "Giảm số lượng Laptop". */
  nhanTruyCap: string;
  disabled?: boolean;
  required?: boolean;
  "aria-invalid"?: boolean;
  "aria-describedby"?: string | undefined;
};

export function QuantityStepper({
  id,
  giaTri,
  onChange,
  toiThieu,
  toiDa,
  nhanTruyCap,
  disabled = false,
  ...aria
}: QuantityStepperProps) {
  const so = docSoNguyen(giaTri);
  const keoVe = (n: number) => Math.min(toiDa, Math.max(toiThieu, n));
  const coTheGiam = !disabled && so !== null && so > toiThieu;
  const coTheTang = !disabled && (so === null || so < toiDa);

  return (
    <div className="inline-flex items-center gap-1">
      <IconButton
        nhanTruyCap={`Giảm ${nhanTruyCap}`}
        bieuTuong={<IconRemove kichThuoc="lg" />}
        disabled={!coTheGiam}
        onClick={() => onChange(String(keoVe((so ?? toiThieu) - 1)))}
      />
      {/* Bọc cố định bề rộng: TextField luôn w-full nên không thu hẹp bằng className của ô. */}
      <div className="w-control-lg shrink-0">
        <TextField
          id={id}
          inputMode="numeric"
          value={giaTri}
          disabled={disabled}
          onChange={(e) => onChange(e.target.value)}
          className="text-center type-body-strong tabular-nums"
          {...aria}
        />
      </div>
      <IconButton
        nhanTruyCap={`Tăng ${nhanTruyCap}`}
        bieuTuong={<IconAdd kichThuoc="lg" />}
        disabled={!coTheTang}
        onClick={() => onChange(String(keoVe(so === null ? toiThieu : so + 1)))}
      />
    </div>
  );
}
