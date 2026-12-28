using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.UnitTests.NgonNgu;

/// <summary>
/// B01 — Kiểm thử bộ phân giải header X-App-Language theo hợp đồng I18N-1.
/// </summary>
public sealed class NgonNguUngDungTests
{
    [Fact]
    public void PhanGiaiHeader_ThieuHoacRong_TraVeVi()
    {
        Assert.Equal(NgonNguUngDung.Vi, NgonNguUngDungExtensions.PhanGiaiHeader(null));
        Assert.Equal(NgonNguUngDung.Vi, NgonNguUngDungExtensions.PhanGiaiHeader([]));
        Assert.Equal(NgonNguUngDung.Vi, NgonNguUngDungExtensions.PhanGiaiHeader([""]));
        Assert.Equal(NgonNguUngDung.Vi, NgonNguUngDungExtensions.PhanGiaiHeader(["   "]));
        Assert.Equal(NgonNguUngDung.Vi, NgonNguUngDungExtensions.PhanGiaiHeader([null]));
    }

    [Theory]
    [InlineData("en", NgonNguUngDung.En)]
    [InlineData(" en ", NgonNguUngDung.En)]
    [InlineData("\ten\t", NgonNguUngDung.En)]
    [InlineData("vi", NgonNguUngDung.Vi)]
    [InlineData(" vi ", NgonNguUngDung.Vi)]
    public void PhanGiaiHeader_GiaTriHopLe_TraVeDungNgonNgu(string giaTri, NgonNguUngDung kyVong)
    {
        Assert.Equal(kyVong, NgonNguUngDungExtensions.PhanGiaiHeader([giaTri]));
    }

    [Theory]
    [InlineData("EN")]
    [InlineData("Vi")]
    [InlineData("en-US")]
    [InlineData("vi-VN")]
    [InlineData("en,vi")]
    [InlineData("*")]
    [InlineData("fr")]
    [InlineData("en;q=0.9")]
    public void PhanGiaiHeader_GiaTriKhongHopLe_TraVeVi(string giaTri)
    {
        Assert.Equal(NgonNguUngDung.Vi, NgonNguUngDungExtensions.PhanGiaiHeader([giaTri]));
    }

    [Fact]
    public void PhanGiaiHeader_LapNhieuHeader_TraVeVi()
    {
        Assert.Equal(NgonNguUngDung.Vi, NgonNguUngDungExtensions.PhanGiaiHeader(["en", "en"]));
        Assert.Equal(NgonNguUngDung.Vi, NgonNguUngDungExtensions.PhanGiaiHeader(["en", "vi"]));
    }

    [Fact]
    public void LayMa_TraVeDungMaChuan()
    {
        Assert.Equal("vi", NgonNguUngDung.Vi.LayMa());
        Assert.Equal("en", NgonNguUngDung.En.LayMa());
    }
}

