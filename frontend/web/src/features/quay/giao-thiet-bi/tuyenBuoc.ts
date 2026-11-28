// Tuyến của bốn bước Giao thiết bị theo thứ tự (SCR-NV-04..07). Sở hữu: Thịnh.
import { BAN_DO_TUYEN } from "@/shared/tuyen/banDoTuyen";

export const TUYEN_BUOC = [
  BAN_DO_TUYEN["SCR-NV-04"].tuyen,
  BAN_DO_TUYEN["SCR-NV-05"].tuyen,
  BAN_DO_TUYEN["SCR-NV-06"].tuyen,
  BAN_DO_TUYEN["SCR-NV-07"].tuyen,
] as const;

export type SoBuoc = 1 | 2 | 3 | 4;
