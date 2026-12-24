// DataTable — CMP-18 Bảng dữ liệu (DS 8.4; FC 5.2). Sở hữu: Thịnh (shared core).
// Bảng thật (caption, th scope), hàng tiêu đề cố định khi cuộn, cuộn ngang trong khung, trạng thái
// thân bằng StateView. Kiểu (ĐX-DS-19): khung trắng viền mảnh bo radius.lg, tiêu đề cột nền subtle, đường kẻ ngang
// giữa các dòng, dòng cao size.table.row. Hành động ở dòng: tối đa 2 nút văn bản sm, từ 3 gom vào Menu (ĐX-DS-14).
// Chọn một dòng (chonMot, D14-T, SCR-NV-05): ô đầu là nút chọn (CMP-07) có tên truy cập, bấm cả dòng
// cũng chọn; dòng được chọn nền color.surface.selected, dấu hiệu ngoài màu là nút chọn đã chọn. Dòng
// không chọn được thì nút chọn vô hiệu. Làm nổi bật (lamNoiBat, DS mục 6): vạch nhấn border.width.accent
// ở đầu dòng kèm chữ thay thế cho trình đọc màn hình. Cột ô tích (chon, D26-T, SCR-QT-11): chọn
// nhiều dòng; ô tích có tên truy cập, dòng không chọn được thì ô tích vô hiệu. Phần còn lại
// (onChonDong) ở contracts.ts, bổ sung ở ngày dùng đến.
import { Fragment, useState, type ReactNode } from "react";
import { Button } from "./Button";
import { classNames } from "./classNames";
import { IconExpandMore } from "./icons/IconExpandMore";
import { Menu, type HanhDongDong } from "./Menu";

// Kiểu mục hành động định nghĩa ở Menu; xuất lại ở đây để màn hình chỉ cần import từ DataTable.
export type { HanhDongDong };

export type CotBang<TDong> = {
  khoa: string;
  tieuDe: string;
  /** right cho số lượng, tiền (DS CMP-18). */
  canLe?: "left" | "right";
  /** Mã, ngày giờ, tiền không xuống dòng. */
  khongXuongDong?: boolean;
  hienThi: (dong: TDong) => ReactNode;
};

/** Tối đa số hành động hiện trực tiếp ở dòng; vượt số này thì gom vào Menu (ĐX-DS-14). */
export const SO_HANH_DONG_TRUC_TIEP_TOI_DA = 2;

export type DataTableProps<TDong> = {
  /** Tên bảng cho trình đọc màn hình (caption ẩn). */
  tieuDe: string;
  dsCot: ReadonlyArray<CotBang<TDong>>;
  dsDong: ReadonlyArray<TDong>;
  /** Khóa ổn định của dòng (maPhong, maLoai), không dùng chỉ số (FC 5.2). */
  khoaDong: (dong: TDong) => string;
  /** Đang tải lần đầu/rỗng/lỗi: StateView thay phần thân bảng, giữ hàng tiêu đề. */
  trangThaiThan?: ReactNode;
  hanhDongDong?: (dong: TDong) => ReadonlyArray<HanhDongDong>;
  /** Đang tải lại khi đã có dữ liệu: giữ dữ liệu cũ, đánh dấu aria-busy (FC 5.2). */
  dangTaiLai?: boolean;
  /** Chọn một dòng trong bảng (nhóm nút chọn cùng `ten`). */
  chonMot?: {
    /** name của nhóm nút chọn, duy nhất trên màn hình. */
    ten: string;
    tieuDeCot: string;
    khoaDaChon: string | null;
    onChon: (dong: TDong) => void;
    /** Mặc định mọi dòng chọn được. */
    coTheChon?: (dong: TDong) => boolean;
    nhanTruyCap: (dong: TDong) => string;
  };
  /** Cột chọn nhiều bằng ô tích (CMP-07). Bấm ô tích không kích hoạt chọn dòng của chonMot. */
  chon?: {
    dsKhoaDaChon: ReadonlySet<string>;
    onDoiChon: (khoa: string, chon: boolean) => void;
    nhanTruyCap: (dong: TDong) => string;
    /** Mặc định mọi dòng chọn được; dòng không chọn được thì ô tích vô hiệu. */
    coTheChon?: (dong: TDong) => boolean;
  };
  /**
   * Dòng mở rộng (D21-T, SCR-NV-11): ô đầu có nút expand_more/expand_less (aria-expanded) mang tên
   * truy cập; vùng mở rộng nền color.surface.subtle trải hết các cột. Trạng thái mở giữ theo khoaDong nên
   * tải lại dữ liệu không đóng dòng đang mở.
   */
  moRong?: {
    noiDung: (dong: TDong) => ReactNode;
    nhanTruyCap: (dong: TDong) => string;
  };
  /** Làm nổi bật dòng (DS mục 6); chuThayThe đọc cho trình đọc màn hình. */
  lamNoiBat?: (
    dong: TDong,
  ) => { kieu: "THONG_TIN" | "CANH_BAO"; chuThayThe: string } | null;
};

