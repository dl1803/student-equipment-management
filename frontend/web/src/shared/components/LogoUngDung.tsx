// Logo EquiLend (DS ĐX-DS-19, thay ĐX-DS-18 ở web; bản vẽ nhóm tạo trên Figma). Sở hữu: Thịnh (shared core).
// Ô vuông bo góc nền color.brand.primary (xanh lá đậm); hai cung mũi tên mượn đi / trả về màu trắng,
// một đầu mũi tên color.brand.accent (xanh chanh); hộp thiết bị ở giữa. Màu đi qua token.
// Trang trí, ẩn với trình đọc màn hình (tên hệ thống luôn đi kèm bằng chữ).
const NET = {
  fill: "none",
  strokeLinecap: "round",
  className: "stroke-text-inverse",
} as const;

export function LogoUngDung({ className }: { className?: string }) {
  return (
    <svg
      viewBox="0 0 48 48"
      aria-hidden="true"
      focusable="false"
      className={className}
    >
      <rect width="48" height="48" rx="11" className="fill-brand-primary" />
      <path {...NET} strokeWidth={3.2} d="M13.7 20.2A11 11 0 0 1 31.8 16.2" />
      <path d="M34.6 12.6 35.4 20.2 28.4 18.2Z" className="fill-brand-accent" />
      <path {...NET} strokeWidth={3.2} d="M34.3 27.8A11 11 0 0 1 16.2 31.8" />
      <path d="M13.4 35.4 12.6 27.8 19.6 29.8Z" className="fill-text-inverse" />
      <rect
        x="18.5"
        y="18.5"
        width="11"
        height="11"
        rx="2"
        strokeWidth={2.4}
        className="fill-none stroke-text-inverse"
      />
      <path
        strokeWidth={2.4}
        d="M18.5 22.6h11"
        className="stroke-text-inverse"
      />
    </svg>
  );
}
