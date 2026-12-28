package com.nhom13.quanlymuontra;

import android.content.Context;
import android.os.Handler;
import android.os.Looper;
import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import com.nhom13.quanlymuontra.data.api.OkHttpClientFactory;
import com.nhom13.quanlymuontra.data.ngonngu.KhoNgonNgu;
import com.nhom13.quanlymuontra.data.ngonngu.QuanLyNgonNgu;
import com.nhom13.quanlymuontra.data.repository.DangKyChoRepository;
import com.nhom13.quanlymuontra.data.repository.HoSoMuonRepository;
import com.nhom13.quanlymuontra.data.repository.NgonNguRepository;
import com.nhom13.quanlymuontra.data.repository.PhieuMuonRepository;
import com.nhom13.quanlymuontra.data.repository.PhieuYeuCauRepository;
import com.nhom13.quanlymuontra.data.repository.ThongBaoRepository;
import com.nhom13.quanlymuontra.data.repository.TraCuuRepository;
import com.nhom13.quanlymuontra.data.repository.ViPhamRepository;
import com.nhom13.quanlymuontra.data.repository.XacThucRepository;
import com.nhom13.quanlymuontra.data.session.SessionManager;
import com.nhom13.quanlymuontra.data.session.TokenStore;
import com.nhom13.quanlymuontra.generated.JSON;
import com.nhom13.quanlymuontra.generated.api.SinhVienApi;
import com.nhom13.quanlymuontra.generated.api.XacThucApi;
import okhttp3.HttpUrl;
import okhttp3.OkHttpClient;
import retrofit2.Retrofit;
import retrofit2.converter.gson.GsonConverterFactory;

/**
 * Điểm lắp ráp duy nhất của ứng dụng, tạo một lần trong {@link UngDung} (FA 5.1, ĐX-FA-12).
 *
 * <p>Không dùng framework DI: các thành phần dùng chung ({@code OkHttpClient}, client Retrofit,
 * {@code SessionManager}, các {@code Repository}) được tạo thủ công tại đây và chỉ được thêm vào
 * khi lớp của chúng tồn tại, để không có trường nào không có người dùng. {@code ViewModel} nhận phụ
 * thuộc qua {@link AppViewModelFactory}, không tự truy cập lớp này.
 *
 * <p>Hàm tạo nhận sẵn các thành phần để kiểm thử dựng bằng bản giả; bản dùng thật do {@link
 * #taoChoUngDung(Context)} lắp ráp. D07-L thêm {@link HoSoMuonRepository}; D08-L thêm {@link
 * TraCuuRepository}; D11-L thêm {@link PhieuYeuCauRepository}; D13-L thêm {@link
 * DangKyChoRepository}. D14-L thêm {@link PhieuMuonRepository}. D15-L thêm {@link
 * ViPhamRepository}. D16-L thêm {@link ThongBaoRepository}.
 */
public final class AppContainer {

    private final SessionManager sessionManager;
    private final XacThucRepository xacThucRepository;
    private final HoSoMuonRepository hoSoMuonRepository;
    private final TraCuuRepository traCuuRepository;
    private final PhieuYeuCauRepository phieuYeuCauRepository;
    private final DangKyChoRepository dangKyChoRepository;
    private final PhieuMuonRepository phieuMuonRepository;
    private final ViPhamRepository viPhamRepository;
    private final ThongBaoRepository thongBaoRepository;
    @Nullable private final QuanLyNgonNgu quanLyNgonNgu;
    @Nullable private final NgonNguRepository ngonNguRepository;

    public AppContainer(
            @NonNull SessionManager sessionManager,
            @NonNull XacThucRepository xacThucRepository,
            @NonNull HoSoMuonRepository hoSoMuonRepository,
            @NonNull TraCuuRepository traCuuRepository,
            @NonNull PhieuYeuCauRepository phieuYeuCauRepository,
            @NonNull DangKyChoRepository dangKyChoRepository,
            @NonNull PhieuMuonRepository phieuMuonRepository,
            @NonNull ViPhamRepository viPhamRepository,
            @NonNull ThongBaoRepository thongBaoRepository) {
        this(
                sessionManager,
                xacThucRepository,
                hoSoMuonRepository,
                traCuuRepository,
                phieuYeuCauRepository,
                dangKyChoRepository,
                phieuMuonRepository,
                viPhamRepository,
                thongBaoRepository,
                null,
                null);
    }

