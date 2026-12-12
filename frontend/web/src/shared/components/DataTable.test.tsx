// @vitest-environment jsdom
import { fireEvent, render, screen, within } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import { DataTable } from "./DataTable";
import { KeyValueList } from "./KeyValueList";
import { Pagination } from "./Pagination";
import { Select } from "./Select";
import { StateView } from "./StateView";

type Dong = { ma: string; ten: string; tien: string };
const DONG: Dong[] = [
  { ma: "a", ten: "Phòng A1", tien: "1.000 VNĐ" },
  { ma: "b", ten: "Phòng B2", tien: "2.000 VNĐ" },
];
const COT = [
  { khoa: "ten", tieuDe: "Tên", hienThi: (d: Dong) => d.ten },
  {
    khoa: "tien",
    tieuDe: "Tiền",
    canLe: "right" as const,
    hienThi: (d: Dong) => d.tien,
  },
];

describe("DataTable", () => {
  it("CMP-18: là bảng thật có caption, tiêu đề cột scope=col, số căn phải", () => {
    render(
      <DataTable
        tieuDe="Danh sách phòng"
        dsCot={COT}
        dsDong={DONG}
        khoaDong={(d) => d.ma}
      />,
    );
    const bang = screen.getByRole("table", { name: "Danh sách phòng" });
    const dsTieuDe = within(bang).getAllByRole("columnheader");
    expect(dsTieuDe.map((th) => th.textContent)).toEqual(["Tên", "Tiền"]);
    expect(dsTieuDe[0]?.getAttribute("scope")).toBe("col");
    expect(screen.getByText("2.000 VNĐ").className).toContain("text-right");
  });

  it("CMP-18: hành động ở dòng là nút văn bản; mục ẩn không hiện", () => {
    const sua = vi.fn();
    render(
      <DataTable
        tieuDe="Bảng"
        dsCot={COT}
        dsDong={DONG}
        khoaDong={(d) => d.ma}
        hanhDongDong={(d) => [
          { nhan: "Sửa", onClick: () => sua(d.ma) },
          { nhan: "Xóa", onClick: vi.fn(), an: d.ma === "a" },
        ]}
      />,
    );
    expect(screen.getAllByRole("button", { name: "Sửa" })).toHaveLength(2);
    expect(screen.getAllByRole("button", { name: "Xóa" })).toHaveLength(1);
    fireEvent.click(
      screen.getAllByRole("button", { name: "Sửa" })[1] ?? document.body,
    );
    expect(sua).toHaveBeenCalledWith("b");
  });

  it("ĐX-DS-14: từ 3 hành động hiện thì gom vào Menu; ngưỡng tính sau khi bỏ mục ẩn", () => {
    const xoa = vi.fn();
    render(
      <DataTable
        tieuDe="Bảng"
        dsCot={COT}
        dsDong={DONG}
        khoaDong={(d) => d.ma}
        hanhDongDong={(d) => [
          { nhan: "Sửa", onClick: vi.fn() },
          { nhan: "Khóa", onClick: vi.fn(), huyBo: true, an: d.ma === "a" },
          { nhan: "Xóa", onClick: () => xoa(d.ma), huyBo: true },
        ]}
      />,
    );
    // Dòng a: 2 mục hiện → nút trực tiếp; dòng b: 3 mục → Menu.
    const [dongA, dongB] = screen.getAllByRole("row").slice(1);
    expect(
      within(dongA ?? document.body).getByRole("button", { name: "Xóa" }),
    ).toBeTruthy();
    expect(
      within(dongA ?? document.body).queryByRole("button", {
        name: "Thao tác",
      }),
    ).toBeNull();
    const nut = within(dongB ?? document.body).getByRole("button", {
      name: "Thao tác",
    });
    expect(
      within(dongB ?? document.body).queryByRole("button", { name: "Sửa" }),
    ).toBeNull();

    fireEvent.click(nut);
    fireEvent.click(screen.getByRole("menuitem", { name: "Xóa" }));
    expect(xoa).toHaveBeenCalledWith("b");
  });

  it("CMP-18: trạng thái thân (rỗng) thay phần thân bảng, giữ hàng tiêu đề", () => {
    render(
      <DataTable
        tieuDe="Bảng"
        dsCot={COT}
        dsDong={[]}
        khoaDong={(d) => d.ma}
        trangThaiThan={
          <StateView loai="RONG" thongDiep="Chưa có phòng thiết bị" />
        }
      />,
    );
    expect(screen.getAllByRole("columnheader")).toHaveLength(2);
    expect(screen.getByText("Chưa có phòng thiết bị")).toBeTruthy();
  });
});

