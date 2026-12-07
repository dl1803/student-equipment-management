import http from 'k6/http';
import { check, sleep, fail } from 'k6';
import { Counter, Trend } from 'k6/metrics';
import { SharedArray } from 'k6/data';

const BASE_URL = (__ENV.BASE_URL || '').replace(/\/+$/, '');
const DU_LIEU = __ENV.DU_LIEU || '';
const SO_VU = Number(__ENV.SO_VU || 100);
const THOI_GIAN_NONG_GIAY = Number(__ENV.THOI_GIAN_NONG_GIAY || 60);
const THOI_LUONG_GIU_GIAY = Number(__ENV.THOI_LUONG_GIU_GIAY || 300);
const THINK_GIAY = Number(__ENV.THINK_GIAY || 1);
const TIMEOUT_YEU_CAU = __ENV.TIMEOUT_YEU_CAU || '30s';
const NGUONG_P95_MS = 1500;
const TONG_TOI_DA_GIAY = 720;
const SO_DONG_LOI_TOI_DA_MOI_VU = 3;

if (!BASE_URL) {
    throw new Error('Thiếu biến BASE_URL (ví dụ http://localhost:5283).');
}
if (!DU_LIEU) {
    throw new Error('Thiếu biến DU_LIEU (đường dẫn tuyệt đối tới tệp JSON dữ liệu đo).');
}
if (THOI_GIAN_NONG_GIAY + THOI_LUONG_GIU_GIAY > TONG_TOI_DA_GIAY) {
    throw new Error('Tổng thời lượng vượt 720 giây; access token chỉ có hạn 15 phút.');
}

function docDuLieu() {
    return JSON.parse(open(DU_LIEU).replace(/^\uFEFF/, ''));
}

const dsMaThe = new SharedArray('ds-ma-the', function () { return docDuLieu().dsMaThe; });
const dsThietBi = new SharedArray('ds-thiet-bi', function () { return docDuLieu().dsThietBi; });
const dsMaLoai = new SharedArray('ds-ma-loai', function () { return docDuLieu().dsMaLoai; });
const dsMaPhong = new SharedArray('ds-ma-phong', function () { return docDuLieu().dsMaPhong; });
const dsTuKhoa = new SharedArray('ds-tu-khoa', function () { return docDuLieu().dsTuKhoa; });

const doTraCuu = new Trend('do_tra_cuu', true);
const doKiemThe = new Trend('do_kiem_the', true);
const doKiemThietBi = new Trend('do_kiem_thiet_bi', true);
const phanHoi2xx = new Counter('phan_hoi_2xx');
const phanHoi4xx = new Counter('phan_hoi_4xx');
const phanHoi5xx = new Counter('phan_hoi_5xx');
const phanHoiKhongCo = new Counter('phan_hoi_khong_co');
const loi401 = new Counter('loi_401');

const TRA_CUU = { ma: 'tra_cuu', ten: 'GET /api/v1/sv/tra-cuu/thiet-bi', trend: doTraCuu };
const KIEM_THE = { ma: 'kiem_the', ten: 'GET /api/v1/quay/sinh-vien/the/{maThe}', trend: doKiemThe };
const KIEM_THIET_BI = { ma: 'kiem_thiet_bi', ten: 'POST /api/v1/quay/phieu-muon/kiem-tra-thiet-bi', trend: doKiemThietBi };

let soDongLoiDaGhi = 0;

http.setResponseCallback(http.expectedStatuses(200));

export const options = {
    scenarios: {
        nfr03: {
            executor: 'ramping-vus',
            startVUs: 0,
            stages: [
                { duration: THOI_GIAN_NONG_GIAY + 's', target: SO_VU },
                { duration: THOI_LUONG_GIU_GIAY + 's', target: SO_VU },
            ],
            gracefulRampDown: '30s',
            gracefulStop: '30s',
        },
    },
    setupTimeout: '240s',
    thresholds: {
        'http_req_duration{endpoint:tra_cuu}': ['p(95)<' + NGUONG_P95_MS],
        'http_req_duration{endpoint:kiem_the}': ['p(95)<' + NGUONG_P95_MS],
        'http_req_duration{endpoint:kiem_thiet_bi}': ['p(95)<' + NGUONG_P95_MS],
        do_tra_cuu: ['p(95)<' + NGUONG_P95_MS],
        do_kiem_the: ['p(95)<' + NGUONG_P95_MS],
        do_kiem_thiet_bi: ['p(95)<' + NGUONG_P95_MS],
        loi_401: ['count==0'],
    },
    summaryTrendStats: ['avg', 'min', 'med', 'max', 'p(90)', 'p(95)', 'p(99)'],
};

