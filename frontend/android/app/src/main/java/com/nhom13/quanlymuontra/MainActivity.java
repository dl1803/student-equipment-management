package com.nhom13.quanlymuontra;

import android.graphics.drawable.Drawable;
import android.os.Bundle;
import android.view.View;
import androidx.annotation.Nullable;
import androidx.appcompat.app.AppCompatActivity;
import androidx.appcompat.app.AppCompatDelegate;
import androidx.core.graphics.Insets;
import androidx.core.os.LocaleListCompat;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowCompat;
import androidx.core.view.WindowInsetsCompat;
import androidx.navigation.NavController;
import androidx.navigation.NavDestination;
import androidx.navigation.NavGraph;
import androidx.navigation.NavOptions;
import androidx.navigation.fragment.NavHostFragment;
import com.nhom13.quanlymuontra.data.ngonngu.NgonNgu;
import com.nhom13.quanlymuontra.data.ngonngu.QuanLyNgonNgu;
import com.nhom13.quanlymuontra.data.repository.NgonNguRepository;
import com.nhom13.quanlymuontra.data.session.SessionManager;
import com.nhom13.quanlymuontra.data.session.TrangThaiPhien;
import com.nhom13.quanlymuontra.databinding.ActivityMainBinding;
import com.nhom13.quanlymuontra.ui.hoso.HoSoMuonFragmentArgs;
import com.nhom13.quanlymuontra.ui.ngonngu.ChonNgonNguDialogFragment;

/**
 * Activity duy nhất (FA 5.3): chứa {@code NavHostFragment}, thanh tiêu đề (CMP-28) và thanh điều
 * hướng dưới (CMP-27), và quan sát trạng thái phiên để đưa người dùng về đăng nhập khi phiên kết
 * thúc.
 *
 * <p>Chuyển tab không dùng {@code NavigationUI.setupWithNavController}: hàm đó đưa ngăn xếp về điểm
 * bắt đầu của graph (KhoiDongFragment), mà KhoiDongFragment đã bị gỡ khỏi ngăn xếp sau khi khởi
 * động. Ở đây dùng cùng các tùy chọn (một bản duy nhất, lưu và khôi phục trạng thái) nhưng đưa ngăn
 * xếp về {@code trangChuFragment} (màn hình gốc luôn nằm ở đáy ngăn xếp sau khi khởi động/đăng
 * nhập), giúp phím Back ở các tab phụ quay về Trang chủ trước khi thoát ứng dụng (FA 5.3).
 *
 * <p>D07-L: (1) SCR-SV-14 là màn hình gốc nhưng có nút Quay lại khi mở từ Xem lý do, từ ô Hồ sơ
 * mượn ở Trang chủ hoặc ở chế độ bị chặn (Wireframes ĐX-WF-14); mở từ thanh điều hướng thì không
 * có. (2) Chạm tab Hồ sơ không khôi phục trạng thái đã lưu, vì bản đã lưu có thể mang {@code
 * coNutQuayLai=true} của lần mở trước và làm hiện nút Quay lại sai khi chạm tab.
 *
 * <p>Chạm tab Trang chủ cũng dùng {@code taoTuyChonTab(false)} (không khôi phục trạng thái đã lưu):
 * Trang chủ là điểm gốc ở đáy ngăn xếp, khi mở Tra cứu hoặc Hồ sơ từ ô lối vào trên Trang chủ rồi
 * chạm tab Trang chủ, {@code restoreState=true} có thể khôi phục lại chính màn hình vừa pop, khiến
 * phải chạm tab Trang chủ hai lần mới quay về được.
 */
public class MainActivity extends AppCompatActivity {

    /** Bốn màn hình gốc có thanh điều hướng dưới; mã trùng mã mục trong menu_bottom_nav.xml. */
    private static final int[] TAB_GOC = {
        R.id.trangChuFragment,
        R.id.traCuuThietBiFragment,
        R.id.thongBaoFragment,
        R.id.hoSoMuonFragment
    };