describe("Pagination", () => {
  it("CMP-19: hiển thị khoảng, số trang; Trước vô hiệu ở trang 1, Sau đổi trang", () => {
    const onDoiTrang = vi.fn();
    render(
      <Pagination
        trang={1}
        kichThuoc={20}
        tongSo={45}
        onDoiTrang={onDoiTrang}
      />,
    );
    expect(screen.getByText("Hiển thị 1–20 trên tổng 45")).toBeTruthy();
    expect(screen.getByText("Trang 1 / 3")).toBeTruthy();
    expect(screen.getByRole("button", { name: "Trước" })).toHaveProperty(
      "disabled",
      true,
    );
    fireEvent.click(screen.getByRole("button", { name: "Sau" }));
    expect(onDoiTrang).toHaveBeenCalledWith(2);
  });

  it("CMP-19: trang cuối → Sau vô hiệu, khoảng đúng", () => {
    render(
      <Pagination trang={3} kichThuoc={20} tongSo={45} onDoiTrang={vi.fn()} />,
    );
    expect(screen.getByText("Hiển thị 41–45 trên tổng 45")).toBeTruthy();
    expect(screen.getByRole("button", { name: "Sau" })).toHaveProperty(
      "disabled",
      true,
    );
  });

  it("CMP-19: tổng không vượt một trang → ẩn", () => {
    const { container } = render(
      <Pagination trang={1} kichThuoc={20} tongSo={20} onDoiTrang={vi.fn()} />,
    );
    expect(container.innerHTML).toBe("");
  });

  it("CMP-19: tổng giảm còn một trang nhưng đang ở trang 2 → vẫn hiện, Trước dùng được", () => {
    const onDoiTrang = vi.fn();
    render(
      <Pagination
        trang={2}
        kichThuoc={20}
        tongSo={20}
        onDoiTrang={onDoiTrang}
      />,
    );
    expect(screen.getByText("Trang 2 / 1")).toBeTruthy();
    fireEvent.click(screen.getByRole("button", { name: "Trước" }));
    expect(onDoiTrang).toHaveBeenCalledWith(1);
  });
});

describe("Select", () => {
  it("CMP-06: <select> gốc có mục Tất cả; chọn trả giá trị, chọn Tất cả trả null", () => {
    const onChange = vi.fn();
    render(
      <>
        <label htmlFor="loc">Trạng thái</label>
        <Select
          id="loc"
          dsLuaChon={[
            { giaTri: "false", nhan: "Đang sử dụng" },
            { giaTri: "true", nhan: "Đã ngưng sử dụng" },
          ]}
          giaTri={null}
          onChange={onChange}
          coMucTatCa
        />
      </>,
    );
    const o = screen.getByLabelText("Trạng thái");
    expect(o.tagName).toBe("SELECT");
    expect(
      within(o)
        .getAllByRole("option")
        .map((op) => op.textContent),
    ).toEqual(["Tất cả", "Đang sử dụng", "Đã ngưng sử dụng"]);
    fireEvent.change(o, { target: { value: "true" } });
    expect(onChange).toHaveBeenLastCalledWith("true");
    fireEvent.change(o, { target: { value: "" } });
    expect(onChange).toHaveBeenLastCalledWith(null);
  });

  it("CMP-06: không có mục Tất cả và chưa chọn → hiện gợi ý (không chọn lại được), không tự hiện lựa chọn đầu", () => {
    render(
      <>
        <label htmlFor="coSo">Cơ sở</label>
        <Select
          id="coSo"
          dsLuaChon={[{ giaTri: "A", nhan: "Cơ sở A" }]}
          giaTri={null}
          onChange={vi.fn()}
          goiY="Chọn cơ sở"
        />
      </>,
    );
    const o = screen.getByLabelText("Cơ sở") as HTMLSelectElement;
    expect(o.value).toBe("");
    expect(o.selectedOptions[0]?.textContent).toBe("Chọn cơ sở");
    expect(o.options[0]?.disabled).toBe(true);
  });
});

