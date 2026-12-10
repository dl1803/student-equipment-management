import { describe, expect, it } from "vitest";
import { docTyLePhanTram } from "./docTyLePhanTram";

describe("docTyLePhanTram", () => {
  it.each([
    ["15", 15],
    ["15,5", 15.5],
    ["15.5", 15.5],
    ["12.25", 12.25],
    ["0,5", 0.5],
    ["100", 100],
  ])("FC 5.6: '%s' → %s (giữ nguyên phần thập phân)", (chuoi, ketQua) => {
    expect(docTyLePhanTram(chuoi)).toBe(ketQua);
  });

  it.each([
    ["0", 0],
    ["-5", -5],
    ["-0.5", -0.5],
    ["101", 101],
  ])(
    "FC 5.6: '%s' → %s (không chặn miền ở client; BE kiểm tra 0 < x ≤ 100)",
    (chuoi, ketQua) => {
      expect(docTyLePhanTram(chuoi)).toBe(ketQua);
    },
  );

  it.each([
    "",
    " ",
    " 15",
    "15 ",
    "abc",
    "15.5abc",
    "1.234,5",
    "1,2,3",
    "1.2.3",
    "15,",
    ",5",
    ".5",
    "+15",
    "1e2",
    "NaN",
    "Infinity",
    "-Infinity",
    "15%",
    "9".repeat(400),
  ])("FC 5.6: '%s' → null (sai cú pháp hoặc không hữu hạn)", (chuoi) => {
    expect(docTyLePhanTram(chuoi)).toBeNull();
  });
});