const LOP_NOI_BAT = {
  THONG_TIN: "bg-surface-selected",
  CANH_BAO: "bg-tone-danger-bg",
} as const;

const LOP_VACH_NHAN = {
  THONG_TIN: "border-l-border-selected",
  CANH_BAO: "border-l-tone-danger-solid",
} as const;

export function DataTable<TDong>({
  tieuDe,
  dsCot,
  dsDong,
  khoaDong,
  trangThaiThan,
  hanhDongDong,
  dangTaiLai = false,
  chonMot,
  chon,
  moRong,
  lamNoiBat,
}: DataTableProps<TDong>) {
  const coHanhDong = hanhDongDong !== undefined;
  const soCot =
    dsCot.length +
    (coHanhDong ? 1 : 0) +
    (chonMot !== undefined ? 1 : 0) +
    (chon !== undefined ? 1 : 0) +
    (moRong !== undefined ? 1 : 0);
  const [dsMo, setDsMo] = useState<ReadonlySet<string>>(new Set());
  const doiMo = (khoa: string) =>
    setDsMo((cu) => {
      const moi = new Set(cu);
      if (moi.has(khoa)) moi.delete(khoa);
      else moi.add(khoa);
      return moi;
    });

  return (
    <div className="overflow-x-auto rounded-lg border border-border-subtle bg-surface-default">
      <table
        className="w-full border-collapse"
        aria-busy={dangTaiLai || undefined}
      >
        <caption className="sr-only">{tieuDe}</caption>
        <thead className="sticky top-0 z-[var(--ds-z-sticky)] border-b border-border-subtle bg-surface-subtle">
          <tr>
            {moRong !== undefined ? (
              <th scope="col" className="w-control-sm px-4 py-3">
                <span className="sr-only">Mở rộng</span>
              </th>
            ) : null}
            {chonMot !== undefined ? (
              <th
                scope="col"
                className="w-control-sm px-4 py-3 text-left type-label-sm text-text-secondary"
              >
                {chonMot.tieuDeCot}
              </th>
            ) : null}
            {chon !== undefined ? (
              <th scope="col" className="w-control-sm px-4 py-3">
                <span className="sr-only">Chọn</span>
              </th>
            ) : null}
            {dsCot.map((cot) => (
              <th
                key={cot.khoa}
                scope="col"
                className={classNames(
                  "px-4 py-3 type-label-sm text-text-secondary",
                  cot.canLe === "right" ? "text-right" : "text-left",
                )}
              >
                {cot.tieuDe}
              </th>
            ))}
            {coHanhDong ? (
              <th
                scope="col"
                className="px-4 py-3 text-right type-label-sm text-text-secondary"
              >
                <span className="sr-only">Thao tác</span>
              </th>
            ) : null}
          </tr>
        </thead>
        <tbody>
          {trangThaiThan !== undefined ? (
            <tr>
              <td colSpan={soCot}>{trangThaiThan}</td>
            </tr>
          ) : (
            dsDong.map((dong) => {
              const dsHanhDong = (hanhDongDong?.(dong) ?? []).filter(
                (hd) => hd.an !== true,
              );
              // Ngưỡng tính sau khi bỏ mục ẩn: cùng màn hình, dòng có 2 mục hiện thì là nút trực tiếp,
              // dòng có từ 3 mục hiện thì gom vào Menu (ĐX-DS-14).
              const gomVaoMenu =
                dsHanhDong.length > SO_HANH_DONG_TRUC_TIEP_TOI_DA;
              const khoa = khoaDong(dong);
              const noiBat = lamNoiBat?.(dong) ?? null;
              const chonDuoc =
                chonMot !== undefined && (chonMot.coTheChon?.(dong) ?? true);
              const daChon =
                chonMot !== undefined && chonMot.khoaDaChon === khoa;
              const dangMo = moRong !== undefined && dsMo.has(khoa);
              return (
                <Fragment key={khoa}>
                  <tr
                    onClick={chonDuoc ? () => chonMot?.onChon(dong) : undefined}
                    className={classNames(
                      // Dòng cuối bỏ kẻ dưới: khung bảng đã có viền (CMP-18).
                      "h-table-row border-b border-border-subtle transition-colors last:border-b-0",
                      daChon
                        ? "bg-surface-selected"
                        : noiBat !== null
                          ? LOP_NOI_BAT[noiBat.kieu]
                          : "hover:bg-surface-subtle",
                      chonDuoc && "cursor-pointer",
                    )}
                  >
                    {moRong !== undefined ? (
                      <td className="px-4 py-3">
                        <button
                          type="button"
                          aria-expanded={dangMo}
                          aria-label={moRong.nhanTruyCap(dong)}
                          onClick={(e) => {
                            e.stopPropagation();
                            doiMo(khoa);
                          }}
                          className="grid size-control-sm place-items-center rounded-md text-text-secondary hover:bg-surface-muted"
                        >
                          <IconExpandMore
                            kichThuoc="md"
                            className={classNames(
                              "transition-transform",
                              dangMo && "rotate-180",
                            )}
                          />
                        </button>
                      </td>
                    ) : null}
                    {chonMot !== undefined ? (
                      <td className="px-4 py-3">
                        <input
                          type="radio"
                          name={chonMot.ten}
                          checked={daChon}
                          disabled={!chonDuoc}
                          onChange={() => chonMot.onChon(dong)}
                          onClick={(e) => e.stopPropagation()}
                          aria-label={chonMot.nhanTruyCap(dong)}
                          className="size-icon-md cursor-pointer accent-action-primary-bg disabled:cursor-not-allowed"
                        />
                      </td>
                    ) : null}
                    {chon !== undefined ? (
                      <td
                        className="px-4 py-3"
                        onClick={(e) => e.stopPropagation()}
                      >
                        <input
                          type="checkbox"
                          checked={chon.dsKhoaDaChon.has(khoa)}
                          disabled={!(chon.coTheChon?.(dong) ?? true)}
                          onChange={(e) =>
                            chon.onDoiChon(khoa, e.target.checked)
                          }
                          aria-label={chon.nhanTruyCap(dong)}
                          className="size-icon-md cursor-pointer accent-action-primary-bg disabled:cursor-not-allowed"
                        />
                      </td>
                    ) : null}
                    {dsCot.map((cot, i) => (
                      <td
                        key={cot.khoa}
                        className={classNames(
                          "px-4 py-3 type-body text-text-primary",
                          cot.canLe === "right" && "text-right tabular-nums",
                          cot.khongXuongDong && "whitespace-nowrap",
                          // Vạch nhấn ở ô đầu khi không có cột chọn; có cột chọn thì vẫn đặt ở ô
                          // dữ liệu đầu để không đè nút chọn.
                          i === 0 &&
                            noiBat !== null &&
                            classNames(
                              "border-l-[length:var(--ds-border-width-accent)]",
                              LOP_VACH_NHAN[noiBat.kieu],
                            ),
                        )}
                      >
                        {cot.hienThi(dong)}
                        {i === 0 && noiBat !== null ? (
                          <span className="sr-only">
                            {" "}
                            ({noiBat.chuThayThe})
                          </span>
                        ) : null}
                      </td>
                    ))}
                    {coHanhDong ? (
                      // Bấm nút/menu ở dòng không được kích hoạt chọn dòng của tr.
                      <td
                        className="px-4 py-3 text-right whitespace-nowrap"
                        onClick={(e) => e.stopPropagation()}
                      >
                        {gomVaoMenu ? (
                          <Menu dsMuc={dsHanhDong} />
                        ) : (
                          <div className="inline-flex gap-2">
                            {dsHanhDong.map((hd) => (
                              <Button
                                key={hd.nhan}
                                bienThe="tertiary"
                                kichThuoc="sm"
                                onClick={hd.onClick}
                              >
                                {hd.nhan}
                              </Button>
                            ))}
                          </div>
                        )}
                      </td>
                    ) : null}
                  </tr>
                  {dangMo && moRong !== undefined ? (
                    <tr className="border-b border-border-subtle bg-surface-subtle last:border-b-0">
                      <td colSpan={soCot} className="px-4 py-3">
                        {moRong.noiDung(dong)}
                      </td>
                    </tr>
                  ) : null}
                </Fragment>
              );
            })
          )}
        </tbody>
      </table>
    </div>
  );
}
