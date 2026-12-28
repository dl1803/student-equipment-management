package com.nhom13.quanlymuontra.data.ngonngu;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import com.google.gson.JsonElement;
import com.google.gson.JsonObject;
import com.google.gson.JsonParseException;
import com.google.gson.JsonParser;
import com.google.gson.JsonPrimitive;

/**
 * Kiểm tra nghiêm ngặt biên JSON của {@code /api/v1/auth/ngon-ngu}: phân biệt rõ khóa {@code
 * ngonNgu} bị thiếu, giá trị {@code null}, chuỗi hợp lệ ({@code vi}/{@code en}) và giá trị sai.
 */
public final class BoPhanTichTuyChonNgonNgu {

    public static final class KetQuaDoc {
        public final boolean hopLe;
        @Nullable public final NgonNgu ngonNgu;

        private KetQuaDoc(boolean hopLe, @Nullable NgonNgu ngonNgu) {
            this.hopLe = hopLe;
            this.ngonNgu = ngonNgu;
        }

        @NonNull
        public static KetQuaDoc hopLe(@Nullable NgonNgu ngonNgu) {
            return new KetQuaDoc(true, ngonNgu);
        }

        @NonNull
        public static KetQuaDoc khongHopLe() {
            return new KetQuaDoc(false, null);
        }
    }

    private static final String KHOA_NGON_NGU = "ngonNgu";

    private BoPhanTichTuyChonNgonNgu() {}

    @NonNull
    public static KetQuaDoc docTuyChon(@Nullable String json) {
        if (json == null || json.isEmpty()) {
            return KetQuaDoc.khongHopLe();
        }
        try {
            JsonElement goc = JsonParser.parseString(json);
            if (!goc.isJsonObject()) {
                return KetQuaDoc.khongHopLe();
            }
            JsonObject doiTuong = goc.getAsJsonObject();
            if (!doiTuong.has(KHOA_NGON_NGU)) {
                return KetQuaDoc.khongHopLe();
            }
            JsonElement giaTri = doiTuong.get(KHOA_NGON_NGU);
            if (giaTri.isJsonNull()) {
                return KetQuaDoc.hopLe(null);
            }
            if (!giaTri.isJsonPrimitive()) {
                return KetQuaDoc.khongHopLe();
            }
            JsonPrimitive nguyenThuy = giaTri.getAsJsonPrimitive();
            if (!nguyenThuy.isString()) {
                return KetQuaDoc.khongHopLe();
            }
            NgonNgu ngonNgu = NgonNgu.tuMa(nguyenThuy.getAsString());
            return ngonNgu != null ? KetQuaDoc.hopLe(ngonNgu) : KetQuaDoc.khongHopLe();
        } catch (JsonParseException | IllegalStateException e) {
            return KetQuaDoc.khongHopLe();
        }
    }

    /** Phân tích phản hồi PUT 200: bắt buộc có chuỗi {@code vi} hoặc {@code en}, không null. */
    @Nullable
    public static NgonNgu docDaLuu(@Nullable String json) {
        KetQuaDoc ketQua = docTuyChon(json);
        if (!ketQua.hopLe || ketQua.ngonNgu == null) {
            return null;
        }
        return ketQua.ngonNgu;
    }

    /** Phân tích trường {@code ngonNguNoiDung} của thông báo; thiếu trường coi là {@code vi}. */
    @Nullable
    public static NgonNgu docNgonNguThongBao(@Nullable String giaTri) {
        if (giaTri == null) {
            return NgonNgu.VI;
        }
        return NgonNgu.tuMa(giaTri);
    }
}
