namespace QuanLyMuonTra.Modules.BaoCao.Application;

public sealed record CotBaoCao<TDong>(string KhoaJson, string TieuDe, Func<TDong, object?> LayGiaTri);