    private ActivityMainBinding binding;
    private NavController dieuHuong;
    private SessionManager sessionManager;
    @Nullable private QuanLyNgonNgu quanLyNgonNgu;
    @Nullable private NgonNguRepository ngonNguRepository;

    @Override
    protected void onCreate(@Nullable Bundle savedInstanceState) {
        AppContainer container = ((UngDung) getApplication()).getAppContainer();
        quanLyNgonNgu = container.getQuanLyNgonNgu();
        ngonNguRepository = container.getNgonNguRepository();
        if (savedInstanceState == null && quanLyNgonNgu != null) {
            LocaleListCompat heThong = AppCompatDelegate.getApplicationLocales();
            if (heThong.isEmpty()) {
                ChonNgonNguDialogFragment.apDungLocale(quanLyNgonNgu.getDangXem());
            } else {
                quanLyNgonNgu.dongBoTuHeThong(
                        NgonNgu.tuLocale(heThong.get(0)),
                        container.getSessionManager().getTokenPair() != null);
            }
        }
        super.onCreate(savedInstanceState);
        // targetSdk 36 bắt buộc giao diện tràn viền: tự đệm theo lề an toàn của hệ thống.
        WindowCompat.setDecorFitsSystemWindows(getWindow(), false);
        binding = ActivityMainBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        ViewCompat.setOnApplyWindowInsetsListener(
                binding.getRoot(),
                (khung, lePhuHeThong) -> {
                    Insets le =
                            lePhuHeThong.getInsets(
                                    WindowInsetsCompat.Type.systemBars()
                                            | WindowInsetsCompat.Type.displayCutout()
                                            | WindowInsetsCompat.Type.ime());
                    khung.setPadding(le.left, le.top, le.right, le.bottom);
                    return WindowInsetsCompat.CONSUMED;
                });

        sessionManager = ((UngDung) getApplication()).getAppContainer().getSessionManager();
        NavHostFragment navHost =
                (NavHostFragment) getSupportFragmentManager().findFragmentById(R.id.fcv_dieu_huong);
        dieuHuong = navHost.getNavController();

        caiThanhTieuDe();
        caiThanhDieuHuong();
        dieuHuong.addOnDestinationChangedListener(
                (boDieuHuong, dich, thamSo) -> capNhatKhung(dich, thamSo));

        // Tiến trình bị hệ điều hành hủy rồi dựng lại: ngăn xếp điều hướng được khôi phục nhưng
        // SessionManager mới còn trống. Đọc lại phiên; nếu không còn thì trạng thái KHONG_CO_PHIEN
        // đưa
        // người dùng về đăng nhập ở bước quan sát bên dưới.
        if (savedInstanceState != null
                && sessionManager.getTrangThaiPhien().getValue() == TrangThaiPhien.CHUA_KHOI_PHUC) {
            sessionManager.restore();
        }
        sessionManager.getTrangThaiPhien().observe(this, this::khiTrangThaiPhienDoi);
    }

    @Override
    protected void onResume() {
        super.onResume();
        if (quanLyNgonNgu != null) {
            LocaleListCompat heThong = AppCompatDelegate.getApplicationLocales();
            if (!heThong.isEmpty()) {
                quanLyNgonNgu.dongBoTuHeThong(
                        NgonNgu.tuLocale(heThong.get(0)), sessionManager.getTokenPair() != null);
            }
        }
    }

    private void caiThanhTieuDe() {
        binding.tbManHinh.setNavigationContentDescription(R.string.hanh_dong_quay_lai);
        binding.tbManHinh.setNavigationOnClickListener(nut -> dieuHuong.popBackStack());
    }

    private void caiThanhDieuHuong() {
        NavOptions tuyChonKhoiPhuc = taoTuyChonTab(true);
        // D07-L: tab Hồ sơ luôn mở mới; tab Trang chủ luôn về màn hình gốc, không khôi phục bản
        // đã lưu (xem Javadoc của lớp).
        NavOptions tuyChonMoi = taoTuyChonTab(false);
        binding.bnvDieuHuong.setOnItemSelectedListener(
                muc -> {
                    int maMuc = muc.getItemId();
                    NavOptions tuyChon =
                            (maMuc == R.id.trangChuFragment || maMuc == R.id.hoSoMuonFragment)
                                    ? tuyChonMoi
                                    : tuyChonKhoiPhuc;
                    dieuHuong.navigate(maMuc, null, tuyChon);
                    return true;
                });
        // Chạm lại tab đang chọn: về màn hình gốc của tab, không tải lại.
        binding.bnvDieuHuong.setOnItemReselectedListener(
                muc -> dieuHuong.popBackStack(muc.getItemId(), false));
    }