    public AppContainer(
            @NonNull SessionManager sessionManager,
            @NonNull XacThucRepository xacThucRepository,
            @NonNull HoSoMuonRepository hoSoMuonRepository,
            @NonNull TraCuuRepository traCuuRepository,
            @NonNull PhieuYeuCauRepository phieuYeuCauRepository,
            @NonNull DangKyChoRepository dangKyChoRepository,
            @NonNull PhieuMuonRepository phieuMuonRepository,
            @NonNull ViPhamRepository viPhamRepository,
            @NonNull ThongBaoRepository thongBaoRepository,
            @Nullable QuanLyNgonNgu quanLyNgonNgu,
            @Nullable NgonNguRepository ngonNguRepository) {
        this.sessionManager = sessionManager;
        this.xacThucRepository = xacThucRepository;
        this.hoSoMuonRepository = hoSoMuonRepository;
        this.traCuuRepository = traCuuRepository;
        this.phieuYeuCauRepository = phieuYeuCauRepository;
        this.dangKyChoRepository = dangKyChoRepository;
        this.phieuMuonRepository = phieuMuonRepository;
        this.viPhamRepository = viPhamRepository;
        this.thongBaoRepository = thongBaoRepository;
        this.quanLyNgonNgu = quanLyNgonNgu;
        this.ngonNguRepository = ngonNguRepository;
    }

    /**
     * Lắp ráp bản dùng thật (FA 5.5, 5.8): {@code SessionManager} trên kho mã hóa, {@code
     * OkHttpClient} chính (có {@code LanguageInterceptor}, {@code AuthInterceptor} và {@code
     * TokenAuthenticator}), {@code Retrofit} trỏ tới {@code BuildConfig.API_BASE_URL} với bộ chuyển
     * đổi Gson của bộ sinh, rồi các {@code Repository}.
     */
    @NonNull
    public static AppContainer taoChoUngDung(@NonNull Context context) {
        HttpUrl diaChiGoc = HttpUrl.get(BuildConfig.API_BASE_URL);
        SessionManager sessionManager = new SessionManager(TokenStore.create(context));
        QuanLyNgonNgu quanLyNgonNgu = new QuanLyNgonNgu(KhoNgonNgu.tao(context));
        OkHttpClient client =
                OkHttpClientFactory.taoClientChinh(sessionManager, diaChiGoc, quanLyNgonNgu);
        Retrofit retrofit =
                new Retrofit.Builder()
                        .baseUrl(diaChiGoc)
                        .client(client)
                        .addConverterFactory(GsonConverterFactory.create(new JSON().getGson()))
                        .build();
        XacThucRepository xacThucRepository =
                new XacThucRepository(retrofit.create(XacThucApi.class), sessionManager);
        SinhVienApi sinhVienApi = retrofit.create(SinhVienApi.class);
        HoSoMuonRepository hoSoMuonRepository = new HoSoMuonRepository(sinhVienApi);
        TraCuuRepository traCuuRepository = new TraCuuRepository(sinhVienApi);
        PhieuYeuCauRepository phieuYeuCauRepository = new PhieuYeuCauRepository(sinhVienApi);
        DangKyChoRepository dangKyChoRepository = new DangKyChoRepository(sinhVienApi);
        PhieuMuonRepository phieuMuonRepository = new PhieuMuonRepository(sinhVienApi);
        ViPhamRepository viPhamRepository = new ViPhamRepository(sinhVienApi);
        ThongBaoRepository thongBaoRepository = new ThongBaoRepository(sinhVienApi);
        Handler handlerChinh = new Handler(Looper.getMainLooper());
        NgonNguRepository ngonNguRepository =
                new NgonNguRepository(client, diaChiGoc, quanLyNgonNgu, handlerChinh::post);
        return new AppContainer(
                sessionManager,
                xacThucRepository,
                hoSoMuonRepository,
                traCuuRepository,
                phieuYeuCauRepository,
                dangKyChoRepository,
                phieuMuonRepository,
                viPhamRepository,
                thongBaoRepository,
                quanLyNgonNgu,
                ngonNguRepository);
    }

    @NonNull
    public SessionManager getSessionManager() {
        return sessionManager;
    }

    @NonNull
    public XacThucRepository getXacThucRepository() {
        return xacThucRepository;
    }

    @NonNull
    public HoSoMuonRepository getHoSoMuonRepository() {
        return hoSoMuonRepository;
    }

    @NonNull
    public TraCuuRepository getTraCuuRepository() {
        return traCuuRepository;
    }

    @NonNull
    public PhieuYeuCauRepository getPhieuYeuCauRepository() {
        return phieuYeuCauRepository;
    }

    @NonNull
    public DangKyChoRepository getDangKyChoRepository() {
        return dangKyChoRepository;
    }

    @NonNull
    public PhieuMuonRepository getPhieuMuonRepository() {
        return phieuMuonRepository;
    }

    @NonNull
    public ViPhamRepository getViPhamRepository() {
        return viPhamRepository;
    }

    @NonNull
    public ThongBaoRepository getThongBaoRepository() {
        return thongBaoRepository;
    }

    @Nullable
    public QuanLyNgonNgu getQuanLyNgonNgu() {
        return quanLyNgonNgu;
    }

    @Nullable
    public NgonNguRepository getNgonNguRepository() {
        return ngonNguRepository;
    }
}
