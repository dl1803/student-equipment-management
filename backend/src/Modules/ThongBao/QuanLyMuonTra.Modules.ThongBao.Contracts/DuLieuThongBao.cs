namespace QuanLyMuonTra.Modules.ThongBao.Contracts;

public abstract record DuLieuThongBao
{
    public abstract string LoaiThongBao { get; }
}

public sealed record DuLieuNhacHanTra(string MaPhieu, DateTimeOffset HanTra) : DuLieuThongBao
{
    public override string LoaiThongBao => MaLoaiThongBao.NhacHanTra;
}

public sealed record DuLieuQuaHan(string MaPhieu, DateTimeOffset HanTra) : DuLieuThongBao
{
    public override string LoaiThongBao => MaLoaiThongBao.QuaHan;
}

public sealed record DuLieuThietBiChoSanSang(string TenLoai, DateTimeOffset HanGiuCho) : DuLieuThongBao
{
    public override string LoaiThongBao => MaLoaiThongBao.ThietBiChoSanSang;
}

public sealed record DuLieuDuyetYeuCau(string MaYeuCau, DateTimeOffset HanGiuCho) : DuLieuThongBao
{
    public override string LoaiThongBao => MaLoaiThongBao.DuyetHoacTuChoi;
}

public sealed record DuLieuTuChoiYeuCau(string MaYeuCau, string LyDoTuChoi) : DuLieuThongBao
{
    public override string LoaiThongBao => MaLoaiThongBao.DuyetHoacTuChoi;
}

public sealed record DuLieuViPhamPhiPhat(string MaBienBan, long TongTienVnd) : DuLieuThongBao
{
    public override string LoaiThongBao => MaLoaiThongBao.ViPhamPhiPhat;
}

public sealed record DuLieuNhacBaoTri(string MaThietBi, DateOnly NgayDenHan) : DuLieuThongBao
{
    public override string LoaiThongBao => MaLoaiThongBao.NhacBaoTri;
}