describe("KeyValueList", () => {
  it("CMP-14: cặp tên – giá trị; thiếu giá trị hiển thị —; mã dùng type.code", () => {
    render(
      <KeyValueList
        dsDong={[
          { ten: "Tên loại", giaTri: "Laptop" },
          { ten: "Hãng sản xuất", giaTri: null },
          { ten: "Mã", giaTri: "TB-001", laMa: true },
        ]}
      />,
    );
    expect(screen.getByText("Tên loại").tagName).toBe("DT");
    expect(screen.getByText("—").tagName).toBe("DD");
    expect(screen.getByText("TB-001").className).toContain("type-code");
  });
});

describe("DataTable chọn một dòng và làm nổi bật (CMP-18, D14-T)", () => {
  type Dong = { ma: string; ten: string; chonDuoc: boolean };
  const DS: Dong[] = [
    { ma: "A", ten: "Dòng A", chonDuoc: true },
    { ma: "B", ten: "Dòng B", chonDuoc: false },
  ];

  function hienThiBang(khoaDaChon: string | null, onChon = vi.fn()) {
    render(
      <DataTable<Dong>
        tieuDe="Bảng chọn"
        dsCot={[{ khoa: "ten", tieuDe: "Tên", hienThi: (d) => d.ten }]}
        dsDong={DS}
        khoaDong={(d) => d.ma}
        chonMot={{
          ten: "nhomChon",
          tieuDeCot: "Chọn",
          khoaDaChon,
          onChon,
          coTheChon: (d) => d.chonDuoc,
          nhanTruyCap: (d) => `Chọn ${d.ten}`,
        }}
        lamNoiBat={(d) =>
          d.ma === "B" ? { kieu: "THONG_TIN", chuThayThe: "của bạn" } : null
        }
      />,
    );
    return onChon;
  }

  it("nút chọn có tên truy cập, cùng nhóm; bấm nút hoặc cả dòng đều chọn; dòng không chọn được thì vô hiệu", () => {
    const onChon = hienThiBang(null);
    const a = screen.getByRole("radio", { name: "Chọn Dòng A" });
    const b = screen.getByRole("radio", { name: "Chọn Dòng B" });
    expect(a.getAttribute("name")).toBe("nhomChon");
    expect(b).toHaveProperty("disabled", true);
    expect(screen.getByRole("columnheader", { name: "Chọn" })).toBeTruthy();

    fireEvent.click(a);
    expect(onChon).toHaveBeenCalledTimes(1);
    fireEvent.click(screen.getByText("Dòng A"));
    expect(onChon).toHaveBeenCalledTimes(2);
    fireEvent.click(screen.getByText("Dòng B"));
    expect(onChon).toHaveBeenCalledTimes(2);
  });

  it("dòng đã chọn: nút chọn checked và nền surface.selected; dòng nổi bật có vạch nhấn và chữ thay thế", () => {
    hienThiBang("A");
    const a = screen.getByRole("radio", { name: "Chọn Dòng A" });
    expect(a).toHaveProperty("checked", true);
    expect(a.closest("tr")?.className).toContain("bg-surface-selected");

    const dongB = screen.getByText("Dòng B").closest("tr");
    expect(dongB?.textContent).toContain("(của bạn)");
    expect(dongB?.querySelector("td:nth-child(2)")?.className).toContain(
      "border-l-border-selected",
    );
  });
});

describe("DataTable cột ô tích chọn nhiều (CMP-18, D26-T)", () => {
  it("ô tích có tên truy cập; tích/bỏ tích báo khóa dòng; dòng không chọn được thì vô hiệu", () => {
    const onDoiChon = vi.fn<(khoa: string, chon: boolean) => void>();
    render(
      <DataTable<Dong>
        tieuDe="Bảng"
        dsCot={COT}
        dsDong={DONG}
        khoaDong={(d) => d.ma}
        chon={{
          dsKhoaDaChon: new Set(["b"]),
          onDoiChon,
          nhanTruyCap: (d) => `Chọn ${d.ten}`,
          coTheChon: (d) => d.ma !== "b",
        }}
      />,
    );
    const oA = screen.getByRole("checkbox", { name: "Chọn Phòng A1" });
    const oB = screen.getByRole("checkbox", { name: "Chọn Phòng B2" });
    expect((oA as HTMLInputElement).checked).toBe(false);
    expect((oB as HTMLInputElement).checked).toBe(true);
    expect((oB as HTMLInputElement).disabled).toBe(true);
    fireEvent.click(oA);
    expect(onDoiChon).toHaveBeenCalledWith("a", true);
    expect(screen.getAllByRole("columnheader")).toHaveLength(3);
  });
});
