"use client";

// Ngữ cảnh LuongGiaoThietBi (FA 4.3, 4.7; FC dòng "Ngữ cảnh luồng"). Sở hữu: Thịnh.
// Đặt tại app/nv/giao-thiet-bi/layout.tsx cho bốn bước SCR-NV-04..07; mất khi rời nhóm tuyến
// giao-thiet-bi hoặc tải lại trang (ĐX-FA-19).
// - sinhVien: hồ sơ SV vừa quét ở bước 1 (nguyên phản hồi máy chủ, kể cả hopLe và lý do).
// - nguon: nguồn đã qua kiểm tra ở bước 2 — yêu cầu đã gửi (bước lập phiếu dùng lại) và kết quả máy chủ
//   trả (SV nguồn, loại và số lượng, vị trí lấy hàng). dsThietBi: bản nháp thiết bị của bước 3 (mô tả, ảnh).
// - phieuDaLap: phiếu mượn vừa lập ở bước 3, hiển thị ở bước 4.
// Đặt lại: "Quét thẻ khác" (bước 1), "Giao cho sinh viên khác" (bước 4).
// Vào bước 1 (FA 4.7) do provider quyết định khi đường dẫn đổi sang bước 1. Layout không bị Next ẩn nên
// thấy đúng đường dẫn thật; màn hình bước 1 thì có thể đang ẩn mà effect vẫn chạy lại.
// - Có dấu "quay lại" (thanh tiến trình gọi danhDauQuayLai; nút Quay lại/Tiến của trình duyệt qua
//   popstate): trước khi lập phiếu giữ hồ sơ, sau khi lập phiếu chuyển về bước 4.
// - Không có dấu (mục menu Giao thiết bị, lối vào khác): đặt lại luồng.
// Dấu dùng một lần, bị bỏ ở mỗi lần đổi đường dẫn. Bấm lại mục menu khi đang ở bước 1 không đổi đường
// dẫn nên không đặt lại; "Quét thẻ khác" làm việc đó.
import { usePathname, useRouter } from "next/navigation";
import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useRef,
  useState,
  type ReactNode,
} from "react";
import type {
  KetQuaKiemTraNguon,
  KiemTraNguonRequest,
  PhieuMuon,
  SinhVienTheInfo,
} from "@/shared/api/types";
import type { ThietBiNhap } from "./banNhapThietBi";
import { TUYEN_BUOC } from "./tuyenBuoc";

export type NguonDaKiemTra = {
  yeuCau: KiemTraNguonRequest;
  ketQua: KetQuaKiemTraNguon;
};

type TrangThaiLuong = {
  sinhVien: SinhVienTheInfo | null;
  nguon: NguonDaKiemTra | null;
  dsThietBi: ThietBiNhap[];
  phieuDaLap: PhieuMuon | null;
};

const TRONG: TrangThaiLuong = {
  sinhVien: null,
  nguon: null,
  dsThietBi: [],
  phieuDaLap: null,
};

export type GiaTriLuongGiaoThietBi = TrangThaiLuong & {
  /** Ghi hồ sơ SV vừa quét; bỏ mọi dữ liệu của các bước sau (SV khác thì nguồn cũ không còn đúng). */
  ghiNhanSinhVien: (sinhVien: SinhVienTheInfo) => void;
  /** Bỏ toàn bộ dữ liệu luồng, về trạng thái bắt đầu. */
  datLai: () => void;
  /** Ghi phiếu mượn vừa lập ở bước 3 (giữ SV và nguồn để bước 4 hiển thị). */
  /** Ghi nguồn đã kiểm tra hợp lệ ở bước 2; bỏ dữ liệu của bước 3 trở đi. */
  ghiNhanNguon: (nguon: NguonDaKiemTra) => void;
  ghiNhanPhieuDaLap: (phieu: PhieuMuon) => void;
  /** Bản nháp bước 3: thêm thiết bị đã qua kiểm tra (mô tả rỗng, chưa ảnh). */
  themThietBi: (thietBi: ThietBiNhap["thietBi"]) => void;
  capNhatThietBi: (
    maThietBi: string,
    thayDoi: Partial<Omit<ThietBiNhap, "thietBi">>,
  ) => void;
  xoaThietBi: (maThietBi: string) => void;
  /** Đánh dấu lần đổi đường dẫn kế tiếp là quay lại (thanh tiến trình, nút Quay lại của trình duyệt). */
  danhDauQuayLai: () => void;
};

export const LuongGiaoThietBiContext =
  createContext<GiaTriLuongGiaoThietBi | null>(null);

