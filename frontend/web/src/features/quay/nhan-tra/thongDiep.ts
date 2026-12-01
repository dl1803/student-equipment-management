// Thông điệp riêng của luồng Nhận trả (FC 5.5; UI-Screens 6.8, 6.9). Sở hữu: Thịnh.
export const THONG_DIEP_NHAN_TRA = {
  THIET_BI_KHONG_THUOC_PHIEU:
    "Thiết bị không thuộc phiếu mượn đang hiệu lực nào",
  KHONG_TIM_THAY_THIET_BI: "Không tìm thấy thiết bị",
  RONG_THEO_SV: "Không có phiếu ở trạng thái này của sinh viên",
  GHI_CHU_KHOA_QUYEN: "Sinh viên bị khóa quyền mượn vẫn được trả thiết bị.",
  // SCR-NV-09
  NGOAI_PHIEU: "Thiết bị không thuộc phiếu này",
  DA_CO_KET_QUA: "Thiết bị đã có kết quả kiểm tra",
  DA_THEM: "Thiết bị đã có trong lần ghi này",
  CHUA_CHON_THIET_BI:
    "Chưa có thiết bị nào trong lần ghi. Quét mã hoặc chọn thiết bị chưa có kết quả ở danh sách.",
  KHONG_TIM_THAY_PHIEU: "Không tìm thấy phiếu mượn",
} as const;
