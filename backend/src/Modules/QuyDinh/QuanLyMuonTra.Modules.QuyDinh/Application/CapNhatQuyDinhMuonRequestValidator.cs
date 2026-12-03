using FluentValidation;

namespace QuanLyMuonTra.Modules.QuyDinh.Application;

internal sealed class CapNhatQuyDinhMuonRequestValidator : AbstractValidator<CapNhatQuyDinhMuonRequest>
{
    public CapNhatQuyDinhMuonRequestValidator()
    {
        RuleFor(x => x.MaNhom).NotNull().MinimumLength(1).WithMessage("Mã nhóm sinh viên không được để trống.");
        RuleFor(x => x.DsNgoaiLeTheoLoai).NotNull().WithMessage("Danh sách ngoại lệ theo loại không được để trống.");
    }
}
