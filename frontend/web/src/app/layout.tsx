// Layout gốc: Server Component chỉ khai báo metadata, phông và <html lang="vi"> (FC 4.1, 5.8, 8.2).
// Providers → AuthProvider → AuthGate bọc mọi tuyến (FA 4.4): AuthGate quyết định khởi động,
// đăng nhập hay vào nội dung, nên không tuyến nào dựng trước khi biết trạng thái phiên.
import type { Metadata } from "next";
import { Be_Vietnam_Pro, Inter, JetBrains_Mono } from "next/font/google";
import type { ReactNode } from "react";
import { AuthGate } from "@/features/xac-thuc/AuthGate";
import { AuthProvider } from "@/features/xac-thuc/AuthProvider";
import { Providers } from "@/providers/Providers";
import "./globals.css";

// Phông web theo DS ĐX-DS-19 (FC 8.2): chữ Inter, tiêu đề Be Vietnam Pro, mã JetBrains Mono.
const inter = Inter({
  subsets: ["vietnamese", "latin"],
  weight: ["400", "500", "600", "700"],
  display: "swap",
  variable: "--font-inter",
});

const beVietnam = Be_Vietnam_Pro({
  subsets: ["vietnamese", "latin"],
  weight: ["600", "700"],
  display: "swap",
  variable: "--font-be-vietnam",
});

const jetbrainsMono = JetBrains_Mono({
  subsets: ["vietnamese", "latin"],
  weight: ["400", "500"],
  display: "swap",
  variable: "--font-jetbrains-mono",
});

export const metadata: Metadata = {
  title: "EquiLend · Hệ thống mượn trả thiết bị",
  description: "Web dành cho nhân viên và quản trị viên",
};

export default function RootLayout({ children }: { children: ReactNode }) {
  return (
    <html
      lang="vi"
      className={`${inter.variable} ${beVietnam.variable} ${jetbrainsMono.variable}`}
    >
      <body>
        <Providers>
          <AuthProvider>
            <AuthGate>{children}</AuthGate>
          </AuthProvider>
        </Providers>
      </body>
    </html>
  );
}
