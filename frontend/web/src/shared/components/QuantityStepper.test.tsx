// @vitest-environment jsdom
// CMP-10 Bộ chọn số lượng (DS 8.3, D28-T).
import { fireEvent, render, screen } from "@testing-library/react";
import { useState } from "react";
import { describe, expect, it } from "vitest";
import { QuantityStepper } from "./QuantityStepper";

function Mau({ dau, toiDa = 3 }: { dau: string; toiDa?: number }) {
  const [v, setV] = useState(dau);
  return (
    <QuantityStepper
      id="sl"
      giaTri={v}
      onChange={setV}
      toiThieu={1}
      toiDa={toiDa}
      nhanTruyCap="số lượng Laptop"
    />
  );
}

const nut = (ten: string) =>
  screen.getByRole("button", { name: ten }) as HTMLButtonElement;
const o = () => screen.getByRole("textbox") as HTMLInputElement;

describe("QuantityStepper (CMP-10)", () => {
  it("nút giảm vô hiệu ở mức tối thiểu; tăng tới tối đa thì nút tăng vô hiệu", () => {
    render(<Mau dau="1" />);
    expect(nut("Giảm số lượng Laptop").disabled).toBe(true);
    fireEvent.click(nut("Tăng số lượng Laptop"));
    fireEvent.click(nut("Tăng số lượng Laptop"));
    expect(o().value).toBe("3");
    expect(nut("Tăng số lượng Laptop").disabled).toBe(true);
    fireEvent.click(nut("Giảm số lượng Laptop"));
    expect(o().value).toBe("2");
  });

  it("gõ tay vẫn được; giá trị ngoài khoảng được kéo về khi bấm nút", () => {
    render(<Mau dau="1" toiDa={5} />);
    fireEvent.change(o(), { target: { value: "9" } });
    expect(o().value).toBe("9");
    expect(nut("Tăng số lượng Laptop").disabled).toBe(true);
    fireEvent.click(nut("Giảm số lượng Laptop"));
    expect(o().value).toBe("5");
    fireEvent.change(o(), { target: { value: "" } });
    fireEvent.click(nut("Tăng số lượng Laptop"));
    expect(o().value).toBe("1");
  });
});
