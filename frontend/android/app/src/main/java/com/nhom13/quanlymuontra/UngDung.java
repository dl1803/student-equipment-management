package com.nhom13.quanlymuontra;

import android.annotation.SuppressLint;
import android.app.Application;
import android.util.Log;
import androidx.annotation.NonNull;
import com.bumptech.glide.Glide;
import com.bumptech.glide.GlideBuilder;
import com.nhom13.quanlymuontra.data.ngonngu.QuanLyNgonNgu;
import com.nhom13.quanlymuontra.ui.ngonngu.ChonNgonNguDialogFragment;

/** Lớp {@link Application}: nơi duy nhất tạo {@link AppContainer} (FA 5.1). */
public class UngDung extends Application {

    private AppContainer appContainer;

    @Override
    @SuppressLint("VisibleForTests")
    public void onCreate() {
        super.onCreate();
        // D27-L (FA 5.7): Glide mặc định ghi "Load failed for [<URL>]" ở mức WARN khi tải ảnh lỗi,
        // mà URL ảnh tình trạng là URL ký có token. Đặt mức ERROR để URL không vào nhật ký hệ
        // thống. Phải chạy trước mọi Glide.with(...), nên đặt ở đây, trước khi tạo AppContainer.
        // Không dùng AppGlideModule vì cần thêm thư viện biên dịch chưa được nhóm duyệt (FC 1.4).
        Glide.init(this, new GlideBuilder().setLogLevel(Log.ERROR));
        appContainer = AppContainer.taoChoUngDung(this);
        QuanLyNgonNgu quanLyNgonNgu = appContainer.getQuanLyNgonNgu();
        if (quanLyNgonNgu != null) {
            ChonNgonNguDialogFragment.apDungLocale(quanLyNgonNgu.getDangXem());
        }
    }

    @NonNull
    public AppContainer getAppContainer() {
        return appContainer;
    }
}
