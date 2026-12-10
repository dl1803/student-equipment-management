// @vitest-environment jsdom
// CMP-07 Ô tích (D22-T).
import { fireEvent, render, screen } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import { Checkbox } from "./Checkbox";

describe("Checkbox (CMP-07)", () => {
  it("là ô tích gốc có tên theo nhãn; bấm nhãn đổi trạng thái", () => {
    const onChange = vi.fn<(c: boolean) => void>();
    render(
      <Checkbox
        id="o1"
        nhan="LT-001 · Laptop"
        checked={false}
        onChange={onChange}
      />,
    );
    const o = screen.getByRole("checkbox", { name: "LT-001 · Laptop" });
    expect(o).toHaveProperty("checked", false);
    fireEvent.click(screen.getByText("LT-001 · Laptop"));
    expect(onChange).toHaveBeenCalledWith(true);
  });

  it("đã chọn → bấm gửi false; vô hiệu thì ô tích gốc disabled", () => {
    const onChange = vi.fn<(c: boolean) => void>();
    const { rerender } = render(
      <Checkbox id="o2" nhan="Mục" checked onChange={onChange} />,
    );
    fireEvent.click(screen.getByRole("checkbox", { name: "Mục" }));
    expect(onChange).toHaveBeenLastCalledWith(false);

    // Trình duyệt không kích hoạt ô tích disabled (jsdom vẫn phát change nên chỉ kiểm thuộc tính).
    rerender(
      <Checkbox id="o2" nhan="Mục" checked onChange={onChange} disabled />,
    );
    expect(screen.getByRole("checkbox", { name: "Mục" })).toHaveProperty(
      "disabled",
      true,
    );
  });

  it("chuyển aria-invalid và aria-describedby xuống ô tích", () => {
    render(
      <Checkbox
        id="o3"
        nhan="Mục"
        checked={false}
        onChange={() => {}}
        aria-invalid
        aria-describedby="loi-o3"
      />,
    );
    const o = screen.getByRole("checkbox", { name: "Mục" });
    expect(o.getAttribute("aria-invalid")).toBe("true");
    expect(o.getAttribute("aria-describedby")).toBe("loi-o3");
  });
});