export function LuongGiaoThietBiProvider({
  children,
}: {
  children: ReactNode;
}) {
  const [trangThai, setTrangThai] = useState<TrangThaiLuong>(TRONG);
  // Ref, không phải state: chỉ đọc khi bước 1 mở, không cần dựng lại giao diện.
  const quayLai = useRef(false);

  const ghiNhanSinhVien = useCallback((sinhVien: SinhVienTheInfo) => {
    setTrangThai({ ...TRONG, sinhVien });
  }, []);
  const ghiNhanNguon = useCallback((nguon: NguonDaKiemTra) => {
    setTrangThai((cu) => ({ ...cu, nguon, dsThietBi: [], phieuDaLap: null }));
  }, []);
  const ghiNhanPhieuDaLap = useCallback((phieuDaLap: PhieuMuon) => {
    setTrangThai((cu) => ({ ...cu, phieuDaLap }));
  }, []);
  const themThietBi = useCallback((thietBi: ThietBiNhap["thietBi"]) => {
    setTrangThai((cu) => ({
      ...cu,
      dsThietBi: [
        ...cu.dsThietBi,
        { thietBi, moTa: "", dsMaAnh: [], anhXong: true },
      ],
    }));
  }, []);
  const capNhatThietBi = useCallback(
    (maThietBi: string, thayDoi: Partial<Omit<ThietBiNhap, "thietBi">>) => {
      setTrangThai((cu) => ({
        ...cu,
        dsThietBi: cu.dsThietBi.map((tb) =>
          tb.thietBi.maThietBi === maThietBi ? { ...tb, ...thayDoi } : tb,
        ),
      }));
    },
    [],
  );
  const xoaThietBi = useCallback((maThietBi: string) => {
    setTrangThai((cu) => ({
      ...cu,
      dsThietBi: cu.dsThietBi.filter(
        (tb) => tb.thietBi.maThietBi !== maThietBi,
      ),
    }));
  }, []);
  const datLai = useCallback(() => {
    setTrangThai((cu) =>
      cu.sinhVien === null &&
      cu.nguon === null &&
      cu.dsThietBi.length === 0 &&
      cu.phieuDaLap === null
        ? cu
        : TRONG,
    );
  }, []);
  const danhDauQuayLai = useCallback(() => {
    quayLai.current = true;
  }, []);

  // Nút Quay lại/Tiến của trình duyệt phải đặt dấu TRƯỚC khi Next đổi đường dẫn. Kiểm chứng trên trình
  // duyệt: Next 16 đã đổi đường dẫn trước khi popstate tới, nên nghe sự kiện "navigate" kiểu "traverse"
  // của Navigation API (phát trước khi điều hướng xảy ra); popstate chỉ là dự phòng cho trình duyệt chưa
  // có Navigation API.
  useEffect(() => {
    // Kiểu DOM của TypeScript chưa có window.navigation: đọc qua Reflect và thu hẹp bằng instanceof.
    const dieuHuong: unknown = Reflect.get(window, "navigation");
    if (dieuHuong instanceof EventTarget) {
      const khiDieuHuong = (e: Event) => {
        if ("navigationType" in e && e.navigationType === "traverse") {
          danhDauQuayLai();
        }
      };
      dieuHuong.addEventListener("navigate", khiDieuHuong);
      return () => dieuHuong.removeEventListener("navigate", khiDieuHuong);
    }
    window.addEventListener("popstate", danhDauQuayLai, { capture: true });
    return () =>
      window.removeEventListener("popstate", danhDauQuayLai, {
        capture: true,
      });
  }, [danhDauQuayLai]);

  // Quyết định khi đường dẫn đổi sang bước 1. So với đường dẫn trước nên StrictMode chạy lại effect
  // (cùng đường dẫn) không làm gì thêm.
  const router = useRouter();
  const duongDan = usePathname();
  const duongDanTruoc = useRef(duongDan);
  const coPhieu = trangThai.phieuDaLap !== null;
  const coPhieuRef = useRef(coPhieu);
  useEffect(() => {
    coPhieuRef.current = coPhieu;
  }, [coPhieu]);
  useEffect(() => {
    if (duongDanTruoc.current === duongDan) return;
    duongDanTruoc.current = duongDan;
    const laQuayLai = quayLai.current;
    quayLai.current = false;
    if (duongDan !== TUYEN_BUOC[0]) return;
    if (laQuayLai && coPhieuRef.current) router.replace(TUYEN_BUOC[3]);
    else if (!laQuayLai) datLai();
  }, [duongDan, router, datLai]);

  const giaTri = useMemo<GiaTriLuongGiaoThietBi>(
    () => ({
      ...trangThai,
      ghiNhanSinhVien,
      ghiNhanNguon,
      ghiNhanPhieuDaLap,
      themThietBi,
      capNhatThietBi,
      xoaThietBi,
      datLai,
      danhDauQuayLai,
    }),
    [
      trangThai,
      ghiNhanSinhVien,
      ghiNhanNguon,
      ghiNhanPhieuDaLap,
      themThietBi,
      capNhatThietBi,
      xoaThietBi,
      datLai,
      danhDauQuayLai,
    ],
  );
  return (
    <LuongGiaoThietBiContext.Provider value={giaTri}>
      {children}
    </LuongGiaoThietBiContext.Provider>
  );
}

export function useLuongGiaoThietBi(): GiaTriLuongGiaoThietBi {
  const giaTri = useContext(LuongGiaoThietBiContext);
  if (giaTri === null) {
    throw new Error(
      "useLuongGiaoThietBi phải dùng bên trong LuongGiaoThietBiProvider (app/nv/giao-thiet-bi/layout.tsx)",
    );
  }
  return giaTri;
}
