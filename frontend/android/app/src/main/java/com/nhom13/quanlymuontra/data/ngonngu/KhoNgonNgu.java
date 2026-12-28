package com.nhom13.quanlymuontra.data.ngonngu;

import android.content.Context;
import android.content.SharedPreferences;
import androidx.annotation.NonNull;

/**
 * Kho lưu duy nhất mã ngôn ngữ công khai ({@code vi} hoặc {@code en}) trên thiết bị. Không lưu
 * thông tin tài khoản hoặc token.
 */
public interface KhoNgonNgu {

    String TEN_TEP = "ngon_ngu_cong_khai";
    String KHOA_MA = "ma";

    @NonNull
    NgonNgu docCongKhai();

    void luuCongKhai(@NonNull NgonNgu ngonNgu);

    @NonNull
    static KhoNgonNgu tao(@NonNull Context context) {
        Context appContext = context.getApplicationContext();
        return new SharedPreferencesKhoNgonNgu(appContext);
    }

    final class SharedPreferencesKhoNgonNgu implements KhoNgonNgu {

        private final Context context;

        SharedPreferencesKhoNgonNgu(@NonNull Context context) {
            this.context = context;
        }

        @NonNull
        @Override
        public NgonNgu docCongKhai() {
            try {
                SharedPreferences prefs =
                        context.getSharedPreferences(TEN_TEP, Context.MODE_PRIVATE);
                NgonNgu ngonNgu = NgonNgu.tuMa(prefs.getString(KHOA_MA, null));
                return ngonNgu != null ? ngonNgu : NgonNgu.VI;
            } catch (RuntimeException e) {
                return NgonNgu.VI;
            }
        }

        @Override
        public void luuCongKhai(@NonNull NgonNgu ngonNgu) {
            try {
                context.getSharedPreferences(TEN_TEP, Context.MODE_PRIVATE)
                        .edit()
                        .putString(KHOA_MA, ngonNgu.getMa())
                        .apply();
            } catch (RuntimeException ignored) {
                // Nếu kho không khả dụng, ứng dụng vẫn tiếp tục chạy với lựa chọn trong bộ nhớ.
            }
        }
    }
}