    private static NavOptions taoTuyChonTab(boolean khoiPhucTrangThai) {
        return new NavOptions.Builder()
                .setLaunchSingleTop(true)
                .setRestoreState(khoiPhucTrangThai)
                .setPopUpTo(R.id.trangChuFragment, false, true)
                .build();
    }

    /**
     * Phiên kết thúc (hết hạn, đăng xuất): xóa toàn bộ ngăn xếp đã lưu trong khi {@code
     * trangChuFragment} còn nằm trên ngăn xếp hiện tại rồi mới về đăng nhập bằng action toàn cục
     * (FA 5.3 quy tắc 5, FA 3.5).
     *
     * <p>Không gọi {@code clearBackStack} sau {@code actionGlobalToDangNhapSinhVienFragment}: khi
     * mở một màn hình từ Trang chủ rồi chuyển tab (có {@code popUpTo trangChuFragment
     * saveState=true}), {@code NavController} gắn bản lưu đó vào khóa {@code trangChuFragment}. Nếu
     * đã xóa {@code trangChuFragment} khỏi ngăn xếp trước, {@code clearBackStack(trangChuFragment)}
     * sẽ khôi phục bản lưu lên trên màn hình đăng nhập rồi bỏ qua bước pop vì không tìm thấy {@code
     * trangChuFragment}, làm kẹt màn hình cũ trên khung đã ẩn thanh điều hướng. Ở KhoiDongFragment
     * và màn hình đăng nhập không làm gì: KhoiDongFragment tự điều hướng theo kết quả của nó.
     */
    private void khiTrangThaiPhienDoi(TrangThaiPhien trangThai) {
        if (trangThai == TrangThaiPhien.CO_PHIEN) {
            NavDestination dich = dieuHuong.getCurrentDestination();
            if (dich != null && !laManHinhChung(dich.getId())) {
                taiTuyChonNgonNguBanDau();
            }
            return;
        }
        if (trangThai != TrangThaiPhien.KHONG_CO_PHIEN) {
            return;
        }
        if (quanLyNgonNgu != null) {
            quanLyNgonNgu.ketThucPhien();
            ChonNgonNguDialogFragment.apDungLocale(quanLyNgonNgu.getNgonNguCongKhai());
        }
        NavDestination dich = dieuHuong.getCurrentDestination();
        if (dich == null || laManHinhChung(dich.getId())) {
            return;
        }
        xoaTatCaNganXepDaLuuTruocKhiDangXuat();
        dieuHuong.navigate(NavGraphDirections.actionGlobalToDangNhapSinhVienFragment());
    }

    private void taiTuyChonNgonNguBanDau() {
        if (quanLyNgonNgu == null
                || ngonNguRepository == null
                || quanLyNgonNgu.isDaPhatYeuCauDocBanDau()
                || sessionManager.getTokenPair() == null) {
            return;
        }
        QuanLyNgonNgu.YeuCauDoc yeuCau = quanLyNgonNgu.batDauDocBanDau();
        ngonNguRepository.layNgonNguCuaToi(
                ketQua -> {
                    if (ketQua.thanhCong) {
                        NgonNgu canApDung = quanLyNgonNgu.ghiNhanDocBanDau(yeuCau, ketQua.ngonNgu);
                        if (canApDung != null) {
                            ChonNgonNguDialogFragment.apDungLocale(canApDung);
                        }
                    } else {
                        quanLyNgonNgu.ghiNhanDocBanDauLoi(yeuCau, ketQua.khongHoTro);
                    }
                });
    }

