// @vitest-environment jsdom
// CMP-07 Nút chọn (D24-T).
import { createRef } from "react";
import { fireEvent, render, screen } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import { RadioGroup } from "./RadioGroup";

const DS = [
  { giaTri: "A", nhan: "Đưa về Sẵn sàng" },
  { giaTri: "B", nhan: "Đề xuất thanh lý" },
] as const;

describe("RadioGroup (CMP-07)", () => {
  it("nhóm có tên theo legend; chưa chọn gì khi giaTri null; bấm nhãn chọn", () => {
    const onChange = vi.fn<(v: "A" | "B") => void>();
    render(
      <RadioGroup
        tenNhom="Kết quả"
        name="ketQua"
        dsLuaChon={DS}
        giaTri={null}
        onChange={onChange}
      />,
    );
    const nhom = screen.getByRole("group", { name: "Kết quả" });
    expect(nhom).toBeTruthy();
    const dsNut = screen.getAllByRole("radio");
    expect(dsNut.map((n) => (n as HTMLInputElement).checked)).toEqual([
      false,
      false,
    ]);
    fireEvent.click(screen.getByText("Đề xuất thanh lý"));
    expect(onChange).toHaveBeenCalledWith("B");
  });

  it("giá trị đang chọn được đánh dấu; lỗi gắn vào nhóm", () => {
    render(
      <RadioGroup
        tenNhom="Kết quả"
        name="ketQua"
        dsLuaChon={DS}
        giaTri="A"
        onChange={() => {}}
        loi="Chọn kết quả"
      />,
    );
    expect(
      screen.getByRole("radio", { name: "Đưa về Sẵn sàng" }),
    ).toHaveProperty("checked", true);
    const nhom = screen.getByRole("group", { name: "Kết quả" });
    expect(nhom.getAttribute("aria-invalid")).toBe("true");
    expect(nhom.getAttribute("aria-describedby")).toBe("ketQua-loi");
    expect(screen.getByRole("alert").textContent).toContain("Chọn kết quả");
  });

  it("ref gắn vào nút đầu tiên khi chưa chọn, vào nút đang chọn khi đã chọn (để focus lỗi)", () => {
    const ref = createRef<HTMLInputElement>();
    const { rerender } = render(
      <RadioGroup
        tenNhom="Kết quả"
        name="ketQua"
        dsLuaChon={DS}
        giaTri={null}
        onChange={() => {}}
        ref={ref}
      />,
    );
    expect(ref.current?.value).toBe("A");
    rerender(
      <RadioGroup
        tenNhom="Kết quả"
        name="ketQua"
        dsLuaChon={DS}
        giaTri="B"
        onChange={() => {}}
        ref={ref}
      />,
    );
    expect(ref.current?.value).toBe("B");
  });
});
