// Hình minh họa trang trí của SCR-CM-02 (DS 11.2, ĐX-DS-19; theo bản Figma EquiLend): máy tính xách tay
// ở giữa, máy chiếu và phiếu mượn nổi hai bên, vòng hai mũi tên mượn đi / trả về bao quanh, dấu duyệt.
// Vẽ bằng SVG, màu qua token (class fill-*/stroke-*), nhóm tự vẽ nên không vướng giấy phép ảnh. Ẩn với
// trình đọc màn hình vì không mang thông tin. Sở hữu: Thịnh.
export function HinhMinhHoaDangNhap() {
  return (
    <svg
      viewBox="0 0 480 340"
      aria-hidden="true"
      focusable="false"
      className="w-full max-w-dialog-md"
    >
      {/* Quầng sáng nền */}
      <circle
        cx="240"
        cy="170"
        r="150"
        opacity="0.08"
        className="fill-text-inverse"
      />
      <circle
        cx="240"
        cy="170"
        r="104"
        opacity="0.08"
        className="fill-text-inverse"
      />

      {/* Vòng mượn đi (trên) và trả về (dưới) */}
      <path
        d="M100 170A140 140 0 0 1 361 100"
        fill="none"
        strokeWidth="6"
        strokeLinecap="round"
        opacity="0.7"
        className="stroke-text-inverse"
      />
      <path
        d="M380 170A140 140 0 0 1 119 240"
        fill="none"
        strokeWidth="6"
        strokeLinecap="round"
        opacity="0.7"
        className="stroke-text-inverse"
      />

      {/* Máy tính xách tay */}
      <rect
        x="150"
        y="100"
        width="180"
        height="124"
        rx="12"
        className="fill-surface-default"
      />
      <rect
        x="162"
        y="112"
        width="156"
        height="100"
        rx="6"
        className="fill-surface-selected"
      />
      <rect
        x="176"
        y="128"
        width="72"
        height="10"
        rx="5"
        className="fill-text-link"
      />
      <rect
        x="176"
        y="148"
        width="110"
        height="8"
        rx="4"
        className="fill-border-subtle"
      />
      <rect
        x="176"
        y="164"
        width="92"
        height="8"
        rx="4"
        className="fill-border-subtle"
      />
      <rect
        x="176"
        y="184"
        width="52"
        height="16"
        rx="8"
        className="fill-text-link"
      />
      <path d="M132 224H348L338 240H142Z" className="fill-surface-default" />
      <rect
        x="214"
        y="226"
        width="52"
        height="5"
        rx="2.5"
        className="fill-border-subtle"
      />

      {/* Phiếu mượn nổi bên trái */}
      <rect
        x="24"
        y="250"
        width="124"
        height="86"
        rx="12"
        className="fill-surface-default"
      />
      <rect
        x="38"
        y="266"
        width="62"
        height="9"
        rx="4.5"
        className="fill-text-primary"
      />
      <rect
        x="38"
        y="284"
        width="94"
        height="7"
        rx="3.5"
        className="fill-border-subtle"
      />
      <rect
        x="38"
        y="298"
        width="76"
        height="7"
        rx="3.5"
        className="fill-border-subtle"
      />
      <rect
        x="38"
        y="314"
        width="44"
        height="12"
        rx="6"
        className="fill-brand-accent"
      />

      {/* Máy chiếu nổi bên phải */}
      <rect
        x="360"
        y="20"
        width="104"
        height="62"
        rx="12"
        className="fill-surface-default"
      />
      <circle cx="440" cy="51" r="16" className="fill-text-link" />
      <circle cx="440" cy="51" r="7" className="fill-brand-accent" />
      <rect
        x="374"
        y="38"
        width="40"
        height="8"
        rx="4"
        className="fill-border-subtle"
      />
      <rect
        x="374"
        y="54"
        width="28"
        height="8"
        rx="4"
        className="fill-border-subtle"
      />

      {/* Đầu mũi tên: mượn đi (chanh), trả về (trắng) — vẽ sau để không bị thẻ che */}
      <path
        d="M368 112 367.7 91.5 350.3 101.5Z"
        className="fill-brand-accent"
      />
      <path
        d="M112 228 129.7 238.5 112.3 248.5Z"
        opacity="0.9"
        className="fill-text-inverse"
      />

      {/* Dấu duyệt */}
      <circle cx="330" cy="214" r="24" className="fill-brand-accent" />
      <path
        d="M319 214l8 8 15-16"
        fill="none"
        strokeWidth="4"
        strokeLinecap="round"
        strokeLinejoin="round"
        className="stroke-text-primary"
      />
    </svg>
  );
}