function tieuDe(token, coBody) {
    const tieuDeYeuCau = { Accept: 'application/json' };
    if (token) {
        tieuDeYeuCau.Authorization = 'Bearer ' + token;
    }
    if (coBody) {
        tieuDeYeuCau['Content-Type'] = 'application/json';
    }
    return tieuDeYeuCau;
}

function docJson(res) {
    try {
        return res.json();
    } catch (e) {
        return null;
    }
}

function dangNhap(duongDan, body, nhan) {
    const res = http.post(BASE_URL + duongDan, JSON.stringify(body), {
        headers: tieuDe(null, true),
        tags: { endpoint: nhan, name: 'POST ' + duongDan },
        timeout: '120s',
    });
    const json = res.status === 200 ? docJson(res) : null;
    if (!json || !json.accessToken) {
        fail('Đăng nhập thất bại (' + nhan + '): HTTP ' + res.status + '.');
    }
    return json.accessToken;
}

function ghiNhan(res, dinhDanh, pha) {
    if (res.status >= 200 && res.status < 300) {
        phanHoi2xx.add(1);
    } else if (res.status >= 400 && res.status < 500) {
        phanHoi4xx.add(1);
    } else if (res.status >= 500) {
        phanHoi5xx.add(1);
    } else {
        phanHoiKhongCo.add(1);
    }
    if (res.status === 401) {
        loi401.add(1);
    }
    if (pha === 'do') {
        dinhDanh.trend.add(res.timings.duration);
    }
    if (res.status !== 200 && soDongLoiDaGhi < SO_DONG_LOI_TOI_DA_MOI_VU) {
        soDongLoiDaGhi += 1;
        console.error('LOI endpoint=' + dinhDanh.ma + ' pha=' + pha + ' status=' + res.status
            + ' thoiGianMs=' + Math.round(res.timings.duration) + ' body=' + String(res.body).substring(0, 300));
    }
}

function guiYeuCau(dinhDanh, phuongThuc, duongDan, token, pha, body) {
    const tuyChon = {
        headers: tieuDe(token, body !== undefined),
        tags: { endpoint: dinhDanh.ma, name: dinhDanh.ten, phase: pha },
        timeout: TIMEOUT_YEU_CAU,
    };
    const res = phuongThuc === 'POST'
        ? http.post(BASE_URL + duongDan, JSON.stringify(body), tuyChon)
        : http.get(BASE_URL + duongDan, tuyChon);
    ghiNhan(res, dinhDanh, pha);
    return res;
}

function duongDanTraCuu(lan) {
    const co = '?trang=1&kichThuoc=20';
    switch (lan % 5) {
        case 1:
            return '/api/v1/sv/tra-cuu/thiet-bi' + co + '&ten=' + encodeURIComponent(dsTuKhoa[lan % dsTuKhoa.length]);
        case 2:
            return '/api/v1/sv/tra-cuu/thiet-bi' + co + '&maLoai=' + dsMaLoai[lan % dsMaLoai.length];
        case 3:
            return '/api/v1/sv/tra-cuu/thiet-bi' + co + '&maPhong=' + dsMaPhong[lan % dsMaPhong.length];
        case 4:
            return '/api/v1/sv/tra-cuu/thiet-bi' + co + '&conHang=true';
        default:
            return '/api/v1/sv/tra-cuu/thiet-bi' + co;
    }
}

function duongDanKiemThe(chiSo) {
    return '/api/v1/quay/sinh-vien/the/' + encodeURIComponent(dsMaThe[chiSo % dsMaThe.length]);
}

function thanKiemThietBi(chiSo) {
    const tb = dsThietBi[chiSo % dsThietBi.length];
    return { maThietBi: tb.maThietBi, maPhong: tb.maPhong, maLoai: tb.maLoai };
}

