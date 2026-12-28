using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Api.NgonNgu;

public static class BoPhanGiaiNgonNgu
{
    private static readonly object KhoaNgonNgu = new();

    public static NgonNguUngDung LayNgonNgu(this HttpContext httpContext)
    {
        if (httpContext.Items.TryGetValue(KhoaNgonNgu, out var giaTri) && giaTri is NgonNguUngDung ngonNgu)
        {
            return ngonNgu;
        }

        return NgonNguUngDungExtensions.MacDinh;
    }

    public static void GanNgonNgu(this HttpContext httpContext, NgonNguUngDung ngonNgu)
    {
        httpContext.Items[KhoaNgonNgu] = ngonNgu;
    }
}

