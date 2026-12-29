// @vitest-environment jsdom
import { fireEvent, render, screen } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import { SegmentedControl } from "./SegmentedControl";

const DS = [
  { giaTri: "A", nhan: "Một" },
  { giaTri: "B", nhan: "Hai" },
  { giaTri: "C", nhan: "Ba" },
] as const;

describe("SegmentedControl (CMP-08)", () => {
  it("nhóm nút chọn có tên; chưa chọn thì ô đầu nhận Tab; mũi tên chuyển lựa chọn vòng tròn; ô chọn có aria-checked", () => {
    const onChange = vi.fn();
    const { rerender } = render(
      <SegmentedControl
        tenNhom="Kết quả"
        dsLuaChon={DS}
        giaTri={null}
        onChange={onChange}
      />,
    );
    expect(screen.getByRole("radiogroup", { name: "Kết quả" })).toBeTruthy();
    const [mot, , ba] = screen.getAllByRole("radio");
    expect(mot?.getAttribute("tabindex")).toBe("0");
    expect(ba?.getAttribute("tabindex")).toBe("-1");

    fireEvent.keyDown(mot as HTMLElement, { key: "ArrowLeft" });
    expect(onChange).toHaveBeenLastCalledWith("C");

    rerender(
      <SegmentedControl
        tenNhom="Kết quả"
        dsLuaChon={DS}
        giaTri="B"
        onChange={onChange}
      />,
    );
    const hai = screen.getByRole("radio", { name: "Hai" });
    expect(hai.getAttribute("aria-checked")).toBe("true");
    expect(hai.getAttribute("tabindex")).toBe("0");
    fireEvent.keyDown(hai, { key: "ArrowRight" });
    expect(onChange).toHaveBeenLastCalledWith("C");
  });

  it("D-D36T-01 cột hẹp: chữ được xuống dòng trong ô (không nowrap), ô cao tối thiểu control.md", () => {
    render(
      <SegmentedControl
        tenNhom="Kết quả"
        dsLuaChon={DS}
        giaTri="A"
        onChange={vi.fn()}
      />,
    );
    for (const o of screen.getAllByRole("radio")) {
      expect(o.className).not.toContain("whitespace-nowrap");
      expect(o.className).toContain("min-h-control-md");
      expect(o.className).toContain("min-w-0");
    }
  });
});