export function setup() {
    const dsBatBuoc = [dsMaThe, dsThietBi, dsMaLoai, dsMaPhong, dsTuKhoa];
    for (let i = 0; i < dsBatBuoc.length; i++) {
        if (dsBatBuoc[i].length === 0) {
            fail('Tệp dữ liệu đo thiếu hoặc rỗng một trong năm danh sách bắt buộc.');
        }
    }
    const thieu = ['SV_MSSV', 'SV_MAT_KHAU', 'NV_TEN_DANG_NHAP', 'NV_MAT_KHAU'].filter(function (k) { return !__ENV[k]; });
    if (thieu.length > 0) {
        fail('Thiếu biến môi trường: ' + thieu.join(', ') + '.');
    }

    const suc = http.get(BASE_URL + '/health', {
        tags: { endpoint: 'health_khoi_dong', name: 'GET /health' },
        timeout: '120s',
    });
    console.log('KHOI_DONG_HEALTH status=' + suc.status + ' thoiGianMs=' + Math.round(suc.timings.duration));
    if (suc.status !== 200) {
        fail('GET /health không trả 200.');
    }

    const svToken = dangNhap('/api/v1/auth/sinh-vien/dang-nhap', { mssv: __ENV.SV_MSSV, matKhau: __ENV.SV_MAT_KHAU }, 'dang_nhap_sv');
    const nvToken = dangNhap('/api/v1/auth/nhan-vien/dang-nhap', { tenDangNhap: __ENV.NV_TEN_DANG_NHAP, matKhau: __ENV.NV_MAT_KHAU }, 'dang_nhap_nv');

    const mauTraCuu = http.get(BASE_URL + duongDanTraCuu(0), {
        headers: tieuDe(svToken, false),
        tags: { endpoint: 'mau_tra_cuu', name: TRA_CUU.ten },
        timeout: TIMEOUT_YEU_CAU,
    });
    const mauKiemThe = http.get(BASE_URL + duongDanKiemThe(0), {
        headers: tieuDe(nvToken, false),
        tags: { endpoint: 'mau_kiem_the', name: KIEM_THE.ten },
        timeout: TIMEOUT_YEU_CAU,
    });
    const mauKiemThietBi = http.post(BASE_URL + '/api/v1/quay/phieu-muon/kiem-tra-thiet-bi', JSON.stringify(thanKiemThietBi(0)), {
        headers: tieuDe(nvToken, true),
        tags: { endpoint: 'mau_kiem_thiet_bi', name: KIEM_THIET_BI.ten },
        timeout: TIMEOUT_YEU_CAU,
    });
    console.log('MAU tra_cuu=' + mauTraCuu.status + ' kiem_the=' + mauKiemThe.status + ' kiem_thiet_bi=' + mauKiemThietBi.status);
    if (mauTraCuu.status !== 200 || mauKiemThe.status !== 200 || mauKiemThietBi.status !== 200) {
        fail('Yêu cầu mẫu không trả 200; kiểm tra tài khoản, quyền phòng và tệp dữ liệu đo.');
    }

    return { svToken: svToken, nvToken: nvToken, batDau: Date.now() };
}

export default function (du) {
    const pha = (Date.now() - du.batDau) / 1000 < THOI_GIAN_NONG_GIAY ? 'warmup' : 'do';
    const lan = __VU * 31 + __ITER;

    const traCuu = guiYeuCau(TRA_CUU, 'GET', duongDanTraCuu(lan), du.svToken, pha);
    check(traCuu, {
        'tra_cuu: HTTP 200': function (r) { return r.status === 200; },
        'tra_cuu: có danhSach': function (r) { const j = docJson(r); return j !== null && Array.isArray(j.danhSach); },
    });
    sleep(THINK_GIAY);

    const kiemThe = guiYeuCau(KIEM_THE, 'GET', duongDanKiemThe(lan), du.nvToken, pha);
    check(kiemThe, {
        'kiem_the: HTTP 200': function (r) { return r.status === 200; },
        'kiem_the: có maSV': function (r) { const j = docJson(r); return j !== null && typeof j.maSV === 'string'; },
    });
    sleep(THINK_GIAY);

    const kiemThietBi = guiYeuCau(KIEM_THIET_BI, 'POST', '/api/v1/quay/phieu-muon/kiem-tra-thiet-bi', du.nvToken, pha, thanKiemThietBi(lan));
    check(kiemThietBi, {
        'kiem_thiet_bi: HTTP 200': function (r) { return r.status === 200; },
        'kiem_thiet_bi: có maThietBi': function (r) { const j = docJson(r); return j !== null && typeof j.maThietBi === 'string'; },
    });
    sleep(THINK_GIAY);
}