    private void xoaTatCaNganXepDaLuuTruocKhiDangXuat() {
        boolean coTrangChu = coDiemDenTrongNganXep(R.id.trangChuFragment);
        if (coTrangChu) {
            dieuHuong.popBackStack(R.id.trangChuFragment, false);
        }
        NavDestination hienTai = dieuHuong.getCurrentDestination();
        int maGiuLai = coTrangChu ? R.id.trangChuFragment : (hienTai != null ? hienTai.getId() : 0);
        xoaNganXepTrongGraph(dieuHuong.getGraph(), maGiuLai);
        if (coTrangChu) {
            dieuHuong.clearBackStack(R.id.trangChuFragment);
        }
    }

    private void xoaNganXepTrongGraph(NavGraph graph, int maGiuLai) {
        for (NavDestination nut : graph) {
            int maNut = nut.getId();
            if (maNut == maGiuLai || maNut == R.id.trangChuFragment) {
                continue;
            }
            if (nut instanceof NavGraph) {
                xoaNganXepTrongGraph((NavGraph) nut, maGiuLai);
            }
            dieuHuong.clearBackStack(maNut);
        }
    }

    private boolean coDiemDenTrongNganXep(int maDiemDen) {
        try {
            dieuHuong.getBackStackEntry(maDiemDen);
            return true;
        } catch (IllegalArgumentException e) {
            return false;
        }
    }

    /**
     * Bật hoặc ẩn thanh tiêu đề, thanh điều hướng dưới và nút Quay lại theo điểm đến (UI-Screens
     * 4.1).
     */
    private void capNhatKhung(NavDestination dich, @Nullable Bundle thamSo) {
        int ma = dich.getId();
        boolean laManHinhChung = laManHinhChung(ma);
        boolean laTabGoc = laTabGoc(ma);

        if (!laManHinhChung && sessionManager.getTokenPair() != null) {
            taiTuyChonNgonNguBanDau();
        }

        int hienTieuDe = laManHinhChung ? View.GONE : View.VISIBLE;
        binding.tbManHinh.setVisibility(hienTieuDe);
        binding.vDuongKeDuoiTieuDe.setVisibility(hienTieuDe);
        binding.tbManHinh.setTitle(dich.getLabel());
        // Màn hình gốc không có nút Quay lại, trừ SCR-SV-14 ở ngữ cảnh được quy định; màn hình mở
        // chồng có.
        if (coNutQuayLai(ma, laTabGoc, thamSo)) {
            binding.tbManHinh.setNavigationIcon(R.drawable.ic_arrow_back);
        } else {
            binding.tbManHinh.setNavigationIcon((Drawable) null);
        }

        int hienDieuHuong = laTabGoc ? View.VISIBLE : View.GONE;
        binding.bnvDieuHuong.setVisibility(hienDieuHuong);
        binding.vDuongKeTrenDieuHuong.setVisibility(hienDieuHuong);
        if (laTabGoc) {
            binding.bnvDieuHuong.getMenu().findItem(ma).setChecked(true);
        }
    }

    /**
     * Nút Quay lại (ĐX-WF-14): màn hình không phải tab gốc luôn có; SCR-SV-14 chỉ có khi mở từ Xem
     * lý do, từ ô Hồ sơ mượn ở Trang chủ ({@code coNutQuayLai}) hoặc ở chế độ bị chặn ({@code
     * cheDoBiChan}).
     */
    private static boolean coNutQuayLai(int ma, boolean laTabGoc, @Nullable Bundle thamSo) {
        if (!laTabGoc) {
            return true;
        }
        if (ma != R.id.hoSoMuonFragment || thamSo == null) {
            return false;
        }
        HoSoMuonFragmentArgs args = HoSoMuonFragmentArgs.fromBundle(thamSo);
        return args.getCoNutQuayLai() || args.getCheDoBiChan();
    }

    private static boolean laManHinhChung(int ma) {
        return ma == R.id.khoiDongFragment || ma == R.id.dangNhapSinhVienFragment;
    }

    private static boolean laTabGoc(int ma) {
        for (int tab : TAB_GOC) {
            if (tab == ma) {
                return true;
            }
        }
        return false;
    }
}
