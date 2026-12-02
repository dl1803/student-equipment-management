using ClosedXML.Excel;

namespace QuanLyMuonTra.Modules.BaoCao.Application;

public static class GhiXlsxBaoCao
{
    public static byte[] Ghi<TDong>(string loai, IReadOnlyList<CotBaoCao<TDong>> cacCot, IReadOnlyList<TDong> dsDong)
    {
        using var sach = new XLWorkbook();
        var trang = sach.Worksheets.Add(loai);
        for (var c = 0; c < cacCot.Count; c++)
        {
            trang.Cell(1, c + 1).Value = cacCot[c].TieuDe;
        }

        for (var h = 0; h < dsDong.Count; h++)
        {
            for (var c = 0; c < cacCot.Count; c++)
            {
                var giaTri = cacCot[c].LayGiaTri(dsDong[h]);
                var o = trang.Cell(h + 2, c + 1);
                switch (giaTri)
                {
                    case null:
                        break;
                    case int so:
                        o.Value = so;
                        break;
                    default:
                        o.Value = DinhDangGiaTri.ChuoiHoa(giaTri);
                        break;
                }
            }
        }

        using var luong = new MemoryStream();
        sach.SaveAs(luong);

        return luong.ToArray();
    }
}
