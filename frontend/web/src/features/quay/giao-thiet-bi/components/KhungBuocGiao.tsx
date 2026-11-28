"use client";

// Khung chung của bốn bước Giao thiết bị (Wireframes SCR-NV-04..07, P-08): tiêu đề "Giao thiết bị",
// thanh tiến trình (CMP-31) ngay dưới tiêu đề, rồi nội dung bước. Sở hữu: Thịnh.
import type { ReactNode } from "react";
import { Stepper } from "@/shared/components/Stepper";
import { useLuongGiaoThietBi } from "../LuongGiaoThietBi";
import { NHAN_BUOC } from "../thongDiep";
import { TUYEN_BUOC, type SoBuoc } from "../tuyenBuoc";

const DS_BUOC = NHAN_BUOC.map((nhan, i) => ({ nhan, href: TUYEN_BUOC[i] }));

export function KhungBuocGiao({
  buoc,
  children,
}: {
  buoc: SoBuoc;
  children: ReactNode;
}) {
  const { danhDauQuayLai, phieuDaLap } = useLuongGiaoThietBi();
  return (
    <main className="flex flex-col gap-section">
      <h1 className="type-title-screen text-text-primary">Giao thiết bị</h1>
      <Stepper
        tenThanh="Các bước giao thiết bị"
        dsBuoc={DS_BUOC}
        buocHienTai={buoc}
        onQuayLai={danhDauQuayLai}
        // Đã lập phiếu: không quay lại bước 1–3 (FA 4.7).
        choQuayLai={phieuDaLap === null}
      />
      {children}
    </main>
  );
}
